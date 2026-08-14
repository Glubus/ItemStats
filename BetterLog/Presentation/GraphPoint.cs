namespace BetterLog.Presentation
{
    internal readonly struct GraphPoint
    {
        public GraphPoint(int stackCount, double value)
        {
            StackCount = stackCount;
            Value = value;
        }

        public int StackCount { get; }
        public double Value { get; }
    }
}
