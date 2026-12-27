using GameObjects;
using GameObjects.PersonDetail;
using System.Runtime.Serialization.Json;
var c = new VirtualOfficerCleanup();
var s = new GameScenario();
Person Add()
{
    int id = 25000 + s.Persons.Count;
    var p = new Person { ID = id, Strain = id, Name = "武将" + id,
        PersonBiography = new() { ID = id, Brief = "于215年3月在洛阳被曹操发掘成才。" } };
    s.FatherIds[id] = s.MotherIds[id] = -1;
    s.Persons.Add(p); s.AvailablePersons.Add(p); return p;
}
int n = 0;
void Check(bool ok) { if (!ok) throw new Exception("Failed " + (n + 1)); n++; }
// 来源标记和其他资料矛盾时，以保护为准。模拟读档后双亲引用已清空。
var scenarioOfficer = Add();
VirtualOfficerCleanup.RecordLegacyExclusions(s, true);
Check(c.Confirm(s, new PersonList { scenarioOfficer }, manualSelection: true) == 0);
s = new();
var excluded = Add(); excluded.ExcludeFromLegacyCleanup = true;
var orphan = Add(); s.FatherIds[orphan.ID] = 999999;
var incomplete = Add(); s.MotherIds.Remove(incomplete.ID);
var grownChild = Add(); grownChild.IsGeneratedChildren = true;
var chronicled = Add(); chronicled.PersonBiography.History = "史实资料";
var childBio = Add(); childBio.PersonBiography.Brief = "某之长子，某之长子。在200年1月于洛阳出生。";
var withoutBio = Add(); withoutBio.PersonBiography = null;
var wrongId = Add(); wrongId.PersonBiography.ID++;
VirtualOfficerCleanup.RecordLegacyExclusions(s, false);
s.FatherIds.Clear(); s.MotherIds.Clear();
grownChild.IsGeneratedChildren = false;
Check(c.Scan(s).Selectable.Count == 0);
Check(c.Confirm(s, s.Persons, manualSelection: true) == 0);
var annual = new VirtualOfficerCleanup { Automatic = true, AnnualThreshold = 0 };
annual.YearPassed(s);
Check(s.Persons.All(p => p.Alive));
var eligible = Add();
var selectedBeforeChange = c.Scan(s).Selectable;
Check(selectedBeforeChange.Single() == eligible);
eligible.PersonBiography.Romance = "演义资料";
Check(c.Confirm(s, selectedBeforeChange, manualSelection: true) == 0 && eligible.Alive);
s = new();
var duplicate = Add();
s.Persons.Add(new Person { ID = duplicate.ID, GeneratedBySearchOrRecruitment = false });
Check(c.Confirm(s, new PersonList { duplicate }, manualSelection: true) == 0);
s = new();
var detached = Add();
s.Persons.Clear();
Check(c.Confirm(s, new PersonList { detached }, manualSelection: true) == 0);
s = new();
// 即使其他界面残留勾选标记，也只能快照本次列表。确认前重新取得的双亲信息必须生效。
var historicalSelection = Add(); historicalSelection.GeneratedBySearchOrRecruitment = false;
var adultSelection = Add(); adultSelection.Generation = 2;
var unselected = Add();
var selectedOfficer = Add(); selectedOfficer.StrengthIncludingExperience = 92;
var newlyRelated = Add();
var mixed = c.Scan(s);
historicalSelection.Selected = adultSelection.Selected = selectedOfficer.Selected = newlyRelated.Selected = true;
var snapshot = mixed.SelectedOfficers();
Check(snapshot.SequenceEqual(new[] { selectedOfficer, newlyRelated }));
selectedOfficer.Selected = newlyRelated.Selected = false;
unselected.Selected = true;
newlyRelated.Mother = historicalSelection;
Check(c.Confirm(s, snapshot, manualSelection: true) == 1);
Check(!selectedOfficer.Alive && historicalSelection.Alive && adultSelection.Alive && newlyRelated.Alive && unselected.Alive);
s = new();
// 原「0/3」场景：普通技能不再保护，高能力者仅可勾选，指定保留始终有效。
var skilled = Add();
skilled.Skills.Add(1);
var threshold = Add();
threshold.StrengthIncludingExperience = 70;
var pinned = Add();
pinned.KeepVirtualOfficer = true;
pinned.Skills.Add(1);
var review = c.Scan(s);
Check(review.Identified.Count == 3 && review.Candidates.Single() == skilled);
Check(review.Selectable.SequenceEqual(new[] { skilled, threshold }));
Check(review.Retained["五维最高值 ≥ 70"].Single() == threshold);
Check(review.Retained["已指定保留"].Single() == pinned);
Check(c.Confirm(s, new PersonList { threshold }) == 0);
Check(c.Confirm(s, new PersonList { threshold, pinned }, manualSelection: true) == 1);
Check(!threshold.Alive && skilled.Alive && pinned.Alive);
Check(c.Confirm(s, review.Candidates) == 1 && !skilled.Alive && pinned.Alive);
s = new();
var changed = Add();
var replacement = Add();
var subset = c.Scan(s).Selectable;
changed.Stunts.Add(1);
s.AvailablePersons.Remove(replacement);
s.AvailablePersons.Add(new Person { ID = replacement.ID, Strain = replacement.ID });
Check(c.Confirm(s, subset, manualSelection: true) == 0);
s = new();
var powerful = Add();
powerful.CommandIncludingExperience = 95;
var ordinary = Add();
ordinary.Skills.Add(1);
var special = Add();
special.Stunts.Add(1);
var auto = new VirtualOfficerCleanup { Automatic = true, AnnualThreshold = 0 };
auto.YearPassed(s);
Check(powerful.Alive && special.Alive && !ordinary.Alive);
Check(c.Scan(s).Candidates.Count == 0 && c.Scan(s).Selectable.Single() == powerful);
s = new();
var old = Add(); old.GeneratedBySearchOrRecruitment = false;
var custom = Add(); custom.ID = custom.Strain = 9000;
var father = Add(); var child = Add(); child.Father = father;
var adult = Add(); adult.Generation = 2;
Add().IsGeneratedChildren = true; Add().Mother = Add(); Add().Strain = 100;
Add().KeepVirtualOfficer = true; Add().Stunts.Add(1); Add().RealTitles.Add(1); Add().UniqueTitles.Add(1); Add().Treasures.Add(1);
var high = Add(); high.CommandIncludingExperience = 70;
var total = Add(); total.CommandIncludingExperience = total.StrengthIncludingExperience = total.IntelligenceIncludingExperience = total.PoliticsIncludingExperience = total.GlamourIncludingExperience = 60;
s.Factions.Add(new() { LeaderID = Add().ID, PrinceID = Add().ID });
s.Architectures.Add(new() { MayorID = Add().ID });
s.Militaries.Add(new() { LeaderID = Add().ID, FollowedLeaderID = Add().ID, RecruitmentPerson = Add() });
s.Legions.Add(new() { CoreTroop = new() { Leader = Add() } });
s.Troops.Add(new() { Persons = new() { Add() }, Leader = Add() });
s.Captives.Add(new() { CaptivePerson = Add() });
s.PreparedAvailablePersons.Add(Add()); Add().TaskDays = 1; Add().LocationTroop = new(); Add().Spouse = Add();
Check(c.Candidates(s).Count == 0);
Check(c.Scan(s).Selectable.SequenceEqual(new[] { high, total }));
Check(c.Confirm(s, new PersonList { old, custom, father, child, adult }, manualSelection: true) == 0);
var wild = Add(); wild.Status = PersonStatus.NoFaction;
var officer = Add(); var laterProtected = Add(); var preview = c.Candidates(s); Check(preview.Count == 3);
laterProtected.KeepVirtualOfficer = true; var later = Add();
Check(c.Confirm(s, preview) == 2); Check(later.Alive && laterProtected.Alive);
Check(!wild.Alive && !officer.Available && s.Persons.Contains(wild) && !s.AvailablePersons.Contains(wild));
Check(c.Confirm(s, preview) == 0);
s = new(); for (int i = 0; i < 500; i++) Add();
c.Automatic = true; c.YearPassed(s); Check(c.Count(s) == 500);
Add(); c.Automatic = false; c.YearPassed(s); Check(c.Count(s) == 501);
c.PopulationLimit = 501; Check(c.IsFull(s)); c.PopulationLimit = 0; Check(!c.IsFull(s));
c.Automatic = true; c.YearPassed(s); Check(c.Count(s) == 0 && s.Persons.Count == 501);
var ser = new DataContractJsonSerializer(typeof(VirtualOfficerCleanup)); using var ms = new MemoryStream(); ser.WriteObject(ms, c); ms.Position = 0;
var settings = (VirtualOfficerCleanup)ser.ReadObject(ms); Check(settings.Automatic && settings.PopulationLimit == 0 && settings.AbilityLimit == 70 && settings.TotalLimit == 300);
// 模拟旧档中高编号原剧本人物、成年子女、残缺亲子引用及伪造列传。
s = new();
s.Architectures.Add(new() { Name = "洛阳" });
var original = new GameScenario();
original.Date.Year = 190;
Person Legacy(string name)
{
    var p = Add(); p.Name = name; p.GeneratedBySearchOrRecruitment = false;
    p.PersonBiography = new() { ID = p.ID, Brief = "于215年3月在洛阳被曹操发掘成才。勤奋的将领。" };
    s.FatherIds[p.ID] = s.MotherIds[p.ID] = -1;
    return p;
}
var leader = Legacy("曹操"); original.Persons.Add(leader);
var historical = Legacy("原剧本人物"); original.Persons.Add(historical);
Legacy("原剧本人物");
var grown = Legacy("成年子女"); s.FatherIds[grown.ID] = leader.ID;
var broken = Legacy("残缺引用"); s.MotherIds[broken.ID] = 998877;
var missing = Legacy("缺父亲记录"); s.FatherIds.Remove(missing.ID);
Legacy("子女").IsGeneratedChildren = true;
Legacy("异族").Strain = 19;
Legacy("后代").Generation = 2;
Legacy("有父亲").Father = leader;
Legacy("事件人物").ExcludeFromLegacyCleanup = true;
Legacy("日期异常").YearAvailable = 214;
Legacy("有史传").PersonBiography.History = "历史记录";
Legacy("错配").PersonBiography.ID = 1234;
Legacy("模糊匹配").PersonBiography.Brief = "其他列传中提到于215年3月在洛阳被曹操发掘成才。";
Legacy("无效月份").PersonBiography.Brief = "于215年13月在洛阳被曹操发掘成才。";
Legacy("未知地点").PersonBiography.Brief = "于215年3月在他处被曹操发掘成才。";
Legacy("未知人物").PersonBiography.Brief = "于215年3月在洛阳被佚名发掘成才。";
var legacyHigh = Legacy("高能力"); legacyHigh.StrengthIncludingExperience = 70;
Legacy("保留").KeepVirtualOfficer = true;
var first = Legacy("在野"); first.Skills.Add(1); first.Status = PersonStatus.NoFaction;
var second = Legacy("招贤");
VirtualOfficerCleanup.RecordLegacyExclusions(s, false);
Check(grown.ExcludeFromLegacyCleanup && broken.ExcludeFromLegacyCleanup && missing.ExcludeFromLegacyCleanup);
s.MotherIds[broken.ID] = -1; VirtualOfficerCleanup.RecordLegacyExclusions(s, false); Check(broken.ExcludeFromLegacyCleanup);
Check(c.ScanLegacy(s, null) == null);
original.ScenarioTitle = "不同剧本"; Check(c.ScanLegacy(s, original) == null); original.ScenarioTitle = s.ScenarioTitle;
var scan = c.ScanLegacy(s, original); Check(scan.Retained.Values.Sum(group => group.Count) == 2);
Check(scan.Identified.Count == 4 && scan.Candidates.SequenceEqual(new[] { first, second }));
c.AnnualThreshold = 0; c.Automatic = true; c.YearPassed(s); Check(c.Count(s) == 0 && first.Alive && second.Alive);
second.KeepVirtualOfficer = true; var newcomer = Legacy("预览后新增");
Check(c.ConfirmLegacy(s, original, scan.Candidates) == 1 && !first.Alive && second.Alive && newcomer.Alive);
Check(grown.Alive && historical.Alive && broken.Alive && missing.Alive);
Check(c.ConfirmLegacy(s, original, scan.Candidates) == 0);
Check(scan.Selectable.SequenceEqual(new[] { legacyHigh, first, second }));
legacyHigh.Selected = historical.Selected = grown.Selected = broken.Selected = missing.Selected = true;
Check(scan.SelectedOfficers().Single() == legacyHigh);
// 绕过界面传入受保护者，仍须在确认时拦截。
var selection = new PersonList { legacyHigh, historical, grown, broken, missing, second };
Check(c.ConfirmLegacy(s, null, selection, manualSelection: true) == 0);
Check(c.ConfirmLegacy(s, original, selection, manualSelection: true) == 1);
Check(!legacyHigh.Alive && historical.Alive && grown.Alive && broken.Alive && missing.Alive && second.Alive && newcomer.Alive);
for (int i = 0; i < 3000; i++) Legacy("虚拟" + i);
Check(c.ScanLegacy(s, original).Candidates.Count == 3001);
VirtualOfficerCleanup.RecordLegacyExclusions(s, true); Check(c.ScanLegacy(s, original).Identified.Count == 0);
var backup = new GameScenario();
foreach (var p in s.Persons)
{
    backup.Persons.Add(p);
    backup.FatherIds[p.ID] = p.Father?.ID ?? -1;
    backup.MotherIds[p.ID] = p.Mother?.ID ?? -1;
}
Check(!VirtualOfficerCleanup.MatchesBackup(s, null));
Check(VirtualOfficerCleanup.MatchesBackup(s, backup));
backup.MotherIds.Remove(grown.ID);
Check(!VirtualOfficerCleanup.MatchesBackup(s, backup));
backup.MotherIds[grown.ID] = -1;
backup.FatherIds[grown.ID] = 123;
Check(!VirtualOfficerCleanup.MatchesBackup(s, backup));
Console.WriteLine(n + " checks passed");
namespace GameObjects.PersonDetail { public enum PersonStatus { Normal, NoFaction, None } public enum OutsideTaskKind { 无 } }
namespace GameObjects
{
    class PersonList : List<Person> { public List<Person> GameObjects => this; }
    class GameDate { public int Year = 216, Month = 1; }
    class GameScenario
    {
        public string ScenarioTitle = "测试", ScenarioDescription = "";
        public GameDate Date = new();
        public Dictionary<int, int> FatherIds = new(), MotherIds = new();
        public int DaySince;
        public bool JustSaved; public PersonList Persons = new(), AvailablePersons = new(), PreparedAvailablePersons = new();
        public List<Legion> Legions = new(); public List<Troop> Troops = new(); public List<Military> Militaries = new(); public List<Captive> Captives = new(); public List<Faction> Factions = new(); public List<Architecture> Architectures = new();
        public void ClearPersonStatusCache() { }
        public void ClearPersonWorkCache() { }
    }
    class Faction { public int LeaderID, PrinceID; }
    class Architecture { public string Name; public int MayorID; }
    class Military { public int LeaderID, FollowedLeaderID; public Person RecruitmentPerson; }
    class Troop { public Person Leader; public PersonList Persons = new(); }
    class Legion { public Troop CoreTroop; }
    class Captive { public Person CaptivePerson; }
    class Biography { public int ID, FactionColor = 52; public string Brief, History, Romance; }
    class Person
    {
        public string Name; public Biography PersonBiography; public int YearAvailable = 215; public bool ExcludeFromLegacyCleanup;
        public bool Alive = true, Available = true, GeneratedBySearchOrRecruitment = true, IsGeneratedChildren, KeepVirtualOfficer, Immortal, huaiyun, Selected;
        public int ID, Strain, Generation = 1, TaskDays, ArrivingDays, CommandIncludingExperience = 50, StrengthIncludingExperience = 50, IntelligenceIncludingExperience = 50, PoliticsIncludingExperience = 50, GlamourIncludingExperience = 50;
        public Person Father, Mother, Spouse, ConvincingPerson, WaitForFeiZi;
        public object LocationArchitecture = new(), LocationTroop, BelongedCaptive, RecruitmentMilitary;
        public PersonStatus Status; public OutsideTaskKind OutsideTask;
        public List<int> Brothers = new(), Skills = new(), Stunts = new(), RealTitles = new(), UniqueTitles = new(), Treasures = new();
    }
}
