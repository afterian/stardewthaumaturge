# Full feature play-test

Version 0.15.0: everything in the design except The Beyond (chapter 8), whose art is not drawn yet.

## Automatic

`deploy\selftest.bat` builds the mod, starts Stardew with only this mod, loads your latest save (never saved), plays 129 checks across every feature and writes a report and screenshots to `%LOCALAPPDATA%\StardewThaumaturge\selftest\results`. Close the game first.

## Scripted playthrough of the checklist

`powershell -ExecutionPolicy Bypass -File deploy\selftest.ps1 -Only journey` plays the checklist below through the game's own paths: button presses on the mod, the crafting menu, placing and picking up, the mines, sleeping, saving and reloading. Because it sleeps, the loaded farm is first given a new id so it saves into a folder of its own, which is deleted afterwards. Your saves are not written.

Last run 2026-11-29: 59 of 59 checks, after fixing what it found (below). Not covered by it: the K and R keys, online co-op, and how anything feels to play.

Found and fixed on 2026-11-29:

- Nothing spent essence after the first wand (chapter 3 was locked behind Mines 40). It now opens with the first essence, and the Almanac shows a next step.
- The Wizard's first letter took two nights to arrive.
- Taking up an essence jar, wellspring jar, twin mirror or pedestal lost what was in it.

## By hand

### Shortcuts for testing

Set `"TestMode": true` and `"ChapterGates": false` in `Mods/StardewThaumaturge/config.json` (or Generic Mod Config Menu), then in the SMAPI console:

| Command | Does |
| --- | --- |
| `thaum_give` | Seer's Lens and Almanac |
| `thaum_give <Name> [count]` | Any item, e.g. `thaum_give TwigWand`, `thaum_give ImbuingPedestal 4`, `thaum_give StrawGolem` |
| `thaum_insight 500` | Insight to buy entries |
| `thaum_learn` | Learns every entry and recipe |
| `thaum_essence` | Fills your wand |
| `thaum_where` | Lists the wellsprings |

**Zap (new in 0.8.0):** with any wand, use it while a monster is within eight tiles; a bolt homes in for 3 essence and drops a green slime. Foci open at Mines level 10, Imbuing at 40, Deep Magic at 80, with no friendship needed.

**One essence (0.9.0):** every wellspring fills the same meter (Twig 50, Elderwood 150, Moonwood 300), jars, crystals and bean seeds come in one kind, and recipes cost a single number. Wellspring colours are looks only.

**Swung wand (0.10.0):** wands are weapons. Tap use to swing: it zaps or casts at the same time. Hold use near a wellspring: you stop, face it and hold the wand out while drawing. Old wands in your bag are swapped on load.

**Cauldron (0.13.0):** hold one ingredient and use it on the cauldron; it takes the essence from your wand and brews for half an hour, then shows a ready bubble. Use it again to collect. With anything else in hand it opens the recipe list; picking one there decides what an item shared by two recipes (fiber, copper bars) makes. Witchlight is now a torch plus essence. Charcoal (0.13.3): 10 wood and 10 essence make 1 coal, known from the start. Loading pours the essence out of the wand at two a second with big swirling motes.

**Wand controls (0.12.0):** tap Square to swing; a nearby monster gets the homing zap, or your focus goes with the swing. Hold Square and you plant your feet: by a wellspring with the left stick at rest you draw from it; otherwise you charge a shot, aim the scanner-style marker with the left stick (the mouse on PC) and let go to fire (30 to 60 damage with charge, 3 essence). Push the stick while drawing to switch to aiming. Clicking the right stick opens the focus wheel.

**Forester golem (0.29.0):** give a golem the Lumber Hat, hold the Golem Bell, ring the golem, pick "Set work area", then ring up to five spots (each is the middle of a 9x9 area). Ring the golem, or switch off the bell, to finish early. Check: it chops grown trees in every area, plants a seed where each one stood, carries wood, sap and seeds to its chest, and leaves fruit trees alone. Setting the areas again replaces the old ones.

**Golems come later (0.18.5):** chapter 4 opens after your first Imbuing ritual; every rig needs a Golem Core (ritual: Arcane Alloy on the altar; Woven Cloth, two Essence Crystals and a Slime on the pedestals; 30 essence). Work areas: Straw 3x3, Elderwood 5x5, Stone 7x7, Iron 9x9, Farsighted one ring more. Watched golems walk to each thing, do it, then the item goes.

