# Feature inventory: Thaumcraft 4 and friends

Researched 2026-11-28. This is reference material for what the original does and what we do with each part. The design itself is in [design-plan.md](../design-plan.md).

**Verdicts:** **Keep** (same idea), **Simplify**, **Merge** (folded into something else), **Later** (after the first release), **Cut**. Milestones M1-M8 are defined in the design plan.

## How sure we are

| Area | Source | Confidence |
| --- | --- | --- |
| Research entry names (199), aspects (48), foci, caps, rods, golem cores, upgrades and accessories | Thaumcraft 4.2 language file in [GTNH-Translations](https://github.com/GTNewHorizons/GTNH-Translations) | High for names |
| Aura nodes, wand building, infusion, warp | [FTB Wiki](https://ftbwiki.org/Thaumcraft_4) | Good, some pages only partly read |
| Blood Magic altar, orbs, sigils, rituals | [FTB Wiki](https://ftbwiki.org/Blood_Magic) | Good |
| Thaumic Tinkerer 2, Forbidden Magic | FTB Wiki | Good, short pages |
| Golem materials and cores, research, nodes, infusion, warp, plants | The mod's own in-game guide text, in the same translation file (2026-11-28, second pass) | Good; GTNH may have changed small numbers |
| Other add-ons, crucible and essentia details | Claude's own knowledge, not checked | Check before relying on a detail |

**About code:** Thaumcraft 4 is closed source (all rights reserved, by Azanor), so we did not read or decompile its code. Blood Magic's repository is public (CC BY 4.0 on its current branch). We copy ideas and rules only: no code, art, sounds or text from either, and our own Stardew-style names for things.

## 1. Basics and the world

| Thaumcraft feature | What it does | Verdict | In Thaumaturge | M |
| --- | --- | --- | --- | --- |
| Thaumonomicon | The in-game book of everything you can research | Keep | **The Almanac**: guidebook plus research tree, like the Tinkerer's Journal | 1 |
| Aspects (6 primal, 42 compound) | Every item is made of aspects | Simplify | Six essences only | 1 |
| Thaumometer | Scan blocks, items and creatures to learn their aspects | Keep | **Scan mode** on the Seer's Lens, with a short mini game | 1 |
| Goggles of Revealing | See aura nodes, get a vis discount | Keep | **Seer's Lens** (first), later **Seer's Spectacles** (worn hat) | 1, 5 |
| Aura nodes | Floating pools of magic you drain with a wand | Keep | **Wellsprings** | 1-2 |
| Node types: Normal, Pure, Dark, Unstable, Hungry, Tainted | Different behaviour and rewards | Keep | Calm, Radiant, Gloom, Flickering, Greedy, Murky | 1, 7 |
| Brightness: Bright, Pale, Fading | Bigger or slower recharge | Simplify | Three sizes: small, medium, large | 1 |
| Node recharge and draining | Nodes slowly refill; draining one empty can damage it | Change | No refill: a drained wellspring pops and a new one spawns elsewhere | 2 |
| Nodes feeding on each other | Big nodes eat small ones | Cut | Too fiddly | |
| Node Tapping I/II, Node Preserver | Drain faster; never empty a node | Simplify | Faster draining only; you want to empty them | 2 |
| Node in a Jar | Carry a node home; it stops recharging | Keep | **Wellspring Jar**: capture, place and use | 6 |
| Node stabilizers, transducer, energized nodes | Industrialise nodes for constant power | Cut | A fed Hungry wellspring in a bottle is the home supply | |
| Ores and crystal shards | Six elemental crystals found underground | Keep | **Essence Crystals** from Mine rocks and geodes | 1-2 |
| Greatwood and Silverwood trees | Magic woods for wands | Keep | **Elderwood** and **Moonwood** saplings (Wizard's mail) | 5 |
| Cinderpearl, Shimmerleaf | Magic plants | Simplify | Two forageables | 3 |
| Structures (obelisks, totems, mounds) | World generation with nodes and loot | Later | Hand-placed ruins on vanilla maps | 7 |
| Wisps | Hostile floating sparks that drop essence | Later | Mine monster | 7 |
| Pech | Goblin traders | Later | A night trader | 7 |
| Thaumium, enchanted fabric, tallow | Basic magic materials | Simplify | **Arcane Alloy**, **Woven Cloth** | 3 |
| Phial, jars, tables, item grate, hungry chest | Containers and furniture | Simplify | Essence Jar; Hungry Chest kept; the rest cut | 3 |

## 2. Research

| Thaumcraft feature | What it does | Verdict | In Thaumaturge | M |
| --- | --- | --- | --- | --- |
| Scanning for research points | Points per aspect from new things | Keep | Scan anything once for **Insight** | 1 |
| Research table hex puzzle | Connect aspects on a hex grid to finish a note | Simplify | Buy entries in the Almanac with Insight; the mini game moved to scanning | 2 |
| Research notes, Knowledge Fragments | Paper discoveries, found in loot | Simplify | **Lost Pages** from chests, artifacts and trash give free Insight | 2 |
| Research Expertise and Mastery, duplication, deconstruction table | Cheaper research, copying, salvage | Simplify | One perk for cheaper research | 5 |
| Category tabs and hidden research | Six tabs, some secret | Keep | Six Almanac chapters plus hidden entries | 1+ |

## 3. Wands (Thaumaturgy)

| Thaumcraft feature | What it does | Verdict | In Thaumaturge | M |
| --- | --- | --- | --- | --- |
| Wand = 2 caps + 1 rod | Rod sets capacity, cap sets discount | Simplify | Four wand tiers, upgraded like tools; no caps | 2, 5 |
| Rods: Wood, Greatwood, Silverwood, Obsidian, Bone, Blaze, Ice, Quartz, Reed | Capacity and a perk that slowly refills one element | Simplify | Twig, Elderwood, Moonwood | 5 |
| Caps: Iron, Gold, Copper, Silver, Thaumium, Void | Discounts | Cut | | |
| Sceptres | Craft-only wand with a bigger buffer | Cut | | |
| Staves (and Staff of the Primal) | Huge late wands | Later | One **Staff** | 8 |
| Wand Recharge Pedestal, Compound Focus, Vis Charging Relay | Charge wands at home | Keep | **Charging Pedestal** | 5, 7 |
| Vis Amulet (Vis Storage) | Extra vis | Keep | **Essence Locket** trinket | 5 |
| Harnessing Vis, Focal Manipulator | Vis network; focus upgrades | Simplify | Upgrades at the Arcane Workbench | 5 |
| Focus Pouch | Swap foci quickly | Keep | Focus wheel on the wand, no extra item | 5 |
| Focus: Fire | Flame stream | Keep | **Ember**: damage, burns weeds | 5 |
| Focus: Frost | Ice shots | Keep | **Rime**: slows monsters, freezes water to stand on | 5 |
| Focus: Shock | Lightning | Keep | **Spark**: chain damage, charges Lightning Rods | 5 |
| Focus: Excavation | Mines at range | Keep | **Delve**: break rocks at range | 5 |
| Focus: Equal Trade | Swaps blocks | Simplify | **Mason**: swap floors and paths in an area | 7 |
| Focus: Portable Hole | Temporary tunnel | Simplify | **Blink**: short hop over fences and water | 7 |
| Focus: Warding | Unbreakable blocks | Cut | Mod Master already stops fence decay | |
| Focus: Nine Hells | Summons fire bats | Later | | |
| Focus: Pech's Curse | Poison | Cut | | |
| Focus: Primal | Unstable explosive blasts | Later | Endgame focus | 8 |
| Focus upgrades (21: Potency, Frugal, Treasure, Enlarge, Extend, Architect and per-focus) | Branching upgrades | Simplify | Potency, Frugal, Reach, Treasure + one special each | 5 |

## 4. Alchemy

| Thaumcraft feature | What it does | Verdict | In Thaumaturge | M |
| --- | --- | --- | --- | --- |
| Crucible | Boil items into aspects, toss a catalyst in to transmute | Keep | **Cauldron** | 3 |
| Nitor, Alumentum | Floating light; super fuel | Keep | **Witchlight**; **Bright Coal** | 3 |
| Metal transmutation and purification (11 entries) | Turn nuggets into more metal; more bars from ore | Simplify | Bar transmutation and ore doubling, vanilla metals only | 3 |
| Alchemical duplication and manufacture, entropic processing | Copy common materials, convert junk | Simplify | A small recipe list (cloth, slime, clay, fertiliser) | 3 |
| Essentia distillation: furnace, alembics, jars, labels | Industrial essence storage | Simplify | **Distiller** machine fills **Essence Jars** | 6 |
| Tubes, filters, centrifuge, reservoir, crystallisation | Pipe network for essence | Cut | Jars within range are used directly; no pipes | |
| Void Jar | Destroys overflow | Merge | A toggle on the jar | 6 |
| Thaumatorium | Auto-alchemy | Keep | **Self-Stirring Cauldron** | 7 |
| Advanced Alchemical Furnace | Faster distilling | Later | | 7 |
| Bath salts, Arcane Spa, sanitising soap | Remove warp | Simplify | A soak in the town spa (Bath House) | 7 |
| Liquid Death, Bottled Taint | Hostile fluids | Cut | | |

## 5. Artifice (devices, tools, armour)

| Thaumcraft feature | What it does | Verdict | In Thaumaturge | M |
| --- | --- | --- | --- | --- |
| Arcane Worktable | Crafting that costs wand vis | Keep | **Arcane Workbench** | 5 |
| Infusion altar and pedestals, with instability | Big rituals that build the best items | Keep | **Imbuing Altar**: live ritual, one layout, decor in range steadies it | 6 |
| Infusion enchanting | Enchantments by ritual | Simplify | Extra enchants at the altar | 7 |
| Elemental tools (axe, pick, sword, shovel, hoe) | Tools with powers | Keep | Rituals that add a power to your own iridium tools and sword | 6 |
| Boots of the Traveler, Thaumostatic Harness and Girdle | Speed, flight | Simplify | **Wayfarer Boots**; no flight | 5 |
| Runic shielding (ring, girdle, amulet variants) | Absorbing shield | Simplify | One **Ward Ring** with two upgrades | 6 |
| Thaumium Fortress armour, Helm of Revealing, faceplates | Armour with perks | Simplify | Lens upgrade only; no armour set | 7 |
| Arcane Lamp, Lamp of Growth, Lamp of Fertility | Light; crop growth; animal breeding | Keep | All three | 6, 7 |
| Arcane Bellows, Infernal Furnace | Faster smelting | Simplify | **Ember Forge** (fast furnace) | 6 |
| Arcane Bore, Arcane Ear, Levitator | Auto-miner, note detector, lift | Cut | Golems and Energistics cover automation | |
| Mirrors and Hand Mirror, Essentia Mirrors | Move items across distance | Simplify | **Twin Mirrors** link two chests | 7 |
| Travelling Trunk | Chest that follows you | Keep | **Trotting Trunk** | 4 |
| Paving stones of travel and warding | Speed path; mob barrier | Keep | Two floor types | 5 |
| Brain in a Jar | Stores XP | Cut | | |
| Bone Bow, primal arrows | Ranged weapon | Cut | Foci cover ranged combat | |
| Banners, warded arcana, warded doors | Decoration and locks | Later | Decorations | 8 |
| Ethereal Bloom, Flux Scrubber | Cleans taint and flux | Keep | **Clearbloom** flower | 7 |

## 6. Golemancy

**Golems.** From the mod's guide: Straw, Wood, Tallow, Clay, Flesh, Stone, Iron and Thaumium bodies trade speed, toughness, self-repair, carry limit (from 4 for wood up to 32 for iron) and one or two upgrade slots. Each needs an animation core (its job); without one it stays still. The Golemancer's Bell selects a golem, marks its home and the blocks it works with, and picks it up with settings kept. Advanced golems gain a slot, speed and sight. Upgrades also unlock new behaviour in some cores (for example, an order upgrade lets a harvest golem replant).

| Thaumcraft feature | Verdict | In Thaumaturge | M |
| --- | --- | --- | --- |
| 8 materials | Simplify | Straw, Elderwood, Stone, Iron, each an exo-suit a Junimo drives | 4 |
| Golemancer's Bell | Keep | **Golem Bell**: pick up, set home, mark chests and area | 4 |
| Core: Gather | Keep | Pick up forage and debris | 4 |
| Core: Harvest | Keep | Harvest and replant crops | 4 |
| Core: Empty, Fill, Sorting | Merge | **Porter**: move and sort between marked chests | 4 |
| Core: Decanting | Simplify | **Waterer** | 4 |
| Core: Use | Simplify | **Tender**: load and empty machines | 4 |
| Core: Chop | Keep | Lumber: chop trees, replant | 4 |
| Core: Guard | Keep | Fight monsters on the farm or follow in the Mines | 6 |
| Core: Butcher | Cut | Replaced by a **Rancher** core (pet, milk, shear, gather) | 4 |
| Core: Fishing | Keep | Fishes slowly into a chest | 6 |
| Core: Alchemy | Merge | Self-Stirring Cauldron | 7 |
| Upgrades: Air, Earth, Fire, Water, Order, Entropy (speed, strength, damage and capacity, range, sorting smarts, defence) | Keep | One per element: speed, carry, combat, range, filters, toughness | 6 |
| Advanced Golems | Simplify | Iron golems get a second upgrade slot | 6 |
| Accessories: top hat, fez, bowtie, spectacles, dart launcher, visor, plating, mace | Simplify | Cosmetic hats; no weapon add-ons | 7 |
| Golem Fetter | Cut | The bell can pause golems | |

## 7. Warp, taint and the Eldritch endgame

| Thaumcraft feature | What it does | Verdict | In Thaumaturge | M |
| --- | --- | --- | --- | --- |
| Warp (permanent, sticky, temporary) | Forbidden knowledge causes visions and debuffs | Simplify | **Murk**: a tiny, mostly visual debuff, washed off in the town spa | 7 |
| Sanity Checker | Shows warp | Cut | The haze on the farmer is enough | |
| Flux | Pollution from sloppy alchemy and infusion | Merge | Failed rituals add Murk | 6 |
| Taint biomes and creatures | Spreading corruption | Simplify | Murk spreads gently inside the house, easy to clean; never touches crops | 7 |
| Crimson Cult, Opening the Eye, Eldritch Epiphany and Revelation | Story that opens the endgame | Simplify | A short Wizard questline | 8 |
| Outer Lands, Sinister Lodestone, guardians and bosses | Endgame dungeon dimension | Keep, smaller | **The Beyond**: a floor-by-floor realm with a boss | 8 |
| Primal Charm, Primordial Pearl, Primal Crusher, Primal Arrows | Endgame materials and items | Simplify | **Starmetal** and the Primal focus | 8 |
| Void metal tools, caps and robes | Endgame gear that adds warp | Simplify | Starmetal caps and staff | 8 |

## 8. Add-ons

| Add-on | Main idea | Verdict | In Thaumaturge |
| --- | --- | --- | --- |
| **Blood Magic** | Pay health into an altar as Life Essence; altar tiers, orbs, sigils, rituals | Cut | Not in this mod (user, 2026-11-28). Maybe a separate tie-in mod later; notes below |
| Thaumic Tinkerer 2 | Enchanter, infused seeds (breed crops for aspects), mob summoner, overpowered endgame module | Partly | **Infused Seeds** (great fit for a farm) in M7; rest cut |
| Forbidden Magic | Sin-themed shards, tools and wands; tainted items | Cut | |
| Tainted Magic | Darker gear and foci | Cut | |
| Thaumic Horizons | Creature modification and experiments | Later | Possibly familiars |
| Thaumic Exploration | Assorted gadgets (think tank, trunks, caps) | Later | Pick favourites after release |
| Automagy | Smarter golems and logistics | Merge | Golem filters and schedules |
| Thaumic Bases | Extra plants and building blocks | Later | Decorations |
| Warp Theory | Wilder warp effects | Cut | |
| Thaumic Energistics | Essence inside Applied Energistics | Later | A bridge with Stardew Energistics: jars and golem output feed the network |

### Blood Magic notes, for a possible tie-in mod

Researched but out of scope here: a blood altar built in six tiers from rune rings; self and mob sacrifice for Life Essence; six blood orbs and a soul network; runes; slates; over twenty sigils; over forty rituals; bound tools and armour; demons and alchemy potions.

## Appendix A: all 199 research entries

Names as listed in the 4.2 language file, grouped by Claude's reading of them (the file does not record which tab each is in).

- **Basics:** Research, Knowledge Fragments, Aspects of Magic, Auras and Nodes, Ores, Plants & Trees, Research Expertise, Research Mastery, Research Duplication, Deconstruction Table, Thaumometer, Glass Phial, Table, Arcane Worktable, Research Table, Thaumonomicon, Warp/Flux, The Pech, Enchantments.
- **Wands:** Basic Wand Craft, Item Grate, Advanced and Master Node Tapping, Node Preserver, Scepters, 4 cap entries (Copper, Gold, Silver, Thaumium) plus Void caps, 8 rod entries, 9 staff entries, 10 focus entries, Focus Pouch, Wand Recharge Pedestal, Compound Recharge Focus, Node Stabilizer (2), Vis Storage, Harnessing Vis, Vis Charging Relay, Node in a Jar, Focal Manipulation, Vampire Bats upgrade.
- **Alchemy:** Basic Alchemy, Nitor, Alumentum, Magical Metallurgy, Magic Tallow, 5 transmutations, 5 purifications, Alchemical Duplication, Alchemical Manufacture, Entropic Processing, Essentia Distillation, Warded Jars, Essentia Tubes (2), Centrifuge, Void Jar, Automated Alchemy, Advanced Essentia Storage, Essentia Crystallization, Advanced Alchemical Furnace, Bath Salts, Arcane Spa, Sanitizing Soap, Liquid Death, Bottled Taint, Ethereal Bloom, Flux Scrubber.
- **Artifice:** Basic Artificing, Goggles, Hungry Chest, Enchanted Fabric, 5 elemental tools, Infusion, Infusion Enchantment, Infernal Furnace, Arcane Bellows, Arcane Stone, Brain in a Jar, Harness, Girdle, Arcane Bore, Levitator, Arcane Ear, Mirror Magic, Hand Mirror, Essentia Mirrors, 2 paving stones, Arcane Lamp, Lamp of Growth, Lamp of Fertility, Travelling Trunk, Boots of the Traveler, Bone Bow, Primal Arrows, 6 runic shielding entries, Warded Arcana, Fortress Armor, Helm of Revealing, 3 faceplates, Banners.
- **Golemancy:** 8 golem materials, Golemancer's Bell, 12 cores plus the blank core, 6 upgrades, Advanced Golems, Golem Fetter, 8 accessories.
- **Eldritch:** Eldritch Epiphany, Eldritch Revelation, Void Metal, Void Thaumaturge Robes, Void Caps, Sanity Check, The Crimson Cult, Opening the Eye, Primordial Pearl, Primordial Node Manipulation, The Outer Lands, Revelations in the Outer Lands, Sinister Lodestone, Primal Crusher.

## Appendix B: aspects

Primals: Aer, Terra, Ignis, Aqua, Ordo, Perditio. Compounds (by meaning): void, light, energy, motion, weather, life, death, flight, darkness, slime, plant, tree, soul, man, beast, undead, mind, senses, crop, harvest, metal, mine, tool, weapon, ice, crystal, heal, travel, poison, eldritch, armour, hunger, craft, greed, cloth, machine, magic, aura, taint.
