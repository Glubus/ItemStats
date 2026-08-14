using System;

namespace BetterLog.Mechanics
{
    internal sealed class MechanicLine
    {
        public MechanicLine(
            string label,
            MechanicUnit unit,
            Func<int, double> formula,
            bool graphable = false,
            double? maximum = null,
            string note = null)
        {
            if (string.IsNullOrWhiteSpace(label))
            {
                throw new ArgumentException("A mechanic label is required.", nameof(label));
            }

            Label = label;
            Unit = unit;
            Formula = formula ?? throw new ArgumentNullException(nameof(formula));
            Graphable = graphable;
            Maximum = maximum;
            Note = note;
        }

        public string Label { get; }
        public MechanicUnit Unit { get; }
        public Func<int, double> Formula { get; }
        public bool Graphable { get; }
        public double? Maximum { get; }
        public string Note { get; }

        public double Evaluate(int stackCount)
        {
            if (stackCount < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(stackCount));
            }

            double value = Formula(stackCount);
            return Maximum.HasValue ? Math.Min(value, Maximum.Value) : value;
        }
    }
}
