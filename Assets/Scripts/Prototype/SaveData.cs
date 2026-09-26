using System;
using System.Collections.Generic;

namespace NannyInc.Prototype
{
    /// <summary>
    /// Everything that survives the app closing, as one serializable blob.
    ///
    /// The field layout mirrors the two tiers in plan section 19A: the permanent
    /// block carries across houses, the run block is wiped when you move house.
    /// Keeping it a single object means cloud save (plan section 18) can upload
    /// it later without restructuring anything.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        /// <summary>Bump when the shape changes, and handle the old shape in <see cref="SaveSystem"/>.</summary>
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;

        // ---- permanent: survives moving house ----
        public int diamonds;
        public int houseIndex;

        // ---- run state: wiped on moving house ----
        public double coins;
        public double earnedThisHouse;
        public List<StationSave> stations = new List<StationSave>();

        /// <summary>
        /// UTC, always. Local time shifts under DST and travel, which would hand
        /// the player free offline earnings or silently eat them.
        /// </summary>
        public long lastSaveUtcTicks;
    }

    [Serializable]
    public class StationSave
    {
        public string name;
        public int level = 1;
        public bool helper;
    }
}
