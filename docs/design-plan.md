# Stardew Thaumaturge - Design plan (v3)

Updated 2026-11-28 with the user's second round of feedback: make it simpler and more Stardew, wellsprings respawn instead of refilling, and go deeper. Background on the original mod: [research/thaumcraft-inventory.md](research/thaumcraft-inventory.md). Numbers are starting points to tune in play tests.

## 1. Brief and pillars

Bring the Thaumcraft 4 experience to Stardew Valley: a wand, a lens that shows magic nodes, draining them, a deep tree of unlocks and golems for automation. Play tested, with a guidebook. Blood magic is not part of this mod (maybe a tie-in later).

- **Hunt, drain, move on.** Every day there is a reason to go exploring.
- **Stardew simple.** One research currency, six essences, items you already know, machines that work overnight, upgrades that work like tool upgrades.
- **Deep through many small discoveries,** not through fiddly systems. No pipes, no compound elements, no puzzle maths.
- **Junimo golems you can watch.**
- **Our own Stardew-style names, art and words.**

## 2. A day as a thaumaturge

Check the golems, put something in the Distiller, then go looking: hold the Seer's Lens, spot a wellspring glowing past the trees, drain it dry so another appears somewhere new, scan the odd thing you have never seen, and spend what you learned in the Almanac that evening.

## 3. Wellsprings

**Rules**

- Wellsprings **do not refill**. Each holds a fixed amount.
- Drain one completely and it pops. A **new one appears somewhere else** the next morning.
- A partly drained wellspring stays as it is, so finishing it is what brings the next one.
- If your wand is already full of an essence, the extra turns into a little Insight, so you can always finish a wellspring.
- **Spawns are spread evenly.** The world is split into areas (farm surroundings, town, forest, mountain, beach, desert, island, mines). A new wellspring goes to the area with the fewest, at least a set distance from the others, and not where the last one popped.
- About 12 exist at once (more after unlocking new areas). One mine wellspring waits every 10 floors or so.
- Only the lens (later the Spectacles) shows them. A faint glimmer gives away nearby ones.

**Sizes:** Small (about 20 essence), Medium (50), Large (100).

**Mix:** the place decides. Water at the beach, Earth in the forest, Air on the mountain, Fire and Shadow down the mines, Light in town, plus a random second essence. Rain favours Water spawns, storms Air.

| Type | How common | What it does |
| --- | --- | --- |
| Calm | most | Just essence |
| Radiant | rare | Gives Insight as you drain it |
| Gloom | uncommon | Out at night; rich in Shadow; may draw a monster |
| Flickering | uncommon | Large, but gone after one day |
| **Hungry** | rare | **Eats things.** Pulls in dropped items, forage, weeds and loose stones nearby, and grows as it eats. The only wellspring that gains essence. Drop it something valuable for a bigger reward. Never eats crops, chests, machines or people |
| Murky | late | Rich, but leaves Murk on you |

## 4. Essences, Insight and scanning

**Six essences**, and no others: Air (pale yellow), Water (blue), Fire (red), Earth (green), Light (white-gold), Shadow (violet). The wand holds each separately.

**Insight** is one number, earned mainly by scanning.

**Scanning mini game.** The lens switches to scan mode: a scanner-shaped cursor that moves like the building cursor (mouse or controller). Things never scanned shine. Pick one, then for a few seconds keep the scanner on the drifting motes and press as the ring closes. Success gives Insight (more for rarer things), a clean run gives a bonus, a miss just lets you try again. A setting skips the game.

| Scan group | Examples | Insight each |
| --- | --- | --- |
| Everyday | weeds, stone, common crops and forage | 1 |
| Valley | trees, machines, buildings, fish, gems | 2 |
| Creatures | farm animals, monsters, villagers' pets | 3 |
| Wonders | wellspring types, artifacts, legendary fish, odd scenery | 5 |

The Almanac keeps a **scan collection** with pages to fill, like the shipping and fishing collections, with small rewards for completing a page.

## 5. The wand

- Upgraded **like a tool**: Twig Wand, Elderwood Wand, Moonwood Wand, Starmetal Staff. Each needs materials, essence and two nights at the Wizard. No separate caps.

| Wand | Holds of each | Extra |
| --- | --- | --- |
| Twig | 25 | |
| Elderwood | 75 | Drains 50% faster |
| Moonwood | 150 | Drains twice as fast; 2 focus upgrade slots |
| Starmetal Staff | 300 | Drains from 3 tiles away |

- **Foci** change what the wand does. Switch with the focus wheel. Each can take **upgrades**: Stronger, Thrifty, Wider, Lucky.

