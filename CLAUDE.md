# Stardew Thaumaturge - instructions for Claude

Start every session by reading `docs/HANDOFF.md`. It holds the status, decisions, open items and next steps.

- **What:** a Stardew Valley SMAPI mod (C#, .NET 6, Stardew 1.6+). A Thaumcraft-4-inspired magic mod: wand, wellsprings (they never refill; drained ones respawn elsewhere), a scanning mini game, Almanac research, alchemy and Junimo golems (M0-M7 built in 0.7.0; M8 The Beyond waits for art). Keep it Stardew-simple. No blood magic: that is a possible separate tie-in mod.
- **Source of truth:** `docs/design-plan.md` (design, once agreed) and `docs/decisions.md` (confirmed decisions log). Update `docs/decisions.md` and `docs/HANDOFF.md` status as work lands.
- **Respect:** credit Thaumcraft (Azanor) as inspiration. Never copy their code, art, sounds, text or item names.
- **Play tests:** every feature ships with an in-game play-test scenario and an Almanac (guidebook) entry.
- **User:** first-time modder. Claude writes and tests the code; give the user short, exact steps for anything they must do on the PC or Steam Decks.
- **Testing:** game-independent logic lives in `src/StardewThaumaturge.Core` (no game references; a test enforces it): `dotnet test tests/StardewThaumaturge.Tests`. In game: `deploy\selftest.bat` (never saves). Run it before pushing a feature.
- **Deploy:** the mod pack loader lives in afterian/stardewmodmaster (`deploy/mods.json`, entry `StardewThaumaturge`). Every commit pushed to `main` is built by the PC watcher and installed on the Steam Decks, so keep `main` loadable. Check the `pc-build` tick or cross: `gh api repos/afterian/stardewthaumaturge/commits/<sha>/status`.
- **This repo is public:** never commit secrets, game files or game assets.
- **Art:** no placeholder art (user, 2026-11-28). `docs/art-asset-list.md` is the art director's brief; build a feature only once its real PNGs are in `artwork/exports/` (the build copies them to `assets/sprites/`).