**Golem life (0.18.0):** golems walk each stop, carry loads to the chest, and when idle amble about their home, hop, wave, look around, nap after 10 pm and greet you with a heart. They switch to the new animation sheets (art list rows 86-90) as soon as those are exported.

**New golem hats (0.17.0):** Miner (10 fiber, 2 copper bars) breaks rocks and boulders in its area (try the farm quarry or the Mountain quarry) and brings stone, ore and gems to a chest. Grass Cutter (25 fiber) cuts grass; half becomes hay in the silos. The Harvest golem now hoes bare ground in its area when nothing is ripe.

**Arcane Workbench (0.16.0):** works like the Cauldron. Every recipe there is one kind of item plus essence (2 Fire Quartz for Ember, 10 Elderwood for the Elderwood Wand); anything needing several items is an Imbuing Altar ritual. Hold the item and use it on the table; it takes the essence from your wand, works for half an hour, then shows a ready bubble. Collect from any tile beside it. If something is missing it says what. With anything else (or a wand, unless the upgrade's parts are all there) it opens the recipe list; picking there decides what a shared part makes.

**More to study (0.15.0):** furnishings painted into the maps (beds, shelves, stoves, benches, lamps, signs) can be scanned, in houses and outdoors. Each different piece counts once.

**Heartstring focus (0.15.3):** buy it in Almanac chapter 5 (5 Insight), make it at the Arcane Workbench (1 Woven Cloth, 10 essence; its first recipe) and use it to learn it. Choose it on the focus wheel and cast at a villager within 8 tiles: 50 essence, once a day. +30 friendship now and +30 the first time you talk to them that day; until bed a heart floats over them, a heart at the screen edge points to them, and a box shows where they are.

Keys: **K** opens the Almanac, **R** (right stick click) chooses a focus while holding a wand.

### Checklist

| # | Try | Expect |
| --- | --- | --- |
| 1 | Visit the Wizard's tower, sleep | His letter with the lens and Almanac |
| 2 | Walk around holding the lens | Swirls in town, forest, mountain, beach, backwoods; faint glimmers without it |
| 3 | Use the lens, study things | Scanner cursor and mini game; Insight; Almanac goals tick |
| 4 | Craft a Twig Wand, hold use within five tiles of a wellspring | Essence flows into the meter; the swirl pops when empty; a new one elsewhere next day |
| 5 | Drop stones by a Hungry wellspring | It eats them and grows |
| 6 | Break mine rocks; use a crystal | Crystals pour into the wand |
| 7 | Cauldron | Every learned recipe makes its item from items plus wand essence |
| 8 | Distiller with jars nearby | Next morning the jars hold liquid of the right colour, with tags |
| 9 | Plant Elderwood and Moonwood seeds; essence bean seeds | Trees grow (shake Elderwood for beans); beans ripen into crystals |
| 10 | Place a golem, give it a job hat, ring it | It works every 10 minutes into chests; area, take and give marks |
| 11 | Workbench: wand upgrade, a focus, a charm; R to choose | Each focus does its job away from wellsprings |
| 12 | Spectacles, boots, locket, ward ring, paving | Wellsprings hands-free; speed; more essence; floor stones |
| 13 | Altar with four pedestals (two tiles out at each corner) and full jars; tap with wand | A half-minute ritual; fix the fallen item and the puff |
| 14 | Empty Wellspring Jar on a wellspring, set it down | Draw from it; feed a Hungry one |
| 15 | Get Murky (Gloom wellsprings, failed rituals) | Haze, house patches; click to wipe; spa washes it off |
| 16 | Trotting Trunk; twin mirrors; self-stirring cauldron; hungry chest | Trunk follows; shared storage; brews overnight; gathers drops |
| 17 | After 8 pm on a visit night | The Hoarder in town sells from a shop |
| 18 | Online co-op on two Decks | Not yet tested: check wellsprings, golems and stations for both players |

## Known limits

- **The Beyond** (chapter 8, Starmetal Staff, Starfall focus) waits for its art.
- **Multiplayer is untested.** Golems, wellsprings and overnight work run on the host.
- Wand upgrades are made at the Arcane Workbench (the plan said at the Wizard).
- Rime slows monsters but does not freeze water to walk on. Mason cycles path styles.
- Golem Bell area marks show only for golems in the current location.
- Balance (costs, drop rates, prices) is a first guess for this play-test to tune.