| Focus | Uses | Does |
| --- | --- | --- |
| Ember | Fire | Flame burst at monsters; clears weeds |
| Rime | Water | Slows monsters; freezes water to walk on |
| Spark | Air | Chain lightning; fills Lightning Rods |
| Delve | Earth | Breaks rocks from a distance |
| Bloom | Water, Earth | Waters and grows a patch |
| Lantern | Light | Leaves a floating light |
| Blink | Shadow, Air | Short hop over fences and water |
| Mason | Earth | Swaps floors and paths in an area |
| Starfall (late) | all six | Heavy blast |

## 6. Growing and making

**New trees** (saplings from the Wizard, grow like vanilla trees, can be tapped):

- **Elderwood:** big, gold-flecked; wood for wands and golems. Sometimes grows **Essence Bean pods**.
- **Moonwood:** pale and rare; once grown it may **hold a small wellspring in its branches**, a new one some weeks after you drain it.

**New plants:** Cinder Flower (Fire, summer), Shimmer Leaf (grows near Moonwood; used against Murk), Essence Beans (replant for an essence of your choice, slowly).

**Crystals:** six essence crystals from crystal rocks in the Mines and geodes; nine can be stacked into a decorative cluster.

**Stations**, each working like a vanilla machine:

| Station | Works like | Does |
| --- | --- | --- |
| Cauldron | Crafting table plus wand essence | Alchemy recipes |
| Distiller | Keg | Turns an item into essence crystals overnight |
| Arcane Workbench | Crafting table plus wand essence | Foci and magic gear |
| Imbuing Altar | A big ritual | Item in the middle, ingredients on 4 to 8 pedestals, ready next morning. Untidy rituals add a little Murk |
| Essence Jar | Chest | Stores essence; stations and pedestals draw from jars nearby |
| Charging Pedestal | Machine | Refills your wand from jars |

## 7. Junimo golems

A golem is a **tiny exo-suit that a Junimo climbs into and drives**.

**Bodies**

| Rig | Speed | Carries | Upgrades |
| --- | --- | --- | --- |
| Straw | quick | 1 stack | 0 |
| Elderwood | steady | 3 | 1 |
| Stone | slow | 9 | 1 |
| Iron | slow | 18 | 2 |

**Jobs** are a little hat the Junimo wears, so you can tell them apart at a glance.

| Job hat | Does | Later improvement |
| --- | --- | --- |
| Gather | Picks up forage and loose items into a chest | Collects tapper and fruit tree goods |
| Harvest | Harvests ripe crops | Replants with Clever upgrade |
| Water | Waters crops | Refills pet bowls and slime water |
| Porter | Moves items between marked chests | Sorts into chests that already hold that item |
| Lumber | Chops marked trees | Replants saplings |
| Rancher | Pets, milks, shears, collects | Fills feeders |
| Tender | Empties and refills machines | Chooses the input by your list |
| Guard (later) | Chases off farm monsters, follows you in the Mines | |
| Fisher (later) | Fishes slowly into a chest | |

**Golem Bell:** ring a golem to select it, then mark its home, work area, take-from chest and give-to chest. Ring again to pick it up with everything kept. Marks show while you hold the bell.

**Upgrades** (one per essence): Swift (Air), Strong backpack (Earth), Fierce (Fire), Far-sighted (Water), Clever (Light: filters, replanting), Sturdy (Shadow).

**Getting them:** unlocked when the Junimos appear (one Community Center bundle; on the Joja route, 3 hearts with the Wizard). Golems never trample crops or block doors.

## 8. Murk

A gentle stand-in for warp and taint. A faint purple haze and a tiny debuff on you, from gloomy or murky wellsprings and untidy rituals. It can spread a little **inside your house** as dusty patches: slow, capped, wiped with one swing. A soak in the town spa washes it off you. Shimmer Leaf blooms tidy patches by themselves. Never touches crops, animals or items. Can be switched off.

## 9. The Almanac

The guidebook and the research tree in one, like the Tinkerer's Journal: chapters, goals that tick off per player, live recipes, a thank-you letter and gift per chapter. Each entry is bought with **Insight** once its chapter is open. Costs in brackets.

