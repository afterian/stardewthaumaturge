# Stardew Thaumaturge - Code implementation plan (draft)

Written 2026-11-28 from [design-plan.md](design-plan.md). The design plan says *what*; this says *how and in what order*. Everything here is a proposal until the design is approved.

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
  Unease/       UneaseMeter
  Vital/        LifePool, AltarTier, RitualSpec
  Progression/  TierGate, GateEvaluator
  Guide/        AlmanacBook (chapters, goals)
  Persistence/  SaveModel, SaveMigrator
  Art/          AssetCatalog
src/StardewThaumaturge/
  ModEntry, ModConfig, Ids.cs
  Content/      items, big craftables, recipes, mail, maps (via AssetRequested)
  World/        WellspringRenderer, LensOverlay, drain effects
  Wand/         input handling, charge HUD, foci
  Blocks/       StudyDesk, Cauldron, Workbench, Altar, Distiller, Jar, HeartAltar
  Golems/       spawning, pathing, job execution
  UI/           AlmanacMenu, ResearchView, WorkbenchMenu, GolemMenu, FocusWheel
  Multiplayer/  messages, host router
  Testing/      Scenarios, TestRunner
tests/StardewThaumaturge.Tests/
```

## 3. Technical spikes (prove before building on them)

| # | Question | Plan A | Before |
| --- | --- | --- | --- |
| S1 | A wand that is a real tool, holds charge and survives saving | `Data/Tools` entry with charge in `modData`, behaviour from SMAPI input events; avoid custom C# item classes (the save cannot serialise them without SpaceCore) | M2 |
| S2 | Draw and save wellsprings without adding objects to the map | Mod save data plus world-space drawing in `RenderedWorld` | M1 |
| S3 | Scan anything under the cursor and identify it reliably (objects, crops, monsters, machines) | Qualified item IDs and NPC/monster names; first-scan log per player | M1 |
| S4 | Golems that walk, path and work | Own character class created at day start and removed before saving, state in mod save data; reuse vanilla pathfinding; harvest and machine calls through game methods | M6 (prototype during M3) |
| S5 | Golems working while you are in another location | Simulate jobs off-screen by time, animate only where a player is | M6 |
| S6 | Wand and rings worn or used with vanilla 1.6 trinket and equipment slots | Rings and hats are vanilla data; locket as ring | M4 |
| S7 | The Beyond as a new location with floors | `Data/Locations` plus a small set of room maps, layout picked by seed | M9 |
| S8 | Online co-op for per-player research with host-owned world | Host-authoritative messages, same pattern as Energistics | M2, hardened M9 |

## 4. Saved data

```
SaveModel { SchemaVersion;
  Wellsprings[location] = { tile, type, strength, mix, current, max };
  Players[id] = { ScanLog, Insight, Unlocked, LifePool, Unease, GuideTicks };
  Golems[] = { id, body, core, upgrades, home, area, chests, filters, carried };
  Altars, Jars (contents also in modData), BlightTiles; }
```

## 5. Milestone tasks

| M | Core | Game side | Play tests |
| --- | --- | --- | --- |
| M0 | AssetCatalog, SaveModel, GateEvaluator, test helpers | Ids, TextureRegistry, settings menu, test mode, self-test runner (start from Mod Master's), spikes S2 and S3 | `boot`, `save-reload` |
| M1 | EssenceValues, Wellspring spawn rules, ScanLog | Wizard mail, Lens, wellspring drawing, scanning, Almanac chapter 1 | `first-letter`, `scan`, `see-wellsprings` |
| M2 | Drain and refill, CostCalculator, ResearchTree | Wand, charge HUD, Study Desk, research screen, crystals in rocks | `drain`, `refill`, `research` |
| M3 | Breakdown, cauldron recipes | Cauldron, materials, transmutation, 2 forageables | `cauldron-recipes` (every recipe) |
| M4 | Rod, cap and focus specs | Arcane Workbench, wand upgrades, 4 foci, Spectacles, boots, paving, saplings | `wand-upgrade`, one per focus |
| M5 | PatternMatcher, Instability | Altar, pedestals, Distiller, jars, empowered tools, lamps | `ritual-success`, `ritual-fail`, `distil` |
| M6 | JobPlanner, TaskQueue, filters | Golem bell, bodies, cores, golem menu, Trotting Trunk | one per core, `golem-week`, `golem-save-reload` |
| M7 | Bottling, UneaseMeter, Blight rules | Bottled wellsprings, Anchor Stone, effects, mirrors, Clearbloom | `bottle`, `unease-off` |
| M8 | LifePool, altar tiers, rituals, seed breeding | Heart Altar, charms, rituals, Infused Seeds | one per ritual and charm |
| M9 | Beyond layout | Realm, boss, questline, multiplayer hardening, Nexus page | `playthrough` (day one to the last Almanac page) |

## 6. Delivery and testing

- `dotnet test tests/StardewThaumaturge.Tests` runs without the game; CI runs it on every push.
- Each push to `main` is built by the Mod Master PC watcher (`pc-build` status) and installed on the Steam Decks, so unfinished features stay behind test mode or a config switch.
- Build order inside a milestone: Core with tests, then content data, then game side, then play test, then Almanac text.
