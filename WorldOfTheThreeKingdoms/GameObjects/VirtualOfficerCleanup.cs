using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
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
            return p.GeneratedBySearchOrRecruitment && IsIndependentOfficer(p);
        }

        private static bool IsIndependentOfficer(Person p)
        {
            return p.ID >= 25000 && !p.ExcludeFromLegacyCleanup &&
                p.Alive && p.Available && !p.IsGeneratedChildren &&
                p.Father == null && p.Mother == null && p.Generation == 1 && p.Strain == p.ID;
        }

        internal static void RecordLegacyExclusions(GameScenario scenario, bool fromScenario)
        {
            // 沿用旧档的排除字段。剧本人物、子女及残缺亲子记录优先于任何来源标记。
            // 必须在读档解析父母引用及清空原始编号表之前执行。
            foreach (Person person in scenario.Persons)
            {
                if (person.ID < 25000) continue;
                int father, mother;
                if (fromScenario || person.IsGeneratedChildren ||
                    !scenario.FatherIds.TryGetValue(person.ID, out father) || father != -1 ||
                    !scenario.MotherIds.TryGetValue(person.ID, out mother) || mother != -1)
                    person.ExcludeFromLegacyCleanup = true;
            }
        }

        internal sealed class CleanupScan
        {
            internal readonly PersonList Identified = new PersonList();
            internal readonly PersonList Selectable = new PersonList();
            internal readonly PersonList Candidates = new PersonList();
            internal readonly Dictionary<string, PersonList> Retained = new Dictionary<string, PersonList>();

            // 只从本次可选名单取快照。查看名单时界面会重置 Selected，不能在删除时再读它。
            internal PersonList SelectedOfficers()
            {
                var selected = new PersonList();
                foreach (Person p in Selectable)
                    if (p.Selected) selected.Add(p);
                return selected;
            }

            internal void Add(Person p, string reason)
            {
                Identified.Add(p);
                if (reason == null)
                {
                    Candidates.Add(p);
                    return;
                }
                PersonList group;
                if (!Retained.TryGetValue(reason, out group))
                    Retained.Add(reason, group = new PersonList());
                group.Add(p);
            }
        }

        private static readonly Regex Discovery = new Regex(
            @"\A于([1-9][0-9]{0,3})年([1-9]|1[0-2])月在([^被。，\s]{1,32})被([^被。，\s]{1,32})发掘成才。");

        private static Match DiscoveryRecord(Person p)
        {
            var bio = p.PersonBiography;
            if (bio == null || bio.ID != p.ID || bio.FactionColor != 52 ||
                !string.IsNullOrEmpty(bio.History) || !string.IsNullOrEmpty(bio.Romance) ||
                string.IsNullOrEmpty(bio.Brief)) return null;
            var match = Discovery.Match(bio.Brief);
            if (!match.Success || int.Parse(match.Groups[1].Value) != p.YearAvailable) return null;
            return match;
        }

        // 旧档仅允许单独手动扫描，绝不把推断结果写成新版本的来源标记。
        internal CleanupScan ScanLegacy(GameScenario scenario, GameScenario original)
        {
            if (original == null || string.IsNullOrWhiteSpace(scenario.ScenarioTitle) ||
                original.ScenarioTitle != scenario.ScenarioTitle ||
                original.ScenarioDescription != scenario.ScenarioDescription ||
                original.Persons == null || original.Persons.Count == 0 || original.Date == null ||
                original.Date.Year < 1 || original.Date.Month < 1 || original.Date.Month > 12 ||
                original.Date.Year > scenario.Date.Year) return null;

            var known = new Dictionary<int, Person>();
            var names = new HashSet<string>();
            var cities = new HashSet<string>();
            foreach (Architecture city in scenario.Architectures) cities.Add(city.Name);
            foreach (Person person in scenario.Persons)
            {
                if (known.ContainsKey(person.ID)) return null;
                known.Add(person.ID, person);
                names.Add(person.Name);
            }

            var originalIds = new HashSet<int>();
            var originalNames = new HashSet<string>();
            foreach (Person person in original.Persons)
            {
                Person current;
                if (!originalIds.Add(person.ID) || !known.TryGetValue(person.ID, out current) ||
                    string.IsNullOrEmpty(person.Name) || person.Name != current.Name) return null;
                originalNames.Add(person.Name);
            }

            var scan = new CleanupScan();
            var protectedIds = ProtectedIds(scenario);
            foreach (Person p in scenario.AvailablePersons)
            {
                Person current;
                if (p.GeneratedBySearchOrRecruitment ||
                    !IsIndependentOfficer(p) || originalIds.Contains(p.ID) || originalNames.Contains(p.Name) ||
                    !known.TryGetValue(p.ID, out current) || !ReferenceEquals(current, p)) continue;
                var match = DiscoveryRecord(p);
                if (match == null || !cities.Contains(match.Groups[3].Value) ||
                    !names.Contains(match.Groups[4].Value) || match.Groups[4].Value == p.Name) continue;
                int year = p.YearAvailable;
                int month = int.Parse(match.Groups[2].Value);
                if (year < original.Date.Year || year > scenario.Date.Year ||
                    (year == original.Date.Year && month < original.Date.Month) ||
                    (year == scenario.Date.Year && month > scenario.Date.Month)) continue;
                Classify(scan, p, protectedIds);
            }
            return scan;
        }

        internal static bool MatchesBackup(GameScenario scenario, GameScenario copy)
        {
            if (copy == null || copy.ScenarioTitle != scenario.ScenarioTitle ||
                copy.DaySince != scenario.DaySince || copy.Persons == null ||
                copy.Persons.Count != scenario.Persons.Count || copy.FatherIds == null ||
                copy.MotherIds == null) return false;
            var saved = new Dictionary<int, Person>();
            foreach (Person person in copy.Persons)
            {
                if (saved.ContainsKey(person.ID)) return false;
                saved.Add(person.ID, person);
            }
            foreach (Person p in scenario.Persons)
            {
                Person other;
                int father, mother;
                if (!saved.TryGetValue(p.ID, out other) || other.Name != p.Name ||
                    other.Alive != p.Alive || other.Available != p.Available ||
                    !copy.FatherIds.TryGetValue(p.ID, out father) || father != (p.Father?.ID ?? -1) ||
                    !copy.MotherIds.TryGetValue(p.ID, out mother) || mother != (p.Mother?.ID ?? -1))
                    return false;
            }
            return true;
        }

        internal int ConfirmLegacy(GameScenario scenario, GameScenario original, PersonList preview, bool manualSelection = false)
        {
            var current = ScanLegacy(scenario, original);
            if (current == null) return 0;
            var approved = new Dictionary<int, Person>();
            foreach (Person p in preview) approved[p.ID] = p;
            return Remove(scenario, manualSelection ? current.Selectable : current.Candidates, approved);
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

        // 每人只列首个保留原因，预览、确认及年末清理共用同一判定。
        private void Classify(CleanupScan scan, Person p, HashSet<int> protectedIds)
        {
            string reason = ProtectionReason(p, protectedIds);
            if (reason == null)
            {
                scan.Selectable.Add(p);
                reason = AbilityReason(p);
            }
            scan.Add(p, reason);
        }

        private static string ProtectionReason(Person p, HashSet<int> protectedIds)
        {
            if (p.KeepVirtualOfficer) return "已指定保留";
            if (!protectedIds.Add(p.ID)) return "任职、部队或人物关联";
            if (p.Immortal) return "不死武将";
            if (p.LocationArchitecture == null || p.LocationTroop != null || p.BelongedCaptive != null ||
                (p.Status != PersonStatus.Normal && p.Status != PersonStatus.NoFaction))
                return "出征、被俘或状态受限";
            if (p.OutsideTask != OutsideTaskKind.无 || p.TaskDays > 0 || p.ArrivingDays > 0 ||
                p.RecruitmentMilitary != null) return "任务、移动或征兵中";
            if (p.Spouse != null || p.huaiyun || p.Brothers.Count > 0 || p.WaitForFeiZi != null)
                return "婚姻、亲属或结义关系";
            if (p.Stunts.Count > 0) return "拥有特技";
            if (p.RealTitles.Count > 0 || p.UniqueTitles.Count > 0) return "拥有称号";
            if (p.Treasures.Count > 0) return "持有宝物";

            return null;
        }

        private string AbilityReason(Person p)
        {
            // 按含经验的五维比较，避免因受伤、疲劳等临时减益误判。
            int command = p.CommandIncludingExperience, strength = p.StrengthIncludingExperience;
            int intelligence = p.IntelligenceIncludingExperience, politics = p.PoliticsIncludingExperience;
            int glamour = p.GlamourIncludingExperience;
            if (command >= AbilityLimit || strength >= AbilityLimit || intelligence >= AbilityLimit ||
                politics >= AbilityLimit || glamour >= AbilityLimit) return "五维最高值 ≥ " + AbilityLimit;
            if (command + strength + intelligence + politics + glamour >= TotalLimit)
                return "五维总和 ≥ " + TotalLimit;
            return null;
        }

        internal CleanupScan Scan(GameScenario scenario)
        {
            var protectedIds = ProtectedIds(scenario);
            var scan = new CleanupScan();
            // 活动名单必须指向总表中唯一的同一人物，避免编号冲突或残留对象被选中。
            var known = new Dictionary<int, Person>();
            foreach (Person p in scenario.Persons)
            {
                if (p.ID < 25000) continue;
                known[p.ID] = known.ContainsKey(p.ID) ? null : p;
            }
            foreach (Person p in scenario.AvailablePersons)
            {
                Person current;
                if (!IsGeneratedOfficer(p) || !known.TryGetValue(p.ID, out current) ||
                    !ReferenceEquals(current, p) || DiscoveryRecord(p) == null) continue;
                Classify(scan, p, protectedIds);
            }
            return scan;
        }

        internal PersonList Candidates(GameScenario scenario)
        {
            return Scan(scenario).Candidates;
        }

        internal int Confirm(GameScenario scenario, PersonList preview, bool manualSelection = false)
        {
            // 仅处理预览中仍然合格的同一批人物，不补选预览后新增的人物。
            var approved = new Dictionary<int, Person>();
            foreach (Person p in preview) approved[p.ID] = p;
            var current = Scan(scenario);
            return Remove(scenario, manualSelection ? current.Selectable : current.Candidates, approved);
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
