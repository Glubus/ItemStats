using System;
using System.Collections.Generic;
using BetterLog.Persistence;
using BetterLog.Tracking;
using Xunit;

namespace BetterLog.Tests.Tracking;

public sealed class RunTrackerTests
{
    [Fact]
    public void InventoryChangesCountOnlyNewlyAcquiredCopies()
    {
        RunTracker tracker = StartedTracker();
        tracker.ObserveInventory(Snapshot(("Syringe", 2)));
        tracker.ObserveInventory(Snapshot(("Syringe", 5)));
        tracker.ObserveInventory(Snapshot(("Syringe", 1)));

        RunCheckpoint checkpoint = tracker.CreateCheckpoint();

        Assert.Equal(5, checkpoint.Items["Syringe"].Copies);
    }

    [Fact]
    public void KillCreditsEveryDistinctHeldItemOnce()
    {
        RunTracker tracker = StartedTracker();
        tracker.ObserveInventory(Snapshot(("Syringe", 3), ("Bear", 1)));

        tracker.RecordKill();
        RunCheckpoint checkpoint = tracker.CreateCheckpoint();

        Assert.Equal(1, checkpoint.Items["Syringe"].KillsWhileHeld);
        Assert.Equal(1, checkpoint.Items["Bear"].KillsWhileHeld);
    }

    [Fact]
    public void VictoryCreditsHeldItemsAndEquipmentOnlyOnce()
    {
        RunTracker tracker = StartedTracker();
        tracker.ObserveInventory(new InventorySnapshot(
            new Dictionary<string, int> { ["Syringe"] = 4 },
            "CommandMissile"));
        tracker.RecordEquipmentActivation("CommandMissile");

        tracker.CompleteRun(true, DateTime.UtcNow);
        tracker.CompleteRun(true, DateTime.UtcNow.AddSeconds(1));
        RunCheckpoint checkpoint = tracker.CreateCheckpoint();

        Assert.Equal(1, checkpoint.Items["Syringe"].WinsWhileHeld);
        Assert.Equal(1, checkpoint.Equipment["CommandMissile"].WinsWhileHeld);
        Assert.Equal(1, checkpoint.Equipment["CommandMissile"].Activations);
        Assert.True(checkpoint.Won);
        Assert.NotNull(checkpoint.CompletedAtUtc);
    }

    [Fact]
    public void ConsecutiveCheckpointsContainOnlyUnflushedDeltas()
    {
        RunTracker tracker = StartedTracker();
        tracker.ObserveInventory(Snapshot(("Syringe", 2)));
        tracker.RecordKill();

        RunCheckpoint first = tracker.CreateCheckpoint();
        tracker.AcknowledgeCheckpoint(first.Sequence);
        tracker.RecordKill();
        RunCheckpoint second = tracker.CreateCheckpoint();

        Assert.Equal(1, first.Sequence);
        Assert.Equal(2, second.Sequence);
        Assert.Equal(2, first.Items["Syringe"].Copies);
        Assert.Equal(1, first.Items["Syringe"].KillsWhileHeld);
        Assert.Equal(0, second.Items["Syringe"].Copies);
        Assert.Equal(1, second.Items["Syringe"].KillsWhileHeld);
    }

    [Fact]
    public void UnacknowledgedCheckpointIsRetriedWithoutLosingDeltas()
    {
        RunTracker tracker = StartedTracker();
        tracker.ObserveInventory(Snapshot(("Syringe", 2)));

        RunCheckpoint failedAttempt = tracker.CreateCheckpoint();
        RunCheckpoint retry = tracker.CreateCheckpoint();

        Assert.Same(failedAttempt, retry);
        Assert.Equal(1, retry.Sequence);
        Assert.Equal(2, retry.Items["Syringe"].Copies);

        tracker.AcknowledgeCheckpoint(retry.Sequence);
        RunCheckpoint following = tracker.CreateCheckpoint();
        Assert.Equal(2, following.Sequence);
        Assert.Empty(following.Items);
    }

    [Fact]
    public void CompletedRunWithNoItemsStillProducesCompletionCheckpoint()
    {
        RunTracker tracker = StartedTracker();

        tracker.CompleteRun(false, DateTime.UtcNow);
        RunCheckpoint checkpoint = tracker.CreateCheckpoint();

        Assert.Empty(checkpoint.Items);
        Assert.False(checkpoint.Won);
        Assert.NotNull(checkpoint.CompletedAtUtc);
    }

    private static RunTracker StartedTracker()
    {
        var tracker = new RunTracker();
        tracker.BeginRun(
            "profile", "Test Profile", Guid.NewGuid(), "Commando",
            DateTime.UtcNow.AddMinutes(-5));
        return tracker;
    }

    private static InventorySnapshot Snapshot(params (string Name, int Count)[] items)
    {
        var values = new Dictionary<string, int>();
        foreach ((string name, int count) in items)
        {
            values[name] = count;
        }

        return new InventorySnapshot(values, null);
    }
}
