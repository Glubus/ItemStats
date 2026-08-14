# BetterLog Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Replace ItemStatsPlus with a Logbook-only BetterLog plugin that shows hidden item/equipment mechanics, formula-driven stack graphs, and SQLite-backed personal statistics.

**Architecture:** Keep mechanics, tracking, persistence, and RoR2 UI integration independent. Structured mechanic definitions feed both text and graph rendering; a run-scoped accumulator consumes RoR2 events and commits idempotent deltas through a SQLite repository; Logbook hooks wrap native tooltips and page builders and always fall back to vanilla behavior.

**Tech Stack:** C# 8-compatible `netstandard2.1`, BepInEx 5, RoR2/Unity assemblies, Microsoft.Data.Sqlite 8.0.10, SQLitePCLRaw.bundle_e_sqlite3 2.1.6, xUnit on `net8.0`.

**Spec:** `docs/superpowers/specs/2026-08-14-betterlog-design.md`

## Global Constraints

- The assembly, BepInEx plugin, configuration, installation directory, and docs use `BetterLog`; plugin ID is `com.Glubus.BetterLog`.
- BetterLog is client-side and changes only the native Logbook; old hover, pickup, ping, and ItemStatsPlus public API behavior is removed.
- Tooltip graphs evaluate real registered formulas for stack counts 1 through 8 by default.
- Custom statistics begin at installation, are scoped per local profile, and are labelled as tracked by BetterLog.
- SQLite data lives at `BepInEx/config/BetterLog/betterlog.db`; catalog names, not numeric runtime indices, are persisted.
- Missing mechanics, reflection failures, and persistence failures fall back to vanilla Logbook behavior.
- The first release covers items and equipment only; boundaries must permit monster support later.

---

### Task 1: Rename the product and create a testable project boundary

**Files:**
- Rename: `ItemStats/ItemStats.csproj` -> `BetterLog/BetterLog.csproj`
- Rename: `ItemStats/ItemStatsPlugin.cs` -> `BetterLog/BetterLogPlugin.cs`
- Rename: `ItemStats.sln` -> `BetterLog.sln`
- Create: `BetterLog/Properties/AssemblyInfo.cs`
- Create: `BetterLog.Tests/BetterLog.Tests.csproj`
- Create: `BetterLog.Tests/PluginIdentityTests.cs`
- Modify: `README.md`
- Modify: `Dockerfile`

**Interfaces:**
- Consumes: existing BepInEx and RoR2 assembly references under `BetterLog/libs`.
- Produces: `BetterLog.BetterLogPlugin`, assembly `BetterLog.dll`, and an xUnit test project that can access internals.

- [ ] **Step 1: Move the project directory and solution with Git-aware renames**

Run:

```powershell
git mv ItemStats BetterLog
git mv ItemStats.sln BetterLog.sln
```

- [ ] **Step 2: Write the failing identity test**

```csharp
using Xunit;

namespace BetterLog.Tests;

public sealed class PluginIdentityTests
{
    [Fact]
    public void MetadataUsesBetterLogIdentity()
    {
        Assert.Equal("com.Glubus.BetterLog", BetterLogPlugin.PluginId);
        Assert.Equal("BetterLog", BetterLogPlugin.PluginName);
        Assert.Equal("0.1.0", BetterLogPlugin.PluginVersion);
    }
}
```

- [ ] **Step 3: Add the test project and verify the identity test fails**

Create `BetterLog.Tests.csproj` targeting `net8.0`, reference `../BetterLog/BetterLog.csproj`, and add `Microsoft.NET.Test.Sdk`, `xunit`, and `xunit.runner.visualstudio`. Run:

```powershell
dotnet test BetterLog.Tests\BetterLog.Tests.csproj --filter PluginIdentityTests
```

Expected: FAIL because `BetterLogPlugin` does not exist.

- [ ] **Step 4: Apply the product rename**

Set `<AssemblyName>BetterLog</AssemblyName>`, `<RootNamespace>BetterLog</RootNamespace>`, version `0.1.0`, and a Logbook-focused description. Rename namespaces from `ItemStats` to `BetterLog`, rename the plugin class and constants, remove `Stats/Api/ItemStatsApi.cs`, and add:

```csharp
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("BetterLog.Tests")]
```

Remove hover, pickup, ping, notification, and pickup resolver hook groups while retaining only Logbook-related startup. Update solution, Docker paths, and README build names.

