using System;
using System.Collections.Generic;

namespace GameObjects
{
    // One instance per computer faction, reused between turns. Never serialized.
    internal sealed class OffensivePolicy
    {
        private readonly Dictionary<int, int> committed = new Dictionary<int, int>();
        internal int Level { get; private set; }

        internal static int Normalize(int level)
        {
            return level >= 1 && level <= 3 ? level : 0;
        }

        internal void Begin(int level)
        {
            Level = Normalize(level);
            committed.Clear();
        }

        internal void Add(int target, int troops)
        {
            if (Level >= 2 && troops > 0) committed[target] = Count(target) + troops;
        }

        private int Count(int target)
        {
            int count;
            return committed.TryGetValue(target, out count) ? count : 0;
        }

        internal int Slots(int target)
        {
            if (Level < 2) return int.MaxValue;
            return Math.Max(0, (Level == 3 ? 24 : 12) - Count(target));
        }

        internal int Priority(int target)
        {
            if (Count(target) == 0) return 0;
            return Level == 3 ? 600 : 300;
        }

        // Reduce the threshold further for follow-up waves, including small detachments.
        internal int Required(int target, int force)
        {
            if (Level == 0 || force <= 0) return force;
            int percent = 100 - 10 * Level;
            if (Count(target) > 0) percent -= Level == 3 ? 30 : 20;
            return (int)(((long)force * percent + 99) / 100);
        }

        internal int Reserve(int threat, int army)
        {
            if (Level == 0) return threat;
            return Math.Max(Math.Max(6, army / 5), (int)(threat * (1 - 0.1 * Level)));
        }

        internal static int RetreatChance(int chance, int level)
        {
            return chance <= 0 || chance >= 30 ? chance : chance * (5 - level) / 5;
        }
    }
}
