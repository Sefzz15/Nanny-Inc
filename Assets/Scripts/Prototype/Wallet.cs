using System;

namespace NannyInc.Prototype
{
    /// <summary>Coins, and nothing else. Raises an event so the UI can react without polling.</summary>
    public class Wallet
    {
        public double Coins { get; private set; }

        /// <summary>Fires with the signed delta: +12 on earn, -40 on spend.</summary>
        public event Action<double> Changed;

        public void Add(double amount)
        {
            Coins += amount;
            Changed?.Invoke(amount);
        }

        public bool CanAfford(double amount) => Coins >= amount;

        public bool TrySpend(double amount)
        {
            if (!CanAfford(amount)) return false;
            Coins -= amount;
            Changed?.Invoke(-amount);
            return true;
        }
    }

    /// <summary>
    /// Idle games reach absurd numbers fast, so every number the player sees goes
    /// through here: 1234 -> "1.2K", 45600000 -> "45.6M".
    /// </summary>
    public static class Num
    {
        static readonly string[] Suffixes = { "", "K", "M", "B", "T", "Qa", "Qi" };

        public static string Money(double value)
        {
            if (value < 1000d) return "$" + Math.Floor(value).ToString("0");

            int tier = 0;
            while (value >= 1000d && tier < Suffixes.Length - 1)
            {
                value /= 1000d;
                tier++;
            }

            // One decimal below 100 ("$9.4K"), none above ("$412K") -- keeps the
            // width of the label roughly stable so it does not jitter as it counts.
            return value < 100d
                ? "$" + value.ToString("0.0") + Suffixes[tier]
                : "$" + value.ToString("0") + Suffixes[tier];
        }
    }
}
