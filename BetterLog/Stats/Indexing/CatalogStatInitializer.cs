using System;
using BetterLog.Mechanics;

namespace BetterLog.Stats
{
    internal sealed class CatalogStatInitializer
    {
        private readonly VanillaStatRegistrar vanillaRegistrar;
        private readonly EquipmentMechanicRegistrar equipmentRegistrar;

        public CatalogStatInitializer(
            VanillaStatRegistrar vanillaRegistrar,
            EquipmentMechanicRegistrar equipmentRegistrar)
        {
            this.vanillaRegistrar = vanillaRegistrar ??
                                    throw new ArgumentNullException(nameof(vanillaRegistrar));
            this.equipmentRegistrar = equipmentRegistrar ??
                                      throw new ArgumentNullException(nameof(equipmentRegistrar));
        }

        public void Initialize()
        {
            vanillaRegistrar.RegisterAll();
            equipmentRegistrar.RegisterAll();
        }
    }
}
