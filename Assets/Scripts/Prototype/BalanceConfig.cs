using System;
using UnityEngine;

namespace NannyInc.Prototype
{
    /// <summary>One care station's starting numbers, before the per-house scale is applied.</summary>
    [Serializable]
    public class StationTemplate
    {
        public string name = "Station";
        public string color = "FFFFFF";
        public double baseIncome = 1d;
        public double baseCost = 10d;
        public float serveSeconds = 1f;
    }

    /// <summary>
    /// Every tunable number in the game, in one place.
    ///
    /// These are data rather than <c>const</c> for a reason: the shipped games in
    /// this genre drive balance from remote config and A/B test it, because there
    /// is no analytically correct cost curve -- only one that tests well against
    /// your players. Keeping the numbers in a file means a balance change is an
    /// edit, not a recompile, and later a server push rather than a store update.
    ///
    /// Defaults below are placeholders, not validated values.
    /// </summary>
    [Serializable]
    public class BalanceConfig
    {
        // ---- station upgrade curve ----
        public double costGrowth = 1.15d;
        public double helperCostMultiplier = 25d;

        /// <summary>Levels that double a station's output. Each one reached pays a diamond.</summary>
        public int[] milestones = { 10, 25, 50, 100, 150, 200, 250 };

        // ---- houses ----
        /// <summary>How much bigger every number gets per house. Wholly unvalidated.</summary>
        public double houseScale = 9d;

        public double startingCash = 20d;

        /// <summary>Station level cap per house. Set per city, not by formula.</summary>
        public int[] levelCaps = { 25, 50, 150, 150, 250 };

        public int completionBonusBase = 5;
        public int completionBonusPerHouse = 3;

        // ---- offline earnings ----
        public double offlineRate = 0.5d;
        public double offlineCapHours = 2d;

        // ---- misc ----
        public float autosaveSeconds = 30f;

        public StationTemplate[] stations =
        {
            new StationTemplate { name = "Bottle", color = "F6A6C1", baseIncome =  4d, baseCost =  12d, serveSeconds = 1.2f },
            new StationTemplate { name = "Diaper", color = "7ED6C4", baseIncome = 14d, baseCost =  90d, serveSeconds = 2.0f },
            new StationTemplate { name = "Bath",   color = "6FB3F2", baseIncome = 55d, baseCost = 700d, serveSeconds = 3.2f },
        };
    }

    /// <summary>Loads <see cref="BalanceConfig"/> from Resources/balance.json, falling back to the defaults above.</summary>
    public static class Balance
    {
        const string ResourceName = "balance";

        static BalanceConfig _current;

        public static BalanceConfig Current
        {
            get
            {
                if (_current == null) Load();
                return _current;
            }
        }

        public static void Load()
        {
            // Start from the built-in defaults so a partial or older balance.json
            // only overrides what it actually specifies.
            _current = new BalanceConfig();

            var asset = Resources.Load<TextAsset>(ResourceName);
            if (asset == null)
            {
                Debug.Log("[Balance] No Resources/balance.json found; using built-in defaults.");
                return;
            }

            try
            {
                JsonUtility.FromJsonOverwrite(asset.text, _current);
            }
            catch (Exception e)
            {
                // A broken balance file must never stop the game booting.
                Debug.LogWarning("[Balance] balance.json could not be read, using defaults: " + e.Message);
                _current = new BalanceConfig();
            }
        }

        /// <summary>Parses "RRGGBB" or "#RRGGBB". Returns magenta on failure, so mistakes are visible.</summary>
        public static Color ParseColor(string hex)
        {
            if (string.IsNullOrEmpty(hex)) return Color.magenta;
            if (hex[0] == '#') hex = hex.Substring(1);

            int rgb;
            if (hex.Length != 6 || !int.TryParse(hex, System.Globalization.NumberStyles.HexNumber,
                                                 System.Globalization.CultureInfo.InvariantCulture, out rgb))
                return Color.magenta;

            return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f);
        }
    }
}
