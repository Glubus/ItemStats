using System;
using System.Collections.Generic;

namespace BetterLog.Persistence
{
    internal readonly struct ItemRunDelta
    {
        public ItemRunDelta(long copies, long killsWhileHeld, long winsWhileHeld)
        {
            Copies = copies;
            KillsWhileHeld = killsWhileHeld;
            WinsWhileHeld = winsWhileHeld;
        }

        public long Copies { get; }
        public long KillsWhileHeld { get; }
        public long WinsWhileHeld { get; }
    }

    internal readonly struct EquipmentRunDelta
    {
        public EquipmentRunDelta(long activations, long winsWhileHeld)
        {
            Activations = activations;
            WinsWhileHeld = winsWhileHeld;
        }

        public long Activations { get; }
        public long WinsWhileHeld { get; }
    }

    internal sealed class RunCheckpoint
    {
        public RunCheckpoint(
            string profileKey,
            string profileDisplayName,
            Guid runId,
            int sequence,
            string survivorName,
            DateTime startedAtUtc,
            DateTime? completedAtUtc,
            bool won,
            IReadOnlyDictionary<string, ItemRunDelta> items,
            IReadOnlyDictionary<string, EquipmentRunDelta> equipment)
        {
            ProfileKey = profileKey ?? throw new ArgumentNullException(nameof(profileKey));
            ProfileDisplayName = profileDisplayName ?? string.Empty;
            RunId = runId;
            Sequence = sequence;
            SurvivorName = survivorName ?? string.Empty;
            StartedAtUtc = startedAtUtc;
            CompletedAtUtc = completedAtUtc;
            Won = won;
            Items = items ?? throw new ArgumentNullException(nameof(items));
            Equipment = equipment ?? throw new ArgumentNullException(nameof(equipment));
        }

        public string ProfileKey { get; }
        public string ProfileDisplayName { get; }
        public Guid RunId { get; }
        public int Sequence { get; }
        public string SurvivorName { get; }
        public DateTime StartedAtUtc { get; }
        public DateTime? CompletedAtUtc { get; }
        public bool Won { get; }
        public IReadOnlyDictionary<string, ItemRunDelta> Items { get; }
        public IReadOnlyDictionary<string, EquipmentRunDelta> Equipment { get; }
    }
}
