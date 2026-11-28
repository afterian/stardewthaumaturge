# Stardew Thaumaturge - Code implementation plan (draft)

Written 2026-11-28 from [design-plan.md](design-plan.md). The design plan says *what*; this says *how and in what order*. Updated with the user's answers the same day.

## 1. Approach

- **Data first.** Research entries, recipes, essence values, golem bodies and cores are data tables in Core, not code. Most of the depth is then adding rows plus a test.
- **Core first.** Rules that don't need the game live in `StardewThaumaturge.Core` with xUnit tests.
- **Placeholders.** Every sprite loads through one `TextureRegistry` that draws a placeholder of the right size until the export exists.
- **Every feature is play tested** by a scenario in an in-game self-test, enforced by a `PlayTestCoverage` test.

## 2. Layout

```
src/StardewThaumaturge.Core/        no game references
  Essence/      Primal, Compound, EssenceBag, EssenceValues (item -> essences)
  Wellsprings/  Wellspring, SpawnRules, RefillRules, DrainRules
  Wand/         RodSpec, CapSpec, FocusSpec, CostCalculator
  Research/     ResearchEntry, ResearchTree, Insight, ScanLog
  Alchemy/      CauldronRecipe, Breakdown
  Rituals/      PatternMatcher (altar and rune layouts), Instability
  Golems/       GolemSpec, JobPlanner, TaskQueue, FilterRules
  Scanning/     ScanMinigame (motes, timing, scoring), ScanTargets
  Murk/         MurkLevel, SpreadRules
  Progression/  TierGate, GateEvaluator
  Guide/        AlmanacBook (chapters, goals)
  Persistence/  SaveModel, SaveMigrator
  Art/          AssetCatalog
src/StardewThaumaturge/
  ModEntry, ModConfig, Ids.cs
  Content/      items, big craftables, recipes, mail, maps (via AssetRequested)
  World/        WellspringRenderer, LensOverlay, ScanCursor, drain effects
  Wand/         input handling, charge HUD, foci
  Blocks/       StudyDesk, Cauldron, Workbench, Altar, Distiller, Jar
  Golems/       spawning, pathing, job execution
  UI/           AlmanacMenu, ResearchView, ScanMinigameView, WorkbenchMenu, GolemMenu, FocusWheel
  Multiplayer/  messages, host router
  Testing/      Scenarios, TestRunner
tests/StardewThaumaturge.Tests/
```

## 3. Technical spikes (prove before building on them)

| # | Question | Plan A | Before |
| --- | --- | --- | --- |
| S1 | A wand that is a real tool, holds charge and survives saving | `Data/Tools` entry with charge in `modData`, behaviour from SMAPI input events; avoid custom C# item classes (the save cannot serialise them without SpaceCore) | M2 |
| S2 | Draw and save wellsprings without adding objects to the map | Mod save data plus world-space drawing in `RenderedWorld` | M1 |
| S3 | A build-style scan cursor (mouse and controller) that identifies whatever it is over | Own input mode like the carpenter placement cursor; qualified item IDs and NPC/monster names; first-scan log per player | M1 |
| S4 | Golems that walk, path and work | Own character class created at day start and removed before saving, state in mod save data; reuse vanilla pathfinding; harvest and machine calls through game methods | M4 (prototype during M2) |
| S5 | Golems working while you are in another location | Simulate jobs off-screen by time, animate only where a player is | M4 |
| S6 | Wand and rings worn or used with vanilla 1.6 trinket and equipment slots | Rings and hats are vanilla data; locket as ring | M5 |
| S7 | The Beyond as a new location with floors | `Data/Locations` plus a small set of room maps, layout picked by seed | M8 |
| S8 | Online co-op for per-player research with host-owned world | Host-authoritative messages, same pattern as Energistics | M2, hardened M8 |
| S9 | New trees and forage plants through the vanilla tree and crop systems | `Data/WildTrees`, `Data/Crops`, forage spawn entries | M3 |

## 4. Saved data

```
SaveModel { SchemaVersion;
  Wellsprings[location] = { tile, type, strength, mix, current, max };
  Players[id] = { ScanLog, Insight, Unlocked, Murk, GuideTicks };
  Golems[] = { id, body, core, upgrades, home, area, chests, filters, carried };
  Altars, Jars (contents also in modData), MurkTiles; }
```

## 5. Milestone tasks

| M | Core | Game side | Play tests |
| --- | --- | --- | --- |
| M0 | AssetCatalog, SaveModel, GateEvaluator, test helpers | Ids, TextureRegistry, settings menu, test mode, self-test runner (start from Mod Master's), spikes S2 and S3 | `boot`, `save-reload` |
| M1 | EssenceValues, Wellspring spawn rules, ScanLog, ScanMinigame | Wizard mail, Lens, scan cursor and mini game, wellspring drawing, Almanac chapter 1 | `first-letter`, `scan-minigame`, `see-wellsprings` |
| M2 | Drain and refill, CostCalculator, ResearchTree | Wand, charge HUD, Study Desk, research screen, crystals in rocks | `drain`, `refill`, `research` |
| M3 | Breakdown, cauldron recipes | Cauldron, materials, Elderwood, Moonwood, two forageables | `cauldron-recipes` (every recipe), `grow-trees` |
| M4 | GolemSpec, JobPlanner, TaskQueue, filters | Golem Bell, Junimo rigs (4 bodies), jobs Gather, Harvest, Water, Porter, Lumber, Rancher, Tender; golem menu | one per job, `golem-week`, `golem-save-reload` |
| M5 | Rod, cap and focus specs | Arcane Workbench, wand upgrades, 4 foci, Spectacles, boots, paving | `wand-upgrade`, one per focus |
| M6 | PatternMatcher, Instability, upgrades | Altar, pedestals, Distiller, jars, empowered tools, lamps, Iron rig, golem upgrades, Guard and Fisher | `ritual-success`, `ritual-fail`, `distil`, one per upgrade |
| M7 | Bottling, MurkLevel, SpreadRules, seed breeding | Bottled wellsprings, Anchor Stone, Murk in the house, spa cleanse, mirrors, Clearbloom, Infused Seeds | `bottle`, `murk-spread-and-clean`, `murk-off` |
| M8 | Beyond layout | Realm, boss, questline, multiplayer hardening, Nexus page | `playthrough` (day one to the last Almanac page) |

The first pass is M0 to M4.

## 6. Delivery and testing

- `dotnet test tests/StardewThaumaturge.Tests` runs without the game; CI runs it on every push.
- Each push to `main` is built by the Mod Master PC watcher (`pc-build` status) and installed on the Steam Decks, so unfinished features stay behind test mode or a config switch.
- Build order inside a milestone: Core with tests, then content data, then game side, then play test, then Almanac text.
