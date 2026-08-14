# ItemStatsPlus

ItemStatsPlus is a client-side Risk of Rain 2 UI mod maintained by Glubus. It
shows detailed item and equipment descriptions on hover, pickup, and ping. Item
tooltips can also show calculated values for the current stack count.

ItemStatsPlus is a fork of [Moffein's `ItemStats`](https://github.com/Moffein/ItemStats)
project. That project was itself based on
[ontrigger's `ItemStatsMod`](https://github.com/ontrigger/ItemStatsMod). The fork
keeps the original detailed UI behavior while introducing a new architecture, a
public modder API, and indexed stack-stat calculation.

## Modder API

ItemStatsPlus is an optional integration, not a required mod dependency. Add its
DLL only as a non-copied compile reference:

```xml
<Reference Include="ItemStatsPlus">
  <HintPath>path/to/ItemStatsPlus.dll</HintPath>
  <Private>false</Private>
</Reference>
```

Use a BepInEx soft dependency to guarantee load order when ItemStatsPlus is
installed. Guard the call and keep all ItemStatsPlus types in a separate
integration class, so the mod still loads when the DLL is absent:

```csharp
using BepInEx;
using BepInEx.Bootstrap;
using ItemStats.Stats;
using RoR2;

[BepInDependency(ItemStatsPlugin.PluginId, BepInDependency.DependencyFlags.SoftDependency)]
public sealed class MyPlugin : BaseUnityPlugin
{
    private void Awake()
    {
        if (!Chainloader.PluginInfos.ContainsKey(ItemStatsPlugin.PluginId))
        {
            return;
        }

        ItemStatsPlusIntegration.Register(MyContent.MyItem);
    }
}

internal static class ItemStatsPlusIntegration
{
    public static void Register(ItemDef item)
    {
        ItemStatsApi.RegisterItem(item, context =>
        {
            float attackSpeed = context.StackCount * 15f;
            return $"Attack speed: {attackSpeed:0.#}%";
        });
    }
}
```

Do not add ItemStatsPlus to the required dependencies in the Thunderstore
manifest. The soft dependency attribute is sufficient for optional integration.
Register providers after the custom `ItemDef` or `EquipmentDef` has received its
catalog index. A provider is evaluated only when its tooltip is displayed.

The context exposes the item, the current stack count, and—when the calling UI
has one—the local `CharacterMaster` and inventory. Equipment providers use
`EquipmentStatContext`:

```csharp
ItemStatsApi.RegisterEquipment(equipment, context => "Cooldown: 20s");
```

Manual providers take priority over automatic detection. Return an empty string
when no extra line should be displayed. Provider exceptions are logged and do
not break the tooltip. `IgnoreItem` and `IgnoreEquipment` opt definitions out of
all ItemStatsPlus overrides.

## Automatic detection

When no provider exists, ItemStatsPlus conservatively recognizes explicit linear
English stack expressions such as `15% (+15% per stack)` and replaces them with
the value at the current stack count. Rich-text tags between both values are
preserved. Non-linear rules, proc coefficients, caps, conditional effects, and
localized wording are deliberately not guessed; register a manual provider for
those cases.

Descriptions are parsed once when the RoR2 item catalog becomes available. The
resulting calculation rules are indexed by `ItemIndex`, so displaying a tooltip
does not run a regular expression. Automatic detection can be disabled in the
generated BepInEx configuration.

## Architecture

- `Configuration` owns configuration loading.
- `Game` resolves world pickups and queues notifications.
- `Integration` owns and cleans up RoR2 hooks.
- `Stats` owns the public API, provider registry, formatting, and detection.

Vanilla definitions follow one strict convention: each catalog item has its own
`Register<Item>` method, and every balance value used by that method is declared
as a named local constant. This keeps game updates reviewable one item at a time
and prevents unexplained numeric literals from spreading through the registry.
The current vanilla registry covers all 176 item definitions in the audited
base-game and DLC catalog, including Drifter's scrap effects.

The project targets `netstandard2.1`. A local SDK is not required. Build the
artifact image from the repository root:

```sh
docker build --tag itemstatsplus-build .
```

The final image contains only `ItemStatsPlus.dll` and its optional symbols. With
BuildKit, export them directly to a local directory:

```sh
docker build --output type=local,dest=./artifacts .
```
