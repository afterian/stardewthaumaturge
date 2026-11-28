# Stardew Thaumaturge - Art asset list (draft)

Drafted 2026-11-28 from [design-plan.md](design-plan.md). Matches design plan v4. **The first pass is M1 to M4; make those first.** Item numbers are stable IDs, so they are not always in order. Editable originals go in `artwork/source/`, final PNGs in `artwork/exports/` with the file names below. Code uses placeholders until a file exists.

## Style guide

- **Stardew pixel art.** Hard pixels, no anti-aliasing or blur, dark material-coloured outlines (not pure black), light from the upper left.
- **Cottage wizardry.** Warm wood, aged brass, cloth, chalk, crystals and candlelight. Think the Wizard's tower and Junimo charm, not a dark fantasy lab.
- **Essence colours, used everywhere:** Air pale yellow, Water blue, Fire red, Earth green, Light white-gold, Shadow violet.
- **One magic accent:** a soft glowing rune marks anything that is "awake".
- **Original only.** Do not copy or trace Thaumcraft or vanilla Stardew sprites. Junimo drivers are drawn fresh in the Stardew style.

## Jars: the showpiece

The user wants the jars to be well designed and lovely to look at; give them more polish than anything else, and do a concept pass before final frames.

- **Glass** you can see into: a back layer, the essence inside, then a front layer with one or two crisp highlights, so code can draw the contents between them.
- **Fittings** in warm wood and aged brass: cork or domed lid, a band, a small stand.
- **Essence Jar:** a squat rounded apothecary jar with a hanging paper tag carrying the essence symbol. The liquid level reads at a glance and the surface shimmers.
- **Wellspring Jar:** taller and grander, a bell jar on a carved base, with the captive swirl floating clear of the glass and casting a soft glow.
- A shelf of six full essence jars should look like a set.

## Sprite specs

| Kind | Size per frame (px) | Notes |
| --- | --- | --- |
| Inventory item | 16 x 16 | |
| Placeable machine | 16 x 32 | Bottom 16 px sits on the tile; first frame is also the icon |
| Large altar | 32 x 32 | 2 x 1 tiles footprint |
| Floor tile | 16 x 16 | |
| Golem | 16 x 24, 4 columns x 4 rows | Rows: down, right, up, left; columns: walk cycle |
| World effect | 16 x 16 or 32 x 32 | Looping frames |
| UI icon | 16 x 16 or 9 x 9 | |
| Menu frame | 48 x 48, 9-slice | |

PNG with transparency, drawn at 1x (the game scales by 4). Frames left to right in one strip, in the order listed. Lower-case file names with dashes. Strips that share a row layout keep the same registration.

## M1: Sight

| # | File | Size | Frames | Description |
| --- | --- | --- | --- | --- |
| 1 | `seers-lens.png` | 16x16 | 1 | Round crystal lens in a brass ring with a short wooden handle |
| 2 | `almanac.png` | 16x16 | 1 | Thick leather book, brass corners, a six-pointed rune on the cover |
| 3 | `wellspring.png` | 32x32 per frame | 3 sizes (rows) x 8 | Floating swirl of soft light with orbiting motes, small, medium and large; white/grey so code can tint it per essence |
| 4 | `wellspring-types.png` | 32x32 | radiant, gloom, flickering, murky | One overlay per type: halo; dark core; broken ring; dusty violet drips |
| 81 | `wellspring-hungry.png` | 32x32 per frame | idle x 4, chomp x 4, full x 2 | Inward spiral with a little toothy mouth; cute and greedy, not scary |
| 82 | `wellspring-pop.png` | 32x32 | 6 | Burst of motes when drained dry |
| 5 | `essence-icons.png` | 16x16 | air, water, fire, earth, light, shadow | Six small emblem orbs, each readable by shape as well as colour |
| 7 | `lost-page.png` | 16x16 | 1 | Torn yellowed page with faint glyphs |
| 8 | `almanac-frame.png` | 48x48 | 1 | 9-slice open-book border, parchment centre |
| 9 | `almanac-chapters.png` | 16x16 | 8 | Chapter icons: eye, wand, cauldron, golem head, gear-and-quill, altar, jar, star door |
| 10 | `scan-sparkle.png` | 16x16 | 6 | Ring of sparks shown on a successful scan |
| 79 | `scan-cursor.png` | 16x16 | ready, new target, already scanned, busy | Scanner icon used as a build-style cursor: a brass lens with corner brackets |
| 80 | `scan-minigame.png` | 32x32 | ring x 6, mote x 4, hit, miss | Closing ring, drifting motes (white for tinting), hit and miss flashes |

