# Stardew Thaumaturge - Handoff

Date: 2026-11-28. Status: **M0 and M1 (Sight) built and passing the in-game play-test; M2 (the wand) is next.** The user approved building on 2026-11-28.

## Read these, in order

1. `docs/HANDOFF.md`: this file.
2. `docs/design-plan.md`: the design. Decisions and open proposals are in section 13.
3. `docs/research/thaumcraft-inventory.md`: every feature of the original and what we do with it.
4. `docs/implementation-plan.md`: code layout, spikes, milestones.
5. `docs/art-asset-list.md`: sprites by milestone.
6. `docs/decisions.md`: confirmed decisions and open questions.

## Build and test

- `dotnet test tests/StardewThaumaturge.Tests` runs without the game.
- `deploy\selftest.bat` builds, starts the game with only this mod, loads the latest save (never saved), plays every scenario and writes screenshots to `%LOCALAPPDATA%\StardewThaumaturge\selftestesults`. Close the game first; check no other mod's test is running.
- By hand: `docs/testing/m1-sight.md`.

## Code map

- `src/StardewThaumaturge.Core`: wellspring spawning, scan log and mini game, Almanac contents, art catalogue.
- `src/StardewThaumaturge`: `Content/` (items, letter, textures), `Wellsprings/` (saved in the farm's modData), `Scanning/`, `UI/AlmanacMenu`, `Testing/SelfTest`. Player progress lives in the player's modData.

## Open items

- [ ] **The user to try M1** and say how wellsprings and the scanning game feel.
- [ ] **Not done in M1:** Lost Pages, Mine wellsprings, Woods and Railroad spawns (gated areas), farmhand play (untested).
- [ ] **Art not committed:** `artwork/review`, `artwork/source`, `tools/` and the art team's docs are still local. Only `artwork/exports` is committed.
- [ ] **Art still to come for later milestones:** the held candidates (see `docs/art-answers-01.md`).

## Next steps

1. M2: Twig Wand, draining, respawn elsewhere, essence meter, buying the wand chapter, crystal rocks.
