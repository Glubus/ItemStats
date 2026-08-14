using System;
using System.Collections.Generic;
using BepInEx.Logging;
using BetterLog.Persistence;
using BetterLog.Mechanics;
using BetterLog.Configuration;

namespace BetterLog.Integration
{
    internal sealed class HookManager : IDisposable
    {
        private readonly IReadOnlyList<IHookGroup> hookGroups;
        private bool installed;

        public HookManager(
            ManualLogSource logger,
            MechanicCatalog catalog,
            IBetterLogRepository repository,
            PluginSettings settings)
        {
            hookGroups = CreateHookGroups(logger, catalog, repository, settings);
        }

        public void Install()
        {
            if (installed)
            {
                return;
            }

            foreach (IHookGroup hookGroup in hookGroups)
            {
                hookGroup.Install();
            }

            installed = true;
        }

        public void Dispose()
        {
            if (!installed)
            {
                return;
            }

            foreach (IHookGroup hookGroup in hookGroups)
            {
                hookGroup.Dispose();
            }

            installed = false;
        }

        private static IReadOnlyList<IHookGroup> CreateHookGroups(
            ManualLogSource logger,
            MechanicCatalog catalog,
            IBetterLogRepository repository,
            PluginSettings settings)
        {
            List<IHookGroup> groups = new List<IHookGroup>
            {
                new LogBookHooks(
                    catalog,
                    repository,
                    settings.GraphMaximumStacks,
                    settings.MechanicDetails,
                    settings.ScalingGraphs,
                    logger)
            };
            if (repository != null && settings.PersonalTracking)
            {
                groups.Add(new TrackingHooks(repository, logger));
            }

            return groups;
        }
    }
}
