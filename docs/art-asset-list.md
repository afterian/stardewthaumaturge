# Stardew Thaumaturge - Art asset list (draft)

Drafted 2026-11-28 from [design-plan.md](design-plan.md). Names and contents may change until the design is approved, so **start with M1 and M2**, which are the least likely to move. Editable originals go in `artwork/source/`, final PNGs in `artwork/exports/` with the file names below. Code uses placeholders until a file exists.

## Style guide

- **Stardew pixel art.** Hard pixels, no anti-aliasing or blur, dark material-coloured outlines (not pure black), light from the upper left.
- **Cottage wizardry.** Warm wood, aged brass, cloth, chalk, crystals and candlelight. Think the Wizard's tower and Junimo charm, not a dark fantasy lab.
- **Essence colours, used everywhere:** Air pale yellow, Water blue, Fire red, Earth green, Light white-gold, Shadow violet.
- **One magic accent:** a soft glowing rune marks anything that is "awake".
- **Original only.** Do not copy or trace Thaumcraft, Blood Magic or vanilla Stardew sprites.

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
| 3 | `wellspring-calm.png` | 32x32 | 8 | Floating swirl of soft light with orbiting motes; drawn in white/grey so code can tint it per essence |
| 4 | `wellspring-types.png` | 32x32 | radiant, gloom, flickering, greedy, blighted | One overlay per type: halo; dark core; broken ring; toothy inward spiral; sickly drips |
| 5 | `essence-icons.png` | 16x16 | air, water, fire, earth, light, shadow | Six small emblem orbs, each readable by shape as well as colour |
| 6 | `compound-icons.png` | 16x16 | life, growth, beast, metal, crystal, motion, mind, magic | Same style, eight emblems |
| 7 | `lost-page.png` | 16x16 | 1 | Torn yellowed page with faint glyphs |
| 8 | `almanac-frame.png` | 48x48 | 1 | 9-slice open-book border, parchment centre |
| 9 | `almanac-chapters.png` | 16x16 | 9 | Chapter icons: eye, wand, cauldron, gear-and-quill, altar, golem head, jar, heart, star door |
| 10 | `scan-sparkle.png` | 16x16 | 6 | Ring of sparks shown on a successful scan |

## M2: Wand

| # | File | Size | Frames | Description |
| --- | --- | --- | --- | --- |
| 11 | `wand.png` | 16x16 | 1 | Plain wooden wand with copper caps, held like a tool, pointing up-right |
| 12 | `study-desk.png` | 16x32 | empty, in use | Small desk with candle, quill, rune chart |
| 13 | `essence-crystals.png` | 16x16 | 6 | One cut crystal per primal, distinct silhouettes |
| 14 | `essence-meter.png` | 8x48 | frame, fill | Vertical vial; fill tinted by code |
| 15 | `drain-stream.png` | 16x16 | 6 | Wisps flowing toward the wand, white for tinting |

## M3: Alchemy

| # | File | Size | Frames | Description |
| --- | --- | --- | --- | --- |
| 16 | `cauldron.png` | 16x32 | empty, simmering 1, simmering 2, ready | Iron pot on stones |
| 17 | `witchlight.png` | 16x16 | 4 | Floating warm flame-orb |
| 18 | `bright-coal.png` | 16x16 | 1 | Coal with glowing cracks |
| 19 | `arcane-alloy.png` | 16x16 | 1 | Bar with a violet sheen and a rune stamp |
| 20 | `woven-cloth.png` | 16x16 | 1 | Folded cloth with gold thread |
| 21 | `magic-forage.png` | 16x16 | cinder flower, shimmer leaf | Two original forageables |

## M4: Artifice

| # | File | Size | Frames | Description |
| --- | --- | --- | --- | --- |
| 22 | `arcane-workbench.png` | 16x32 | idle, working | Workbench with inlaid rune circle |
| 23 | `wand-rods.png` | 16x16 | wood, elderwood, moonwood, gale, tide, ember, stone | Rod item icons |
| 24 | `wand-caps.png` | 16x16 | copper, gold, iridium, starmetal | Cap item icons |
| 25 | `wands-assembled.png` | 16x16 | 7 rods x 4 caps (row per rod) | Full wand for each pairing |
| 26 | `foci.png` | 16x16 | ember, rime, spark, delve, mason, blink, primal | Crystal lenses in a socket, one colour and shape each |
| 27 | `focus-effects.png` | 16x16 | 4 rows x 4 frames | Fire puff, ice shard, lightning arc, digging burst |
| 28 | `seers-spectacles.png` | 20x80 | 4 facings | Hat-slot spectacles in vanilla hat layout |
| 29 | `wayfarer-boots.png` | 16x16 | 1 | Sturdy boots with a small wing stitch |
| 30 | `essence-locket.png` | 16x16 | 1 | Locket with six tiny stones |
| 31 | `charging-pedestal.png` | 16x32 | empty, charging 1, charging 2 | Stone pedestal with brass claws |
| 32 | `paving.png` | 16x16 | swift, warding | Two inlaid floor stones |
| 33 | `saplings.png` | 16x16 | elderwood, moonwood | Sapling items |
| 34 | `tree-elderwood.png` | vanilla tree sheet 48x160 | 4 seasons (one file each) | Broad, deep brown, golden leaf flecks |
| 35 | `tree-moonwood.png` | vanilla tree sheet 48x160 | 4 seasons (one file each) | Pale silver bark, blue-white leaves |

