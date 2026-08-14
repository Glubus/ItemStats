# BetterLog Design

## Purpose

BetterLog is a client-side Risk of Rain 2 mod that enriches the native Logbook. Its first release covers items and equipment. Monster support will follow through the same catalog, presentation, tracking, and persistence boundaries.

The old ItemStatsPlus hover, pickup, and ping features are removed. BetterLog only changes Logbook content and records personal statistics used by its detailed pages.

## User Experience

### Logbook tooltip

Every discovered item and equipment entry keeps its vanilla title and description and adds:

- exact or normally hidden mechanical values, such as proc coefficient, radius, duration, cooldown, caps, and effective chances;
- a scaling graph for stack counts one through eight when at least one meaningful value scales;
- a compact textual fallback when a graph cannot be rendered.

Equipment without stack scaling shows its mechanical statistics without an artificial graph.

### Detailed entry page

The detailed Logbook page keeps the vanilla content and adds a BetterLog statistics section. Item pages show:

- total copies collected since BetterLog tracking began;
- kills made while the item was present in the player's inventory;
- successful runs completed while the item was present at victory;
- average copies collected per tracked run, including runs where none were collected;
- the three survivors with the highest total number of copies collected, with their counts.

Equipment pages show activations instead of copies collected and include the applicable held-time and run statistics. Native historical RoR2 values may be displayed separately and must be labelled so they are not confused with BetterLog-tracked values.

All custom historical metrics are explicitly labelled as tracked by BetterLog and start when the mod is installed.

## Architecture

### Plugin identity

The assembly, BepInEx plugin name, configuration section, installation directory, and documentation use `BetterLog`. The plugin identifier is `com.Glubus.BetterLog`. The existing ItemStatsPlus public API is removed because BetterLog is a different product with a Logbook-only contract.

### Mechanics catalog

A mechanics catalog associates an `ItemIndex` or `EquipmentIndex` with structured stat definitions. Each definition contains a localized label token or fallback label, unit, formula, graph eligibility, and optional cap or explanatory note. Formulas accept a stack count so the same source produces tooltip text and graph points.

Vanilla registrations remain split into reviewable catalog files. Existing item formulas are migrated rather than discarded. Equipment definitions are added using the same structured model. Missing definitions fall back to the vanilla description without breaking the Logbook.

### Presentation

The presentation layer has no event tracking or database responsibility. It:

1. resolves the selected entry and its mechanic definition;
2. renders compact mechanical text;
3. evaluates graphable series for stacks one through eight;
4. builds a graph prefab sized for the native tooltip;
5. renders personal statistics for the detailed page.

Graphs are generated from the actual registered formulas. Textures and prefabs are cached by definition and disposed when the plugin unloads. Multiple series use stable colors and labels. Constant-only definitions do not produce an empty or misleading graph.

### Logbook integration

The integration layer hooks pickup entry construction and page construction/viewing. It wraps the native tooltip delegate rather than replacing entry discovery or lock rules. The native tooltip is obtained first, then BetterLog content is appended only for available entries.

Detailed page additions are attached to the page generated for the selected item or equipment. BetterLog does not replace category navigation or the complete Logbook controller. Reflection-dependent members are validated once at startup. Any failed customization is logged and returns the vanilla result.

### Runtime tracking

Tracking is scoped to the active local user profile and authoritative local player. A run session records:

- the selected survivor;
- item acquisition deltas;
- equipment activations;
- kills credited to the local player while each item is held;
- the inventory and equipment state at victory;
- whether the run completed successfully.

Each kill increments the run counter for every tracked item currently held, once per killed enemy. Each victory increments the win counter once for every distinct item held at victory. Survivor rankings use copies acquired, not runs held. The global item average is total acquired copies divided by all completed runs tracked for that profile, including zero-copy runs.

Tracking begins only after catalogs and the local profile are ready. Events without a valid local profile or local player are ignored. Duplicate callbacks are guarded by stable run and event state.

### SQLite persistence

The database lives at `BepInEx/config/BetterLog/betterlog.db`. BetterLog ships a private SQLite provider and the required native Windows x64 library in `BepInEx/plugins/BetterLog`; it does not rely on a game-provided SQLite installation.

The initial schema contains:

- `schema_version(version)`;
- `profiles(profile_key, display_name, created_at, updated_at)`;
- `runs(id, profile_key, survivor_name, started_at, completed_at, won)`;
- `item_totals(profile_key, item_name, copies, kills_while_held, wins_while_held)`;
- `item_survivors(profile_key, item_name, survivor_name, copies)`;
- `equipment_totals(profile_key, equipment_name, activations, wins_while_held)`;
- `equipment_survivors(profile_key, equipment_name, survivor_name, activations)`.

Catalog names, rather than numeric indices, are persisted because indices can change between game versions or mod lists. Composite primary keys prevent duplicate aggregate rows. Foreign keys and indexes support profile, item/equipment, and top-survivor queries.

Runtime counters remain in memory during active play. BetterLog commits them in one transaction at stage completion, victory, and run teardown. A checkpoint updates the existing run instead of double-counting already-flushed deltas. Database work is serialized and kept off hot combat callbacks. On shutdown, a final best-effort flush occurs.

Schema migrations run in transactions. An unsupported newer schema disables personal-stat persistence and logs a clear error. A corrupt or unavailable database never prevents the vanilla Logbook or mechanics display from working.

## Configuration

The initial configuration exposes:

- enable or disable mechanic details;
- enable or disable scaling graphs;
- enable or disable personal tracking;
- graph stack maximum, defaulting to eight and constrained to a safe range;
- enable diagnostic logging.

Personal tracking is enabled by default. Disabling it stops event collection and database writes but leaves existing data intact.

## Testing and Verification

Pure formula evaluation, graph-series generation, aggregation, ranking, checkpoint delta calculation, schema creation, migrations, and SQL queries are tested outside Unity where practical. Integration boundaries use small adapters so tracking behavior can be tested without a running game.

Verification consists of:

1. clean build for `netstandard2.1`;
2. automated unit and database tests using a temporary SQLite database;
3. inspection of the plugin package and dependency paths;
4. installation to the requested `dev` BepInEx profile;
5. game-log verification that BetterLog loads, creates/migrates the database, installs hooks, and reports catalog counts;
6. manual Logbook checks for one linear item, one capped/non-linear item, one non-scaling equipment, and an entry without a BetterLog definition.

## Delivery Scope

The first delivery establishes the full BetterLog architecture, SQLite tracking, generic item/equipment UI, and a meaningful audited catalog migrated from the current item definitions. It does not add monsters, replace the complete Logbook UI, infer pre-installation custom history, or synchronize statistics between machines.
