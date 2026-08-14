using System;
using BepInEx.Configuration;

namespace BetterLog.Configuration
{
    internal sealed class PluginSettings
    {
        private PluginSettings()
        {
        }

        public bool MechanicDetails { get; private set; }
        public bool ScalingGraphs { get; private set; }
        public bool PersonalTracking { get; private set; }
        public int GraphMaximumStacks { get; private set; }
        public bool DiagnosticLogging { get; private set; }

        public static PluginSettings Load(ConfigFile config)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            return new PluginSettings
            {
                MechanicDetails = config.Bind(
                    "Logbook", "Show Mechanic Details", true,
                    "Show exact and normally hidden mechanics in Logbook tooltips.").Value,
                ScalingGraphs = config.Bind(
                    "Logbook", "Show Scaling Graphs", true,
                    "Show formula-driven stack scaling graphs when a mechanic changes.").Value,
                PersonalTracking = config.Bind(
                    "Tracking", "Enable Personal Tracking", true,
                    "Track item and equipment statistics in BetterLog's local SQLite database.").Value,
                GraphMaximumStacks = ClampGraphMaximum(config.Bind(
                    "Logbook", "Graph Maximum Stacks", 8,
                    "Maximum stack count shown by graphs (2 through 20).").Value),
                DiagnosticLogging = config.Bind(
                    "Diagnostics", "Verbose Logging", false,
                    "Log additional BetterLog initialization details.").Value
            };
        }

        internal static int ClampGraphMaximum(int value)
        {
            return Math.Max(2, Math.Min(20, value));
        }
    }
}
