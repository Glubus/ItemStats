using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace BetterLog.Stats
{
    internal sealed class LinearStackDescriptionDetector : IStackDescriptionDetector
    {
        private static readonly Regex LinearStackExpression = new Regex(
            @"(?<base>[+-]?\d+(?:[\.,]\d+)?)\s*(?<unit>%|s|m|hp)?\s*" +
            @"(?<separator>(?:\s|<[^>]+>)*)" +
            @"\(\s*\+(?<increment>\d+(?:[\.,]\d+)?)\s*(?<incrementUnit>%|s|m|hp)?" +
            @"\s+per\s+stack\s*\)",
            RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

        public IStackDescriptionRule Detect(string description)
        {
            if (string.IsNullOrEmpty(description))
            {
                return null;
            }

            List<LinearStackValue> values = new List<LinearStackValue>();
            foreach (Match match in LinearStackExpression.Matches(description))
            {
                LinearStackValue value = Parse(match);
                if (value != null)
                {
                    values.Add(value);
                }
            }

            return values.Count == 0
                ? null
                : new LinearStackDescriptionRule(description, values);
        }

        private static LinearStackValue Parse(Match match)
        {
            double baseValue;
            double increment;
            if (!TryParse(match.Groups["base"].Value, out baseValue) ||
                !TryParse(match.Groups["increment"].Value, out increment))
            {
                return null;
            }

            string unit = match.Groups["unit"].Value;
            string incrementUnit = match.Groups["incrementUnit"].Value;
            if (!string.Equals(unit, incrementUnit, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            return new LinearStackValue(
                match.Index,
                match.Length,
                baseValue,
                increment,
                unit,
                match.Groups["separator"].Value);
        }

        private static bool TryParse(string value, out double result)
        {
            return double.TryParse(
                value.Replace(',', '.'),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out result);
        }
    }
}
