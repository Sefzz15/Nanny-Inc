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
        public readonly string Name;
        public readonly Color Color;

        readonly double _baseIncome;
        readonly double _baseCost;
        readonly float _serveSeconds;

        public int Level { get; private set; } = 1;
        public bool HasHelper { get; private set; }

        /// <summary>0..1 while a baby is being cared for; -1 when idle.</summary>
        public float Progress { get; private set; } = -1f;

        public Station(string name, Color color, double baseIncome, double baseCost, float serveSeconds)
        {
            Name = name;
            Color = color;
            _baseIncome = baseIncome;
            _baseCost = baseCost;
            _serveSeconds = serveSeconds;
        }

        // Cost climbs exponentially, income only linearly. That gap is what makes
        // progress slow down on its own -- section 5 of the plan.
        const double CostGrowth = 1.15;

        public double UpgradeCost => _baseCost * Math.Pow(CostGrowth, Level - 1);
        public double HelperCost => _baseCost * 25.0;

        /// <summary>The x2 jumps at level 10 and 25 that break the slowdown.</summary>
        public int MilestoneMultiplier => Level >= 25 ? 4 : Level >= 10 ? 2 : 1;

        public bool NextLevelIsMilestone => Level + 1 == 10 || Level + 1 == 25;

        public double IncomePerBaby => _baseIncome * Level * MilestoneMultiplier;
        public float ServeSeconds => _serveSeconds;
        public bool IsBusy => Progress >= 0f;

        public bool TryStartCare()
        {
            if (IsBusy) return false;
            Progress = 0f;
            return true;
        }

        public void Upgrade() => Level++;
        public void HireHelper() => HasHelper = true;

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
