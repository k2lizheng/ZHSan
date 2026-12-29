using GameObjects;
using System.Diagnostics;

static void Check(bool ok, string description)
{
    if (!ok) throw new Exception(description);
}

var policy = new OffensivePolicy();
foreach (int level in new[] { -1, 0, 5, int.MaxValue })
{
    policy.Begin(level, 0);
    policy.Add(1, 50);
    Check(policy.Level == 0 && policy.Required(1, 123) == 123 &&
        policy.Slots(1) == int.MaxValue && policy.Reserve(0, 60) == 0, "Default mode");
}
for (int level = 1; level <= 3; level++)
{
    policy.Begin(level, 0);
    Check(policy.Required(9, 100) == 100 - 10 * level, "First wave");
    Check(policy.Reserve(0, 120) == 24 && policy.Reserve(0, 15) == 6, "Garrison floor");
    Check(policy.Reserve(100, 120) == 100 - 10 * level, "Threat reserve");
    Check(OffensivePolicy.RetreatChance(10, level) == 10 - level * 2 &&
          OffensivePolicy.RetreatChance(40, level) == 40, "Retreat when heavily outnumbered");
    policy.Add(9, 3);
    policy.Add(9, 2);
    Check(policy.Required(9, 100) == new[] { 100, 90, 60, 40 }[level], "Second wave");
    Check(policy.Priority(10) == 0 && (policy.Priority(9) > 0) == (level >= 2), "Target priority");
    if (level >= 2)
    {
        Check(policy.Slots(9) == (level == 3 ? 19 : 7), "Count both cities");
        policy.Add(9, 25);
        Check(policy.Slots(9) == 0, "No overfill");
        policy.Begin(level, 0);
        Check(policy.Priority(9) == 0 && policy.Slots(9) > 0, "Rebuild after losses");
    }
}
for (int i = 0; i < 1000; i++) policy.Add(i, 4);
long checksum = 0;
var timer = Stopwatch.StartNew();
long start = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < 1000000; i++)
{
    int target = i % 2000;
    checksum += policy.Priority(target) + policy.Slots(target) + policy.Required(target, 100);
}
long allocated = GC.GetAllocatedBytesForCurrentThread() - start;
Check(checksum == 377000000, "Mixed active and idle fronts");
Console.WriteLine($"Passed. 1M decisions: {timer.ElapsedMilliseconds} ms, {allocated} bytes allocated.");

policy.Begin(4, 719);
Check(policy.Opening && policy.Level == 4, "Last opening day");
Check(policy.HellPriority(1, false, true, 10) > policy.HellPriority(2, false, false, 10), "Empty city");
Check(policy.Required(1, 101) == 51 && policy.Slots(1) == 40, "First assault");
Check(policy.Reserve(0, 101) == 11 && policy.Reserve(0, 9) == 3 && policy.Reserve(100, 101) == 50, "Guard floor");
Check(OffensivePolicy.TransferReserve(5, 120) == 12, "Rear guard");
Check(OffensivePolicy.SupplyDeficit(60, 10, 50) == 0 &&
      OffensivePolicy.SupplyDeficit(60, 10, 20) == 90, "Count incoming units");
policy.Add(1, 4);
Check(policy.Required(1, 101) == 26 && policy.Slots(1) == 36, "Reinforce");
Check(policy.HellPriority(1, true, false, 20) > policy.HellPriority(2, true, false, 20), "Concentrate");
policy.Add(1, 20);
Check(policy.HellPriority(1, true, false, 20) < policy.HellPriority(2, true, false, 20), "Second front");
policy.Add(1, 16);
Check(policy.Slots(1) == 0, "Cap");
policy.Begin(4, 720);
Check(!policy.Opening && policy.Slots(1) == 40, "Late game");
Check(policy.HellPriority(1, true, false, 20) > policy.HellPriority(2, false, false, 20), "Player priority");
Check(policy.HellPriority(1, true, false, 5) > policy.HellPriority(2, true, false, 50), "Weak garrison");
for (int i = 0; i < 1000; i++) policy.Add(i, 4);
checksum = 0;
timer.Restart();
start = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < 1000000; i++)
{
    int target = i % 2000;
    checksum += policy.HellPriority(target, true, false, 20) + policy.Slots(target) + policy.Required(target, 100);
}
allocated = GC.GetAllocatedBytesForCurrentThread() - start;
Check(checksum == 2480500000L, "Hell mode stress test");
Console.WriteLine($"Hell passed. 1M decisions: {timer.ElapsedMilliseconds} ms, {allocated} bytes allocated.");

