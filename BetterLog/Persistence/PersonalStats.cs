using System.Collections.Generic;

namespace BetterLog.Persistence
{
    internal sealed class SurvivorUsage
    {
        public SurvivorUsage(string survivorName, long count)
        {
            SurvivorName = survivorName;
            Count = count;
        }

        public string SurvivorName { get; }
        public long Count { get; }
    }

    internal sealed class ItemPersonalStats
    {
        public ItemPersonalStats(
            long copies,
            long killsWhileHeld,
            long winsWhileHeld,
            double averageCopiesPerCompletedRun,
            IReadOnlyList<SurvivorUsage> topSurvivors)
        {
            Copies = copies;
            KillsWhileHeld = killsWhileHeld;
            WinsWhileHeld = winsWhileHeld;
            AverageCopiesPerCompletedRun = averageCopiesPerCompletedRun;
            TopSurvivors = topSurvivors;
        }

        public long Copies { get; }
        public long KillsWhileHeld { get; }
        public long WinsWhileHeld { get; }
        public double AverageCopiesPerCompletedRun { get; }
        public IReadOnlyList<SurvivorUsage> TopSurvivors { get; }
    }

    internal sealed class EquipmentPersonalStats
    {
        public EquipmentPersonalStats(
            long activations,
            long winsWhileHeld,
            IReadOnlyList<SurvivorUsage> topSurvivors)
        {
            Activations = activations;
            WinsWhileHeld = winsWhileHeld;
            TopSurvivors = topSurvivors;
        }

        public long Activations { get; }
        public long WinsWhileHeld { get; }
        public IReadOnlyList<SurvivorUsage> TopSurvivors { get; }
    }
}
