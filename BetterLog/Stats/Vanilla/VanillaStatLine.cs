using System;

namespace BetterLog.Stats
{
    internal sealed class VanillaStatLine
    {
        public VanillaStatLine(
            string label,
            Func<ItemStatContext, double> calculate,
            VanillaStatUnit unit)
        {
            Label = label ?? throw new ArgumentNullException(nameof(label));
            Calculate = calculate ?? throw new ArgumentNullException(nameof(calculate));
            Unit = unit;
        }

        public string Label { get; }
        public Func<ItemStatContext, double> Calculate { get; }
        public VanillaStatUnit Unit { get; }
    }
}
