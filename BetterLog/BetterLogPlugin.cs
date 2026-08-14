using BepInEx;
using BetterLog.Configuration;
using BetterLog.Integration;
using BetterLog.Stats;
using RoR2;

namespace BetterLog
{
    [BepInPlugin(PluginId, PluginName, PluginVersion)]
    public sealed class BetterLogPlugin : BaseUnityPlugin
    {
        public const string PluginId = "com.Glubus.BetterLog";
        public const string PluginName = "BetterLog";
        public const string PluginVersion = "0.1.0";

        private HookManager hookManager;

        private void Awake()
        {
            PluginSettings settings = PluginSettings.Load(Config);
            StatRegistry registry = new StatRegistry();
            AutomaticStatIndex automaticStatIndex = new AutomaticStatIndex(
                new LinearStackDescriptionDetector(),
                Logger);
            VanillaStatRegistrar vanillaRegistrar = new VanillaStatRegistrar(
                registry,
                Logger);
            CatalogStatInitializer catalogStatInitializer = new CatalogStatInitializer(
                vanillaRegistrar,
                automaticStatIndex,
                settings.EnableAutomaticDetection);
            StatTextService statTextService = new StatTextService(
                registry,
                automaticStatIndex,
                Logger);

            hookManager = new HookManager(Logger);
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
