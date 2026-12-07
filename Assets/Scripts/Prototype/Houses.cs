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
    /// All numbers come from <see cref="Balance"/> (Resources/balance.json) so the
    /// economy can be retuned without recompiling. They are placeholders until the
    /// spreadsheet exists (plan section 5).
    /// </summary>
    public static class Houses
    {
        static readonly string[] Names =
        {
            "Tiny Apartment", "Family House", "Big Villa", "Townhouse", "Country Estate"
        };

        public static double ScaleFor(int index) => Math.Pow(Balance.Current.houseScale, index);

        public static string NameFor(int index)
        {
            string name = Names[index % Names.Length];
            int loop = index / Names.Length;
            return loop == 0 ? name : name + " " + (loop + 1);
        }

        /// <summary>
        /// Beyond the last configured cap we hold at that value. City 2 will want
        /// its own table -- caps are per city, not an endless formula.
        /// </summary>
        public static int MaxLevelFor(int index)
        {
            int[] caps = Balance.Current.levelCaps;
            if (caps == null || caps.Length == 0) return 25;
            if (index < 0) index = 0;
            return index < caps.Length ? caps[index] : caps[caps.Length - 1];
        }

        /// <summary>
        /// Seed money on arrival, so a new house is never a cold start.
        /// The "starting cash" diamond upgrade (plan 19E) will add to this.
        /// </summary>
        public static double StartingCashFor(int index) => Balance.Current.startingCash * ScaleFor(index);

        /// <summary>A bonus on top of the diamonds already earned from milestones.</summary>
        public static int CompletionBonusFor(int index)
            => Balance.Current.completionBonusBase + index * Balance.Current.completionBonusPerHouse;

        public static Station[] CreateStations(int index)
        {
            double scale = ScaleFor(index);
            int cap = MaxLevelFor(index);

            StationTemplate[] templates = Balance.Current.stations;
            var stations = new Station[templates.Length];

            for (int i = 0; i < templates.Length; i++)
            {
                StationTemplate t = templates[i];
                stations[i] = new Station(
                    t.name,
                    Balance.ParseColor(t.color),
                    baseIncome: t.baseIncome * scale,
                    baseCost: t.baseCost * scale,
                    serveSeconds: t.serveSeconds,
                    maxLevel: cap);
            }

            return stations;
        }
    }
}
