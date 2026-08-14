using System;
using System.Collections.Generic;
using BetterLog.Mechanics;

namespace BetterLog.Presentation
{
    internal sealed class GraphSeriesBuilder
    {
        public IReadOnlyList<GraphSeries> Build(
            MechanicDefinition definition,
            int maximumStacks)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            if (maximumStacks < 2 || maximumStacks > 20)
            {
                throw new ArgumentOutOfRangeException(nameof(maximumStacks));
            }

            List<GraphSeries> result = new List<GraphSeries>();
            foreach (MechanicLine line in definition.Lines)
            {
                if (!line.Graphable)
                {
                    continue;
                }

                List<GraphPoint> points = new List<GraphPoint>(maximumStacks);
                double firstValue = line.Evaluate(1);
                bool changes = false;
                points.Add(new GraphPoint(1, firstValue));
                for (int stackCount = 2; stackCount <= maximumStacks; stackCount++)
                {
                    double value = line.Evaluate(stackCount);
                    changes |= Math.Abs(value - firstValue) > 0.0000001d;
                    points.Add(new GraphPoint(stackCount, value));
                }

                if (changes)
                {
                    result.Add(new GraphSeries(line.Label, line.Unit, points));
                }
            }

            return result;
        }
    }
}
