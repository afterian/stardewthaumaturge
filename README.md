# Stardew Thaumaturge

A Stardew Valley SMAPI mod by afterian: find hidden wellsprings, fill your wand, study, and build golems to help on the farm. Work in progress: the design is a draft and features are not built yet.

- [Handoff](docs/HANDOFF.md): status, decisions, next steps. **Start here.**
- [Design plan](docs/design-plan.md): the draft design.
- [Feature inventory](docs/research/thaumcraft-inventory.md), [implementation plan](docs/implementation-plan.md), [art list](docs/art-asset-list.md).
- [Decisions](docs/decisions.md): confirmed choices and open questions.

## Layout

- `src/StardewThaumaturge/`: the SMAPI mod (`manifest.json`, `ModEntry.cs`, `ModConfig.cs`, `i18n/`).
- `src/StardewThaumaturge.Core/`: game-independent logic, tested without the game.
- `tests/StardewThaumaturge.Tests/`: xUnit tests (`dotnet test tests/StardewThaumaturge.Tests`).
- `artwork/exports/`: final PNGs; each one is copied into the built mod.

## Build on the PC

Needs Stardew Valley 1.6+, SMAPI 4.5.2+ and the .NET 8 SDK (same as the other mods).

```
dotnet build src/StardewThaumaturge/StardewThaumaturge.csproj
```

ModBuildConfig copies the built mod into the game's `Mods` folder. Start the game through SMAPI and type `thaumaturge` in the SMAPI console to check it loaded.

## Steam Decks

The [Stardew Mod Master](https://github.com/afterian/stardewmodmaster) pack loader builds each new `main` commit on the PC and the Steam Decks install it the next time the game starts.

Inspired by Thaumcraft by Azanor and Blood Magic by WayofTime. Not affiliated with or endorsed by them.
