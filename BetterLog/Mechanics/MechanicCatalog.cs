using System;
using System.Collections.Generic;
using RoR2;

namespace BetterLog.Mechanics
{
    internal sealed class MechanicCatalog
    {
        private readonly Dictionary<ItemIndex, MechanicDefinition> items =
            new Dictionary<ItemIndex, MechanicDefinition>();
        private readonly Dictionary<EquipmentIndex, MechanicDefinition> equipment =
            new Dictionary<EquipmentIndex, MechanicDefinition>();

        public int ItemCount => items.Count;
        public int EquipmentCount => equipment.Count;

        public void Register(ItemIndex index, MechanicDefinition definition)
        {
            if (index == ItemIndex.None)
            {
                throw new ArgumentException("A valid item index is required.", nameof(index));
            }

            items[index] = definition ?? throw new ArgumentNullException(nameof(definition));
        }

        public void Register(EquipmentIndex index, MechanicDefinition definition)
        {
            if (index == EquipmentIndex.None)
            {
                throw new ArgumentException("A valid equipment index is required.", nameof(index));
            }

            equipment[index] = definition ?? throw new ArgumentNullException(nameof(definition));
        }

        public bool TryGet(ItemIndex index, out MechanicDefinition definition)
        {
            return items.TryGetValue(index, out definition);
        }

        public bool TryGet(EquipmentIndex index, out MechanicDefinition definition)
        {
            return equipment.TryGetValue(index, out definition);
        }
    }
}
