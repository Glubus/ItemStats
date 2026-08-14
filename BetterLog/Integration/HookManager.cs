using System;
using System.Collections.Generic;
using BepInEx.Logging;

namespace BetterLog.Integration
{
    internal sealed class HookManager : IDisposable
    {
        private readonly IReadOnlyList<IHookGroup> hookGroups;
        private bool installed;

        public HookManager(ManualLogSource logger)
        {
            hookGroups = CreateHookGroups(logger);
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

        private static IReadOnlyList<IHookGroup> CreateHookGroups(ManualLogSource logger)
        {
            return new IHookGroup[] { new LogBookHooks(logger) };
        }
    }
}
