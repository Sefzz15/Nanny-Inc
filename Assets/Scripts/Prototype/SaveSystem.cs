using System;
using System.IO;
using UnityEngine;

namespace NannyInc.Prototype
{
    /// <summary>Reads and writes the save file. Deliberately paranoid: a lost save is a lost player.</summary>
    public static class SaveSystem
    {
        const string FileName = "nanny-save.json";

        static string SavePath   => Path.Combine(Application.persistentDataPath, FileName);
        static string TempPath   => SavePath + ".tmp";
        static string BackupPath => SavePath + ".bak";

        /// <summary>Fraction of active income earned while away.</summary>
        public static double OfflineRate => Balance.Current.offlineRate;

        /// <summary>Offline earnings stop accruing after this long (upgradeable with diamonds later).</summary>
        public static TimeSpan OfflineCap => TimeSpan.FromHours(Balance.Current.offlineCapHours);

        public static void Save(SaveData data)
        {
            data.version = SaveData.CurrentVersion;
            data.lastSaveUtcTicks = DateTime.UtcNow.Ticks;

            try
            {
                string json = JsonUtility.ToJson(data);

                // Write to a temp file first, then swap it in. A crash halfway
                // through can then only destroy the temp file, never the save.
                File.WriteAllText(TempPath, json);

                if (File.Exists(SavePath))
                {
                    try
                    {
                        File.Replace(TempPath, SavePath, BackupPath);
                    }
                    catch (PlatformNotSupportedException)
                    {
                        // Some Android filesystems reject Replace; fall back.
                        File.Copy(SavePath, BackupPath, true);
                        File.Delete(SavePath);
                        File.Move(TempPath, SavePath);
                    }
                }
                else
                {
                    File.Move(TempPath, SavePath);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Save] failed: " + e.Message);
            }
        }

        /// <summary>Returns null when there is no usable save, which means "start a new game".</summary>
        public static SaveData Load()
        {
            return TryRead(SavePath) ?? TryRead(BackupPath);
        }

        static SaveData TryRead(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;

                var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
                if (data == null || data.version <= 0) return null;

                return Migrate(data);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Save] unreadable (" + path + "): " + e.Message);
                return null;
            }
        }

        /// <summary>
        /// Brings an older save up to the current shape. Nothing to do at version 1,
        /// but the hook exists now so adding a field later is not a guessing game.
        /// </summary>
        static SaveData Migrate(SaveData data)
        {
            // if (data.version < 2) { ...set defaults for new fields...; }
            data.version = SaveData.CurrentVersion;
            return data;
        }

        public static void Delete()
        {
            foreach (var path in new[] { SavePath, TempPath, BackupPath })
            {
                try { if (File.Exists(path)) File.Delete(path); }
                catch (Exception e) { Debug.LogWarning("[Save] delete failed: " + e.Message); }
            }
        }

        /// <summary>How long the player was away, clamped to the cap and never negative.</summary>
        public static TimeSpan TimeAway(long lastSaveUtcTicks)
        {
            if (lastSaveUtcTicks <= 0L) return TimeSpan.Zero;

            var last = new DateTime(lastSaveUtcTicks, DateTimeKind.Utc);
            var away = DateTime.UtcNow - last;

            // Negative means the device clock moved backwards. Treat as zero.
            if (away < TimeSpan.Zero) return TimeSpan.Zero;

            TimeSpan cap = OfflineCap;
            return away > cap ? cap : away;
        }
    }
}
