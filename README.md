# PriceAdjuster

Cities Skylines II mod that adjusts road, track, utility, and prefab construction costs and upkeep via configurable
multipliers.

<img src="./Screenshots/Building.jpg" alt="In-game screenshot of building" width="600">
<img src="./Screenshots/UI.jpg" alt="In-game screenshot of UI" width="600">

## AI Disclaimer

As there is a general lack of documentation for CS2 modding, the OpenCode Big Pickle LLM model was used for general
research and decompilation of the game’s DLL files, as well as for updating the documentation and performing minor
refactoring.

Note, though, that this is not your average AI-slop mod. I’m an experienced developer, and I use the tools I’m given
cautiously and with responsibility. No vibe-coding here!

## Building the mod

Targets .NET Framework 4.8. Requires the CS2 modding toolchain environment variables to be set.
See [CS2 Modding Wiki](https://cs2.paradoxwikis.com/Modding_Toolchain) for more info.

Mod is currently developed only on Linux; for building use protontricks & wine:

```sh
protontricks-launch --appid 949230 \
  "/home/<USER>/.steam/steam/steamapps/compatdata/949230/pfx/drive_c/Program Files/dotnet/dotnet.exe" \
  build
```

The same applies when publishing the mod to PDX mods.

## Architecture

### Network pricing system & its dual design

CS2 uses for networks separate ECS components for simulation/building data and UI display data. The mod mirrors this
logic across both:

- **Net logic systems** modify `PlaceableNetComposition` -- the component backing actual in-game network costs
  (`m_ConstructionCost`, `m_UpkeepCost`). This side comes in two flavors depending on how a network type is identified:
    - **Composition systems** (`AbstractNetCompositionPricingSystem<T>`) are used for types whose composition carries an
      identifying component: `RoadComposition` distinguishes highways, `TrackComposition` distinguishes
      train/tram/subway.
      They directly query entities with `PlaceableNetComposition` plus the identifying component.
    - **Lookup systems** (`AbstractNetLookupPricingSystem<T>`) are used for types with no distinguishing composition
      component, such as electricity cables and water/sewage pipes. They query prefab entities carrying the detail
      component (`ElectricityConnectionData`, `WaterPipeConnectionData`) and walk their `NetGeometryComposition` buffers
      to find and update every referencing composition.
- **Net UI systems** (`AbstractNetDataPricingSystem<T>`) modify `PlaceableNetData` -- the component shown in build
  menus and info panels (`m_DefaultConstructionCost`, `m_DefaultUpkeepCost`).

All system pairs use identical classification logic and multiplier application.

### Prefab pricing system

Roundabouts and cul-de-sacs are not networks but placeable prefabs. The mod handles these through a separate prefab
pricing system:

- **Prefab systems** modify `PlaceableObjectData` (`m_ConstructionCost`) on entities that have `NetObjectData`.
  Classification is based on `CompositionFlags.General.Roundabout`, which covers both roundabouts and cul-de-sacs.

This system uses the same non-destructive snapshot and deferred recalculation approach as the net systems.

### Interchange subnet pricing

Pre-made interchanges are placeable prefabs built out of subnet segments (a `SubNet` buffer), and their build-menu
price is derived from those segments. `UISubnetPricingSystem` handles them: it computes a length-weighted average of the
segment price coefficients (current vs original `PlaceableNetData.m_DefaultConstructionCost` of each subnet prefab) and
applies it to the interchange's original `PlaceableObjectData.m_ConstructionCost`.

The system runs in `Modification2`, after the net logic systems, so the coefficients reflect the already-adjusted subnet
prices. Interchanges get their own `OriginalPlaceableNetProps` snapshot and take part in the deferred recalculation.

### Non-destructive modification

When the mod first encounters a network or prefab entity, it snapshots the original `m_ConstructionCost` and
`m_UpkeepCost` into
an `OriginalPlaceableNetProps` component attached to that entity. All subsequent price calculations are always
`original * multiplier`, never accumulated. Removing the mod causes the ECS systems to stop running, leaving entities
with their original values intact since the mod never persists changes to disk.

### Deferred recalculation

When a user changes a multiplier at runtime, `Mod.SchedulePriceRecalculation()` arms a debounced timer (one second)
that `RecalculationSchedulerSystem` checks on its next tick. Once armed, the scheduler queries all entities with
`OriginalPlaceableNetProps` and stamps a `ScheduledPriceRecalculation` tag on each. The pricing systems pick these tags
up on their next update tick and recompute from the saved originals. The same path is triggered by the "Force
recalculate all prices" button in the Advanced settings tab.

### Presets

Price multipliers are organized into multiple presets defined in `PriceSettings.Prices.cs`:

- **Road Painter** -- decreased game prices (all multipliers at 0.5x)
- **Vanilla** -- base game prices (all multipliers at 1.0x)
- **Balanced** -- moderately increased costs, recommended setting
- **Realistic** -- significantly increased costs
- **Hardcore** -- extremely increased costs
- **Custom** -- user-defined via individual sliders

Preset values are hardcoded in the `PresetsEnum` property getters. When the active preset is not `Custom`, the sliders
are hidden and the preset's values are applied directly. Switching to `Custom` enables the individual multiplier
sliders.

Upkeep multipliers have no presets and are always individually adjustable.

On first load (until dismissed), `WelcomePopupSystem` shows a dialog offering to apply the "Balanced" or "Realistic"
preset or keep the base game settings. The choice is remembered via the `HasSeenWelcome` setting.

## Localization

Currently English only (`LocaleEN`). The mod uses Colossal's `IDictionarySource` interface.

As currently this way of localization is not documented on the CS2 Wiki, here are some examples of used helper methods:

| Helper                               | Purpose                    | Example key pattern                       |
|--------------------------------------|----------------------------|-------------------------------------------|
| `GetSettingsLocaleID()`              | Mod name in settings panel | `settings.NODE`                           |
| `GetOptionTabLocaleID(tab)`          | Tab labels                 | `settings.NODE[TAB]`                      |
| `GetOptionGroupLocaleID(group)`      | Group labels               | `settings.NODE[TAB+GROUP]`                |
| `GetOptionLabelLocaleID(property)`   | Setting labels             | `settings.NODE[TAB+GROUP.OPTION]`         |
| `GetOptionDescLocaleID(property)`    | Setting descriptions       | `settings.NODE[TAB+GROUP.OPTION].desc`    |
| `GetOptionWarningLocaleID(property)` | Confirmation dialog text   | `settings.NODE[TAB+GROUP.OPTION].warning` |
| `GetEnumValueLocaleID(enum)`         | Enum dropdown values       | `settings.NODE[TAB+GROUP.OPTION].VALUE`   |

If you want to contribute a new localization, or just fix an existing one, feel free to do so!

To add a new language, create a class implementing `IDictionarySource` with translations for all keys and register it in
`Mod.OnLoad()` via `localizationManager.AddSource("<culture-code>", new LocaleXX(settings))`.

## Used/Modified ECS Components

### Game components (read/modified)

| Component                   | Namespace      | Fields                                                            | Usage                                                                                                                                                |
|-----------------------------|----------------|-------------------------------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------|
| `PlaceableNetComposition`   | `Game.Prefabs` | `m_ConstructionCost` (uint), `m_UpkeepCost` (float)               | **Modified.** Simulation-side network cost data.                                                                                                     |
| `PlaceableNetData`          | `Game.Prefabs` | `m_DefaultConstructionCost` (uint), `m_DefaultUpkeepCost` (float) | **Modified.** UI-side network cost data; original cost also read for subnet coefficients.                                                            |
| `PlaceableObjectData`       | `Game.Prefabs` | `m_ConstructionCost` (uint)                                       | **Modified.** Prefab construction cost data. Used by the prefab pricing system (roundabouts/cul-de-sacs) and `UISubnetPricingSystem` (interchanges). |
| `NetObjectData`             | `Game.Prefabs` | `m_CompositionFlags`                                              | **Read.** `CompositionFlags.General.Roundabout` distinguishes roundabouts/cul-de-sacs from other prefabs.                                            |
| `RoadComposition`           | `Game.Prefabs` | `m_Flags`                                                         | **Read.** `RoadFlags.UseHighwayRules` distinguishes highways from regular roads.                                                                     |
| `TrackComposition`          | `Game.Prefabs` | `m_TrackType`                                                     | **Read.** `TrackTypes` enum distinguishes train/tram/subway.                                                                                         |
| `RoadData`                  | `Game.Prefabs` | `m_Flags`                                                         | **Read.** UI-side equivalent of `RoadComposition` for the same highway check.                                                                        |
| `TrackData`                 | `Game.Net`     | `m_TrackType`                                                     | **Read.** UI-side equivalent of `TrackComposition` for track type checks.                                                                            |
| `ElectricityConnectionData` | `Game.Prefabs` | `m_Voltage`                                                       | **Read.** `ElectricityConnection.Voltage` distinguishes low/high voltage cables.                                                                     |
| `WaterPipeConnectionData`   | `Game.Prefabs` | `m_FreshCapacity`, `m_SewageCapacity`                             | **Read.** Capacity fields distinguish water, sewage, and combined pipes; combined pipes use the average of both multipliers.                         |
| `NetGeometryComposition`    | `Game.Prefabs` | `m_Composition`                                                   | **Read (buffer).** Compositions referencing a prefab; walked by the lookup systems to reach `PlaceableNetComposition` entities.                      |
| `SubNet`                    | `Game.Prefabs` | `m_Prefab`, `m_Curve`                                             | **Read (buffer).** Subnet segments of pre-made interchanges; used by `UISubnetPricingSystem` for length-weighted pricing.                            |

### Custom components (added by mod)

| Component                     | Purpose                                                                                                                                  |
|-------------------------------|------------------------------------------------------------------------------------------------------------------------------------------|
| `OriginalPlaceableNetProps`   | Stores `OriginalPrice` (uint) and `OriginalUpkeep` (float) -- the vanilla values before modification. Attached to every modified entity. |
| `ScheduledPriceRecalculation` | Empty tag component. When present, signals the pricing systems to recompute from originals on the next tick. Removed after processing.   |
