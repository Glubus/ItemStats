using System;
using System.Collections.Generic;
using BetterLog.Persistence;

namespace BetterLog.Tracking
{
    internal sealed class RunTracker
    {
        private readonly Dictionary<string, int> currentItems =
            new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly Dictionary<string, MutableItemStats> itemTotals =
            new Dictionary<string, MutableItemStats>(StringComparer.Ordinal);
        private readonly Dictionary<string, MutableEquipmentStats> equipmentTotals =
            new Dictionary<string, MutableEquipmentStats>(StringComparer.Ordinal);
        private string profileKey;
        private string profileDisplayName;
        private Guid runId;
        private string survivorName;
        private DateTime startedAtUtc;
        private DateTime? completedAtUtc;
        private string currentEquipment;
        private bool active;
        private bool won;
        private int sequence;
        private RunCheckpoint pendingCheckpoint;

        public void BeginRun(
            string newProfileKey,
            string newProfileDisplayName,
            Guid newRunId,
            string newSurvivorName,
            DateTime newStartedAtUtc)
        {
            currentItems.Clear();
            itemTotals.Clear();
            equipmentTotals.Clear();
            profileKey = newProfileKey ?? throw new ArgumentNullException(nameof(newProfileKey));
            profileDisplayName = newProfileDisplayName ?? string.Empty;
            runId = newRunId;
            survivorName = newSurvivorName ?? string.Empty;
            startedAtUtc = newStartedAtUtc;
            completedAtUtc = null;
            currentEquipment = null;
            active = true;
            won = false;
            sequence = 0;
            pendingCheckpoint = null;
        }

        public void ObserveInventory(InventorySnapshot snapshot)
        {
            EnsureActive();
            if (snapshot == null)
            {
                throw new ArgumentNullException(nameof(snapshot));
            }

            foreach (KeyValuePair<string, int> pair in snapshot.ItemCounts)
            {
                int previous = currentItems.TryGetValue(pair.Key, out int count) ? count : 0;
                int current = Math.Max(0, pair.Value);
                if (current > previous)
                {
                    GetItem(pair.Key).Copies += current - previous;
                }
            }

            currentItems.Clear();
            foreach (KeyValuePair<string, int> pair in snapshot.ItemCounts)
            {
                if (pair.Value > 0)
                {
                    currentItems[pair.Key] = pair.Value;
                }
            }

            currentEquipment = snapshot.EquipmentName;
        }

        public void RecordKill()
        {
            EnsureActive();
            foreach (KeyValuePair<string, int> pair in currentItems)
            {
                if (pair.Value > 0)
                {
                    GetItem(pair.Key).Kills++;
                }
            }
        }

        public void RecordEquipmentActivation(string equipmentName)
        {
            EnsureActive();
            if (!string.IsNullOrWhiteSpace(equipmentName))
            {
                GetEquipment(equipmentName).Activations++;
            }
        }

        public void CompleteRun(bool isWin, DateTime completedUtc)
        {
            EnsureActive();
            if (completedAtUtc.HasValue)
            {
                return;
            }

            completedAtUtc = completedUtc;
            won = isWin;
            if (!isWin)
            {
                return;
            }

            foreach (KeyValuePair<string, int> pair in currentItems)
            {
                if (pair.Value > 0)
                {
                    GetItem(pair.Key).Wins++;
                }
            }

            if (!string.IsNullOrWhiteSpace(currentEquipment))
            {
                GetEquipment(currentEquipment).Wins++;
            }
        }

        public RunCheckpoint CreateCheckpoint()
        {
            EnsureActive();
            if (pendingCheckpoint != null)
            {
                return pendingCheckpoint;
            }

            Dictionary<string, ItemRunDelta> itemDeltas =
                new Dictionary<string, ItemRunDelta>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, MutableItemStats> pair in itemTotals)
            {
                MutableItemStats stats = pair.Value;
                long copies = stats.Copies - stats.FlushedCopies;
                long kills = stats.Kills - stats.FlushedKills;
                long wins = stats.Wins - stats.FlushedWins;
                if (copies != 0 || kills != 0 || wins != 0)
                {
                    itemDeltas[pair.Key] = new ItemRunDelta(copies, kills, wins);
                }

            }

            Dictionary<string, EquipmentRunDelta> equipmentDeltas =
                new Dictionary<string, EquipmentRunDelta>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, MutableEquipmentStats> pair in equipmentTotals)
            {
                MutableEquipmentStats stats = pair.Value;
                long activations = stats.Activations - stats.FlushedActivations;
                long wins = stats.Wins - stats.FlushedWins;
                if (activations != 0 || wins != 0)
                {
                    equipmentDeltas[pair.Key] = new EquipmentRunDelta(activations, wins);
                }

            }

            pendingCheckpoint = new RunCheckpoint(
                profileKey,
                profileDisplayName,
                runId,
                sequence + 1,
                survivorName,
                startedAtUtc,
                completedAtUtc,
                won,
                itemDeltas,
                equipmentDeltas);
            return pendingCheckpoint;
        }

        public void AcknowledgeCheckpoint(int acknowledgedSequence)
        {
            EnsureActive();
            if (pendingCheckpoint == null || pendingCheckpoint.Sequence != acknowledgedSequence)
            {
                throw new InvalidOperationException("The BetterLog checkpoint is not pending.");
            }

            foreach (KeyValuePair<string, ItemRunDelta> pair in pendingCheckpoint.Items)
            {
                MutableItemStats stats = GetItem(pair.Key);
                stats.FlushedCopies += pair.Value.Copies;
                stats.FlushedKills += pair.Value.KillsWhileHeld;
                stats.FlushedWins += pair.Value.WinsWhileHeld;
            }

            foreach (KeyValuePair<string, EquipmentRunDelta> pair in pendingCheckpoint.Equipment)
            {
                MutableEquipmentStats stats = GetEquipment(pair.Key);
                stats.FlushedActivations += pair.Value.Activations;
                stats.FlushedWins += pair.Value.WinsWhileHeld;
            }

            sequence = acknowledgedSequence;
            pendingCheckpoint = null;
        }

        private MutableItemStats GetItem(string name)
        {
            if (!itemTotals.TryGetValue(name, out MutableItemStats stats))
            {
                stats = new MutableItemStats();
                itemTotals.Add(name, stats);
            }

            return stats;
        }

        private MutableEquipmentStats GetEquipment(string name)
        {
            if (!equipmentTotals.TryGetValue(name, out MutableEquipmentStats stats))
            {
                stats = new MutableEquipmentStats();
                equipmentTotals.Add(name, stats);
            }

            return stats;
        }

        private void EnsureActive()
        {
            if (!active)
            {
                throw new InvalidOperationException("No BetterLog run is active.");
            }
        }

        private sealed class MutableItemStats
        {
            public long Copies;
            public long Kills;
            public long Wins;
            public long FlushedCopies;
            public long FlushedKills;
            public long FlushedWins;
        }

        private sealed class MutableEquipmentStats
        {
            public long Activations;
            public long Wins;
            public long FlushedActivations;
            public long FlushedWins;
        }
    }
}