- [ ] **Step 5: Run identity tests and a clean build**

Run:

```powershell
dotnet test BetterLog.Tests\BetterLog.Tests.csproj --filter PluginIdentityTests
dotnet build BetterLog.sln -c Debug
```

Expected: PASS and `BetterLog/bin/Debug/netstandard2.1/BetterLog.dll` exists.

- [ ] **Step 6: Commit**

```powershell
git add -A
git commit -m "refactor: rename ItemStatsPlus to BetterLog"
```

### Task 2: Introduce structured mechanics and graph-series evaluation

**Files:**
- Create: `BetterLog/Mechanics/MechanicUnit.cs`
- Create: `BetterLog/Mechanics/MechanicLine.cs`
- Create: `BetterLog/Mechanics/MechanicDefinition.cs`
- Create: `BetterLog/Mechanics/MechanicCatalog.cs`
- Create: `BetterLog/Presentation/GraphPoint.cs`
- Create: `BetterLog/Presentation/GraphSeries.cs`
- Create: `BetterLog/Presentation/GraphSeriesBuilder.cs`
- Create: `BetterLog/Presentation/MechanicTextRenderer.cs`
- Modify: `BetterLog/Stats/Vanilla/*.cs`
- Test: `BetterLog.Tests/Mechanics/GraphSeriesBuilderTests.cs`
- Test: `BetterLog.Tests/Mechanics/MechanicTextRendererTests.cs`

**Interfaces:**
- Consumes: `ItemIndex`, `EquipmentIndex`, catalog names, and existing `Func<int,double>` vanilla formulas.
- Produces: `MechanicCatalog.TryGet(ItemIndex, out MechanicDefinition)`, `TryGet(EquipmentIndex, out MechanicDefinition)`, `GraphSeriesBuilder.Build(MechanicDefinition, int)`, and `MechanicTextRenderer.Render(MechanicDefinition, int)`.

- [ ] **Step 1: Write failing graph tests**

Cover a linear series, a capped series, omission of constant lines, and stack range validation:

```csharp
[Fact]
public void BuildEvaluatesGraphableFormulaForEveryStack()
{
    var definition = new MechanicDefinition("FlatHealth", new[]
    {
        new MechanicLine("Maximum health", MechanicUnit.Health, n => 25d * n, graphable: true)
    });

    GraphSeries series = Assert.Single(new GraphSeriesBuilder().Build(definition, 8));
    Assert.Equal(new[] { 25d, 50d, 75d, 100d, 125d, 150d, 175d, 200d },
        series.Points.Select(point => point.Value));
}
```

- [ ] **Step 2: Run graph tests to verify they fail**

Run `dotnet test BetterLog.Tests/BetterLog.Tests.csproj --filter GraphSeriesBuilderTests`.

Expected: FAIL because the mechanics types do not exist.

- [ ] **Step 3: Implement the structured mechanic model**

`MechanicLine` owns label, unit, formula, graphability, optional maximum, and note. `Evaluate(int stacks)` rejects values below one and applies the optional cap. `MechanicDefinition` requires a stable catalog name and at least one line. `GraphSeriesBuilder.Build` returns only graphable, non-constant series and evaluates stacks `1..maxStacks`.

- [ ] **Step 4: Implement and test text rendering**

Test percentage, seconds, meters, health, multiplier, proc coefficient, and invariant numeric formatting. Render one line per mechanic and append notes without Unity dependencies.

- [ ] **Step 5: Migrate existing item registrations**

Replace `VanillaStatLine`/`VanillaStatDefinition` with the new types while preserving every current catalog registration and formula. `MechanicCatalog.InitializeItems()` resolves catalog names after `ItemCatalog.availability`. Add generic equipment definitions from `EquipmentDef.cooldown` and manual definitions for values already present in descriptions or public fields.

- [ ] **Step 6: Run mechanics tests and build**

Run:

```powershell
dotnet test BetterLog.Tests\BetterLog.Tests.csproj --filter "GraphSeriesBuilderTests|MechanicTextRendererTests"
dotnet build BetterLog.sln -c Debug
```

Expected: PASS; startup can report nonzero item and equipment definition counts.

- [ ] **Step 7: Commit**

```powershell
git add BetterLog BetterLog.Tests
git commit -m "feat: add structured BetterLog mechanics catalog"
```

### Task 3: Add SQLite schema, migrations, and aggregate queries