| Chapter (opens) | Entries |
| --- | --- |
| **1. First Sight** (visit the Wizard) | Seer's Lens (free), Scanning (free), Wellsprings (free), Wellspring types (5), Lost Pages (5) |
| **2. The Wand** (15 things scanned) | Twig Wand (5), Quick Draw: faster draining (10), Essence Crystals (5), Glimmer Sense: hints at nearby wellsprings (10) |
| **3. Cauldron and Garden** (Mines 40, Wizard 2 hearts) | Cauldron (10), Witchlight (5), Bright Coal (5), Arcane Alloy (10), Woven Cloth (10), Elderwood (10), Cinder Flower (5), Transmute bars (15), Ore doubling (20), Copy materials: clay, slime, fibre (15), Distiller (15), Essence Jar (10), Hungry Chest (10) |
| **4. Junimo Helpers** (Junimos appear) | Golem Bell and Straw rig (10), Gather (5), Harvest (10), Porter (10), Water (10), Elderwood rig (15), Lumber (10), Rancher (15), Tender (15), Stone rig (20), Golem hats (5) |
| **5. Artifice** (Mines 80, Wizard 4 hearts) | Arcane Workbench (15), Elderwood Wand (20), Ember, Rime, Delve, Spark, Lantern, Bloom foci (10 each), Focus upgrades (20), Seer's Spectacles (15), Wayfarer Boots (15), Essence Locket (15), Charging Pedestal (15), Swift and Warding paving (5 each), Arcane Lamp (10) |
| **6. Imbuing** (Mines 120, Wizard 5 hearts) | Imbuing Altar (25), Moonwood (20), Empowered axe, pickaxe, hoe, can, sword (15 each), Extra enchants (20), Ward Ring (20), Growth and Fertility Lamps (15 each), Iron rig (25), Golem upgrades (20), Guard and Fisher (20), Trotting Trunk (25) |
| **7. Deep Magic** (Skull Cavern 25, Wizard 7 hearts) | Moonwood Wand (30), Blink and Mason foci (15 each), Bottled Wellspring (30), Twin Mirrors (25), Self-Stirring Cauldron (25), Murk lore and Shimmer Leaf (10), Essence Beans (20), The Hoarder, a night trader (15) |
| **8. The Beyond** (Ginger Island volcano) | Beyond Gate (40), Starmetal (30), Starmetal Staff (40), Starfall focus (40), the boss |

**Empowered tools** add one power to your own iridium tool: the axe fells a whole tree and pulls the drops to you; the pickaxe hints at ore and gems in rocks; the hoe tills a wide patch; the watering can keeps soil wet two days; the sword pushes monsters back with a gust.

**Bottled Wellspring:** catch a wellspring and set it on the farm. It still does not refill, except a Hungry one, which you can keep fed with spare items as a home supply.

**Lost Pages** turn up in chests, fishing treasure, trash cans and artifact spots and give free Insight.

## 10. Multiplayer, settings, other pack mods

- Wellsprings, golems and stations are shared and run by the host. Insight, unlocks and wand essence are per player (a setting can share research).
- Settings: drain speed, wellspring count, research cost, skip scanning game, tier gates, Murk on/off, golem limit. **Test mode** (off by default).
- Mod Master already waters and pets; golem jobs that overlap matter when those tweaks are off. Golems can deliver into Energistics chests. The Fisher golem never opens Fisherman's minigame.

## 11. Roadmap

| M | Name | Done when |
| --- | --- | --- |
| M0 | Foundations | Core rules, placeholder art, test mode and self-test run on PC and Decks |
| M1 | Sight | Lens shows wellsprings; scanning game gives Insight; Almanac chapter 1 |
| M2 | Wand | Draining a wellspring dry makes a new one appear elsewhere; spread stays even over a season |
| M3 | Cauldron and Garden | First recipes, Distiller and jars work; Elderwood grows |
| M4 | Junimo golems | Harvest golem and Porter fill a chest for a week untouched |
| M5 | Artifice | Wand upgrade and four foci |
| M6 | Imbuing | An empowered tool; golem upgrades |
| M7 | Deep magic | Bottled Hungry wellspring at home; Murk and the spa |
| M8 | The Beyond and release | Boss beaten; two Decks pass online co-op; Nexus page |

**First pass: M0 to M4.** Art: [art-asset-list.md](art-asset-list.md). Build details: [implementation-plan.md](implementation-plan.md).

## 12. Decisions and proposals

**Said by the user (2026-11-28):** own Stardew-style names; scanning is a mini game with a build-style scanner cursor; warp and taint tiny, maybe visual, washed off at the spa, gentle spread in the house; golems are exo-suits Junimos drive, in the first pass; no blood magic; new trees and plants; simplify to be more Stardew; wellsprings do not refill but respawn randomly, evenly spread; Hungry ones eat things; go deeper.

**Claude's proposals in v3, please check:**

1. "Juno mod" read as Junimo: golems unlock when the Junimos appear.
2. Hungry wellsprings are the one exception to "no refill": eating makes them grow.
3. Cut to simplify: the eight compound essences, wand caps, the Study Desk (buy research in the Almanac), the clay golem, node preserving and stabilising, altar symmetry maths.
4. Overflow essence becomes Insight, so a full wand never blocks a respawn.
5. Job hats on the Junimos instead of carved golem cores.

## 13. Credits and limits

Inspired by Thaumcraft by Azanor. Not affiliated with or endorsed by its author. No code, art, sounds or text from it is used. This repo is public.