## M5: Imbuing

| # | File | Size | Frames | Description |
| --- | --- | --- | --- | --- |
| 36 | `imbuing-altar.png` | 32x32 | idle, active 1, active 2, failed | Stone altar with a floating rune cube |
| 37 | `imbuing-pedestal.png` | 16x32 | idle, active | Small pedestal; item drawn on top by code |
| 38 | `distiller.png` | 16x32 | idle, working 1, working 2 | Copper still with glass coil |
| 39 | `essence-jar.png` | 16x32 | glass, fill mask, lid | Jar; fill tinted by code |
| 40 | `empower-marks.png` | 9x9 | axe, pick, sword, can, hoe | Rune badge drawn on an empowered tool |
| 41 | `ward-ring.png` | 16x16 | base, upgrade 1, upgrade 2 | Ring with a small shield stone |
| 42 | `lamps.png` | 16x32 | arcane, growth, fertility (lit) | Three brass lamps |
| 43 | `ember-forge.png` | 16x32 | idle, burning 1, burning 2 | Squat stone forge |
| 44 | `hungry-chest.png` | 16x32 | closed, open, chomp | Chest with a toothy lid, cute not scary |
| 45 | `flux-puddle.png` | 16x16 | 4 | Iridescent spill |

## M6: Golems

| # | File | Size | Frames | Description |
| --- | --- | --- | --- | --- |
| 46-50 | `golem-straw.png`, `golem-wood.png`, `golem-clay.png`, `golem-stone.png`, `golem-iron.png` | 16x24 per frame, sheet 64x96 | 4 walk x 4 facings | Five little helpers with the same proportions and a chest rune |
| 51 | `golem-work.png` | 16x24 | 5 bodies x 4 | Working/bending pose for each body |
| 52 | `golem-items.png` | 16x16 | 5 bodies | Placement figurines for inventory |
| 53 | `golem-cores.png` | 16x16 | gather, harvest, water, porter, tender, lumber, rancher, guard, fisher | Round stones carved with a job symbol |
| 54 | `golem-upgrades.png` | 16x16 | 6 primals | Gem inserts |
| 55 | `golem-bell.png` | 16x16 | 1 | Brass handbell with a ribbon |
| 56 | `golem-markers.png` | 9x9 | home, area, take, give, stuck, idle, full | Overlay markers |
| 57 | `trotting-trunk.png` | 16x24 | 4 walk x 4 facings | Chest on stubby legs |

## M7-M9 (later; may change)

| # | File | Size | Frames | Description |
| --- | --- | --- | --- | --- |
| 58 | `bottled-wellspring.png` | 16x32 | 4 | Large bell jar with a captive swirl |
| 59 | `anchor-stone.png` | 16x32 | idle, active | Carved standing stone |
| 60 | `twin-mirrors.png` | 16x32 | idle, active | Oval mirror on a stand |
| 61 | `clearbloom.png` | 16x32 | 4 | White flower that sparkles while cleaning |
| 62 | `blight.png` | 16x16 | 4 floor tiles | Violet-grey creeping patches |
| 63 | `wisp.png` | 16x16 | 4 | Small hostile spark creature |
| 64 | `calming-salts.png` | 16x16 | 1 | Pouch of pink salts |
| 65 | `heart-altar.png` | 32x32 | tier 1, 2, 3 x idle, active | Rose-stone basin |
| 66 | `rune-stones.png` | 16x16 | capacity, speed, thrift | Floor-placed rune blocks |
| 67 | `heart-orbs.png` | 16x16 | 3 | Glass orbs, increasingly ornate |
| 68 | `slates.png` | 16x16 | 3 | Inscribed slates |
| 69 | `charms.png` | 16x16 | water, haste, magnet, lantern, grove, harvest | Small pendants |
| 70 | `ritual-stone.png` | 16x16 | idle, active | Floor rune |
| 71 | `infused-seeds.png` | 16x16 | 6 | Seed packets per primal, plus crop sheets once breeding is designed |
| 72 | `golem-hats.png` | 16x16 | 4 | Top hat, red cap, bow tie, spectacles |
| 73 | `staff.png` | 16x16 | 1 | Tall staff with a starmetal crown |
| 74 | `starmetal.png` | 16x16 | ore, bar | Dark blue metal with star flecks |
| 75 | `beyond-tiles.png` | 16x16 tilesheet | to be specified | Realm tiles, gate and props |
| 76 | `beyond-monsters.png` | to be specified | | Two guardians and a boss |

## Promo

| # | File | Size | Description |
| --- | --- | --- | --- |
| 77 | `mod-icon.png` | 64x64 | Lens and wand crest |
| 78 | `nexus-banner.png` | 480x120 | Night farm with golems working and wellsprings glowing, title in a pixel font |
