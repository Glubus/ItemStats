using System;
using BetterLog.Mechanics;

namespace BetterLog.Stats
{
    internal sealed class VanillaStatLine
    {
        public VanillaStatLine(
            string label,
            Func<ItemStatContext, double> calculate,
            VanillaStatUnit unit,
            Func<int, double> stackFormula = null)
        {
            Label = label ?? throw new ArgumentNullException(nameof(label));
            Calculate = calculate ?? throw new ArgumentNullException(nameof(calculate));
            Unit = unit;
            StackFormula = stackFormula;
        }

        public string Label { get; }
        public Func<ItemStatContext, double> Calculate { get; }
        public VanillaStatUnit Unit { get; }
        public Func<int, double> StackFormula { get; }

        public MechanicLine ToMechanicLine()
        {
            if (StackFormula == null)
            {
                return null;
            }

            return new MechanicLine(
                Label.Trim().TrimEnd(':'),
                MapUnit(Unit),
                StackFormula,
                graphable: true);
        }

        private static MechanicUnit MapUnit(VanillaStatUnit unit)
        {
            switch (unit)
            {
                case VanillaStatUnit.Percentage:
                    return MechanicUnit.Percentage;
                case VanillaStatUnit.Seconds:
                    return MechanicUnit.Seconds;
                case VanillaStatUnit.Meters:
                    return MechanicUnit.Meters;
                case VanillaStatUnit.Health:
                    return MechanicUnit.Health;
                case VanillaStatUnit.Multiplier:
                    return MechanicUnit.Multiplier;
                case VanillaStatUnit.ProcCoefficient:
                    return MechanicUnit.ProcCoefficient;
                default:
                    return MechanicUnit.Number;
            }
        }
    }
}
