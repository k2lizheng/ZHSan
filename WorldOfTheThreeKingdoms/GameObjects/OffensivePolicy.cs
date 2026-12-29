using System;
using System.Collections.Generic;

namespace GameObjects
{
    // Valid only during one city's target selection, before any troops leave.
    internal struct OffensiveFoodEstimate
    {
        internal struct Unit : IComparable<Unit>
        {
            internal readonly int Cost;
            internal readonly bool Naval;

            internal Unit(int cost, bool naval)
            {
                Cost = cost;
                Naval = naval;
            }

            public int CompareTo(Unit other) => Cost.CompareTo(other.Cost);
        }

        private readonly int land;
        private readonly int water;
        private readonly int both;

        internal OffensiveFoodEstimate(List<Unit> units, int commanders, bool ascending)
        {
            land = water = both = 0;
            // Original scan counted the first eligible unit before testing the limit.
            int limit = Math.Max(1, commanders);
            int ships = 0, ground = 0;
            units.Sort();
            for (int i = 0; i < units.Count; i++)
            {
                Unit unit = units[ascending ? i : units.Count - 1 - i];
                if (i < limit) both += unit.Cost;
                if (unit.Naval)
                {
                    if (ships++ < limit) water += unit.Cost;
                }
                else if (ground++ < limit) land += unit.Cost;
                if (ships >= limit && ground >= limit) break;
            }
        }

        internal bool Enough(LinkKind kind, int food, double distance)
        {
            int cost;
            switch (kind)
            {
                case LinkKind.Land: cost = land; break;
                case LinkKind.Water: cost = water; break;
                case LinkKind.Both: cost = both; break;
                default: return false;
            }
            return food >= cost * (distance / 50.0 + 1) * 1.1;
        }
    }

    // Per allocation pass. Include existing convoys and successful departures
    // from the urgent pass before topping up the same destination.
    internal sealed class ReinforcementLedger
    {
        private struct Incoming
        {
            public int Combat;
            public int Total;
        }

        private readonly Dictionary<int, Incoming> incoming = new Dictionary<int, Incoming>();

        internal void Record(int target, int scale, bool transport = false)
        {
            if (scale <= 0) return;
            Incoming current;
            incoming.TryGetValue(target, out current);
            if (!transport) current.Combat += scale;
            current.Total += scale;
            incoming[target] = current;
        }

        internal int Deficit(int target, int minimum, int stationed)
        {
            Incoming current;
            incoming.TryGetValue(target, out current);
            return OffensivePolicy.SupplyDeficit(minimum, stationed, current.Combat);
        }

        internal bool ExceedsLimit(int target, int population, int stationedQuantity)
        {
            // Mirror Architecture.IsTroopExceedsLimit, including transport units.
            Incoming current;
            incoming.TryGetValue(target, out current);
            return population < (long)stationedQuantity + current.Total;
        }
    }

    // One instance per computer faction, reused between turns. Never serialized.
    internal sealed class OffensivePolicy
    {
        private readonly Dictionary<int, int> committed = new Dictionary<int, int>();
        internal const int Hell = 4;
        internal bool Opening { get; private set; }
        internal int Level { get; private set; }

        internal static int Normalize(int level)
        {
            return level >= 1 && level <= Hell ? level : 0;
        }

        internal void Begin(int level, int daySince)
        {
            Level = Normalize(level);
            Opening = Level == Hell && daySince >= 0 && daySince < 720;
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
            return Math.Max(0, (Level == Hell ? 40 : Level == 3 ? 24 : 12) - Count(target));
        }

        internal int Priority(int target)
        {
            if (Count(target) == 0) return 0;
            return Level == 3 ? 600 : 300;
        }

        // Support a fresh attack, then divert excess reinforcements to other fronts.
        internal int HellPriority(int target, bool player, bool vacant, int defenders)
        {
            int deployed = Count(target);
            int focus = deployed == 0 ? 0 : deployed < 8 ? 850 : 850 - (deployed - 7) * 80;
            int weakness = Math.Max(0, 60 - defenders) * 12;
            return focus + weakness + (player ? 1500 : Opening && vacant ? 1100 : 0);
        }

        internal static int TransferReserve(int minimum, int army)
        {
            return Math.Max(minimum, Math.Max(3, (army + 9) / 10));
        }

        internal static int SupplyDeficit(int minimum, int stationed, int incoming)
        {
            int available = stationed + incoming;
            return available < minimum ? minimum * 2 - available : 0;
        }

        // Reduce the threshold further for follow-up waves, including small detachments.
        internal int Required(int target, int force)
        {
            if (Level == 0 || force <= 0) return force;
            int percent = 100 - 10 * Level;
            if (Level == Hell) percent = Count(target) > 0 ? 25 : 50;
            else if (Count(target) > 0) percent -= Level == 3 ? 30 : 20;
            return (int)(((long)force * percent + 99) / 100);
        }

        internal int Reserve(int threat, int army)
        {
            if (Level == 0) return threat;
            if (Level == Hell) return TransferReserve(threat / 2, army);
            return Math.Max(Math.Max(6, army / 5), (int)(threat * (1 - 0.1 * Level)));
        }

        internal static int RetreatChance(int chance, int level)
        {
            return chance <= 0 || chance >= 30 ? chance : chance * (5 - level) / 5;
        }
    }
}
