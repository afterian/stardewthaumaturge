# Stardew Thaumaturge - Code implementation plan (draft)

Written 2026-11-28 from [design-plan.md](design-plan.md). The design plan says *what*; this says *how and in what order*. Matches design plan v4.

## 1. Approach

- **Data first.** Research entries, recipes, essence values, golem bodies and cores are data tables in Core, not code. Most of the depth is then adding rows plus a test.
- **Core first.** Rules that don't need the game live in `StardewThaumaturge.Core` with xUnit tests.
- **No placeholder art.** Nothing is drawn with stand-ins. A milestone is built once its art batch from [art-asset-list.md](art-asset-list.md) is in `artwork/exports/`; a test checks each file's size and frame count.
- **Every feature is play tested** by a scenario in an in-game self-test, enforced by a `PlayTestCoverage` test.

## 2. Layout

```
src/StardewThaumaturge.Core/        no game references
  Essence/      Essence (six), EssenceBag, DistillTable (item -> crystals)
  Wellsprings/  Wellspring, SpawnDirector (areas, even spread), DrainRules, HungryRules
  Wand/         WandTier, FocusSpec, FocusUpgrade, CostCalculator
  Research/     AlmanacEntry, ResearchTree, Insight, ScanLog
  Scanning/     ScanMinigame (motes, timing, scoring), ScanTargets
  Alchemy/      CauldronRecipe, AltarRecipe, Stability, RitualRunner (stages and mishaps)
  Golems/       RigSpec, JobPlanner, TaskQueue, FilterRules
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
  Blocks/       Cauldron, Distiller, Jar, Workbench, Altar, Pedestal, WellspringJar, ChargingPedestal
  Golems/       spawning, pathing, job execution
  UI/           AlmanacMenu (guide, research, collection), ScanMinigameView, WorkbenchMenu, GolemMenu, FocusWheel
  Multiplayer/  messages, host router
  Testing/      Scenarios, TestRunner
tests/StardewThaumaturge.Tests/
```

## 3. Technical spikes (prove before building on them)

| # | Question | Plan A | Before |
| --- | --- | --- | --- |
| S1 | A wand that is a real tool, holds charge and survives saving | `Data/Tools` entry with charge in `modData`, behaviour from SMAPI input events; avoid custom C# item classes (the save cannot serialise them without SpaceCore) | M2 |
| S2 | Draw, save and respawn wellsprings without adding map objects; find valid tiles in every area | Mod save data plus world-space drawing; per-area spawn points checked against the map; seeded random so every player agrees | M1 |
| S3 | A build-style scan cursor (mouse and controller) that identifies whatever it is over | Own input mode like the carpenter placement cursor; qualified item IDs and NPC/monster names; first-scan log per player | M1 |
| S4 | Golems that walk, path and work | Own character class created at day start and removed before saving, state in mod save data; reuse vanilla pathfinding; harvest and machine calls through game methods | M4 (prototype during M2) |
| S5 | Golems working while you are in another location | Simulate jobs off-screen by time, animate only where a player is | M4 |
| S6 | Wand and rings worn or used with vanilla 1.6 trinket and equipment slots | Rings and hats are vanilla data; locket as ring | M5 |
| S7 | The Beyond as a new location with floors | `Data/Locations` plus a small set of room maps, layout picked by seed | M8 |
| S8 | Online co-op for per-player research with host-owned world | Host-authoritative messages, same pattern as Energistics | M2, hardened M8 |
| S9 | New trees and plants through the vanilla tree and crop systems | `Data/WildTrees`, `Data/Crops`, forage spawn entries | M3 |
| S10 | A Hungry wellspring pulling in debris and forage safely | Only touch dropped items, forage, weeds and loose stones; never placed objects | M2 |
| S11 | A live ritual: items drawn on pedestals, essence streams, mishaps, works in multiplayer and survives being interrupted | Host runs the ritual as a timed state machine; clients only draw it; leaving or saving cancels it with nothing lost | M6 (prototype during M3) |

## 4. Saved data

```
SaveModel { SchemaVersion;
  Wellsprings[] = { location, tile, type, size, essences left, born day };  SpawnHistory per area;
  Players[id] = { ScanLog, Insight, Unlocked, WandEssence, Murk, GuideTicks };
  Golems[] = { id, body, core, upgrades, home, area, chests, filters, carried };
  Altars, Jars (contents also in modData), MurkTiles; }
```

## 5. Milestone tasks

| M | Core | Game side | Play tests |
| --- | --- | --- | --- |
| M0 | AssetCatalog, SaveModel, GateEvaluator, test helpers | Ids, TextureRegistry (loads the real exports), settings menu, test mode, self-test runner (start from Mod Master's), spikes S2 and S3 | `boot`, `save-reload` |
| M1 | SpawnDirector, ScanLog, ScanMinigame | Wizard mail, Lens, wellspring drawing, scan cursor and game, Almanac chapter 1 and collection | `first-letter`, `scan-minigame`, `see-wellsprings` |
| M2 | DrainRules, HungryRules, CostCalculator, ResearchTree | Twig Wand, charge HUD, draining, respawn, buying entries, crystal rocks | `drain-respawn`, `spread-season`, `hungry-eats`, `overflow`, `research` |
| M3 | DistillTable, cauldron recipes, wild tree spawn rules | Cauldron, Distiller, Essence Jars, materials, Elderwood (planted and wild), Cinder Flower, Hungry Chest | `cauldron-recipes`, `distil-to-jar`, `grow-trees`, `wild-trees` |
| M4 | RigSpec, JobPlanner, TaskQueue | Golem Bell, rigs (Straw, Elderwood, Stone), seven job hats, golem menu | one per job, `golem-week`, `golem-save-reload` |
| M5 | Wand tiers, focus specs | Arcane Workbench, wand upgrade at the Wizard, foci, focus wheel, Spectacles, boots, locket, pedestal, paving | `wand-upgrade`, one per focus |
| M6 | AltarRecipe, Stability, RitualRunner, upgrades | Altar and pedestals, live ritual, Wellspring Jar, empowered tools, Moonwood, lamps, Iron rig, golem upgrades, Guard, Fisher, Trunk | `ritual-steady`, `ritual-mishaps`, `ritual-indoors`, `capture-and-use`, one per tool power and upgrade |
| M7 | MurkLevel, SpreadRules | Moonwood Wand, mirrors, Self-Stirring Cauldron, Murk and spa, Essence Beans, the Hoarder | `murk-spread-and-clean`, `murk-off` |
| M8 | Beyond layout | Realm, boss, questline, Staff, multiplayer hardening, Nexus page | `playthrough` (day one to the last Almanac page) |

The first pass is M0 to M4.

## 6. Delivery and testing

- `dotnet test tests/StardewThaumaturge.Tests` runs without the game; CI runs it on every push.
- Each push to `main` is built by the Mod Master PC watcher (`pc-build` status) and installed on the Steam Decks, so unfinished features stay behind test mode or a config switch.
- Build order inside a milestone: Core with tests, then content data, then game side, then play test, then Almanac text.
