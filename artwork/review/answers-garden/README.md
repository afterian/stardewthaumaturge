# Garden atlas handoff
Rows 29, 32, and 33 follow docs/art-answers-01.md. Native editable source: garden_atlas.py. Previews: garden-atlas-1x.png and garden-atlas-4x.png. These are handoff-source sheets in review, not a mod build. The engineer can repack to the game's layout.

Bean sheets (both 112×32): seven 16×32 slices, left to right: seed A, seed B, sprout, low tendril, tall vine without pods, ready, regrowing after picking. Coordinates: x=0,16,32,48,64,80,96; y=0. Ground-contact y30. In bean-crop.png the ready cell has stems/leaves only; draw bean-crop-pods.png as the tintable alpha overlay (only x80–95 can contain opaque pixels; greys and white). Compile and tint the ready frame as a composite; do not tint the base leaves or stem. The preview shows the overlay composited in purple on the left, separate raw mask on the right.

Tree sheets (48×160, 8 files): tree-elderwood-<season>.png and tree-moonwood-<season>.png for spring, summer, fall, winter. These are parts atlases, not assumed game layout. Rectangles as x,y,w,h:
- Full canopy and trunk: (0,0,48,96); bottom-center ground contact x24 y94, frame bottom y95.
- Stump: (0,96,16,32); young tree: (16,96,16,32).
- Loose leaves/debris: (32,96,16,16), three separate clusters.
- Seed: (0,128,16,32); sprout: (16,128,16,32); sapling: (32,128,16,32). Early art occupies only bottom 16 px, all three parts use the same baseline within cells.
- Moonwood overlay suggestion: pixel (27,29) in the non-winter adult canopy, with a low-detail patch around it. Nothing has been baked into the art for the wellspring; position the wellspring independently on the winter branches as needed.

Native output validated for size, strict hard alpha, metadata, early-stage size constraints, and leaf/overlay locations. No publish, game packaging or new game-side changes.
