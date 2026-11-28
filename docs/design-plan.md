# Stardew Thaumaturge - Design plan (v2)

Drafted 2026-11-28 from the user's brief and updated the same day with their answers to the seven open questions (section 11). Feature-by-feature detail: [research/thaumcraft-inventory.md](research/thaumcraft-inventory.md).

## 1. Brief and pillars

The user's brief: bring the Thaumcraft 4 experience to Stardew Valley. Make a wand, make something that lets you see the magic nodes, drain them to fill the wand, and grow from there into a deep tree of unlocks and golems for automation. Simplify where it helps. Build it the way Stardew Energistics was built: play tested, with a guidebook.

Pillars:

- **Find it, scan it, drain it.** Exploring the valley is how you get stronger.
- **Deep but not fiddly.** Many unlocks, few chores. No pipes, no hidden maths.
- **Junimo golems you can watch.** Automation walks around your farm, early.
- **Feels like Stardew.** Stardew-style names, the Wizard as your mentor, the Junimos as helpers, cozy over grim.
- **Its own identity.** Inspired by Thaumcraft; our own names, art and words.

Blood magic is **not** part of this mod. It may become a separate tie-in mod later.

## 2. Core loop

1. The **Wizard** writes once you have visited the tower. His letter teaches the **Seer's Lens** and the **Almanac** (the guidebook).
2. The lens shows **Wellsprings** around the valley and lets you **scan** things for **Insight** (section 3).
3. Craft a **Wand**. Hold the use button near a wellspring to draw **Essence** into it. Wellsprings refill overnight; draining one dry shrinks it.
4. Spend Insight at the **Study Desk** to unlock Almanac entries.
5. Unlocks give recipes, which need materials and essence, which open new ways to explore. Repeat.

## 3. Scanning mini game

- Using the lens switches to **scan mode**: a cursor that moves like the building placement cursor, drawn as a scanner icon. It works with mouse and with the controller stick (Steam Deck).
- Things under the cursor are highlighted: new (bright) or already scanned (dim). Items, crops, trees, machines, animals, monsters, wellsprings and scenery can be scanned.
- Picking a new thing starts a **short mini game** (a few seconds): motes in the thing's essence colours drift around it; keep the scanner over them and press as the ring closes. Success gives Insight, a clean run gives a bonus, a miss just means try again.
- Proposed details, to tune in play tests: harder for rare things, a setting to skip the mini game, and inventory items scannable from the menu.

## 4. Magic model

**Six primal essences**, matched to vanilla things for scanning and Essence Crystals:

| Essence | Colour | Vanilla sources |
| --- | --- | --- |
| Air | pale yellow | Bat Wing, Fiber, wind-blown places |
| Water | blue | Frozen Tear, Aquamarine, fish |
| Fire | red | Fire Quartz, Coal, lava floors |
| Earth | green | Earth Crystal, stone, crops |
| Light | white-gold | Solar Essence, Quartz |
| Shadow | violet | Void Essence, monster drops |

**Eight compounds**, used in alchemy and imbuing, made by breaking items down: Life, Growth, Beast, Metal, Crystal, Motion, Mind, Magic.

**Wand storage** is per primal. Starting capacity 50 of each; better rods and caps raise capacity and lower costs.

**Insight** is the research currency, one pool per primal, earned mainly from the scanning mini game, plus **Lost Pages** in loot and a little from draining. Research itself is a simple spend at the Study Desk; the mini game lives in scanning.

## 5. Wellsprings

- Each location has spawn points. New ones are rolled when a save starts and slowly through the year; they are saved with the game.
- Each holds a mix of primals that fits the place (Water at the beach, Shadow and Fire deep in the Mines, Earth in Cindersap Forest).
- Season and weather nudge refill (storms boost Air, rain boosts Water).
- Types: **Calm** (normal), **Radiant** (bonus Insight), **Gloom** (strong at night, may draw monsters), **Flickering** (one-time burst), **Greedy** (eats items you drop near it), **Murky** (late game). Strength: Bright, normal, Faint.
- Only visible with the lens or spectacles.