## M2: Wand

| # | File | Size | Frames | Description |
| --- | --- | --- | --- | --- |
| 11 | `wands.png` | 16x16 | twig, elderwood, moonwood, starmetal staff | Each tier clearly fancier, held like a tool, pointing up-right |
| 13 | `essence-crystals.png` | 16x16 | 6 | One cut crystal per primal, distinct silhouettes |
| 14 | `essence-meter.png` | 8x48 | frame, fill | Vertical vial; fill tinted by code |
| 15 | `drain-stream.png` | 16x16 | 6 | Wisps flowing toward the wand, white for tinting |

## M3: Alchemy and growing

| # | File | Size | Frames | Description |
| --- | --- | --- | --- | --- |
| 16 | `cauldron.png` | 16x32 | empty, simmering 1, simmering 2, ready | Iron pot on stones |
| 17 | `witchlight.png` | 16x16 | 4 | Floating warm flame-orb |
| 18 | `bright-coal.png` | 16x16 | 1 | Coal with glowing cracks |
| 19 | `arcane-alloy.png` | 16x16 | 1 | Bar with a violet sheen and a rune stamp |
| 20 | `woven-cloth.png` | 16x16 | 1 | Folded cloth with gold thread |
| 21 | `magic-plants.png` | 16x16 | cinder flower, shimmer leaf, essence bean | Forage and produce items |
| 83 | `bean-crop.png` | vanilla crop row | stages | Essence Bean plant, white pods for tinting |
| 38 | `distiller.png` | 16x32 | idle, working 1, working 2 | Copper still with glass coil |
| 39 | `essence-jar.png` | 16x32 | back glass, front glass, lid | Layered apothecary jar; see "Jars: the showpiece" |
| 88 | `essence-jar-fill.png` | 16x32 | 8 levels x 2 shimmer | Liquid in white/grey for tinting |
| 89 | `essence-tags.png` | 9x9 | air, water, fire, earth, light, shadow | Paper tags with each essence symbol |
| 90 | `wild-saplings.png` | 16x16 | elderwood x 3, moonwood x 3 | Young wild growth stages, if the vanilla tree sheet layout does not already cover them |
| 44 | `hungry-chest.png` | 16x32 | closed, open, chomp | Chest with a toothy lid, cute not scary |
| 84 | `crystal-rocks.png` | 16x16 | 6 rocks, 6 clusters | Mine rocks and decorative clusters per essence |
| 33 | `saplings.png` | 16x16 | elderwood, moonwood | Sapling items |
| 34 | `tree-elderwood.png` | vanilla tree sheet 48x160 | 4 seasons (one file each) | Broad, deep brown, golden leaf flecks |
| 35 | `tree-moonwood.png` | vanilla tree sheet 48x160 | 4 seasons (one file each) | Pale silver bark, blue-white leaves |

## M4: Junimo golems

Each golem is a tiny exo-suit with a Junimo sitting in an open cockpit, visibly driving: the arms and legs belong to the suit, and the Junimo's face and stalk peek out the top.

| # | File | Size | Frames | Description |
| --- | --- | --- | --- | --- |
| 46, 47, 49, 50 | `golem-straw.png`, `golem-elderwood.png`, `golem-stone.png`, `golem-iron.png` | 16x24 per frame, sheet 64x96 | 4 walk x 4 facings | Four exo-suits with the same proportions, each built of its material, with a Junimo driver and room for a hat on top. If code is to tint the Junimo, it goes on its own white/grey layer (decided in spike S4). Iron can wait for M6 |
| 51 | `golem-work.png` | 16x24 | 4 bodies x 4 | Working/bending pose for each body |
| 52 | `golem-items.png` | 16x16 | 4 bodies | Placement figurines for inventory |
| 53 | `job-hats.png` | 16x16 | gather, harvest, water, porter, lumber, rancher, tender, guard, fisher | Tiny hats drawn to sit on a golem driver, and readable as inventory items: basket cap, straw hat, rain hat, porter cap, plaid cap, cowboy hat, hard hat, helmet, bucket hat |
| 54 | `golem-upgrades.png` | 16x16 | 6 primals | Gem inserts (M6) |
| 55 | `golem-bell.png` | 16x16 | 1 | Brass handbell with a ribbon |
| 56 | `golem-markers.png` | 9x9 | home, area, take, give, stuck, idle, full | Overlay markers |
| 57 | `trotting-trunk.png` | 16x24 | 4 walk x 4 facings | Chest on stubby legs |

