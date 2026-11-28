# Stardew Thaumaturge - Handoff

Date: 2026-11-28. Status: **scaffold built; design v4 (three rounds of user feedback); no features built; the user is reviewing the plan.** A hello-world SMAPI mod (`src/StardewThaumaturge/`) that loads, logs its version and adds a `thaumaturge` console command; a game-independent `StardewThaumaturge.Core` library; xUnit tests and CI.

## Read these, in order

1. `docs/HANDOFF.md`: this file.
2. `docs/design-plan.md`: the design. Decisions and open proposals are in section 13.
3. `docs/research/thaumcraft-inventory.md`: every feature of the original and what we do with it.
4. `docs/implementation-plan.md`: code layout, spikes, milestones.
5. `docs/art-asset-list.md`: sprites by milestone.
6. `docs/decisions.md`: confirmed decisions and open questions.

## Open items

- [ ] **Art:** an art team is working from `docs/art-asset-list.md` (style: `docs/art-direction-v02.md`, their notes in `docs/art-production-handoff.md`). Their files in `artwork/`, `tools/` and their docs are not committed: leave them to the art pass unless the user asks. Engineer answers: `docs/art-answers-01.md`.
- [ ] **Proposals:** the user to check design plan section 13.
- [ ] **First in-game load:** on a Steam Deck (or the PC), check SMAPI lists Stardew Thaumaturge.

## Next steps

1. Wait for the art style and the first art batches. No placeholder art.
2. Once art arrives and the user says go, build M0 then each milestone as its batch lands.
