using System;

namespace NannyInc.Prototype
{
    /// <summary>
    /// Defines each house. Every house after the first raises both costs and
    /// income by the same factor, so the curve restarts higher rather than
    /// getting harder.
    ///
    /// A house is finished when every station is maxed *and* automated -- not by
    /// earning a cash total. Progress is something you build, not something you
    /// accumulate.
    ///
    /// Every number here is a placeholder until the economy spreadsheet exists
    /// (plan section 5). They are tuned to be *playable*, not to be correct.
    /// </summary>
    public static class Houses
    {
        static readonly string[] Names =
        {
            "Tiny Apartment", "Family House", "Big Villa", "Townhouse", "Country Estate"
        };

        /// <summary>
        /// Station level cap per house. This is the real difficulty curve: it sets
        /// how many x2 milestones a station can reach, and therefore how many
        /// diamonds the house is worth.
        /// </summary>
        static readonly int[] LevelCaps = { 25, 50, 150, 150, 250 };

        /// <summary>How much bigger every number gets per house.</summary>
        const double Scale = 9d;

        public static double ScaleFor(int index) => Math.Pow(Scale, index);

        public static string NameFor(int index)
        {
            string name = Names[index % Names.Length];
            int loop = index / Names.Length;
            return loop == 0 ? name : name + " " + (loop + 1);
        }

        /// <summary>
        /// Beyond the fifth house we hold at the last cap. City 2 will want its own
        /// table -- the caps are per city, not an endless formula.
        /// </summary>
        public static int MaxLevelFor(int index)
        {
            if (index < 0) index = 0;
            return index < LevelCaps.Length ? LevelCaps[index] : LevelCaps[LevelCaps.Length - 1];
        }

        /// <summary>
        /// Seed money on arrival, so a new house is never a cold start.
        /// The "starting cash" diamond upgrade (plan 19D) will add to this.
        /// </summary>
        public static double StartingCashFor(int index) => 20d * ScaleFor(index);

        /// <summary>A bonus on top of the diamonds already earned from milestones.</summary>
        public static int CompletionBonusFor(int index) => 5 + index * 3;

        public static Station[] CreateStations(int index)
        {
            double s = ScaleFor(index);
            int cap = MaxLevelFor(index);

            return new[]
            {
                new Station("Bottle", Theme.Bottle, baseIncome:  4d * s, baseCost:  12d * s, serveSeconds: 1.2f, maxLevel: cap),
                new Station("Diaper", Theme.Diaper, baseIncome: 14d * s, baseCost:  90d * s, serveSeconds: 2.0f, maxLevel: cap),
                new Station("Bath",   Theme.Bath,   baseIncome: 55d * s, baseCost: 700d * s, serveSeconds: 3.2f, maxLevel: cap),
            };
        }
    }
}
