# M1 Sight: how to try it

The in-game play-test (`deploy\selftest.bat`) covers this automatically: it loads your latest save, never saves, and leaves a report and screenshots in `%LOCALAPPDATA%\StardewThaumaturge\selftestesults`.

## By hand

| # | Do this | Expect |
| --- | --- | --- |
| 1 | On a save where you have been inside the Wizard's tower, sleep one night | The Wizard's letter with the Seer's Lens and the Almanac |
| 2 | Hold the lens and walk around town, forest, mountain and beach | Floating swirls (wellsprings). Without the lens, a nearby one only glimmers |
| 3 | Use the lens (click, or the X/A button) | Scan mode: a scanner cursor you move with the mouse or left stick |
| 4 | Point at something new and press | The mini game: keep the scanner on the motes, press as the ring closes, three times |
| 5 | Press K, or use the Almanac | Chapter 1, Insight, goals ticking off; buy "Kinds of wellspring" for 5 Insight |

Short cut for testing: set `"TestMode": true` in `Mods/StardewThaumaturge/config.json`, then type `thaum_give` in the SMAPI console.

Not built yet: draining wellsprings (that needs the wand, milestone 2).