## 6. Progression

Unlocks need both an Almanac entry (Insight) and a gate.

| Tier | When | Gate | Opens |
| --- | --- | --- | --- |
| T1 Sight | Spring Y1 | Visit the Wizard's tower | Lens, Almanac, scanning mini game |
| T2 Wand | late Spring Y1 | 15 things scanned | Wand, draining, Study Desk, Essence Crystals |
| T3 Alchemy and growing | Summer Y1 | Mines 40, Wizard 2 hearts | Cauldron, materials, new trees and plants |
| T4 Junimo golems | Summer Y1 | A Community Center bundle done (Joja route: Wizard 3 hearts) | Golem Bell, rigs and jobs |
| T5 Artifice | Fall Y1 | Mines 80, Wizard 4 hearts | Arcane Workbench, rods, caps, foci, Spectacles |
| T6 Imbuing | Winter Y1 | Mines 120, Wizard 5 hearts | Imbuing Altar, Distiller, jars, empowered tools, Iron rig, upgrades |
| T7 Deep magic | Year 2 | Skull Cavern 25, Wizard 7 hearts | Bottled wellsprings, Murk, mirrors, Infused Seeds |
| T8 The Beyond | Year 2-3 | Ginger Island volcano | Endgame realm, Starmetal, boss |

## 7. Junimo golems

A golem is a **tiny wooden or stone exo-suit that a Junimo climbs into and drives**. You build the rig (the **body**), slot in a **job** (core) and later **upgrades**; a Junimo moves in and gets to work. It has a home tile, works an area you mark with the Golem Bell, and delivers into chests you mark. It walks there and back, so placement matters.

| Body | Speed | Carries | Upgrade slots | Unlock |
| --- | --- | --- | --- | --- |
| Straw | fast | 1 stack | 0 | T4 |
| Wood | medium | 2 | 1 | T4 |
| Clay | medium | 3 | 1 (waters faster) | T4 |
| Stone | slow | 6 | 1 | T4 |
| Iron | medium | 9 | 2 | T6 |

Jobs: **Gather, Harvest, Water, Porter** (move and sort between chests) first, then **Lumber, Rancher, Tender** (machines) in the same milestone; **Guard** and **Fisher** later. Upgrade slots stay empty until upgrades arrive at T6.

## 8. Murk (warp and taint, made gentle)

- Some magic leaves **Murk** behind: failed rituals, gloomy wellsprings, the deepest research.
- On the farmer it is a **tiny debuff with a visual** (a faint purple haze). It never costs items or health.
- It can **spread a little inside your house** as dusty violet patches. Slow, capped, never blocks doors or damages furniture, and you wipe a patch with one swing or click.
- **Soaking in the spa** at the Bath House in town washes it off you.
- It never touches crops or animals. A setting turns it off.

## 9. Content (draft names; recipes tuned in play tests)

| Group | Items |
| --- | --- |
| Basics | Seer's Lens, Almanac, Study Desk, Lost Page, 6 Essence Crystals |
| Wand | Wand; rods: Wood, Elderwood, Moonwood, Gale, Tide, Ember, Stone; caps: Copper, Gold, Iridium, Starmetal; Charging Pedestal, Essence Locket |
| Foci | Ember, Rime, Spark, Delve; later Mason, Blink, Primal |
| Alchemy | Cauldron, Witchlight, Bright Coal, Arcane Alloy, Woven Cloth, Distiller, Essence Jar, Self-Stirring Cauldron |
| Growing | Elderwood and Moonwood trees, Cinder Flower, Shimmer Leaf, later Infused Seeds |
| Golems | Golem Bell; rigs: Straw, Wood, Clay, Stone, Iron; jobs: Gather, Harvest, Water, Porter, Lumber, Rancher, Tender, Guard, Fisher; 6 upgrades; hats |
| Artifice and imbuing | Arcane Workbench, Imbuing Altar, Imbuing Pedestal, Seer's Spectacles, Wayfarer Boots, Ward Ring, Arcane Lamp, Growth Lamp, Fertility Lamp, Ember Forge, Hungry Chest, Trotting Trunk, Twin Mirrors, Swift Paving, Warding Paving |
| Deep magic | Bottled Wellspring, Anchor Stone, Clearbloom |
| Endgame | Beyond Gate, Starmetal, Staff |

