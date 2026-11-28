# Stardew Thaumaturge - Design plan (v1 draft, not yet approved)

Drafted 2026-11-28 from the user's brief. Nothing here is final until the user approves it; the open choices are in section 11 and use Claude's recommendation until then. Feature-by-feature detail: [research/thaumcraft-inventory.md](research/thaumcraft-inventory.md).

## 1. Brief and pillars

The user's brief: bring the Thaumcraft 4 experience to Stardew Valley. Make a wand, make something that lets you see the magic nodes, drain them to fill the wand, and grow from there into a deep tree of unlocks, golems for automation and add-on branches such as blood magic. Simplify where it helps. Build it the way Stardew Energistics was built: play tested, with a guidebook.

Pillars:

- **Find it, drain it, study it.** Exploring the valley is how you get stronger.
- **Deep but not fiddly.** Many unlocks, few chores. No pipes, no hidden maths.
- **Golems you can watch.** Automation walks around your farm.
- **Feels like Stardew.** Vanilla ingredients where possible, the Wizard as your mentor, cozy over grim.
- **Its own identity.** Inspired by Thaumcraft; our own names, art and words.

## 2. Core loop

1. The **Wizard** writes once you have visited the tower. His letter teaches the **Seer's Lens** and the **Almanac** (the guidebook).
2. Holding the lens shows **Wellsprings** floating around the valley and lets you **scan** items, machines, crops and monsters for **Insight**.
3. Craft a **Wand**. Hold the use button near a wellspring to draw **Essence** into it. Wellsprings refill overnight; draining one dry shrinks it.
4. Spend Insight at the **Study Desk** to unlock Almanac entries.
5. Unlocks give recipes, which need materials and essence, which open new ways to explore. Repeat.

## 3. Magic model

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

**Insight** is the research currency, one pool per primal, earned by scanning things for the first time, from **Lost Pages** in loot, and a little from draining.

## 4. Wellsprings

- Each location has spawn points. New ones are rolled when a save starts and slowly through the year; they are saved with the game.
- Each holds a mix of primals that fits the place (Water at the beach, Shadow and Fire deep in the Mines, Earth in Cindersap Forest).
- Season and weather nudge refill (storms boost Air, rain boosts Water).
- Types: **Calm** (normal), **Radiant** (bonus Insight), **Gloom** (strong at night, may draw monsters), **Flickering** (one-time burst), **Greedy** (eats items you drop near it), **Blighted** (late game). Strength: Bright, normal, Faint.
- Only visible with the lens or spectacles.

## 5. Progression

Unlocks need both an Almanac entry (Insight) and a gate, so the pace spreads over two years like Energistics.

| Tier | When | Gate | Opens |
| --- | --- | --- | --- |
| T1 Sight | Spring Y1 | Visit the Wizard's tower | Lens, Almanac, scanning |
| T2 Wand | late Spring Y1 | 25 things scanned | Wand, draining, Study Desk, Essence Crystals |
| T3 Alchemy | Summer Y1 | Mines 40, Wizard 2 hearts | Cauldron, materials, transmutation |
| T4 Artifice | Fall Y1 | Mines 80, Wizard 4 hearts | Arcane Workbench, rods, caps, foci, Spectacles |
| T5 Imbuing | Winter Y1 | Mines 120, Wizard 5 hearts | Imbuing Altar, Distiller, jars, empowered tools |
| T6 Golems | Spring Y2 | Altar used 3 times | Golem Bell, golem bodies and cores |
| T7 Deep magic | Summer Y2 | Skull Cavern 25, Wizard 7 hearts | Bottled wellsprings, Unease, Blight, mirrors |
| T8 Vital Arts | Fall Y2 | Wizard 8 hearts, combat level 6 | Heart Altar, orbs, charms, rituals, Infused Seeds |
| T9 The Beyond | Year 3 | Ginger Island volcano, earlier tiers done | Endgame realm, Starmetal, boss |

Golems are what many players come for, so the T6 gate is an open question (section 11).

## 6. Content (draft names; recipes tuned in play tests)

| Group | Items |
| --- | --- |
| Basics | Seer's Lens, Almanac, Study Desk, Lost Page, 6 Essence Crystals |
| Wand | Wand; rods: Wood, Elderwood, Moonwood, Gale, Tide, Ember, Stone; caps: Copper, Gold, Iridium, Starmetal; Charging Pedestal, Essence Locket |
| Foci | Ember, Rime, Spark, Delve; later Mason, Blink, Primal |
| Alchemy | Cauldron, Witchlight, Bright Coal, Arcane Alloy, Woven Cloth, Calming Salts, Distiller, Essence Jar, Self-Stirring Cauldron |
| Artifice | Arcane Workbench, Imbuing Altar, Imbuing Pedestal, Seer's Spectacles, Wayfarer Boots, Ward Ring, Arcane Lamp, Growth Lamp, Fertility Lamp, Ember Forge, Hungry Chest, Trotting Trunk, Twin Mirrors, Swift Paving, Warding Paving |
| Golems | Golem Bell; bodies: Straw, Wood, Clay, Stone, Iron; cores: Gather, Harvest, Water, Porter, Tender, Lumber, Rancher, Guard, Fisher; 6 upgrades; hats |
| Deep magic | Bottled Wellspring, Anchor Stone, Clearbloom |
| Vital Arts | Heart Altar, 3 Rune Stones, 3 Heart Orbs, 3 Slates, 6 charms, Ritual Stone |
| Endgame | Beyond Gate, Starmetal, Staff |

