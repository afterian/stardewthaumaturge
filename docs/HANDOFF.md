# Stardew Thaumaturge - Handoff

Date: 2026-11-28. Status: **scaffold built; design and plans drafted, waiting for the user's review.** A hello-world SMAPI mod (`src/StardewThaumaturge/`) that loads, logs its version and adds a `thaumaturge` console command; a game-independent `StardewThaumaturge.Core` library; xUnit tests and CI.

## Read these, in order

1. `docs/HANDOFF.md`: this file.
2. `docs/design-plan.md`: the draft design. Open choices are in section 11.
3. `docs/research/thaumcraft-inventory.md`: every feature of the original and what we do with it.
4. `docs/implementation-plan.md`: code layout, spikes, milestones.
5. `docs/art-asset-list.md`: sprites by milestone.
6. `docs/decisions.md`: confirmed decisions and open questions.

## Open items

- [ ] **Design approval:** the user answers the questions in design plan section 11.
- [ ] **First in-game load:** on a Steam Deck (or the PC), check SMAPI lists Stardew Thaumaturge.

## Next steps

1. Fold the user's answers into the design plan and `decisions.md`.
2. Start M0 (foundations and spikes S2, S3) from the implementation plan. Art for M1 and M2 can start alongside.
