# Wizard Garden / Production review
Verified against Stardew Energistics docs/artwork-pipeline.md and tools/pixel/README.md and the Thaumaturge Stillroom V02 direction. Drawn and art-directed on the native grid. Editable ASCII clusters for item masters and explicit pixel-coordinate polygons/spans for crop and tree masters; no game art copied, no interpolation, no generator sketches or external parts reused. HSV ramps chosen by material from the approved warm Stillroom direction; no global black grading. This is staged review art, not exports, packaging, or an in-game test.

| Art list rows | File(s) | Contract |
|--|--|--|
| 25–27 | bright-coal.png, arcane-alloy.png, woven-cloth.png | Each 16×16, one native cell |
| 28 | magic-plants.png | 48×16, contiguous 16×16 from left: cinder flower, shimmer leaf, essence bean |
| 29 | bean-crop-candidate.png + bean-pod-tint-candidate.png | 96×32, six 16×32 cells from left: seed, sprout, low tendril, tall canopy, ready pods, bare-regrow. Pod mask same size/order; only ready-pod overlay has alpha. Stem and leaf art does not tint. Verify stage indexing and separate color-overlay behavior before runtime integration. |
| 30–31 | saplings.png, woods.png | Each 32×16; Elderwood then Moonwood |
| 32–33 | tree-{elderwood,moonwood}-{spring,summer,fall,winter}-candidate.png | Eight 48×160 studies. Adult (0,0,48,96), stump (0,96,16,32), mature juvenile (16,96,16,32); row y128 has seed, sprout and sapling from left, 16×32 each. Rectangle convention x,y,w,h. These lower-frame placements are provisional; no runtime asset or tree definition was present to verify custom Id layout. Reserve x32, y96 for runtime-defined behavior. Canvas has seasonal native silhouettes, with dedicated bare limbs and snow in winter. |
| 73 | starmetal.png | 32×16; raw ore then forged bar |

Open garden-review-4x.png for closest-neighbor review, garden-review-1x.png for native comparison. Native sheets exhaustively checked for dimensions, RGBA, strict 0/255 alpha and no embedded metadata. Review background is a hand-picked solid swatch, not a game screenshot. No files modified outside this review folder. No attempt to register gameplay, load SMAPI, or publish.
