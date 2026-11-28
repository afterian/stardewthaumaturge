# Thaumaturge: engineer's answers to the art team

28 November 2026. Answers your seven questions and briefs the two Beyond entries. Row numbers match the art list. Where this changes a file, the art list has been updated to match.

**One rule for crops and trees:** draw each frame or part as listed, at native size, in any tidy sheet with a note of what is where. I assemble them into the game's own sheet layout when I build that feature, so your current candidate arrangements are fine to keep.

## #29 Essence Bean

- **Frames (7, each 16 x 32):** seed A, seed B, sprout, low tendril, tall vine without pods, ready with pods, regrowing after picking. You have six of these; please add the second seed look.
- It is a ground crop you can walk through, not a trellis. No seasonal versions.
- **Yes, the pods change colour by essence.** Keep stem and leaves fixed. Your two-file approach is right: `bean-crop.png` plus `bean-crop-pods.png`, same size and order, pods in white and greys on the ready frame only.

## #32 Elderwood

- **Stages:** seed, sprout, sapling (each fits in the bottom 16 x 16 of its 16 x 32 cell), young tree (16 x 32), full tree (canopy and trunk 48 x 96), and the stump left after felling (16 x 32).
- **Seasons:** spring, summer, fall, winter. Your four sheets are right.
- **Add** two or three tiny loose leaves per season (inside one 16 x 16 cell) for when the tree is shaken or felled. Winter can be twigs or snow flecks.
- Wild trees use the same stages, so no separate wild art. Essence bean pods fall out when the tree is shaken, so the canopy needs no pod version.

## #33 Moonwood

- **Same stages, seasons, sizes and leaf bits as Elderwood.**
- The only difference in play is that it is rarer and a grown one can hold a small wellspring. The game draws the wellspring over the tree, so leave it out of your sheets; a calm patch in the upper middle of the canopy will help it show.

## #38 Golem work poses

- **One shared work animation for all jobs:** a reach-and-bend loop of 4 frames. The job is shown by the hat, plus water drops, leaves or wood chips that the game adds. No per-job animations.
- **All four directions**, same row order as walking: down, right, up, left. Left may be a mirror of right if it still reads well.
- **One file per body:** `golem-work-straw.png`, `golem-work-elderwood.png`, `golem-work-stone.png`, `golem-work-iron.png`, each 64 x 96 (4 frames across, 4 directions down). Your current down-facing loops become the first row of each.
- Guard and Fisher will be briefed with batch 6. Nothing needed now.
- **Job hats:** one front view is enough for all directions. Your head points are confirmed: down (7,4), right (9,4), up (7,4), left (6,4).

## #65 Golem upgrades

- **No upgrade changes the golem's shape.** Your six 16 x 16 gems are the inventory and menu icons and stay as drawn.
- On the golem, each fitted upgrade shows as a **small glowing gem** on the suit. Please add one overlay, `golem-socket.png`, 3 x 3, white and greys so the game tints it per essence.
- **Where it goes** (top-left of the 3 x 3, inside the 16 x 24 cell): down (7,18), right (8,18), up (7,18), left (5,18). The iron suit can hold two, the second 4 pixels to the right. Keep that spot clear on the bodies, or move it and tell me the new points.

## #67 Trotting Trunk

- **Walk:** a hopping 4-frame loop in four directions (down, right, up, left). Standing still uses the first frame. Your walk sheet's order is confirmed.
- **Opening:** add a fifth row, facing down only: half open, fully open (the other two cells empty).
- **One file:** `trotting-trunk.png`, 64 x 120, frames 16 x 24, feet on the same ground line throughout.

## #72 Hoarder

- A night trader who walks in, waits in one spot, and leaves before morning.
- **Walk:** 4 frames in four directions (down, right, up, left). Your walk sheet is confirmed.
- **Add a waiting row:** 4 frames facing down, breathing and rummaging in the pack.
- **One file:** `hoarder.png`, 64 x 160, frames 16 x 32, ground anchor (7,28).
- **Add a shop portrait:** `hoarder-portrait.png`, 128 x 64: two 64 x 64 faces, neutral and pleased.

## The Beyond: what it is

The endgame place, reached through a gate. A quiet realm between the stars: broken stone islands floating over a deep night sky, pale ruins, veins of dark blue starmetal. You descend floor by floor to a keeper at the bottom. Strange and a little lonely, still cozy-game safe: no gore. Names and looks below are starting points for the art director.

## #74 Beyond tiles and gate

**`beyond-tiles.png`**, 16 x 16 tiles on a sheet 256 wide (16 across), any arrangement with a labelled key:

| Group | Tiles |
| --- | --- |
| Ground | plain stone x 4 variants, paved path x 3, cracked x 2 |
| Island edges | 4 sides, 4 outer corners, 4 inner corners |
| Under-edge rock | 16 x 32 face hanging below south edges, x 3 variants |
| Void | starry sky, 4-frame twinkle, frames side by side |
| Starmetal | 2 ore veins set in the ground stone |
| Stairs | way down, way back up |

**`beyond-props.png`**, transparent, labelled:

| Prop | Size | Count |
| --- | --- | --- |
| Breakable rocks | 16 x 16 | 3 |
| Starmetal ore rock | 16 x 16 | 2 |
| Floating crystal | 16 x 32 | 2, each with a 4-frame bob |
| Broken pillar | 16 x 48 | 2 |
| Fallen arch | 48 x 48 | 1 |
| Reward chest | 16 x 32 | closed, open |

**`beyond-gate.png`**: the gate the player builds on the farm, 48 x 64 per frame: dormant, then 4 frames of being awake.

## #75 Beyond monsters

All face the player's world from the same angle as other Stardew creatures. The game handles the hit flash and knockback, so no hurt frames except for the keeper's stagger.

| File | Who | Frame | Animations | Sheet |
| --- | --- | --- | --- | --- |
| `beyond-drifter.png` | Guardian 1: a light, floating lantern-moth spirit, fast and fragile | 16 x 24 | 4-frame float in four directions (down, right, up, left) | 64 x 96 |
| `beyond-sentinel.png` | Guardian 2: a slow, heavy stone watcher with a starmetal core | 32 x 32 | 4-frame walk in four directions, then a fifth row: 4-frame ground slam facing down | 128 x 160 |
| `beyond-keeper.png` | Boss: a tall hooded figure made of night sky, holding a lamp | 64 x 64 | Facing down only. Rows: idle, slam, cast, stagger, fade away; 4 frames each | 256 x 320 |
