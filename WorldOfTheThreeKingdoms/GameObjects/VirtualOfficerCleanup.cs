using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using GameObjects.PersonDetail;

namespace GameObjects
{
    // 只保存设置，候选名单始终从当前局面重新生成。
    [DataContract]
    public sealed class VirtualOfficerCleanup
    {
        [DataMember] public bool Automatic { get; set; }
        [DataMember] public int AbilityLimit { get; set; } = 70;
        [DataMember] public int TotalLimit { get; set; } = 300;
        [DataMember] public int AnnualThreshold { get; set; } = 500;
        [DataMember] public int PopulationLimit { get; set; } = 1000;

        // 子女成年后 IsGeneratedChildren 会清零，编号也可能进入野武将区间。
        // 必须有创建时写入的来源标记，同时满足独立始祖的条件。
        private static bool IsGeneratedOfficer(Person p)
        {
            return p.GeneratedBySearchOrRecruitment && p.ID >= 25000 &&
                p.Alive && p.Available && !p.IsGeneratedChildren &&
                p.Father == null && p.Mother == null && p.Generation == 1 && p.Strain == p.ID;
        }

        internal int Count(GameScenario scenario)
        {
            int count = 0;
            foreach (Person p in scenario.AvailablePersons)
                if (IsGeneratedOfficer(p)) count++;
            return count;
        }

        internal bool IsFull(GameScenario scenario)
        {
            return PopulationLimit > 0 && Count(scenario) >= PopulationLimit;
        }

        private static HashSet<int> ProtectedIds(GameScenario scenario)
        {
            var ids = new HashSet<int>();
            foreach (Faction f in scenario.Factions)
            {
                ids.Add(f.LeaderID);
                ids.Add(f.PrinceID);
            }
            foreach (Architecture a in scenario.Architectures) ids.Add(a.MayorID);
            foreach (Military m in scenario.Militaries)
            {
                ids.Add(m.LeaderID);
                ids.Add(m.FollowedLeaderID);
                if (m.RecruitmentPerson != null) ids.Add(m.RecruitmentPerson.ID);
            }
            foreach (Person pending in scenario.PreparedAvailablePersons) ids.Add(pending.ID);
            foreach (Captive captive in scenario.Captives)
                if (captive.CaptivePerson != null) ids.Add(captive.CaptivePerson.ID);
            foreach (Legion legion in scenario.Legions)
                if (legion.CoreTroop != null && legion.CoreTroop.Leader != null)
                    ids.Add(legion.CoreTroop.Leader.ID);
            foreach (Troop troop in scenario.Troops)
            {
                if (troop.Leader != null) ids.Add(troop.Leader.ID);
                foreach (Person officer in troop.Persons) ids.Add(officer.ID);
            }
            foreach (Person p in scenario.Persons)
            {
                if (p.Father != null) ids.Add(p.Father.ID);
                if (p.Mother != null) ids.Add(p.Mother.ID);
                if (p.Spouse != null) ids.Add(p.Spouse.ID);
                if (p.ConvincingPerson != null) ids.Add(p.ConvincingPerson.ID);
                if (p.WaitForFeiZi != null) ids.Add(p.WaitForFeiZi.ID);
            }
            return ids;
        }

        private bool Eligible(Person p)
        {
            if (p.KeepVirtualOfficer || p.Immortal || p.LocationArchitecture == null ||
                p.LocationTroop != null || p.BelongedCaptive != null ||
                (p.Status != PersonStatus.Normal && p.Status != PersonStatus.NoFaction) ||
                p.OutsideTask != OutsideTaskKind.无 || p.TaskDays > 0 || p.ArrivingDays > 0 ||
                p.RecruitmentMilitary != null || p.Spouse != null || p.huaiyun ||
                p.Brothers.Count > 0 || p.WaitForFeiZi != null ||
                p.Skills.Count > 0 || p.Stunts.Count > 0 || p.RealTitles.Count > 0 ||
                p.UniqueTitles.Count > 0 || p.Treasures.Count > 0) return false;

            // 按含经验的五维比较，避免因受伤、疲劳等临时减益误判。
            int command = p.CommandIncludingExperience, strength = p.StrengthIncludingExperience;
            int intelligence = p.IntelligenceIncludingExperience, politics = p.PoliticsIncludingExperience;
            int glamour = p.GlamourIncludingExperience;
            return command < AbilityLimit && strength < AbilityLimit && intelligence < AbilityLimit &&
                politics < AbilityLimit && glamour < AbilityLimit &&
                command + strength + intelligence + politics + glamour < TotalLimit;
        }

        internal PersonList Candidates(GameScenario scenario)
        {
            var protectedIds = ProtectedIds(scenario);
            var result = new PersonList();
            foreach (Person p in scenario.AvailablePersons)
                if (IsGeneratedOfficer(p) && protectedIds.Add(p.ID) && Eligible(p)) result.Add(p);
            return result;
        }

        internal int Confirm(GameScenario scenario, PersonList preview)
        {
            // 仅处理预览中仍然合格的同一批人物，不补选预览后新增的人物。
            var approved = new Dictionary<int, Person>();
            foreach (Person p in preview) approved[p.ID] = p;
            return Remove(scenario, Candidates(scenario), approved);
        }

        private static int Remove(GameScenario scenario, PersonList current, Dictionary<int, Person> approved)
        {
            var removed = new Dictionary<int, Person>();
            foreach (Person p in current)
            {
                Person original;
                if (approved != null && (!approved.TryGetValue(p.ID, out original) ||
                    !ReferenceEquals(original, p))) continue;
                // 保留人物档案及原 ID，避免年表、关系和旧存档引用指向后来生成的武将。
                p.Status = PersonStatus.None;
                p.LocationArchitecture = null;
                p.Alive = false;
                p.Available = false;
                p.Selected = false;
                removed.Add(p.ID, p);
            }
            if (removed.Count > 0)
            {
                scenario.AvailablePersons.GameObjects.RemoveAll(item =>
                {
                    Person retired;
                    return removed.TryGetValue(item.ID, out retired) && ReferenceEquals(item, retired);
                });
                scenario.ClearPersonStatusCache();
                scenario.ClearPersonWorkCache();
                scenario.JustSaved = false;
            }
            return removed.Count;
        }

        internal void YearPassed(GameScenario scenario)
        {
            if (Automatic && Count(scenario) > AnnualThreshold)
                Remove(scenario, Candidates(scenario), null);
        }
    }
}
