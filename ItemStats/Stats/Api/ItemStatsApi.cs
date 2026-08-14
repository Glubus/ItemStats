using System;
using RoR2;

namespace ItemStats.Stats
{
    public static class ItemStatsApi
    {
        internal static StatRegistry Registry { get; } = new StatRegistry();

        public static void RegisterItem(ItemDef item, Func<ItemStatContext, string> statProvider)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            Registry.Register(item.itemIndex, statProvider);
        }

        public static void RegisterItem(ItemIndex itemIndex, Func<ItemStatContext, string> statProvider)
        {
            Registry.Register(itemIndex, statProvider);
        }

        public static void RegisterEquipment(
            EquipmentDef equipment,
            Func<EquipmentStatContext, string> statProvider)
        {
            if (equipment == null)
            {
                throw new ArgumentNullException(nameof(equipment));
            }

            Registry.Register(equipment.equipmentIndex, statProvider);
        }

        public static void RegisterEquipment(
            EquipmentIndex equipmentIndex,
            Func<EquipmentStatContext, string> statProvider)
        {
            Registry.Register(equipmentIndex, statProvider);
        }

        public static void IgnoreItem(ItemDef item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            Registry.Ignore(item.itemIndex);
        }

        public static void IgnoreEquipment(EquipmentDef equipment)
        {
            if (equipment == null)
            {
                throw new ArgumentNullException(nameof(equipment));
            }

            Registry.Ignore(equipment.equipmentIndex);
        }
    }
}
