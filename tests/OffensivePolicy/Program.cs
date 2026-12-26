using GameObjects;
using System.Diagnostics;

static void Check(bool ok, string description)
{
    if (!ok) throw new Exception(description);
}

var policy = new OffensivePolicy();
foreach (int level in new[] { -1, 0, 4, int.MaxValue })
{
    policy.Begin(level);
    policy.Add(1, 50);
    Check(policy.Level == 0 && policy.Required(1, 123) == 123 &&
        policy.Slots(1) == int.MaxValue && policy.Reserve(0, 60) == 0, "Default mode");
}
for (int level = 1; level <= 3; level++)
{
    policy.Begin(level);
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
        policy.Begin(level);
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
