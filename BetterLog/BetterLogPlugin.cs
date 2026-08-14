using BepInEx;
using BetterLog.Configuration;
using BetterLog.Integration;
using BetterLog.Mechanics;
using BetterLog.Persistence;
using BetterLog.Stats;
using RoR2;
using System;

namespace BetterLog
{
    [BepInPlugin(PluginId, PluginName, PluginVersion)]
    public sealed class BetterLogPlugin : BaseUnityPlugin
    {
        public const string PluginId = "com.Glubus.BetterLog";
        public const string PluginName = "BetterLog";
        public const string PluginVersion = "0.1.0";

        private HookManager hookManager;
        private IBetterLogRepository repository;

        private void Awake()
        {
            PluginSettings settings = PluginSettings.Load(Config);
            StatRegistry registry = new StatRegistry();
            MechanicCatalog mechanicCatalog = new MechanicCatalog();
            AutomaticStatIndex automaticStatIndex = new AutomaticStatIndex(
                new LinearStackDescriptionDetector(),
                Logger);
            VanillaStatRegistrar vanillaRegistrar = new VanillaStatRegistrar(
                registry,
                mechanicCatalog,
                Logger);
            CatalogStatInitializer catalogStatInitializer = new CatalogStatInitializer(
                vanillaRegistrar,
                new EquipmentMechanicRegistrar(mechanicCatalog),
                automaticStatIndex,
                settings.EnableAutomaticDetection);
            StatTextService statTextService = new StatTextService(
                registry,
                automaticStatIndex,
                Logger);

            try
            {
                BetterLogDatabase database = new BetterLogDatabase(
                    System.IO.Path.Combine(
                        Paths.ConfigPath,
                        "BetterLog",
                        "betterlog.db"));
                database.Initialize();
                repository = database;
                Logger.LogInfo("BetterLog SQLite schema " + database.SchemaVersion +
                               " ready at " + database.DatabasePath);
            }
            catch (Exception exception)
            {
                Logger.LogError("BetterLog personal tracking is disabled because SQLite " +
                                "could not start: " + exception);
            }

            hookManager = new HookManager(Logger, repository);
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
            if (repository != null)
            {
                repository.Dispose();
                repository = null;
            }
        }
    }
}