var inbound = new ReinforcementLedger();
inbound.Record(10, 12);
inbound.Record(10, 6, transport: true);
Check(inbound.Deficit(10, 30, 8) == 40, "Transports do not count as combat reinforcements");
Check(!inbound.ExceedsLimit(10, 118, 100) && inbound.ExceedsLimit(10, 117, 100), "Population limit includes transports");
inbound.Record(10, 0);
Check(inbound.Deficit(10, 30, 8) == 40, "Failed dispatch");
inbound.Record(10, 40);
Check(inbound.Deficit(10, 50, 8) == 0, "Second pass includes actual first-pass transfers");
Check(inbound.Deficit(11, 50, 8) == 92, "Independent destination");
Check(new ReinforcementLedger().Deficit(10, 50, 8) == 92, "No stale counts on reload");
Console.WriteLine("Reinforcement checks passed.");

// Compare an indexed pass against the same per-city totals with 10,000 convoys.
const int cities = 250;
var scaleByCity = new int[cities];
var combatByCity = new int[cities];
var batch = new ReinforcementLedger();
for (int i = 0; i < 10000; i++)
{
    int target = i % cities, scale = 6 + i % 23;
    bool transport = i % 7 == 0;
    batch.Record(target, scale, transport);
    scaleByCity[target] += scale;
    if (!transport) combatByCity[target] += scale;
}
timer.Restart();
start = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < 1000000; i++)
{
    int target = i % cities;
    Check(batch.Deficit(target, 2000, 100) == 3900 - combatByCity[target], "Combat total");
    Check(batch.ExceedsLimit(target, 99 + scaleByCity[target], 100), "Total reaches population limit");
    Check(!batch.ExceedsLimit(target, 100 + scaleByCity[target], 100), "Exact population limit");
}
allocated = GC.GetAllocatedBytesForCurrentThread() - start;
Console.WriteLine($"10k convoys, 1M supply checks: {timer.ElapsedMilliseconds} ms, {allocated} bytes allocated.");

// Compare with the original per-route scan on both sort orders, including
// zero commanders, repeated costs and food exactly at the decision boundary.
var random = new Random(12);
int comparisons = 0;
foreach (bool ascending in new[] { false, true })
{
    for (int n = 0; n < 500; n++)
    {
        int commanders = random.Next(12);
        var units = new List<OffensiveFoodEstimate.Unit>();
        int count = random.Next(90);
        for (int i = 0; i < count; i++)
            units.Add(new OffensiveFoodEstimate.Unit(random.Next(20) * 10, random.Next(3) == 0));
        var ordered = ascending ? units.OrderBy(u => u.Cost).ToArray() : units.OrderByDescending(u => u.Cost).ToArray();
        var estimate = new OffensiveFoodEstimate(units, commanders, ascending);
        foreach (var kind in new[] { LinkKind.Land, LinkKind.Water, LinkKind.Both, LinkKind.None })
        {
            int cost = 0, used = 0;
            foreach (var unit in ordered)
            {
                if (kind != LinkKind.Both && (kind == LinkKind.Water) != unit.Naval) continue;
                cost += unit.Cost;
                if (++used >= commanders) break;
            }
            double distance = random.NextDouble() * 400;
            double needed = cost * (distance / 50.0 + 1) * 1.1;
            int boundary = (int)Math.Ceiling(needed);
            for (int food = boundary - 1; food <= boundary + 1; food++)
            {
                Check(estimate.Enough(kind, food, distance) == (kind != LinkKind.None && food >= needed), "Food decision");
                comparisons++;
            }
        }
    }
}
Console.WriteLine($"Passed {comparisons} food comparisons.");