## M5: Artifice

| # | File | Size | Frames | Description |
| --- | --- | --- | --- | --- |
| 22 | `arcane-workbench.png` | 16x32 | idle, working | Workbench with inlaid rune circle |
| 26 | `foci.png` | 16x16 | ember, rime, spark, delve, bloom, lantern, blink, mason, starfall | Crystal lenses in a socket, one colour and shape each |
| 85 | `focus-upgrades.png` | 16x16 | stronger, thrifty, wider, lucky | Small charm stones |
| 86 | `focus-wheel.png` | 64x64 | 1 | Round selector frame |
| 27 | `focus-effects.png` | 16x16 | 4 rows x 4 frames | Fire puff, ice shard, lightning arc, digging burst |
| 28 | `seers-spectacles.png` | 20x80 | 4 facings | Hat-slot spectacles in vanilla hat layout |
| 29 | `wayfarer-boots.png` | 16x16 | 1 | Sturdy boots with a small wing stitch |
| 30 | `essence-locket.png` | 16x16 | 1 | Locket with six tiny stones |
| 31 | `charging-pedestal.png` | 16x32 | empty, charging 1, charging 2 | Stone pedestal with brass claws |
| 32 | `paving.png` | 16x16 | swift, warding | Two inlaid floor stones |

## M6: Imbuing

| # | File | Size | Frames | Description |
| --- | --- | --- | --- | --- |
| 36 | `imbuing-altar.png` | 32x32 | idle, ready, active 1, active 2, collapsed | Stone altar with an inlaid rune ring; reads well indoors and out |
| 37 | `imbuing-pedestal.png` | 16x32 | idle, holding, active | Small carved pedestal; the item is drawn on top by code |
| 91 | `ritual-effects.png` | 16x16 | stream x 6, lift x 4, mote x 4 | Essence streams (white for tinting), items lifting, sparks |
| 92 | `ritual-mishaps.png` | 16x16 | murk puff x 4, dry jar, fallen item marker | Things to notice and fix during a ritual |
| 93 | `stability-gauge.png` | 48x8 | frame, fill | Calm-to-wild gauge |
| 94 | `wellspring-jar.png` | 16x32 | empty back, empty front, base, capturing x 4 | Bell jar showpiece; the captive swirl is item 95 |
| 95 | `wellspring-jar-swirls.png` | 16x16 | calm x 4, radiant x 4, gloom x 4, hungry x 4, murky x 4 | Small swirls drawn inside the jar (white for tinting) |
| 40 | `empower-marks.png` | 9x9 | axe, pick, sword, can, hoe | Rune badge drawn on an empowered tool |
| 41 | `ward-ring.png` | 16x16 | base, upgrade 1, upgrade 2 | Ring with a small shield stone |
| 42 | `lamps.png` | 16x32 | arcane, growth, fertility (lit) | Three brass lamps |

## M7-M8 (later; may change)

| # | File | Size | Frames | Description |
| --- | --- | --- | --- | --- |
| 60 | `twin-mirrors.png` | 16x32 | idle, active | Oval mirror on a stand |
| 62 | `murk.png` | 16x16 | 4 floor patches, 4 haze frames | Soft dusty violet patches for the house floor and a faint haze around the farmer; gentle, not gross |
| 72 | `golem-hats.png` | 16x16 | 4 | Top hat, red cap, bow tie, spectacles |
| 87 | `hoarder.png` | 16x32 | 4 walk x 4 facings | The night trader: small, hooded, carrying an oversized pack (M7) |
| 74 | `starmetal.png` | 16x16 | ore, bar | Dark blue metal with star flecks |
| 75 | `beyond-tiles.png` | 16x16 tilesheet | to be specified | Realm tiles, gate and props |
| 76 | `beyond-monsters.png` | to be specified | | Two guardians and a boss |

## Promo

| # | File | Size | Description |
| --- | --- | --- | --- |
| 77 | `mod-icon.png` | 64x64 | Lens and wand crest |
| 78 | `nexus-banner.png` | 480x120 | Night farm with golems working and wellsprings glowing, title in a pixel font |

Items 64 to 70 are retired (blood magic is not part of this mod).

Also retired by v3: items 6, 12, 23, 24, 25, 43, 45, 48, 58, 59, 61, 63, 71 and 73.
