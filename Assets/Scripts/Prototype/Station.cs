using System;
using UnityEngine;

namespace NannyInc.Prototype
{
    /// <summary>
    /// The rules for one care station. Deliberately contains no UI code:
    /// the numbers *are* the game, and they are far easier to tune (and later
    /// unit-test) when they know nothing about buttons or canvases.
    /// </summary>
    public class Station
    {
        /// <summary>
        /// Levels that double the station's output. Each one reached is worth a
        /// diamond, so the milestone ladder doubles as the diamond economy.
        /// How far a station climbs this ladder is set by the house's level cap.
        /// </summary>
        public static readonly int[] Milestones = { 10, 25, 50, 100, 150, 200, 250 };

        public readonly string Name;
        public readonly Color Color;
        public readonly int MaxLevel;

        readonly double _baseIncome;
        readonly double _baseCost;
        readonly float _serveSeconds;

        public int Level { get; private set; } = 1;
        public bool HasHelper { get; private set; }

        /// <summary>0..1 while a baby is being cared for; -1 when idle.</summary>
        public float Progress { get; private set; } = -1f;

        public Station(string name, Color color, double baseIncome, double baseCost, float serveSeconds, int maxLevel)
        {
            Name = name;
            Color = color;
            _baseIncome = baseIncome;
            _baseCost = baseCost;
            _serveSeconds = serveSeconds;
            MaxLevel = maxLevel;
        }

        // Cost climbs exponentially, income only linearly. That gap is what makes
        // progress slow down on its own -- section 5 of the plan.
        const double CostGrowth = 1.15;

        public double UpgradeCost => _baseCost * Math.Pow(CostGrowth, Level - 1);
        public double HelperCost => _baseCost * 25.0;

        public bool IsMaxed => Level >= MaxLevel;

        /// <summary>Maxed out *and* automated. The house is finished when every station is.</summary>
        public bool IsComplete => IsMaxed && HasHelper;

        /// <summary>x2 for every milestone level reached so far.</summary>
        public int MilestoneMultiplier
        {
            get
            {
                int doublings = 0;
                for (int i = 0; i < Milestones.Length; i++)
                    if (Level >= Milestones[i]) doublings++;
                return 1 << doublings;
            }
        }

        /// <summary>True when the next upgrade crosses a milestone -- worth a diamond.</summary>
        public bool NextLevelIsMilestone
        {
            get
            {
                int next = Level + 1;
                for (int i = 0; i < Milestones.Length; i++)
                    if (Milestones[i] == next) return true;
                return false;
            }
        }

        /// <summary>How many milestones this station can reach before hitting the house cap.</summary>
        public int MilestonesAvailable
        {
            get
            {
                int count = 0;
                for (int i = 0; i < Milestones.Length; i++)
                    if (Milestones[i] <= MaxLevel) count++;
                return count;
            }
        }

        public double IncomePerBaby => _baseIncome * Level * MilestoneMultiplier;
        public float ServeSeconds => _serveSeconds;
        public bool IsBusy => Progress >= 0f;

        /// <summary>Income per second if this station never sits idle -- used for offline earnings.</summary>
        public double IncomePerSecond => IncomePerBaby / _serveSeconds;

        public bool TryStartCare()
        {
            if (IsBusy) return false;
            Progress = 0f;
            return true;
        }

        public void Upgrade()
        {
            if (IsMaxed) return;
            Level++;
        }

        public void HireHelper() => HasHelper = true;

        /// <summary>Puts a loaded save back into this station.</summary>
        public void Restore(int level, bool hasHelper)
        {
            Level = Mathf.Clamp(level, 1, MaxLevel);
            HasHelper = hasHelper;
        }

        /// <summary>Advances time. Returns the coins earned this frame (0 if nothing finished).</summary>
        public double Tick(float deltaTime)
        {
            if (!IsBusy)
            {
                // A helper simply never lets the station sit idle.
                if (HasHelper) Progress = 0f;
                return 0d;
            }

            Progress += deltaTime / _serveSeconds;
            if (Progress < 1f) return 0d;

            Progress = HasHelper ? 0f : -1f;
            return IncomePerBaby;
        }
    }
}
