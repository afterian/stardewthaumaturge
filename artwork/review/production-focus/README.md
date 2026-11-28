# Thaumaturge focus and equipment review

Native masters and art-list layout proofs, not runtime exports. See manifest.json for exact frame order and dimensions. Run draw_focus.py with Pillow to regenerate. The native drawings are editable pixel maps, and the wheel and vial use explicit native-coordinate drawing. No asset is traced from Stardew; the approved stillroom native reference drove the walnut, brass, slate and muted glass ramps.

- All nine foci have distinct icons and four individually drawn effect frames. Includes Mason as row 8, which the effect list's examples omit, following the declared one-row-per-focus structure and exact order of the icons.
- Crystal sheet packs rocks 1–6, then decorative clusters 1–6, in a single unpadded horizontal strip. Paired rocks/cluster colors and growth are deliberately related so players can recognize the essence; rock substrates have individual drawn contours and value clusters.
- Four spectacle facings are stacked, Down / Right / Left / Up as labeled in the manifest, matching Stardew farmer hat registration. Verify visual fit and offsets in game before export; not tested on the farmer.
- Grayscale vial fill and drain-wisps are tint targets. Lens/glass, insignia, all other effects and essence colors are baked. Swift and Warding paving tiles are opaque by design.
- PNGs are RGBA with binary alpha, exact geometry, zero gutters, and nonempty registered cells. Contact sheets show dark 4× nearest neighbor and lighter native 1× proofs, with the tall vial shown at native scale to keep the glass readable. No code, export folder or publishing touched.

