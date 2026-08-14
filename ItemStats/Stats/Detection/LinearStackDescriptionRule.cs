using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ItemStats.Stats
{
    internal sealed class LinearStackDescriptionRule : IStackDescriptionRule
    {
        private readonly string description;
        private readonly IReadOnlyList<LinearStackValue> values;

        public LinearStackDescriptionRule(
            string description,
            IReadOnlyList<LinearStackValue> values)
        {
            this.description = description;
            this.values = values;
        }

        public string Calculate(int stackCount)
        {
            if (stackCount <= 1)
            {
                return description;
            }

            StringBuilder result = new StringBuilder(description.Length + 32);
            int cursor = 0;
            foreach (LinearStackValue value in values)
            {
                result.Append(description, cursor, value.Index - cursor);
                AppendCalculatedValue(result, value, stackCount);
                cursor = value.Index + value.Length;
            }

            result.Append(description, cursor, description.Length - cursor);
            return result.ToString();
        }

        private static void AppendCalculatedValue(
            StringBuilder result,
            LinearStackValue value,
            int stackCount)
        {
            double total = value.BaseValue + value.Increment * (stackCount - 1);
            result.Append(total.ToString("0.####", CultureInfo.InvariantCulture));
            result.Append(value.Unit);
            result.Append(value.Separator);
            result.Append('(');
            result.Append(stackCount);
            result.Append(" stacks)");
        }
    }
}
