using System;
using System.Collections.Generic;

namespace BetterLog.Tracking
{
    internal sealed class InventorySnapshot
    {
        public InventorySnapshot(
            IReadOnlyDictionary<string, int> itemCounts,
            string equipmentName)
        {
            ItemCounts = itemCounts ?? throw new ArgumentNullException(nameof(itemCounts));
            EquipmentName = equipmentName;
        }

        public IReadOnlyDictionary<string, int> ItemCounts { get; }
        public string EquipmentName { get; }
    }
}
