# Stardew Thaumaturge - Art brief and asset list

For the art director. Updated 2026-11-28 from design plan v4. Nothing in the mod is built with stand-in art: features wait for the real thing.

Frame-by-frame answers for rows 29, 32, 33, 38, 65, 67, 72, 74 and 75 are in [the engineer's answers](art-answers-01.md).

## The mod in one paragraph

A magic mod for Stardew Valley. You look through a lens to find **wellsprings**, floating knots of magic, and drain them into a wand. You scan the world to learn, melt items down into glowing liquid kept in **jars**, perform live rituals at an **altar** ringed by four pedestals, and build little **golems**: exo-suits that Junimos climb into and drive around the farm. The Wizard is your mentor.

## What we need from you first: the style

Please define the look before full production starts.

1. **Style guide:** palette, outline and shading rules, materials, and how magic glows.
2. **Six essence colours and symbols.** Our working set is Air pale yellow, Water blue, Fire red, Earth green, Light white-gold, Shadow violet. Adjust as needed, but each must be told apart by shape as well as colour.
3. **Concept pieces for the five things that carry the mod:** the two jars, a golem with its Junimo driver, a wellspring, the altar with pedestals, and the wand in its four tiers.
4. **An in-game mock-up** of a decorated ritual room next to vanilla furniture, so we can judge it at the game's scale.

## Direction from the owner

- It should feel like Stardew: warm, cozy, readable. Magic is charming, never grim.
- **Jars are the showpiece.** The essence jars and wellspring jars must be well designed and lovely to look at. A shelf of six full jars should look like a set people want to display.
- A golem is a mini exo-suit that a Junimo drives.
- Inspired by the Minecraft mod Thaumcraft in its ideas only. All art must be original: do not copy or trace Thaumcraft, and do not copy vanilla Stardew sprites. Junimo drivers are drawn fresh in the Stardew style.

Our own starting suggestions, yours to change: warm wood, aged brass, cloth, chalk, crystal and candlelight; the Wizard's tower rather than a dark laboratory.

## Technical rules (these are fixed by the game)

| Kind | Pixels per frame | Notes |
| --- | --- | --- |
| Inventory item | 16 x 16 | |
| Placeable machine or furniture | 16 x 32 | Bottom 16 sits on the tile; first frame doubles as the icon |
| Altar | 32 x 32 | |
| Floor tile | 16 x 16 | |
| Golem | 16 x 24 | Sheet of 4 walk frames across by 4 facings down (down, right, up, left) |
| Hat-slot item | 20 x 20 | Four facings stacked |
| Tree | 48 x 160 sheet | Same layout as a vanilla wild tree, one file per season look |
| Menu frame | 48 x 48 | Nine-slice |

- Pixel art drawn at 1x; the game shows it at 4x. Hard pixels, no anti-aliasing or blur.
- PNG with transparency. Frames left to right in one strip, in the order listed, all the same size and registration.
- File names in lower case with dashes, exactly as listed. Finished files go in `artwork/exports/`, editable originals in `artwork/source/`.
- "Tintable" means draw it in white and greys; the game colours it per essence.

## Jar construction

The game draws what is inside a jar, so each jar is built in layers: back glass, contents, front glass with one or two crisp highlights, then lid and fittings.

- **Essence Jar:** a squat, rounded apothecary jar with a lid and a hanging paper tag showing the essence symbol. The liquid level reads at a glance and the surface shimmers.
- **Wellspring Jar:** taller and grander, a bell jar on a carved base, with a small swirl of magic floating clear of the glass and lighting it.

## Asset list

Batches follow the build order. Batches 1 to 4 are the first release.

### Batch 1: Sight

| # | File | Size | Frames | What it is |
| --- | --- | --- | --- | --- |
| 1 | `seers-lens.png` | 16x16 | 1 | The lens you look and scan through |
| 2 | `almanac.png` | 16x16 | 1 | The guidebook |
| 3 | `wellspring.png` | 32x32 | 3 rows (small, medium, large) x 8 | Floating swirl of magic with orbiting motes. Tintable |
| 4 | `wellspring-types.png` | 32x32 | radiant, gloom, flickering, murky | Overlay that marks each type |
| 5 | `wellspring-hungry.png` | 32x32 | idle x 4, chomp x 4, full x 2 | A wellspring that eats things; cute and greedy, not scary |
| 6 | `wellspring-pop.png` | 32x32 | 6 | Burst when drained dry. Tintable |
| 7 | `essence-icons.png` | 16x16 | air, water, fire, earth, light, shadow | The six essence emblems (0.9.0: now `essence-icon.png`, one frame) |
| 8 | `lost-page.png` | 16x16 | 1 | A torn page of lore |
| 9 | `almanac-frame.png` | 48x48 | 1 | Open-book menu border |
| 10 | `almanac-chapters.png` | 16x16 | 8 | Chapter icons: eye, wand, cauldron, golem, workbench, altar, jar, star door |
| 11 | `scan-cursor.png` | 16x16 | ready, new, already scanned, busy | Scanner-shaped cursor |
| 12 | `scan-minigame.png` | 32x32 | ring x 6, mote x 4, hit, miss | Closing ring and drifting motes. Motes tintable |
| 13 | `scan-sparkle.png` | 16x16 | 6 | Success sparkle |

### Batch 2: Wand

| # | File | Size | Frames | What it is |
| --- | --- | --- | --- | --- |
| 14 | `wands.png` | 16x16 | twig, elderwood, moonwood, starmetal staff | Each tier clearly grander, held like a tool, pointing up-right |
| 15 | `essence-crystals.png` | 16x16 | 6 | One cut crystal per essence (0.9.0: now `essence-crystal.png`, one frame) |
| 16 | `crystal-rocks.png` | 16x16 | 6 rocks, 6 clusters | Mine rocks and decorative clusters (0.9.0: archived) |
| 17 | `essence-meter.png` | 8x48 | frame, fill | Wand charge vial. Fill tintable |
| 18 | `drain-stream.png` | 16x16 | 6 | Wisps flowing into the wand. Tintable |

### Batch 3: Cauldron and garden

| # | File | Size | Frames | What it is |
| --- | --- | --- | --- | --- |
| 19 | `cauldron.png` | 16x32 | empty, simmer x 2, ready | Alchemy pot |
| 20 | `distiller.png` | 16x32 | idle, working x 3 | Melts items into liquid essence |
| 21 | `essence-jar.png` | 16x32 | back glass, front glass, lid | **Showpiece.** See "Jar construction". New art in game from 0.20.0 (the first jar art is in artwork/archive/essence-jar-v1) |
| 22 | `essence-jar-fill.png` | 16x32 | 8 levels x 2 shimmer | Liquid inside the jar. Tintable |
| 23 | `essence-tags.png` | 9x9 | 6 | Paper tags with essence symbols (0.9.0: archived) |
| 24 | `witchlight.png` | 16x16 | 4 | Floating warm flame |
| 25 | `bright-coal.png` | 16x16 | 1 | Super fuel |
| 26 | `arcane-alloy.png` | 16x16 | 1 | Magic metal bar |
| 27 | `woven-cloth.png` | 16x16 | 1 | Magic cloth |
| 28 | `magic-plants.png` | 16x16 | cinder flower, shimmer leaf, essence bean | New plant produce |
| 29 | `bean-crop.png`, `bean-crop-pods.png` | 16x32 | seed A, seed B, sprout, low, tall, ready, regrow | Essence Bean plant. Pods in the second file, tintable, ready frame only |
| 30 | `saplings.png` | 16x16 | elderwood, moonwood | Sapling items |
| 31 | `woods.png` | 16x16 | elderwood, moonwood | Wood items |
| 32 | `tree-elderwood-<season>.png` | parts, up to 48x96 | seed, sprout, sapling, young, full, stump, leaf bits | Broad, deep brown, gold-flecked tree; four season files |
| 33 | `tree-moonwood-<season>.png` | parts, up to 48x96 | same as row 32 | Pale, silvery, rare tree; four season files |
| 34 | `hungry-chest.png` | 16x32 | closed, open, chomp | A chest with a toothy lid, cute |

### Batch 4: Junimo golems

| # | File | Size | Frames | What it is |
| --- | --- | --- | --- | --- |
| 35 | `golem-straw.png` | 16x24, sheet 64x96 | 4 walk x 4 facings | Exo-suit with a Junimo visibly driving, room for a hat |
| 36 | `golem-elderwood.png` | 16x24, sheet 64x96 | 4 walk x 4 facings | Same proportions, in Elderwood |
| 37 | `golem-stone.png` | 16x24, sheet 64x96 | 4 walk x 4 facings | Same proportions, in stone |
| 38 | `golem-work-<body>.png` (straw, elderwood, stone, iron) | 16x24, sheet 64x96 | 4 work frames x 4 facings | One shared reach-and-bend loop |
| 39 | `golem-items.png` | 16x16 | one per body, including iron | Inventory figurines |
| 40 | `job-hats.png` | 16x16 | gather, harvest, water, porter, lumber, rancher, tender | Tiny job hats, readable on the golem and in the inventory |
| 41 | `golem-bell.png` | 16x16 | 1 | Bell used to command golems |
| 42 | `golem-markers.png` | 9x9 | home, area, take, give, stuck, idle, full | Map markers |

### Batch 5: Artifice

| # | File | Size | Frames | What it is |
| --- | --- | --- | --- | --- |
| 43 | `arcane-workbench.png` | 16x32 | idle, working | Magic workbench |
| 44 | `foci.png` | 16x16 | ember, rime, spark, delve, bloom, lantern, blink, mason, starfall | Lenses that change what the wand does |
| 45 | `focus-upgrades.png` | 16x16 | stronger, thrifty, wider, lucky | Charm stones |
| 46 | `focus-wheel.png` | 64x64 | 1 | Round selector |
| 47 | `focus-effects.png` | 16x16 | one row per focus x 4 | Flame, ice, lightning, digging, blooming, light, blink, starfall |
| 48 | `seers-spectacles.png` | 20x20 | 4 facings | Worn in the hat slot |
| 49 | `wayfarer-boots.png` | 16x16 | 1 | Boots |
| 50 | `essence-locket.png` | 16x16 | 1 | Trinket |
| 51 | `charging-pedestal.png` | 16x32 | empty, charging x 2 | Refills the wand |
| 52 | `paving.png` | 16x16 | swift, warding | Floor tiles |
| 53 | `arcane-lamp.png` | 16x32 | unlit, lit | Bright lamp |

### Batch 6: Imbuing

| # | File | Size | Frames | What it is |
| --- | --- | --- | --- | --- |
| 54 | `imbuing-altar.png` | 32x32 | idle, ready, active x 2, collapsed | Stone altar with a rune ring; works indoors and out |
| 55 | `imbuing-pedestal.png` | 16x32 | idle, holding, active | The game draws the item on top |
| 56 | `ritual-effects.png` | 16x16 | stream x 6, lift x 4, mote x 4 | Essence streams and lifting items. Tintable |
| 57 | `ritual-mishaps.png` | 16x16 | murk puff x 4, dry jar, fallen item | Things to spot and fix |
| 58 | `stability-gauge.png` | 48x8 | frame, fill | Calm-to-wild gauge |
| 59 | `wellspring-jar.png` | 16x32 | back glass, front glass, base, capturing x 4 | **Showpiece.** Bell jar |
| 60 | `wellspring-jar-swirls.png` | 16x16 | calm, radiant, gloom, hungry, murky x 4 each | Small swirls inside the jar. Tintable |
| 61 | `empower-marks.png` | 9x9 | axe, pickaxe, hoe, can, sword | Badge on an empowered tool |
| 62 | `ward-ring.png` | 16x16 | base, upgrade 1, upgrade 2 | Shield ring |
| 63 | `garden-lamps.png` | 16x32 | growth, fertility | Crop and animal lamps |
| 64 | `golem-iron.png` | 16x24, sheet 64x96 | 4 walk x 4 facings | Iron exo-suit |
| 65 | `golem-upgrades.png` | 16x16 | 6 | Gem icons, one per essence (inventory and menu) |
| 66 | `job-hats-late.png` | 16x16 | guard, fisher | Two more hats |
| 67 | `trotting-trunk.png` | 16x24, sheet 64x120 | 4 hop x 4 facings, then half open, open | A chest on stubby legs |

### Batches 7 and 8: later, may change

| # | File | Size | Frames | What it is |
| --- | --- | --- | --- | --- |
| 68 | `twin-mirrors.png` | 16x32 | idle, active | Linked storage mirrors |
| 69 | `self-stirring-cauldron.png` | 16x32 | idle, stirring x 3 | Automatic alchemy |
| 70 | `murk.png` | 16x16 | 4 floor patches, 4 haze frames | Dusty violet patches and a faint haze; gentle, not gross |
| 71 | `golem-cosmetic-hats.png` | 16x16 | 4 | Top hat, red cap, bow tie, spectacles |
| 72 | `hoarder.png` | 16x32, sheet 64x160 | 4 walk x 4 facings, then 4 waiting | Small hooded night trader with a huge pack |
| 73 | `starmetal.png` | 16x16 | ore, bar | Dark blue metal with star flecks |
| 74 | `beyond-tiles.png`, `beyond-props.png`, `beyond-gate.png` | see answers | see answers | Endgame realm tiles, props and gate |
| 75 | `beyond-drifter.png`, `beyond-sentinel.png`, `beyond-keeper.png` | 16x24, 32x32, 64x64 | see answers | Two guardians and a boss |

### Added after the art team's questions

| # | File | Size | Frames | What it is |
| --- | --- | --- | --- | --- |
| 78 | `golem-socket.png` | 3x3 | 1 | Glowing gem shown on a golem for each upgrade. Tintable |
| 79 | `hoarder-portrait.png` | 64x64 | neutral, pleased | Shop portrait |

### Wand animation (asked for 2026-11-29; the game works without these, using the wand icons and the scan sparkle)

Wands are now swung like weapons. The game draws the wand's 16x16 icon (`wands.png`) rotated through the swing, so the icons stay as they are. These add the magic on top. All white or light grey so the code can tint them; transparent background.

| # | File | Size | Frames | What it is |
| --- | --- | --- | --- | --- |
| 80 | `wand-swing-trail.png` | 32x32 | 5, one strip | A soft magic arc that follows a wand swing, drawn rotated to the swing |
| 81 | `wand-tip-glow.png` | 16x16 | 4, looping | A pulsing glow at the wand tip while you hold it out to draw from a wellspring |
| 82 | `wand-cast-burst.png` | 16x16 | 4 | A small flash at the tip when a zap or focus leaves the wand |

### Heartstring focus (asked for 2026-11-29; until then the game's own friendship heart stands in, so nothing is missing)

| # | File | Size | Frames | What it is |
| --- | --- | --- | --- | --- |
| 83 | `focus-heartstring.png` | 16x16 | 1 | The Heartstring focus for the focus wheel: a little heart-shaped charm on a red thread |
| 84 | `heartstring-marker.png` | 16x16 | 4, looping | A beating heart over the chosen villager and at the screen edge pointing to them |

### New golem job hats (asked for 2026-11-30; delivered, in game from 0.18.1)

| # | File | Size | Frames | What it is |
| --- | --- | --- | --- | --- |
| 85 | `job-hats-more.png` | 16x16 | 2: miner, grass cutter | Two more job hats in the style of `job-hats.png`: a miner's helmet with a lamp, a wide sun hat with a sprig of grass |

### Golem animation sets (asked for 2026-11-30, for the new loader-mech golems; delivered 2026-11-30, 48x48 cells, in game from 0.18.1)

Each rig gets one animation sheet. The game uses it as soon as it is in `artwork/exports/`; until then today's walk and work strips are used. File names and layout are fixed; the cell size is yours.

| # | File | What it is |
| --- | --- | --- |
| 86 | `golem-straw-anims.png` | Every animation below for the Straw rig |
| 87 | `golem-elderwood-anims.png` | The same for the Elderwood rig |
| 88 | `golem-stone-anims.png` | The same for the Stone rig |
| 89 | `golem-iron-anims.png` | The same for the Iron rig |
| 90 | `golem-<rig>-anims-seat.png`, one per rig | Optional. Same size and layout, transparent except ONE opaque pixel per cell where the driver's seat is. With it, the game draws the Junimo driver itself from the game's own Junimo sprite (so we never ship game art) and puts the job hat on the driver. Without it, draw the driver into the chassis frames. |

**Layout:** cells all the same size (the V02 and V03 studies suggest 24x24; 16x24 also works). **6 cells across.** Rows go in the order below, **three rows per animation: facing down, facing right, facing up.** Facing left is drawn by mirroring right. An animation with fewer than 6 frames leaves the rest of its row empty. Feet stand on the bottom centre of the cell, the same spot in every cell. So each sheet is 6 cells wide and 54 cells tall.

| Rows | Animation | Frames | What it shows |
| --- | --- | --- | --- |
| 1-3 | idle | 4 | Breathing; the driver bobs in its seat |
| 4-6 | walk | 4 | Walking |
| 7-9 | carry | 4 | Walking with the claws full (the game draws the item it carries above) |
| 10-12 | deposit | 4 | Tipping a load into a chest, once |
| 13-15 | hop | 6 | A happy hop on the spot, once |
| 16-18 | wave | 6 | The driver waves, once (also used to greet the farmer) |
| 19-21 | look | 4 | Looks left and right, curious, once |
| 22-24 | nap | 6 | Slumped and dozing, the driver asleep; at night |
| 25-27 | chop | 6 | Swinging at a tree trunk to its side (Lumber) |
| 28-30 | hoe | 6 | Hoeing the ground in front (Harvest) |
| 31-33 | pick | 4 | Reaching down to pick up a crop or forage (Harvest, Gather) |
| 34-36 | water | 6 | Pouring water on the tile in front (Water) |
| 37-39 | mine | 6 | Smashing a rock in front (Miner) |
| 40-42 | scythe | 6 | A wide low sweep through grass (Grass Cutter) |
| 43-45 | fish | 6 | Casting, then waiting with a gentle bob (Fisher) |
| 46-48 | fight | 4 | A quick claw strike (Guard) |
| 49-51 | pet | 4 | A gentle pat on an animal in front (Rancher) |
| 52-54 | tend | 4 | Working a machine or chest in front (Tender, Porter) |

Loops: idle, walk, carry, nap and all the job animations loop; deposit, hop, wave and look play once. The job animations play for about a second at each spot the golem works, then it walks on.

### Fisher golem fishing (asked for 2026-11-30; delivered and in game from 0.19.0, with seat marks)

The Fisher gets a proper fishing sequence instead of the one-row `fish` loop. Same rules as the sheets above: same cell size as that rig's animation sheet, **6 cells across, three rows per phase (facing down, right, up; left mirrors right)**, feet on the bottom centre of the cell. Draw the rod in the chassis frames; the game draws the line from the rod tip to the bobber.

| # | File | What it is |
| --- | --- | --- |
| 91 | `golem-<rig>-fishing.png`, one per rig (straw, elderwood, stone, iron) | The phases below, in this order, 15 rows |
| 92 | `golem-<rig>-fishing-tip.png`, one per rig | Optional. Same layout, transparent except ONE opaque pixel per cell at the rod tip, so the line starts in the right place. Without it the line starts at the top of the cell's front edge. |
| 94 | `golem-core.png` | 16x16 item: the infused heart of a golem rig, a little glowing core in a wooden or brass cage. Until it is drawn the game shows the essence crystal in gold |
| 93 | `fishing-bobber.png` | 16x16 frames in one strip: bobber floating (4, gentle bob), bite (2, pulled under), splash ring (4). Shared by every rig |

| Rows | Phase | Frames | What it shows |
| --- | --- | --- | --- |
| 1-3 | cast | 6, once | Wind back and fling the line out |
| 4-6 | wait | 4, loops | Holding the rod, the driver patient, maybe a little yawn |
| 7-9 | bite | 4, once | The rod tip dips; the driver jolts upright, surprised |
| 10-12 | reel | 6, loops | Leaning back and reeling in hard |
| 13-15 | catch | 6, once | Lifting the fish up proudly; the game draws the caught fish over the claw on the last two frames |

The game plays them in a cycle: cast, wait for a few seconds, bite, reel for about a second, then catch (or a shrug back into wait when nothing bites).



### Ritual storm (asked for 2026-11-30)

While an Imbuing ritual runs, a storm of essence cloud rolls in from off screen, circles the whole altar and its pedestals (about 8 tiles out, just past the jars) and rolls away when it ends. Until this art arrives the game builds the storm from the wellspring swirl (`wellspring.png`, large size) drawn many times, much bigger and darker.

| # | File | Size | Frames | What it is |
| --- | --- | --- | --- | --- |
| 95 | `ritual-storm-cloud.png` | 64x64 frames, one strip | 8, loops | One billow of dark storm cloud with essence light inside it, churning. The game places 16 of these in a ring around the altar, turning slowly, plus 12 smaller ones inside. Soft edges, so neighbours blend into one wall of cloud |
| 96 | `ritual-storm-eye.png` | 128x128 frames, one strip | 8, loops | The swirl seen from above over the centre, like a huge faint wellspring; drawn very see-through over the whole ritual so the altar stays visible |
| 97 | `ritual-storm-bolt.png` | 32x96 frames, one strip | 4, once | A lightning bolt striking down from the cloud ring, in essence colours; the game plays one with each thunder clap |
| 98 | `ritual-paving.png` | 16x16 tiles, one strip | 1 to 4 variants | Ritual Stone floor tiles, unique to the mod: dark rune-cut paver stones with a faint essence glow in the carving. Laid in a floor round the altar, so they should tile edge to edge; the game picks a variant per tile so a floor is not all alike. The inventory icon is the first tile. Delivered 2026-11-30 (4 variants), in game from 0.21.0 |
| 99 | `edge-marks.png` | 9x9 frames, one strip | 2 (ember, frost) | Small marks shown over the player's head while holding a sword with an Ember or Frost edge, like `empower-marks.png`. Until then nothing is shown; the burn uses the game's own flame |
| 100 | `armor-marks.png` | 9x9 frames, one strip | 3 (warded, golem-hide, wellspring band) | Tiny badges for the HUD when imbued boots or a Wellspring Band are worn |

### Garden Ward (asked for 2026-12-01; delivered and in game from 0.23.1)

A Workbench-tier placeable that shelters a 9x9 patch of crops in a faint bubble: crops inside don't die when the season changes, and crows leave them alone. The bubble must stay very subtle, so the farm still reads clearly through it. Until this art lands the game uses a tinted Arcane Lamp and draws a plain faint ring.

| # | File | Size | Frames | What it is |
| --- | --- | --- | --- | --- |
| 101 | `garden-ward.png` | 16x32 frames, one strip | 4, loops | The ward itself, standing on its tile: a small glass bell or orb on a leafy stand with a soft green-gold glow inside. Frame 1 is also its inventory icon |
| 102 | `garden-ward-bubble.png` | 144x144 frames, one strip | 4, loops slowly | The bubble over the 9x9 area, seen from the game's top-down camera: almost all transparent, a soft rim and two or three faint highlights. The game draws it at about 20% opacity over the crops, centred on the ward |
| 103 | `garden-ward-glint.png` | 16x16 frames, one strip | 6, once | A small glint that runs along the bubble's rim now and then, and a ripple when a crow is turned away |

### Promotion

| # | File | Size | Frames | What it is |
| --- | --- | --- | --- | --- |
| 76 | `mod-icon.png` | 64x64 | 1 | Lens and wand crest |
| 77 | `nexus-banner.png` | 480x120 | 1 | A night farm with golems working and wellsprings glowing, with the title |