**Files:**
- Modify: `BetterLog/BetterLog.csproj`
- Create: `BetterLog/Persistence/IBetterLogRepository.cs`
- Create: `BetterLog/Persistence/BetterLogDatabase.cs`
- Create: `BetterLog/Persistence/SchemaMigrator.cs`
- Create: `BetterLog/Persistence/RunCheckpoint.cs`
- Create: `BetterLog/Persistence/ItemPersonalStats.cs`
- Create: `BetterLog/Persistence/EquipmentPersonalStats.cs`
- Create: `BetterLog/Persistence/SurvivorUsage.cs`
- Test: `BetterLog.Tests/Persistence/BetterLogDatabaseTests.cs`
- Test: `BetterLog.Tests/Persistence/SchemaMigratorTests.cs`

**Interfaces:**
- Consumes: immutable `RunCheckpoint` values containing only deltas since the previous flush.
- Produces: `Initialize()`, `ApplyCheckpoint(RunCheckpoint)`, `GetItemStats(profileKey, itemName, totalCompletedRuns)`, and `GetEquipmentStats(profileKey, equipmentName)`.

- [ ] **Step 1: Add SQLite packages and failing schema tests**

Add exact package references:

```xml
<PackageReference Include="Microsoft.Data.Sqlite" Version="8.0.10" />
<PackageReference Include="SQLitePCLRaw.bundle_e_sqlite3" Version="2.1.6" />
```

Test a temporary file database and assert that initialization creates schema version 1 and all seven data tables from the design.

- [ ] **Step 2: Run schema tests to verify they fail**

Run `dotnet test BetterLog.Tests/BetterLog.Tests.csproj --filter "SchemaMigratorTests|BetterLogDatabaseTests"`.

Expected: FAIL because persistence types do not exist.

- [ ] **Step 3: Implement transactional schema initialization**

Call `SQLitePCL.Batteries_V2.Init()` once. Open with `Mode=ReadWriteCreate;Cache=Shared`, enable foreign keys and a busy timeout, create `schema_version`, and apply migration 1 in a transaction. Reject versions greater than `SchemaMigrator.CurrentVersion` with a descriptive exception.

- [ ] **Step 4: Implement idempotent delta upserts**

Use one transaction per checkpoint. Insert a run once by its stable run GUID; upsert profile, item totals, item-survivor totals, equipment totals, and equipment-survivor totals using additive `ON CONFLICT ... DO UPDATE`. Store a checkpoint sequence for each run and ignore an already-applied sequence so repeated stage callbacks cannot double-count.

- [ ] **Step 5: Implement and test read models**

Query the item aggregate and top three survivor rows ordered by `copies DESC, survivor_name ASC`. Compute average copies as `copies / totalCompletedRuns`, returning zero when no completed run exists. Query equipment activations, wins, and top survivor usage. Test quotes in profile names, duplicate checkpoint rejection, ordering ties, zeros, and persistence after reopening.

- [ ] **Step 6: Verify native assets are copied**

Run `dotnet build BetterLog/BetterLog.csproj -c Debug` and assert output contains `Microsoft.Data.Sqlite.dll`, the SQLitePCLRaw managed assemblies, and `runtimes/win-x64/native/e_sqlite3.dll`. Add an MSBuild target that copies `e_sqlite3.dll` beside `BetterLog.dll` for BepInEx native resolution.

- [ ] **Step 7: Run persistence tests**

Run `dotnet test BetterLog.Tests/BetterLog.Tests.csproj --filter "SchemaMigratorTests|BetterLogDatabaseTests"`.

Expected: PASS with temporary databases deleted by the test fixture.

- [ ] **Step 8: Commit**

```powershell
git add BetterLog BetterLog.Tests
git commit -m "feat: persist BetterLog statistics in SQLite"
```

### Task 4: Build the run accumulator and RoR2 tracking adapter

**Files:**
- Create: `BetterLog/Tracking/RunTracker.cs`
- Create: `BetterLog/Tracking/RunState.cs`
- Create: `BetterLog/Tracking/InventorySnapshot.cs`
- Create: `BetterLog/Tracking/ITrackingContext.cs`
- Create: `BetterLog/Tracking/RoR2TrackingContext.cs`
- Create: `BetterLog/Integration/TrackingHooks.cs`
- Test: `BetterLog.Tests/Tracking/RunTrackerTests.cs`

