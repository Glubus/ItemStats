using System;
using System.Collections.Generic;
using System.Text;
using BetterLog.Mechanics;

namespace BetterLog.Presentation
{
    internal sealed class TooltipBuildResult
    {
        public TooltipBuildResult(
            string bodyText,
            IReadOnlyList<GraphSeries> graphSeries)
        {
            BodyText = bodyText;
            GraphSeries = graphSeries;
        }

        public string BodyText { get; }
        public IReadOnlyList<GraphSeries> GraphSeries { get; }
        public bool HasGraph => GraphSeries.Count > 0;
    }

    internal sealed class TooltipContentBuilder
    {
        private readonly MechanicTextRenderer textRenderer;
        private readonly GraphSeriesBuilder graphBuilder;

        public TooltipContentBuilder(
            MechanicTextRenderer textRenderer,
            GraphSeriesBuilder graphBuilder)
        {
            this.textRenderer = textRenderer ??
                                throw new ArgumentNullException(nameof(textRenderer));
            this.graphBuilder = graphBuilder ??
                                throw new ArgumentNullException(nameof(graphBuilder));
        }

        public TooltipBuildResult Build(
            string vanillaBody,
            MechanicDefinition definition,
            int maximumStacks)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            IReadOnlyList<GraphSeries> series = graphBuilder.Build(definition, maximumStacks);
            StringBuilder body = new StringBuilder(vanillaBody ?? string.Empty);
            if (body.Length > 0)
            {
                body.Append("\n\n");
            }

            body.Append("<style=cStack>HIDDEN MECHANICS</style>\n");
            body.Append(textRenderer.Render(definition, 1));
            if (series.Count > 0)
            {
                body.Append("\n\n<style=cStack>SCALING 1–");
                body.Append(maximumStacks);
                body.Append(" STACKS</style>");
                foreach (GraphSeries graphSeries in series)
                {
                    GraphPoint first = graphSeries.Points[0];
                    GraphPoint last = graphSeries.Points[graphSeries.Points.Count - 1];
                    body.Append('\n');
                    body.Append(graphSeries.Label);
                    body.Append(": ");
                    body.Append(MechanicTextRenderer.FormatValue(first.Value, graphSeries.Unit));
                    body.Append(" → ");
                    body.Append(MechanicTextRenderer.FormatValue(last.Value, graphSeries.Unit));
                }
            }

            return new TooltipBuildResult(body.ToString(), series);
        }
    }
}
