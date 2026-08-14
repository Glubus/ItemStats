using System;
using System.Collections.Generic;
using RoR2;

namespace ItemStats.Stats
{
    internal sealed class StatRegistry
    {
        private readonly Dictionary<ItemIndex, Func<ItemStatContext, string>> itemProviders =
            new Dictionary<ItemIndex, Func<ItemStatContext, string>>();

        private readonly Dictionary<EquipmentIndex, Func<EquipmentStatContext, string>> equipmentProviders =
            new Dictionary<EquipmentIndex, Func<EquipmentStatContext, string>>();

        private readonly HashSet<ItemIndex> ignoredItems = new HashSet<ItemIndex>();
        private readonly HashSet<EquipmentIndex> ignoredEquipment = new HashSet<EquipmentIndex>();

        public void Register(ItemIndex itemIndex, Func<ItemStatContext, string> provider)
        {
            ValidateItemIndex(itemIndex);
            itemProviders[itemIndex] = provider ?? throw new ArgumentNullException(nameof(provider));
        }

        public bool TryRegister(ItemIndex itemIndex, Func<ItemStatContext, string> provider)
        {
            ValidateItemIndex(itemIndex);
            if (provider == null)
            {
                throw new ArgumentNullException(nameof(provider));
            }

            if (itemProviders.ContainsKey(itemIndex))
            {
                return false;
            }

            itemProviders.Add(itemIndex, provider);
            return true;
        }

        public void Register(EquipmentIndex equipmentIndex, Func<EquipmentStatContext, string> provider)
        {
            ValidateEquipmentIndex(equipmentIndex);
            equipmentProviders[equipmentIndex] = provider ?? throw new ArgumentNullException(nameof(provider));
        }

        public bool TryGet(ItemIndex itemIndex, out Func<ItemStatContext, string> provider)
        {
            return itemProviders.TryGetValue(itemIndex, out provider);
        }

        public bool TryGet(EquipmentIndex equipmentIndex, out Func<EquipmentStatContext, string> provider)
        {
            return equipmentProviders.TryGetValue(equipmentIndex, out provider);
        }

        public void Ignore(ItemIndex itemIndex)
        {
            ValidateItemIndex(itemIndex);
            ignoredItems.Add(itemIndex);
        }

        public void Ignore(EquipmentIndex equipmentIndex)
        {
            ValidateEquipmentIndex(equipmentIndex);
            ignoredEquipment.Add(equipmentIndex);
        }

        public bool IsIgnored(ItemIndex itemIndex)
        {
            return ignoredItems.Contains(itemIndex);
        }

        public bool IsIgnored(EquipmentIndex equipmentIndex)
        {
            return ignoredEquipment.Contains(equipmentIndex);
        }

        private static void ValidateItemIndex(ItemIndex itemIndex)
        {
            if (itemIndex == ItemIndex.None)
            {
                throw new ArgumentException("An item must have a valid catalog index.", nameof(itemIndex));
            }
        }

        private static void ValidateEquipmentIndex(EquipmentIndex equipmentIndex)
        {
            if (equipmentIndex == EquipmentIndex.None)
            {
                throw new ArgumentException("Equipment must have a valid catalog index.", nameof(equipmentIndex));
            }
        }
    }
}