**Interfaces:**
- Consumes: `BeginRun`, `ObserveInventory`, `RecordKill`, `RecordEquipmentActivation`, `CompleteRun`, and `CreateCheckpoint` calls containing stable catalog/body names.
- Produces: monotonic `RunCheckpoint` deltas sent to `IBetterLogRepository.ApplyCheckpoint`.

- [ ] **Step 1: Write failing accumulator tests**

Test inventory deltas rather than absolute count, kills credited to every distinct held item, one win per distinct held item/equipment, survivor pickup totals, zero-item completed runs, and two checkpoints that contain no repeated deltas.

```csharp
[Fact]
public void KillCreditsEveryDistinctHeldItemOnce()
{
    tracker.BeginRun("profile", Guid.NewGuid(), "Commando");
    tracker.ObserveInventory(new InventorySnapshot(new Dictionary<string, int>
    {
        ["Syringe"] = 3,
        ["Bear"] = 1
    }, "CommandMissile"));

    tracker.RecordKill();
    RunCheckpoint checkpoint = tracker.CreateCheckpoint();

    Assert.Equal(1, checkpoint.Items["Syringe"].KillsWhileHeld);
    Assert.Equal(1, checkpoint.Items["Bear"].KillsWhileHeld);
}
```

- [ ] **Step 2: Run tracker tests to verify they fail**

Run `dotnet test BetterLog.Tests/BetterLog.Tests.csproj --filter RunTrackerTests`.

Expected: FAIL because `RunTracker` does not exist.

- [ ] **Step 3: Implement pure run accumulation**

Keep current inventory counts, cumulative acquisitions, equipment activations, kill counters, and already-flushed values separate. Treat decreases from scrapping or printing as zero acquisitions. On completion, mark the run once, add wins based on the final distinct inventory/equipment state, and increment the profile's completed-run count even when no tracked pickup exists.

- [ ] **Step 4: Implement the RoR2 context adapter**

Resolve the first local user, its profile key from stable `saveID` with filename fallback, cached master, body catalog name, inventory, and current equipment. Convert runtime indices to `ItemDef.name` and `EquipmentDef.name` before passing them to `RunTracker`.

- [ ] **Step 5: Install event hooks**

Subscribe and unsubscribe symmetrically to:

- `Run.onRunStartGlobal` and `Run.onRunDestroyGlobal`;
- `Stage.onStageStartGlobal` for checkpoint flushing;
- `Inventory.onInventoryChangedGlobal`, filtered to the local master's inventory;
- `GlobalEventManager.onCharacterDeathGlobal`, filtered by `DamageReport.attackerMaster == localMaster`;
- `EquipmentSlot.onServerEquipmentActivated`, filtered to the local body;
- `Run.onClientGameOverGlobal`, using `runReport.gameEnding.isWin`.

Catch and log repository failures without stopping event processing or the Logbook.

- [ ] **Step 6: Run tracking tests and build**

Run:

```powershell
dotnet test BetterLog.Tests\BetterLog.Tests.csproj --filter RunTrackerTests
dotnet build BetterLog.sln -c Debug
```

Expected: PASS and no missing RoR2 event/member compile errors.

- [ ] **Step 7: Commit**

```powershell
git add BetterLog BetterLog.Tests
git commit -m "feat: track item and equipment run statistics"
```

### Task 5: Replace the prototype with generic BetterLog tooltips and graphs

**Files:**
- Replace: `BetterLog/Integration/LogBookHooks.cs`
- Create: `BetterLog/Integration/LogBookEntryDecorator.cs`
- Create: `BetterLog/Presentation/TooltipContentBuilder.cs`
- Create: `BetterLog/Presentation/GraphPrefabFactory.cs`
- Create: `BetterLog/Presentation/GraphTextureRenderer.cs`
- Test: `BetterLog.Tests/Presentation/TooltipContentBuilderTests.cs`
- Test: `BetterLog.Tests/Presentation/GraphTextureRendererTests.cs`

**Interfaces:**
- Consumes: `MechanicCatalog`, `MechanicTextRenderer`, and `GraphSeriesBuilder`.
- Produces: wrapped pickup-entry tooltip delegates and cached Unity graph prefabs keyed by catalog name and stack maximum.

- [ ] **Step 1: Write failing tooltip composition tests**

Test that mechanic text follows the vanilla description, unavailable entries remain unchanged, missing definitions return vanilla content, and a graph marker is added only when graph series exist.

