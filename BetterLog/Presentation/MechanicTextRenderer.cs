using System;
using System.Globalization;
using System.Text;
using BetterLog.Mechanics;

namespace BetterLog.Presentation
{
    internal sealed class MechanicTextRenderer
    {
        public string Render(MechanicDefinition definition, int stackCount)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            StringBuilder builder = new StringBuilder();
            foreach (MechanicLine line in definition.Lines)
            {
                if (builder.Length > 0)
                {
                    builder.Append('\n');
                }

                builder.Append(line.Label);
                builder.Append(": ");
                builder.Append(FormatValue(line.Evaluate(stackCount), line.Unit));
                if (!string.IsNullOrWhiteSpace(line.Note))
                {
                    builder.Append('\n');
                    builder.Append("  ");
                    builder.Append(line.Note.Trim());
                }
            }

            return builder.ToString();
        }

        internal static string FormatValue(double value, MechanicUnit unit)
        {
            double displayValue = unit == MechanicUnit.Percentage ? value * 100d : value;
            return displayValue.ToString("0.##", CultureInfo.InvariantCulture) + Suffix(unit);
        }

        private static string Suffix(MechanicUnit unit)
        {
            switch (unit)
            {
                case MechanicUnit.Percentage:
                    return "%";
                case MechanicUnit.Seconds:
                    return "s";
                case MechanicUnit.Meters:
                    return "m";
                case MechanicUnit.Health:
                    return " HP";
                case MechanicUnit.Multiplier:
                    return "x";
                case MechanicUnit.ProcCoefficient:
                    return " proc";
                default:
                    return string.Empty;
            }
        }
    }
}
