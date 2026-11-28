# Stardew Thaumaturge - Handoff

Date: 2026-11-28. Status: **0.7.0, milestones M0 to M7 built and passing the in-game play-test (129 checks). Next: the user's full feature play-test (`docs/testing/full-playtest.md`). M8 (The Beyond) waits for art.**

## Read these, in order

1. `docs/HANDOFF.md`: this file.
2. `docs/design-plan.md`: the design. Decisions and open proposals are in section 13.
3. `docs/research/thaumcraft-inventory.md`: every feature of the original and what we do with it.
4. `docs/implementation-plan.md`: code layout, spikes, milestones.
5. `docs/art-asset-list.md`: sprites by milestone.
6. `docs/decisions.md`: confirmed decisions and open questions.

## Build and test

- `dotnet test tests/StardewThaumaturge.Tests` runs without the game.
- `deploy\selftest.bat` builds, starts the game with only this mod, loads the latest save (never saved), plays every scenario (`THAUM_SELFTEST_ONLY=a,b` for some) and writes screenshots to `%LOCALAPPDATA%\StardewThaumaturge\selftestesults`. Close the game first and check no other mod's test is running.
- By hand: `docs/testing/full-playtest.md`.

## Code map

- `src/StardewThaumaturge.Core`: `Catalog` (items, recipes, rituals), `Almanac`, `Rules` (distil, jars, rituals, Murk, golems, foci), `Wand`, `Wellsprings`, `Scanning`, `Art`.
- `src/StardewThaumaturge`: `Content/` (data, composed textures), `Wellsprings/`, `Scanning/`, `Magic/` (wand, foci, gear, Murk, trunk and Hoarder), `Stations/` (placed stations, altar ritual, drawing patch), `Golems/`, `World/`, `UI/`, `Testing/SelfTest`.
- Saved data: player progress in the player's modData; wellsprings and golems in the farm's modData; station contents in each object's modData; paving and Murk patches in location modData. No custom game classes are saved.

## Open items

- [ ] **The user's full play-test**, then balance and fixes.
- [ ] **Multiplayer** (two Decks) untested.
- [ ] **The Beyond** art (rows 74, 75 of the art list), then M8.
- [ ] Ideas cut or simplified are listed under "Known limits" in the play-test doc.