- [ ] **Step 2: Run tests to verify they fail**

Run `dotnet test BetterLog.Tests/BetterLog.Tests.csproj --filter "TooltipContentBuilderTests|GraphTextureRendererTests"`.

Expected: FAIL because generic presentation classes do not exist.

- [ ] **Step 3: Implement generic entry decoration**

Hook `LogBookController.BuildPickupEntries`. For each `PickupIndex`, resolve its item or equipment definition, capture its original `Entry.GetTooltipContentDelegate`, and replace it with a typed wrapper. Call the original delegate first, preserve lock/unencountered states, then append mechanics text and a private graph marker.

- [ ] **Step 4: Implement formula-driven graph rendering**

Render axes, grid, legend colors, and one polyline per normalized `GraphSeries`. Handle equal min/max values, negative values, caps, and one-point ranges. Cache generated textures/prefabs and destroy all Unity objects in `Dispose`.

- [ ] **Step 5: Attach per-entry graph prefabs safely**

In the existing `TooltipProvider.SetContent` hook, remove the private marker before calling vanilla, then assign the graph prefab through the validated `extraUIDisplayPrefab` field. Clear the field for non-BetterLog tooltips so recycled providers do not show the previous entry's graph.

- [ ] **Step 6: Run presentation tests and build**

Run:

```powershell
dotnet test BetterLog.Tests\BetterLog.Tests.csproj --filter "TooltipContentBuilderTests|GraphTextureRendererTests"
dotnet build BetterLog.sln -c Debug
```

Expected: PASS; no Bison Steak constant, hard-coded values, or `BETTERLOGBOOK_GRAPH` prototype names remain.

- [ ] **Step 7: Commit**

```powershell
git add BetterLog BetterLog.Tests
git commit -m "feat: add mechanics and scaling graphs to Logbook tooltips"
```

### Task 6: Add personal statistics to detailed Logbook pages

**Files:**
- Create: `BetterLog/Presentation/PersonalStatsTextRenderer.cs`
- Create: `BetterLog/Integration/LogBookPageDecorator.cs`
- Modify: `BetterLog/Integration/LogBookHooks.cs`
- Test: `BetterLog.Tests/Presentation/PersonalStatsTextRendererTests.cs`

**Interfaces:**
- Consumes: `IBetterLogRepository`, `ItemPersonalStats`, `EquipmentPersonalStats`, and the `UserProfile` passed into the page builder.
- Produces: a BetterLog text panel appended through `PageBuilder.AddSimpleTextPanel` after the vanilla `Entry.pageBuilderMethod`.

- [ ] **Step 1: Write failing page-text tests**

Assert item labels and values, two-decimal averages, tracked-since-install notice, top-three ordering, fewer-than-three handling, equipment activation wording, and empty-state text.

- [ ] **Step 2: Run tests to verify they fail**

Run `dotnet test BetterLog.Tests/BetterLog.Tests.csproj --filter PersonalStatsTextRendererTests`.

Expected: FAIL because `PersonalStatsTextRenderer` does not exist.

- [ ] **Step 3: Implement personal-stat formatting**

Produce RoR2 rich text with one heading, compact aligned values, and survivor rows numbered 1 through 3. Do not claim native historical data as BetterLog history. Sanitize user/profile-derived display text before embedding it in rich text.

- [ ] **Step 4: Wrap detailed page builders**

For each available pickup entry, capture `entry.pageBuilderMethod` and assign a wrapper that first invokes the vanilla builder, then resolves the active profile key, queries the appropriate aggregate, and calls `PageBuilder.AddSimpleTextPanel`. If the database is disabled or throws, log once and leave the vanilla page intact.

- [ ] **Step 5: Run page tests and build**

Run:

```powershell
dotnet test BetterLog.Tests\BetterLog.Tests.csproj --filter PersonalStatsTextRendererTests
dotnet build BetterLog.sln -c Debug
```

Expected: PASS and both item and equipment entry delegates compile against current RoR2.dll.

- [ ] **Step 6: Commit**

```powershell
git add BetterLog BetterLog.Tests
git commit -m "feat: show personal statistics on Logbook pages"
```

### Task 7: Wire configuration, startup, failure isolation, and packaging