### Golems in more detail

A golem is built from a **body** (how fast, how much it carries, how many upgrades), a **core** (its job) and optional **upgrades**. It lives at a home tile, works an area you mark with the bell, and delivers into chests you mark. It walks there and back, so placement matters.

| Body | Speed | Carries | Upgrade slots | Unlock |
| --- | --- | --- | --- | --- |
| Straw | fast | 1 stack | 0 | T6 |
| Wood | medium | 2 | 1 | T6 |
| Clay | medium | 3 | 1 (waters faster) | T6 |
| Stone | slow | 6 | 1 | T6 |
| Iron | medium | 9 | 2 | T7 |

## 7. The Almanac (guidebook) and Wizard letters

Same pattern as the Tinkerer's Journal: opened by item or hotkey, one chapter per tier, goals that tick off per player with live recipes and unlock conditions, and a thank-you letter with a small gift per chapter. It also holds the research tree, so there is one book for everything. All letters and pages are original writing.

## 8. Multiplayer, settings, other pack mods

- Host decides everything shared (wellsprings, golems, altars). Research, Insight and wand charge are **per player**; a setting can share research.
- Settings menu (and Generic Mod Config Menu): drain speed, research cost, tier gates on/off, Unease on/off, Blight on/off, golem limit.
- **Test mode** (off by default): free items, fill wand, unlock tiers.
- **Mod Master** waters and pets; golems that do the same are still worth it when those tweaks are off. **Food Time** changes health and energy, so Vital Arts costs are percentages. **Energistics**: golems can deliver into linked chests with no extra work. **Fisherman**: the fishing golem never opens the minigame. **Baddies**: check monster overlap once its concept exists.

## 9. Roadmap

Each milestone is playable from a fresh save, adds its Almanac chapter and ships with play-test scenarios.

| M | Name | Done when |
| --- | --- | --- |
| M0 | Foundations | Core contracts, placeholder art, test mode and self-test run on PC and Decks |
| M1 | Sight | Wizard's letter arrives; lens shows wellsprings; scanning gives Insight; Almanac opens |
| M2 | Wand | Wand drains wellsprings; they refill; Study Desk unlocks an entry |
| M3 | Alchemy | Cauldron breaks items into essences and makes 10 recipes |
| M4 | Artifice | Workbench builds a better wand; four foci work in the Mines |
| M5 | Imbuing | Altar ritual makes an empowered tool; jars feed it |
| M6 | Golems | Harvest golem and Porter fill a chest for a week untouched |
| M7 | Deep magic | A bottled wellspring charges a wand at home; Unease and Blight work and can be off |
| M8 | Vital Arts | Heart Altar tier 3; one ritual and one charm run; Infused Seeds grow |
| M9 | The Beyond and release | Boss beaten; two Decks finish an online co-op test; Nexus page |

**First release can stop after M6** (the core Thaumcraft experience), with M7-M9 as updates.

## 10. Art

[art-asset-list.md](art-asset-list.md), grouped by milestone so art can be made while code is written. Code uses placeholders until files land in `artwork/exports/`.

## 11. Open choices for the user

| # | Question | Claude's recommendation |
| --- | --- | --- |
| 1 | Our own names (Wellspring, Almanac, Seer's Lens) or Thaumcraft's (aura node, Thaumonomicon)? | Our own, as with Energistics. Copying names, art or text from another mod isn't something we'll do |
| 2 | Research: simple spend-Insight, or a puzzle like the original's? | Spend Insight; optional short puzzle for a discount (M4) |
| 3 | Unease and Blight (warp and taint)? | In, gentle, can be switched off, never destroys crops |
| 4 | Golems late (T6, Year 2) or early? | Allow a Straw golem from late Year 1 if you want them sooner; plan currently says T6 |
| 5 | Vital Arts tone: blood, or hearts and lifeforce? | Hearts and lifeforce, to fit Stardew |
| 6 | New trees and plants, or vanilla resources only? | A few new ones (Elderwood, Moonwood, two flowers); everything else vanilla |
| 7 | First release after M6, or wait for everything? | After M6 |

## 12. Credits and limits

Inspired by Thaumcraft by Azanor and Blood Magic by WayofTime. Not affiliated with or endorsed by them. No code, art, sounds or text from either is used. This repo is public.
