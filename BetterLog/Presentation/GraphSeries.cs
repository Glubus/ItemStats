using System.Collections.Generic;
using BetterLog.Mechanics;

namespace BetterLog.Presentation
{
    internal sealed class GraphSeries
    {
        public GraphSeries(string label, MechanicUnit unit, IReadOnlyList<GraphPoint> points)
        {
            Label = label;
            Unit = unit;
            Points = points;
        }

        public string Label { get; }
        public MechanicUnit Unit { get; }
        public IReadOnlyList<GraphPoint> Points { get; }
    }
}