**Files:**
- Replace: `BetterLog/Configuration/PluginSettings.cs`
- Modify: `BetterLog/BetterLogPlugin.cs`
- Modify: `BetterLog/Integration/HookManager.cs`
- Create: `BetterLog/Packaging/README.txt`
- Modify: `README.md`
- Modify: `Dockerfile`
- Test: `BetterLog.Tests/Configuration/PluginSettingsTests.cs`

**Interfaces:**
- Consumes: BepInEx `ConfigFile`, `Paths.ConfigPath`, mechanics catalog, repository, tracker, and hook groups.
- Produces: one disposable BetterLog composition root and a deployable plugin directory.

- [ ] **Step 1: Write failing settings tests**

Test defaults: mechanic details enabled, graphs enabled, personal tracking enabled, graph maximum 8, diagnostics disabled. Test clamping graph maximum to 2 through 20.

- [ ] **Step 2: Implement settings and composition root**

Initialize catalogs only when RoR2 catalogs are available. Create the database under `Path.Combine(Paths.ConfigPath, "BetterLog", "betterlog.db")`; if initialization fails, keep mechanics and graph features active with a disabled repository. Install tracking only when enabled. Dispose hooks, tracker, repository, textures, and prefabs in reverse order.

- [ ] **Step 3: Add concise startup diagnostics**

Log plugin version, item/equipment mechanic counts, database schema version/path, tracking state, and installed hook groups. Diagnostics may add details but must not spam per kill or per frame.

- [ ] **Step 4: Build a deterministic plugin package**

Update the build to stage:

```text
BetterLog/
  BetterLog.dll
  Microsoft.Data.Sqlite.dll
  SQLitePCLRaw.batteries_v2.dll
  SQLitePCLRaw.core.dll
  SQLitePCLRaw.provider.e_sqlite3.dll
  e_sqlite3.dll
  README.txt
```

Do not copy test assemblies, XML docs from game references, or RoR2/BepInEx assemblies.

- [ ] **Step 5: Run the complete automated suite**

Run:

```powershell
dotnet test BetterLog.sln -c Release
dotnet build BetterLog.sln -c Release
git diff --check
```

Expected: all tests PASS, release build succeeds, and diff check is clean.

- [ ] **Step 6: Commit**

```powershell
git add BetterLog BetterLog.Tests README.md Dockerfile BetterLog.sln
git commit -m "build: package BetterLog for BepInEx"
```

### Task 8: Install and validate in the requested dev profile

**Files:**
- Deploy: `D:/ror2-modman/RiskOfRain2/profiles/dev/BepInEx/plugins/BetterLog/*`
- Runtime data: `D:/ror2-modman/RiskOfRain2/profiles/dev/BepInEx/config/BetterLog/betterlog.db`
- Inspect: `D:/ror2-modman/RiskOfRain2/profiles/dev/BepInEx/LogOutput.log`

**Interfaces:**
- Consumes: verified Release package from Task 7.
- Produces: an installed BetterLog plugin and runtime evidence of load/schema/hook success.

- [ ] **Step 1: Verify exact deployment targets**

Resolve the profile and plugin paths, confirm they remain under `D:/ror2-modman/RiskOfRain2/profiles/dev/BepInEx`, and list any existing `BetterLog` or `ItemStatsPlus` plugin files. Do not delete unrelated plugins.

- [ ] **Step 2: Install the release package**

Create `BepInEx/plugins/BetterLog` and copy only the staged files. If an obsolete BetterLog/ItemStatsPlus artifact exists in that same scoped plugin directory, replace it; leave unrelated plugin directories untouched.

- [ ] **Step 3: Verify installed hashes**

Compare SHA-256 hashes and lengths between staged files and installed files. Confirm `BetterLog.dll` has BepInEx metadata `com.Glubus.BetterLog` by inspecting the built assembly.

- [ ] **Step 4: Validate runtime output when the game is launched**

Inspect `LogOutput.log` for BetterLog load, SQLite initialization, catalog counts, and hook installation. Treat `TypeLoadException`, `DllNotFoundException`, SQLite initialization errors, or hook exceptions as failures; diagnose and rebuild before completion.

- [ ] **Step 5: Report the manual in-game checklist**

Verify Bison Steak or another linear item shows real 1–8 points, a capped/non-linear item renders correctly, equipment shows hidden mechanics without a fake graph, a missing definition stays vanilla, and the detailed page gains tracked statistics after a run. Report which checks require the user to launch/play the game if no automated launch is available.

