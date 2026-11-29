# Full feature play-test

Version 0.7.0: everything in the design except The Beyond (chapter 8), whose art is not drawn yet.

## Automatic

`deploy\selftest.bat` builds the mod, starts Stardew with only this mod, loads your latest save (never saved), plays 129 checks across every feature and writes a report and screenshots to `%LOCALAPPDATA%\StardewThaumaturge\selftest\results`. Close the game first.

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
