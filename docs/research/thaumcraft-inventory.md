# Feature inventory: Thaumcraft 4 and friends

Researched 2026-11-28. This is reference material for what the original does and what we do with each part. The design itself is in [design-plan.md](../design-plan.md).

**Verdicts:** **Keep** (same idea), **Simplify**, **Merge** (folded into something else), **Later** (after the first release), **Cut**. Milestones M1-M9 are defined in the design plan.

## How sure we are

| Area | Source | Confidence |
| --- | --- | --- |
| Research entry names (199), aspects (48), foci, caps, rods, golem cores, upgrades and accessories | Thaumcraft 4.2 language file in [GTNH-Translations](https://github.com/GTNewHorizons/GTNH-Translations) | High for names |
| Aura nodes, wand building, infusion, warp | [FTB Wiki](https://ftbwiki.org/Thaumcraft_4) | Good, some pages only partly read |
| Blood Magic altar, orbs, sigils, rituals | [FTB Wiki](https://ftbwiki.org/Blood_Magic) | Good |
| Thaumic Tinkerer 2, Forbidden Magic | FTB Wiki | Good, short pages |
| Golem material behaviour, research minigame, crucible and essentia details, other add-ons | Claude's own knowledge, not checked (the Fandom wiki refused the requests) | Check before relying on a detail |

**About code:** Thaumcraft 4 is closed source (all rights reserved, by Azanor), so we did not read or decompile its code. Blood Magic's repository is public (CC BY 4.0 on its current branch). We copy ideas and rules only: no code, art, sounds or text from either, and our own names for things.

## 1. Basics and the world

| Thaumcraft feature | What it does | Verdict | In Thaumaturge | M |
| --- | --- | --- | --- | --- |
| Thaumonomicon | The in-game book of everything you can research | Keep | **The Almanac**: guidebook plus research tree, like the Tinkerer's Journal | 1 |
| Aspects (6 primal, 42 compound) | Every item is made of aspects | Simplify | 6 primals + 8 compounds | 2-3 |
| Thaumometer | Scan blocks, items and creatures to learn their aspects | Merge | Scanning is done through the Seer's Lens | 1 |
| Goggles of Revealing | See aura nodes, get a vis discount | Keep | **Seer's Lens** (first), later **Seer's Spectacles** (worn hat) | 1, 4 |
| Aura nodes | Floating pools of magic you drain with a wand | Keep | **Wellsprings** | 1-2 |
| Node types: Normal, Pure, Dark, Unstable, Hungry, Tainted | Different behaviour and rewards | Keep | Calm, Radiant, Gloom, Flickering, Greedy, Blighted | 1, 7 |
| Brightness: Bright, Pale, Fading | Bigger or slower recharge | Simplify | Bright, normal, Faint | 1 |
| Node recharge and draining | Nodes refill; draining one to zero damages it | Keep | Refill overnight; draining dry shrinks it | 2 |
| Nodes feeding on each other | Big nodes eat small ones | Cut | Too fiddly | |
| Node Tapping I/II, Node Preserver | Drain faster, never empty a node | Keep | Three Almanac perks | 2, 4 |
| Node in a Jar | Carry a node home | Keep | **Bottled Wellspring**, placed on the farm | 7 |
| Node stabilizers, transducer, energized nodes | Industrialise nodes for constant power | Simplify | **Anchor Stone**: protects a home wellspring and lets it charge pedestals | 7 |
| Ores and crystal shards | Six elemental crystals found underground | Keep | **Essence Crystals** from Mine rocks and geodes | 1-2 |
| Greatwood and Silverwood trees | Magic woods for wands | Keep | **Elderwood** and **Moonwood** saplings (Wizard's mail) | 4 |
| Cinderpearl, Shimmerleaf | Magic plants | Simplify | Two forageables | 3 |
| Structures (obelisks, totems, mounds) | World generation with nodes and loot | Later | Hand-placed ruins on vanilla maps | 8 |
| Wisps | Hostile floating sparks that drop essence | Later | Mine monster | 7 |
| Pech | Goblin traders | Later | A night trader | 8 |
| Thaumium, enchanted fabric, tallow | Basic magic materials | Simplify | **Arcane Alloy**, **Woven Cloth** | 3 |
| Phial, jars, tables, item grate, hungry chest | Containers and furniture | Simplify | Essence Jar; Hungry Chest kept; the rest cut | 3 |

## 2. Research

| Thaumcraft feature | What it does | Verdict | In Thaumaturge | M |
| --- | --- | --- | --- | --- |
| Scanning for research points | Points per aspect from new things | Keep | Scan anything once for **Insight** | 1 |
| Research table hex puzzle | Link aspects to finish a note | Simplify | **Study Desk**: spend Insight; a short optional puzzle can halve the cost | 2, 4 |
| Research notes, Knowledge Fragments | Paper discoveries, found in loot | Simplify | **Lost Pages** from chests, artifacts and trash give free Insight | 2 |
| Research Expertise and Mastery, duplication, deconstruction table | Cheaper research, copying, salvage | Simplify | One perk for cheaper research | 4 |
| Category tabs and hidden research | Six tabs, some secret | Keep | Six Almanac chapters plus hidden entries | 1+ |

## 3. Wands (Thaumaturgy)

| Thaumcraft feature | What it does | Verdict | In Thaumaturge | M |
| --- | --- | --- | --- | --- |
| Wand = 2 caps + 1 rod | Rod sets capacity, cap sets discount | Keep | Same, upgraded at the Arcane Workbench | 2, 4 |
| Rods: Wood, Greatwood, Silverwood, Obsidian, Bone, Blaze, Ice, Quartz, Reed | Capacity and a perk that slowly refills one element | Simplify | Wood, Elderwood, Moonwood + 4 elemental rods | 4 |
| Caps: Iron, Gold, Copper, Silver, Thaumium, Void | Discounts | Simplify | Copper, Gold, Iridium, Starmetal | 4, 8 |
| Sceptres | Craft-only wand with a bigger buffer | Cut | | |
| Staves (and Staff of the Primal) | Huge late wands | Later | One **Staff** | 8 |
| Wand Recharge Pedestal, Compound Focus, Vis Charging Relay | Charge wands at home | Keep | **Charging Pedestal** | 4, 7 |
| Vis Amulet (Vis Storage) | Extra vis | Keep | **Essence Locket** trinket | 4 |
| Harnessing Vis, Focal Manipulator | Vis network; focus upgrades | Simplify | Upgrades at the Arcane Workbench | 4 |
| Focus Pouch | Swap foci quickly | Keep | Focus wheel on the wand, no extra item | 4 |
| Focus: Fire | Flame stream | Keep | **Ember**: damage, burns weeds | 4 |
| Focus: Frost | Ice shots | Keep | **Rime**: slows monsters, freezes water to stand on | 4 |
| Focus: Shock | Lightning | Keep | **Spark**: chain damage, charges Lightning Rods | 4 |
| Focus: Excavation | Mines at range | Keep | **Delve**: break rocks at range | 4 |
| Focus: Equal Trade | Swaps blocks | Simplify | **Mason**: swap floors and paths in an area | 8 |
| Focus: Portable Hole | Temporary tunnel | Simplify | **Blink**: short hop over fences and water | 8 |
| Focus: Warding | Unbreakable blocks | Cut | Mod Master already stops fence decay | |
| Focus: Nine Hells | Summons fire bats | Later | | |
| Focus: Pech's Curse | Poison | Cut | | |
| Focus: Primal | Unstable explosive blasts | Later | Endgame focus | 9 |
| Focus upgrades (21: Potency, Frugal, Treasure, Enlarge, Extend, Architect and per-focus) | Branching upgrades | Simplify | Potency, Frugal, Reach, Treasure + one special each | 4 |

## 4. Alchemy

| Thaumcraft feature | What it does | Verdict | In Thaumaturge | M |
| --- | --- | --- | --- | --- |
| Crucible | Boil items into aspects, toss a catalyst in to transmute | Keep | **Cauldron** | 3 |
| Nitor, Alumentum | Floating light; super fuel | Keep | **Witchlight**; **Bright Coal** | 3 |
| Metal transmutation and purification (11 entries) | Turn nuggets into more metal; more bars from ore | Simplify | Bar transmutation and ore doubling, vanilla metals only | 3 |
| Alchemical duplication and manufacture, entropic processing | Copy common materials, convert junk | Simplify | A small recipe list (cloth, slime, clay, fertiliser) | 3 |
| Essentia distillation: furnace, alembics, jars, labels | Industrial essence storage | Simplify | **Distiller** machine fills **Essence Jars** | 5 |
| Tubes, filters, centrifuge, reservoir, crystallisation | Pipe network for essence | Cut | Jars within range are used directly; no pipes | |
| Void Jar | Destroys overflow | Merge | A toggle on the jar | 5 |
| Thaumatorium | Auto-alchemy | Keep | **Self-Stirring Cauldron** | 7 |
| Advanced Alchemical Furnace | Faster distilling | Later | | 8 |
| Bath salts, Arcane Spa, sanitising soap | Remove warp | Simplify | **Calming Salts** and a soak in the Bath House | 7 |
| Liquid Death, Bottled Taint | Hostile fluids | Cut | | |

## 5. Artifice (devices, tools, armour)

| Thaumcraft feature | What it does | Verdict | In Thaumaturge | M |
| --- | --- | --- | --- | --- |
| Arcane Worktable | Crafting that costs wand vis | Keep | **Arcane Workbench** | 4 |
| Infusion altar and pedestals, with instability | Big rituals that build the best items | Keep | **Imbuing Altar** with pedestals; symmetry lowers risk | 5 |
| Infusion enchanting | Enchantments by ritual | Simplify | Extra enchants at the altar | 8 |
| Elemental tools (axe, pick, sword, shovel, hoe) | Tools with powers | Keep | Rituals that add a power to your own iridium tools and sword | 5 |
| Boots of the Traveler, Thaumostatic Harness and Girdle | Speed, flight | Simplify | **Wayfarer Boots**; no flight | 4 |
| Runic shielding (ring, girdle, amulet variants) | Absorbing shield | Simplify | One **Ward Ring** with two upgrades | 5 |
| Thaumium Fortress armour, Helm of Revealing, faceplates | Armour with perks | Simplify | Lens upgrade only; no armour set | 8 |
| Arcane Lamp, Lamp of Growth, Lamp of Fertility | Light; crop growth; animal breeding | Keep | All three | 5, 7 |
| Arcane Bellows, Infernal Furnace | Faster smelting | Simplify | **Ember Forge** (fast furnace) | 5 |
| Arcane Bore, Arcane Ear, Levitator | Auto-miner, note detector, lift | Cut | Golems and Energistics cover automation | |
| Mirrors and Hand Mirror, Essentia Mirrors | Move items across distance | Simplify | **Twin Mirrors** link two chests | 7 |
| Travelling Trunk | Chest that follows you | Keep | **Trotting Trunk** | 6 |
| Paving stones of travel and warding | Speed path; mob barrier | Keep | Two floor types | 4 |
| Brain in a Jar | Stores XP | Cut | | |
| Bone Bow, primal arrows | Ranged weapon | Cut | Foci cover ranged combat | |
| Banners, warded arcana, warded doors | Decoration and locks | Later | Decorations | 9 |
| Ethereal Bloom, Flux Scrubber | Cleans taint and flux | Keep | **Clearbloom** flower | 7 |

## 6. Golemancy

**Golems.** Thaumcraft has 8 materials (Straw, Wood, Tallow, Clay, Flesh, Stone, Iron, Thaumium) that trade speed, toughness, carry capacity and upgrade slots. Each golem needs an animation core (its job), can take elemental upgrades and accessories, and is directed with the Golemancer's Bell (pick up, mark chests and blocks).

| Thaumcraft feature | Verdict | In Thaumaturge | M |
| --- | --- | --- | --- |
| 8 materials | Simplify | Straw, Wood, Clay, Stone, Iron (golems are a big reason to play, so keep several) | 6 |
| Golemancer's Bell | Keep | **Golem Bell**: pick up, set home, mark chests and area | 6 |
| Core: Gather | Keep | Pick up forage and debris | 6 |
| Core: Harvest | Keep | Harvest and replant crops | 6 |
| Core: Empty, Fill, Sorting | Merge | **Porter**: move and sort between marked chests | 6 |
| Core: Decanting | Simplify | **Waterer** | 6 |
| Core: Use | Simplify | **Tender**: load and empty machines | 6 |
| Core: Chop | Keep | Lumber: chop trees, replant | 6 |
| Core: Guard | Keep | Fight monsters on the farm or follow in the Mines | 8 |
| Core: Butcher | Cut | Replaced by a **Rancher** core (pet, milk, shear, gather) | 6 |
| Core: Fishing | Keep | Fishes slowly into a chest | 8 |
| Core: Alchemy | Merge | Self-Stirring Cauldron | 7 |
| Upgrades: Air, Earth, Fire, Water, Order, Entropy (speed, strength, damage and capacity, range, sorting smarts, defence) | Keep | One per element: speed, carry, combat, range, filters, toughness | 6, 8 |
| Advanced Golems | Simplify | Iron golems get a second upgrade slot | 8 |
| Accessories: top hat, fez, bowtie, spectacles, dart launcher, visor, plating, mace | Simplify | Cosmetic hats; no weapon add-ons | 8 |
| Golem Fetter | Cut | The bell can pause golems | |

## 7. Warp, taint and the Eldritch endgame

| Thaumcraft feature | What it does | Verdict | In Thaumaturge | M |
| --- | --- | --- | --- | --- |
| Warp (permanent, sticky, temporary) | Forbidden knowledge causes visions and debuffs | Simplify | One **Unease** meter with gentle effects; can be turned off | 7 |
| Sanity Checker | Shows warp | Merge | Shown in the Almanac | 7 |
| Flux | Pollution from sloppy alchemy and infusion | Simplify | Failed rituals leave flux puddles to clean | 5 |
| Taint biomes and creatures | Spreading corruption | Simplify | **Blight** only in set places, never eats your crops | 7 |
| Crimson Cult, Opening the Eye, Eldritch Epiphany and Revelation | Story that opens the endgame | Simplify | A short Wizard questline | 9 |
| Outer Lands, Sinister Lodestone, guardians and bosses | Endgame dungeon dimension | Keep, smaller | **The Beyond**: a floor-by-floor realm with a boss | 9 |
| Primal Charm, Primordial Pearl, Primal Crusher, Primal Arrows | Endgame materials and items | Simplify | **Starmetal** and the Primal focus | 9 |
| Void metal tools, caps and robes | Endgame gear that adds warp | Simplify | Starmetal caps and staff | 9 |

## 8. Add-ons

| Add-on | Main idea | Verdict | In Thaumaturge |
| --- | --- | --- | --- |
| **Blood Magic** | Pay health (yours or mobs') into an altar as Life Essence; rune-ringed altar tiers; blood orbs and a soul network; sigils; rituals; bound gear; demons | Keep, as a late branch | **Vital Arts**, below |
| Thaumic Tinkerer 2 | Enchanter, infused seeds (breed crops for aspects), mob summoner, overpowered endgame module | Partly | **Infused Seeds** (great fit for a farm) in M8; rest cut |
| Forbidden Magic | Sin-themed shards, tools and wands; tainted items | Cut | |
| Tainted Magic | Darker gear and foci | Cut | |
| Thaumic Horizons | Creature modification and experiments | Later | Possibly familiars |
| Thaumic Exploration | Assorted gadgets (think tank, trunks, caps) | Later | Pick favourites after release |
| Automagy | Smarter golems and logistics | Merge | Golem filters and schedules |
| Thaumic Bases | Extra plants and building blocks | Later | Decorations |
| Warp Theory | Wilder warp effects | Cut | |
| Thaumic Energistics | Essence inside Applied Energistics | Later | A bridge with Stardew Energistics: jars and golem output feed the network |

### Blood Magic detail

| Blood Magic feature | Verdict | In Thaumaturge (Vital Arts) | M |
| --- | --- | --- | --- |
| Blood Altar, 6 tiers built from rune rings | Simplify | **Heart Altar**, 3 tiers built from rune stones | 8 |
| Self and mob sacrifice | Simplify | Give health or energy; monster kills nearby also feed it | 8 |
| Blood Orbs and Soul Network (6 orbs) | Simplify | 3 **Heart Orbs** set the size of your Lifeforce pool | 8 |
| Runes (capacity, speed, sacrifice and more) | Simplify | Capacity, Speed, Thrift | 8 |
| Slates | Simplify | One slate per altar tier | 8 |
| Sigils (water, lava, air, fast miner, green grove, magnetism, harvest, haste, lamp, divinity and more) | Simplify | 6 charms: Spring Water, Haste, Magnet, Lantern, Green Grove, Harvest | 8 |
| Rituals (40+) | Simplify | 6 farm rituals: Rain Call, Growth, Harvest, Herd's Comfort, Fisher's Hymn, Ore Rising | 8 |
| Imperfect rituals | Cut | | |
| Bound tools and armour, demons, demon will, alchemy potions | Cut or later | Revisit after release | |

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
