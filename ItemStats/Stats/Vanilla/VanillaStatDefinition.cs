using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ItemStats.Stats
{
    internal sealed class VanillaStatDefinition
    {
        private readonly IReadOnlyList<VanillaStatLine> lines;

        public VanillaStatDefinition(params VanillaStatLine[] lines)
        {
            this.lines = lines ?? throw new ArgumentNullException(nameof(lines));
        }

        public string Render(ItemStatContext context)
        {
            StringBuilder text = new StringBuilder();
            foreach (VanillaStatLine line in lines)
            {
                AppendLine(text, line, context);
            }

            return text.ToString().TrimEnd();
        }

        private static void AppendLine(
            StringBuilder text,
            VanillaStatLine line,
            ItemStatContext context)
        {
            double value = line.Calculate(context);
            text.Append(line.Label);
            text.Append(Format(value, line.Unit));
            text.AppendLine();
        }

        private static string Format(double value, VanillaStatUnit unit)
        {
            double displayedValue = unit == VanillaStatUnit.Percentage ? value * 100d : value;
            string suffix = GetSuffix(unit);
            return displayedValue.ToString("0.##", CultureInfo.InvariantCulture) + suffix;
        }

        private static string GetSuffix(VanillaStatUnit unit)
        {
            switch (unit)
            {
                case VanillaStatUnit.Percentage:
                    return "%";
                case VanillaStatUnit.Seconds:
                    return "s";
                case VanillaStatUnit.Meters:
                    return "m";
                case VanillaStatUnit.Health:
                    return " HP";
                case VanillaStatUnit.Multiplier:
                    return "x";
                default:
                    return string.Empty;
            }
        }
    }
}
