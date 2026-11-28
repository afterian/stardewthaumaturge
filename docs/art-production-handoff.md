# Thaumaturge art handoff — Stillroom V02

Art only. No game code, install, playtest, commit, push, release, or Nexus upload.

## Result
- 68 standalone texture files (403 native cells) are byte-verified in `artwork/exports/`; includes the entire Sight opening batch and the six glass-family textures.
- 14 additional drawn candidate PNGs stay in review: proposed Essence Bean row and neutral pod mask, eight seasonal tree sheets, and four provisional companion-related runtime layouts. The other two art-list entries, Beyond tiles and Beyond monsters, still lack terrain and animation specs.
- Original editable 1× masters, packing sources, reference notes, and larger presentation sheets live under the seven `artwork/review/production-*` families. These are independently authored assets, not repackaged Stardew textures. Generated promo banner illustration is retained as a separate editable source.

## Implementation anchors
- Sight #3 is 256 × 96, eight 32 × 32 frames across, size rows in small/medium/large order. Sight #1–13 is the first implementation dependency.
- Glass #21: 3 cells, 16 × 32, back/front/lid. Render back → tinted fill → front → lid → 9 × 9 tag. Preview tag offset (7,13) within the jar. #22: 16 cels, index = liquid level × 2 + shimmer index, levels 0–7. Cells 0 and 1 are intentionally empty; remaining fills are neutral grayscale. Bundle retains the exact frame manifest. #59–60: bell back/front/base plus four capture overlay cels; then swirls in the documented type order. Preview swirl offset (0,8).
- #16 crystal rocks and clusters are a single horizontal strip, rocks first, then clusters. #47 has one four-frame FX row per focus, including Mason. #48 glasses use the Stardew farmer hat convention: Down, Right, Left, Up vertically. Golem walk sheets are independently bound to Down, Right, Up, Left listed in this specific project's art brief. Don't confuse the two conventions. See [Stardew hat layout](https://stardewvalleywiki.com/Modding:Hats).
- The proposed crop and tree sheets carry source rects in the garden README; do not register those layouts in game before confirming the spawn/growth stage mapping. Work pose, upgrade mapping, trunk, and Hoarder are staged as candidates only.
- Next actual QA is to view Sight, then the jars and golems in a disposable save at the same zoom as vanilla decor. Confirm menu nine-slice, tint visibility, motion, and held/worn alignment. These production preview sheets are not game screenshots.

