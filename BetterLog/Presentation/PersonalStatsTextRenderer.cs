using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using BetterLog.Persistence;

namespace BetterLog.Presentation
{
    internal sealed class PersonalStatsTextRenderer
    {
        public string RenderItem(ItemPersonalStats stats)
        {
            if (stats == null)
            {
                throw new ArgumentNullException(nameof(stats));
            }

            StringBuilder text = Header();
            AppendMetric(text, "Copies collected", stats.Copies);
            AppendMetric(text, "Kills while held", stats.KillsWhileHeld);
            AppendMetric(text, "Wins while held", stats.WinsWhileHeld);
            text.Append("\nAverage per completed run: ");
            text.Append(stats.AverageCopiesPerCompletedRun.ToString(
                "0.##", CultureInfo.InvariantCulture));
            AppendSurvivors(text, stats.TopSurvivors);
            return text.ToString();
        }

        public string RenderEquipment(EquipmentPersonalStats stats)
        {
            if (stats == null)
            {
                throw new ArgumentNullException(nameof(stats));
            }

            StringBuilder text = Header();
            AppendMetric(text, "Activations", stats.Activations);
            AppendMetric(text, "Wins while held", stats.WinsWhileHeld);
            AppendSurvivors(text, stats.TopSurvivors);
            return text.ToString();
        }

        private static StringBuilder Header()
        {
            return new StringBuilder(
                "<style=cStack>TRACKED BY BETTERLOG</style>\n" +
                "Statistics begin when BetterLog is installed.");
        }

        private static void AppendMetric(StringBuilder text, string label, long value)
        {
            text.Append('\n');
            text.Append(label);
            text.Append(": ");
            text.Append(value.ToString(CultureInfo.InvariantCulture));
        }

        private static void AppendSurvivors(
            StringBuilder text,
            IReadOnlyList<SurvivorUsage> survivors)
        {
            text.Append("\n\n<style=cStack>TOP SURVIVORS</style>");
            if (survivors == null || survivors.Count == 0)
            {
                text.Append("\nNo survivor usage recorded yet.");
                return;
            }

            for (int index = 0; index < survivors.Count && index < 3; index++)
            {
                SurvivorUsage usage = survivors[index];
                text.Append('\n');
                text.Append(index + 1);
                text.Append(". ");
                text.Append(EscapeRichText(usage.SurvivorName));
                text.Append(" — ");
                text.Append(usage.Count.ToString(CultureInfo.InvariantCulture));
            }
        }

        private static string EscapeRichText(string value)
        {
            return (value ?? string.Empty).Replace("<", "‹").Replace(">", "›");
        }
    }
}
