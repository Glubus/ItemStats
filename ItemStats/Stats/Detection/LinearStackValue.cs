namespace ItemStats.Stats
{
    internal sealed class LinearStackValue
    {
        public LinearStackValue(
            int index,
            int length,
            double baseValue,
            double increment,
            string unit,
            string separator)
        {
            Index = index;
            Length = length;
            BaseValue = baseValue;
            Increment = increment;
            Unit = unit;
            Separator = separator;
        }

        public int Index { get; }
        public int Length { get; }
        public double BaseValue { get; }
        public double Increment { get; }
        public string Unit { get; }
        public string Separator { get; }
    }
}
