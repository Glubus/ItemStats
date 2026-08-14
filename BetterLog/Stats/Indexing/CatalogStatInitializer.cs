using System;

namespace BetterLog.Stats
{
    internal sealed class CatalogStatInitializer
    {
        private readonly VanillaStatRegistrar vanillaRegistrar;
        private readonly AutomaticStatIndex automaticStatIndex;
        private readonly bool automaticDetectionEnabled;

        public CatalogStatInitializer(
            VanillaStatRegistrar vanillaRegistrar,
            AutomaticStatIndex automaticStatIndex,
            bool automaticDetectionEnabled)
        {
            this.vanillaRegistrar = vanillaRegistrar ??
                                    throw new ArgumentNullException(nameof(vanillaRegistrar));
            this.automaticStatIndex = automaticStatIndex ??
                                      throw new ArgumentNullException(nameof(automaticStatIndex));
            this.automaticDetectionEnabled = automaticDetectionEnabled;
        }

        public void Initialize()
        {
            vanillaRegistrar.RegisterAll();
            if (automaticDetectionEnabled)
            {
                automaticStatIndex.Build();
            }
        }
    }
}
