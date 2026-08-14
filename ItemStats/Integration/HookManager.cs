using System;
using System.Collections.Generic;
using BepInEx.Logging;
using ItemStats.Configuration;
using ItemStats.Stats;

namespace ItemStats.Integration
{
    internal sealed class HookManager : IDisposable
    {
        private readonly IReadOnlyList<IHookGroup> hookGroups;
        private bool installed;

        public HookManager(
            PluginSettings settings,
            StatTextService statTextService,
            ManualLogSource logger)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            if (statTextService == null)
            {
                throw new ArgumentNullException(nameof(statTextService));
            }

            hookGroups = CreateHookGroups(settings, statTextService, logger);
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
            PluginSettings settings,
            StatTextService statTextService,
            ManualLogSource logger)
        {
            List<IHookGroup> hookGroups = new List<IHookGroup>();
            if (settings.DetailedHover)
            {
                hookGroups.Add(new HoverHooks(statTextService));
            }

            if (settings.DetailedPickup)
            {
                hookGroups.Add(new PickupDescriptionHooks(statTextService));
            }

            if (settings.PingDetails)
            {
                hookGroups.Add(new PingDetailsHooks(settings, logger));
            }

            hookGroups.Add(new LogBookHooks(logger));

            return hookGroups;
        }
    }
}