**The Almanac** works like the Tinkerer's Journal: opened by item or hotkey, one chapter per tier, goals that tick off per player with live recipes and unlock conditions, and a thank-you letter with a small gift per chapter. It also holds the research tree. All letters and pages are original writing.

**Multiplayer, settings, other pack mods**

- Host decides everything shared (wellsprings, golems, altars). Research, Insight and wand charge are **per player**; a setting can share research.
- Settings menu (and Generic Mod Config Menu): drain speed, research cost, skip the scanning mini game, tier gates on/off, Murk on/off, golem limit.
- **Test mode** (off by default): free items, fill wand, unlock tiers.
- **Mod Master** waters and pets; golem jobs that do the same matter when those tweaks are off. **Energistics**: golems can deliver into linked chests with no extra work. **Fisherman**: the fishing golem never opens the minigame. **Food Time** and **Baddies**: check for overlap as they grow.

## 10. Roadmap

Each milestone is playable from a fresh save, adds its Almanac chapter and ships with play-test scenarios.

| M | Name | Done when |
| --- | --- | --- |
| M0 | Foundations | Core contracts, placeholder art, test mode and self-test run on PC and Decks |
| M1 | Sight | Wizard's letter arrives; lens shows wellsprings; the scanning mini game gives Insight; Almanac opens |
| M2 | Wand | Wand drains wellsprings; they refill; Study Desk unlocks an entry |
| M3 | Alchemy and growing | Cauldron makes its first recipes; Elderwood and Moonwood grow |
| M4 | Junimo golems | Harvest golem and Porter fill a chest for a week untouched |
| M5 | Artifice | Workbench builds a better wand; four foci work in the Mines |
| M6 | Imbuing | Altar ritual makes an empowered tool; jars feed it; golem upgrades |
| M7 | Deep magic | A bottled wellspring charges a wand at home; Murk spreads gently and the spa clears it |
| M8 | The Beyond and release | Boss beaten; two Decks finish an online co-op test; Nexus page |

**The first pass is M0 to M4**: sight, wand, alchemy and Junimo golems. M5-M8 follow as updates. Every push already reaches the Steam Decks, so each milestone can be played as it lands.

**Art:** [art-asset-list.md](art-asset-list.md), grouped by milestone. Code uses placeholders until files land in `artwork/exports/`.

## 11. Decisions

| # | Question | User's answer (2026-11-28) |
| --- | --- | --- |
| 1 | Names | Our own, Stardew-style |
| 2 | Research puzzle | Make **scanning** a mini game, with a build-style cursor drawn as a scanner. (Claude's reading: research stays a simple spend) |
| 3 | Warp and taint | Tiny, maybe visual; the town spa cleans it; may spread in the house, gently and easy to clean |
| 4 | Golems | Unlocked with the "Juno mod"; a golem is a little exo-suit a Junimo drives. (Claude's reading: "Juno" means Junimo, and the gate is the Junimos appearing. To be confirmed) |
| 5 | Blood magic | Not in this mod; maybe a tie-in mod later |
| 6 | New trees and plants | Yes |
| 7 | First release | Golems must be part of the first pass |

## 12. Credits and limits

Inspired by Thaumcraft by Azanor. Not affiliated with or endorsed by its author. No code, art, sounds or text from it is used. This repo is public.
