using System;
using System.Collections.Generic;
using BepInEx.Logging;
using BetterLog.Persistence;

namespace BetterLog.Integration
{
    internal sealed class HookManager : IDisposable
    {
        private readonly IReadOnlyList<IHookGroup> hookGroups;
        private bool installed;

        public HookManager(ManualLogSource logger, IBetterLogRepository repository)
        {
            hookGroups = CreateHookGroups(logger, repository);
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
            IBetterLogRepository repository)
        {
            List<IHookGroup> groups = new List<IHookGroup> { new LogBookHooks(logger) };
            if (repository != null)
            {
                groups.Add(new TrackingHooks(repository, logger));
            }

            return groups;
        }
    }
}
