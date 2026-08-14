using System;
using System.Collections.Generic;

namespace BetterLog.Mechanics
{
    internal sealed class MechanicDefinition
    {
        public MechanicDefinition(string catalogName, IReadOnlyList<MechanicLine> lines)
        {
            if (string.IsNullOrWhiteSpace(catalogName))
            {
                throw new ArgumentException("A catalog name is required.", nameof(catalogName));
            }

            if (lines == null)
            {
                throw new ArgumentNullException(nameof(lines));
            }

            if (lines.Count == 0)
            {
                throw new ArgumentException("At least one mechanic line is required.", nameof(lines));
            }

            CatalogName = catalogName;
            Lines = lines;
        }

        public string CatalogName { get; }
        public IReadOnlyList<MechanicLine> Lines { get; }
    }
}
