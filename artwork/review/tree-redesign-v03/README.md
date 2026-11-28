# Tree redesign V03

Reference only: inspected the installed Stardew Valley Green Rain trees (Types 1 and 2) and the Type 3 fiddlehead stalk. See https://stardewvalleywiki.com/Green_Rain_Trees. No vanilla pixels are used or shipped. Borrowed the strong leaf masses, trailing growth and distinct curled silhouette, not the designs.

- Elderwood: asymmetrical broadleaf crown, short moss ribbons, dark warm bark, early spring tips, and exposed snow-covered forks in winter.
- Moonwood: pale bark and four staggered fern curls with a gap in the upper center for the gameplay wellspring. In winter the leaves are gone but frosted curled branches remain.
- Eight 48x160 hard-alpha PNGs under sprites/, in the existing engine handoff layout. Full tree (0,0,48,96); stump (0,96,16,32); young (16,96,16,32); debris (32,96,16,16); seed, sprout, sapling at x0/16/32 y128 in 16x32 cells. Ground contact remains at y94 on the mature sprite.
- draw_trees.py recreates the native masters; the review board is nearest-neighbor. No game test yet. The current exports are not replaced.
