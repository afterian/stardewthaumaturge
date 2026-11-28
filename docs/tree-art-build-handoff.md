# Approved Elderwood and Moonwood art for build

V03 seasonal trees and V04 lantern layers replace the original art for #32/33. Source textures are in `artwork/exports`. The older trees remain in `artwork/review/answers-garden`. The approved ZIP and machine-readable build manifest are in `artwork/review/tree-lanterns-v04`.

## Base atlas

Eight `tree-{elderwood,moonwood}-{spring,summer,fall,winter}.png` atlases, 48×160. Existing art handoff layout is unchanged. Coordinates are x, y, width, height.

| Part | Rectangle |
|---|---|
| Mature | 0, 0, 48, 96 |
| Stump | 0, 96, 16, 32 |
| Young | 16, 96, 16, 32 |
| Debris | 32, 96, 16, 16 |
| Seed | 0, 128, 16, 32 |
| Sprout | 16, 128, 16, 32 |
| Sapling | 32, 128, 16, 32 |

Mature ground-contact pixel: (24,94). Early-stage art fits the bottom 16 rows of its slot. These are parts atlases, not vanilla XNB substitutions.

## Mature exterior layers

- Draw `-ornament.png` above the mature tree in all lighting. It carries the hard-alpha fruit or frond detail, not a baked halo.
- Draw `-emission.png` above that as a dusk/night accent; leave it off in full daylight. Both 48×96 layers share the mature crop origin, offset (0,0). Use the same map position, scale, depth, motion and fade as the mature tree.
- The manifest includes the fruit and frond accents' local anchors for optional light placement. Match the dusk preview with small, restrained halos if implemented. The halo itself isn't an export.
- Both Elderwood winter layers are intentionally transparent. Moonwood keeps two faint winter lights and leaves x18–31, y21–37 clear for the separately drawn wellspring. These are decorative, not harvestable fruit.
- Source-layout and file integrity checked. No runtime behavior, mod install, in-game test or publishing was performed.

