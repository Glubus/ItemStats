using System;

namespace ItemStats.Stats
{
    internal static class VanillaFormula
    {
        public static double Hyperbolic(double baseValue, double increment, int stacks)
        {
            return 1d - 1d / (1d + baseValue + increment * (stacks - 1));
        }

        public static double Exponential(double baseValue, double increment, int stacks)
        {
            return 1d - (1d - baseValue) * Math.Pow(1d - increment, stacks - 1);
        }

        public static double ExponentialCooldown(double baseCooldown, double reduction, int stacks)
        {
            return baseCooldown * Math.Pow(1d - reduction, stacks - 1);
        }

        public static double Bandolier(int stacks)
        {
            return 1d - 1d / Math.Pow(1d + stacks, 0.33d);
        }
    }
}
