using System;
using RoR2;

namespace BetterLog.Mechanics
{
    internal sealed class EquipmentMechanicRegistrar
    {
        private readonly MechanicCatalog catalog;

        public EquipmentMechanicRegistrar(MechanicCatalog catalog)
        {
            this.catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        }

        public void RegisterAll()
        {
            for (int value = 0; value < EquipmentCatalog.equipmentCount; value++)
            {
                EquipmentDef equipment = EquipmentCatalog.GetEquipmentDef((EquipmentIndex)value);
                if (equipment == null || equipment.equipmentIndex == EquipmentIndex.None)
                {
                    continue;
                }

                catalog.Register(
                    equipment.equipmentIndex,
                    CreateDefinition(equipment.name, equipment.cooldown));
            }
        }

        internal static MechanicDefinition CreateDefinition(
            string catalogName,
            double cooldown)
        {
            return new MechanicDefinition(catalogName, new[]
            {
                new MechanicLine(
                    "Cooldown",
                    MechanicUnit.Seconds,
                    _ => cooldown,
                    graphable: false)
            });
        }
    }
}
