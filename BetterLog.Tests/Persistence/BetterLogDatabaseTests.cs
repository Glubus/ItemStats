using System;
using System.Collections.Generic;
using System.IO;
using BetterLog.Persistence;
using Xunit;

namespace BetterLog.Tests.Persistence;

public sealed class BetterLogDatabaseTests : IDisposable
{
    private readonly string directory = Path.Combine(
        Path.GetTempPath(),
        "BetterLogTests",
        Guid.NewGuid().ToString("N"));

    [Fact]
    public void InitializeCreatesVersionedSchema()
    {
        using var database = CreateDatabase();

        database.Initialize();

        Assert.Equal(1, database.SchemaVersion);
        Assert.True(File.Exists(database.DatabasePath));
        Assert.Equal(
            new[]
            {
                "equipment_survivors", "equipment_totals", "item_survivors",
                "item_totals", "profiles", "runs", "schema_version"
            },
            database.GetTableNamesForDiagnostics());
    }

    [Fact]
    public void ReplayingCheckpointDoesNotDoubleCountItemStats()
    {
        using var database = CreateDatabase();
        database.Initialize();
        Guid runId = Guid.NewGuid();
        RunCheckpoint checkpoint = ItemCheckpoint(runId, 1, "Commando", 3, 4, true);

        database.ApplyCheckpoint(checkpoint);
        database.ApplyCheckpoint(checkpoint);

        ItemPersonalStats stats = database.GetItemStats("profile", "Syringe");
        Assert.Equal(3, stats.Copies);
        Assert.Equal(4, stats.KillsWhileHeld);
        Assert.Equal(1, stats.WinsWhileHeld);
        Assert.Equal(3d, stats.AverageCopiesPerCompletedRun);
    }

    [Fact]
    public void ItemStatsReturnTopThreeSurvivorsByCopies()
    {
        using var database = CreateDatabase();
        database.Initialize();
        database.ApplyCheckpoint(ItemCheckpoint(Guid.NewGuid(), 1, "Commando", 5, 2, true));
        database.ApplyCheckpoint(ItemCheckpoint(Guid.NewGuid(), 1, "Huntress", 3, 1, false));
        database.ApplyCheckpoint(ItemCheckpoint(Guid.NewGuid(), 1, "Loader", 7, 6, true));
        database.ApplyCheckpoint(ItemCheckpoint(Guid.NewGuid(), 1, "Acrid", 2, 0, false));

        ItemPersonalStats stats = database.GetItemStats("profile", "Syringe");

        Assert.Equal(17, stats.Copies);
        Assert.Equal(4.25d, stats.AverageCopiesPerCompletedRun);
        Assert.Collection(
            stats.TopSurvivors,
            usage => Assert.Equal(("Loader", 7L), (usage.SurvivorName, usage.Count)),
            usage => Assert.Equal(("Commando", 5L), (usage.SurvivorName, usage.Count)),
            usage => Assert.Equal(("Huntress", 3L), (usage.SurvivorName, usage.Count)));
    }

    [Fact]
    public void EquipmentStatsAggregateActivationsAndWins()
    {
        using var database = CreateDatabase();
        database.Initialize();
        var equipment = new Dictionary<string, EquipmentRunDelta>
        {
            ["CommandMissile"] = new EquipmentRunDelta(4, 1)
        };
        var checkpoint = new RunCheckpoint(
            "profile", "Test Profile", Guid.NewGuid(), 1, "Engineer",
            DateTime.UtcNow, DateTime.UtcNow, true,
            new Dictionary<string, ItemRunDelta>(), equipment);

        database.ApplyCheckpoint(checkpoint);

        EquipmentPersonalStats stats = database.GetEquipmentStats("profile", "CommandMissile");
        Assert.Equal(4, stats.Activations);
        Assert.Equal(1, stats.WinsWhileHeld);
        SurvivorUsage survivor = Assert.Single(stats.TopSurvivors);
        Assert.Equal(("Engineer", 4L), (survivor.SurvivorName, survivor.Count));
    }

    private BetterLogDatabase CreateDatabase()
    {
        Directory.CreateDirectory(directory);
        return new BetterLogDatabase(Path.Combine(directory, "betterlog.db"));
    }

    private static RunCheckpoint ItemCheckpoint(
        Guid runId,
        int sequence,
        string survivor,
        long copies,
        long kills,
        bool won)
    {
        var items = new Dictionary<string, ItemRunDelta>
        {
            ["Syringe"] = new ItemRunDelta(copies, kills, won ? 1 : 0)
        };
        DateTime now = DateTime.UtcNow;
        return new RunCheckpoint(
            "profile", "Test Profile", runId, sequence, survivor,
            now.AddMinutes(-10), now, won, items,
            new Dictionary<string, EquipmentRunDelta>());
    }

    public void Dispose()
    {
        if (Directory.Exists(directory))
        {
            Directory.Delete(directory, true);
        }
    }
}
