# Stardew Thaumaturge - Handoff

Date: 2026-11-28. Status: **scaffold built; design v3 (two rounds of user feedback); no features built; the user is reviewing the plan.** A hello-world SMAPI mod (`src/StardewThaumaturge/`) that loads, logs its version and adds a `thaumaturge` console command; a game-independent `StardewThaumaturge.Core` library; xUnit tests and CI.

## Read these, in order

1. `docs/HANDOFF.md`: this file.
2. `docs/design-plan.md`: the design. Decisions and open proposals are in section 12.
3. `docs/research/thaumcraft-inventory.md`: every feature of the original and what we do with it.
4. `docs/implementation-plan.md`: code layout, spikes, milestones.
5. `docs/art-asset-list.md`: sprites by milestone.
6. `docs/decisions.md`: confirmed decisions and open questions.

## Open items

- [ ] **v3 proposals:** the user to check design plan section 12.
- [ ] **First in-game load:** on a Steam Deck (or the PC), check SMAPI lists Stardew Thaumaturge.

## Next steps

1. Build M0 (foundations and spikes S2, S3) from the implementation plan, once the user says to start.
2. Art for M1 to M4 can be made alongside.
