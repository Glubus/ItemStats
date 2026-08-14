using BepInEx;
using ItemStats.Configuration;
using ItemStats.Integration;
using ItemStats.Stats;
using RoR2;

namespace ItemStats
{
    [BepInPlugin(PluginId, PluginName, PluginVersion)]
    public sealed class ItemStatsPlugin : BaseUnityPlugin
    {
        public const string PluginId = "com.Glubus.ItemStatsPlus";
        public const string PluginName = "ItemStatsPlus";
        public const string PluginVersion = "2.0.0";

        private HookManager hookManager;

        private void Awake()
        {
            PluginSettings settings = PluginSettings.Load(Config);
            AutomaticStatIndex automaticStatIndex = new AutomaticStatIndex(
                new LinearStackDescriptionDetector(),
                Logger);
            VanillaStatRegistrar vanillaRegistrar = new VanillaStatRegistrar(
                ItemStatsApi.Registry,
                Logger);
            CatalogStatInitializer catalogStatInitializer = new CatalogStatInitializer(
                vanillaRegistrar,
                automaticStatIndex,
                settings.EnableAutomaticDetection);
            StatTextService statTextService = new StatTextService(
                ItemStatsApi.Registry,
                automaticStatIndex,
                Logger);

            hookManager = new HookManager(settings, statTextService, Logger);
            hookManager.Install();

            ItemCatalog.availability.CallWhenAvailable(catalogStatInitializer.Initialize);
        }

        private void OnDestroy()
        {
            if (hookManager == null)
            {
                return;
            }

            hookManager.Dispose();
            hookManager = null;
        }
    }
}
