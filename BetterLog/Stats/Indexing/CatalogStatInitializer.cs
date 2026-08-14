using System;
using BetterLog.Mechanics;

namespace BetterLog.Stats
{
    internal sealed class CatalogStatInitializer
    {
        private readonly VanillaStatRegistrar vanillaRegistrar;
        private readonly AutomaticStatIndex automaticStatIndex;
        private readonly EquipmentMechanicRegistrar equipmentRegistrar;
        private readonly bool automaticDetectionEnabled;

        public CatalogStatInitializer(
            VanillaStatRegistrar vanillaRegistrar,
            EquipmentMechanicRegistrar equipmentRegistrar,
            AutomaticStatIndex automaticStatIndex,
            bool automaticDetectionEnabled)
        {
            this.vanillaRegistrar = vanillaRegistrar ??
                                    throw new ArgumentNullException(nameof(vanillaRegistrar));
            this.equipmentRegistrar = equipmentRegistrar ??
                                      throw new ArgumentNullException(nameof(equipmentRegistrar));
            this.automaticStatIndex = automaticStatIndex ??
                                      throw new ArgumentNullException(nameof(automaticStatIndex));
            this.automaticDetectionEnabled = automaticDetectionEnabled;
        }

        public void Initialize()
        {
            vanillaRegistrar.RegisterAll();
            equipmentRegistrar.RegisterAll();
            if (automaticDetectionEnabled)
            {
                automaticStatIndex.Build();
            }
        }
    }
}
