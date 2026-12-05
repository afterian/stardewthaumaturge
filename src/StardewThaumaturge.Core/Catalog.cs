namespace StardewThaumaturge.Core;

/// <summary>An inventory item the mod adds: icon frame on a sheet.</summary>
public sealed record ThingDef(string Name, string Sheet, int Frame, int Price = 0);

/// <summary>
/// A placeable thing (vanilla "big craftable"). <see cref="Sheet"/> is a strip of 16x32 frames, or a
/// texture composed by the mod when the name starts with "icon-".
/// </summary>
public sealed record BigDef(string Name, string Sheet, int Frame = 0, bool Lamp = false);

/// <summary>A crafting-menu recipe (vanilla ingredients and mod items "M:Name").</summary>
public sealed record CraftDef(string Output, int Count, params (string Item, int N)[] Inputs);

public enum Station { Cauldron, Workbench }

/// <summary>
/// Made at the Cauldron or the Arcane Workbench: always one kind of item plus essence from the wand,
/// loaded like a machine. Anything needing several items is a ritual at the Imbuing Altar.
/// </summary>
public sealed record MagicRecipe(string Id, Station Station, string Entry, string Output, int Count,
    (string Item, int N)[] Inputs, int Essence);

/// <summary>
/// An Imbuing Altar ritual: the centre item, one item on each of four pedestals, and essence from jars.
/// <see cref="Center"/> is an item id or a tool kind ("tool:Axe"). <see cref="Result"/> is an item, or
/// "empower:x" / "enchant:x" to improve the centre item.
/// </summary>
public sealed record RitualDef(string Id, string Entry, string Center, string[] Pedestals,
    int Essence, string Result);

/// <summary>Every item, recipe and ritual. Display text: i18n "item.Name.name"/".text".</summary>
public static class Catalog
{
    /// <summary>Game minutes a Cauldron takes to brew.</summary>
    public const int BrewMinutes = 30;

    public const string Crystal = "EssenceCrystal";
    public const string BeanSeeds = "EssenceBeanSeeds";
    public static readonly IReadOnlyList<string> FocusNames = new[]
        { "Ember", "Rime", "Spark", "Delve", "Bloom", "Lantern", "Blink", "Mason", "Starfall" };   // frame order of foci.png
    public static readonly IReadOnlyList<string> FocusUpgradeNames = new[] { "Stronger", "Thrifty", "Wider", "Lucky" };
    public static readonly IReadOnlyList<string> CosmeticHats = new[] { "TopHat", "RedCap", "BowTie", "TinySpectacles" };

    public static readonly IReadOnlyList<ThingDef> Things = BuildThings();

    private static List<ThingDef> BuildThings()
    {
        var list = new List<ThingDef>
        {
            new("SeersLens", "seers-lens", 0), new("Almanac", "almanac", 0),
            new("TwigWand", "wands", 0, 20), new("ElderwoodWand", "wands", 1, 500), new("MoonwoodWand", "wands", 2, 2000),
            new("LostPage", "lost-page", 0),
            new("BrightCoal", "bright-coal", 0, 60), new("ArcaneAlloy", "arcane-alloy", 0, 200), new("WovenCloth", "woven-cloth", 0, 150),
            new("ElderwoodWood", "woods", 0, 15), new("MoonwoodWood", "woods", 1, 60),
            new("ElderwoodSeed", "saplings", 0, 50), new("MoonwoodSeed", "saplings", 1, 200),
            new("CinderFlower", "magic-plants", 0, 70), new("ShimmerLeaf", "magic-plants", 1, 90), new("EssenceBean", "magic-plants", 2, 80),
            new("GolemBell", "golem-bell", 0, 100),
            new("StrawGolem", "golem-items", 0, 200), new("ElderwoodGolem", "golem-items", 1, 500),
            new("StoneGolem", "golem-items", 2, 500), new("IronGolem", "golem-items", 3, 1500),
            new("SeersSpectaclesIcon", "seers-lens", 0), new("SwiftPaving", "paving", 0, 10), new("WardingPaving", "paving", 1, 10), new("RitualPaving", "ritual-paving", 0, 25),
            new("TrottingTrunk", "icon-trunk", 0, 1000),
            new("GolemCore", "icon-golem-core", 0, 400),
            new("HeartstringFocus", "icon-heartstring", 0, 100),
        };
        list.Add(new(Crystal, "essence-crystal", 0, 40));
        list.Add(new(BeanSeeds, "magic-plants", 2, 40));
        var jobs = new[] { "Gather", "Harvest", "Water", "Porter", "Lumber", "Rancher", "Tender" };
        for (int i = 0; i < jobs.Length; i++)
            list.Add(new(jobs[i] + "Hat", "job-hats", i, 100));
        list.Add(new("GuardHat", "job-hats-late", 0, 200));
        list.Add(new("FisherHat", "job-hats-late", 1, 200));
        list.Add(new("MinerHat", "job-hats-more", 0, 200));
        list.Add(new("GrassCutterHat", "job-hats-more", 1, 150));
        var gems = new[] { "SwiftGem", "FarsightedGem", "FierceGem", "BackpackGem", "CleverGem", "SturdyGem" };
        for (int i = 0; i < 6; i++)
            list.Add(new(gems[i], "golem-upgrades", i, 200));
        for (int i = 0; i < CosmeticHats.Count; i++)
            list.Add(new(CosmeticHats[i], "golem-cosmetic-hats", i, 100));
        for (int i = 0; i < FocusNames.Count; i++)
            list.Add(new(FocusNames[i] + "Focus", "foci", i, 300));
        for (int i = 0; i < FocusUpgradeNames.Count; i++)
            list.Add(new(FocusUpgradeNames[i] + "Charm", "focus-upgrades", i, 300));
        list.RemoveAll(t => t.Name is "SeersSpectaclesIcon" or "StarfallFocus");
        return list;
    }

    public static readonly IReadOnlyList<BigDef> Bigs = new BigDef[]
    {
        new("Cauldron", "cauldron"), new("Distiller", "distiller"), new("EssenceJar", "icon-essence-jar"),
        new("HungryChest", "hungry-chest"), new("Witchlight", "icon-witchlight", Lamp: true),
        new("ArcaneWorkbench", "arcane-workbench"), new("ChargingPedestal", "charging-pedestal"),
        new("ArcaneLamp", "arcane-lamp", 1, Lamp: true),
        new("ImbuingAltar", "icon-altar"), new("ImbuingPedestal", "imbuing-pedestal"),
        new("WellspringJar", "icon-wellspring-jar"),
        new("GrowthLamp", "garden-lamps", 0, Lamp: true), new("FertilityLamp", "garden-lamps", 1, Lamp: true),
        new("TwinMirror", "twin-mirrors"), new("SelfStirringCauldron", "self-stirring-cauldron"),
        new("GardenWard", "garden-ward"),
    };

    public static readonly IReadOnlyList<CraftDef> Crafts = new[]
    {
        new CraftDef("TwigWand", 1, ("388", 10), ("771", 5), ("80", 1)),
        new CraftDef("Cauldron", 1, ("334", 3), ("390", 25), ("382", 5)),
        new CraftDef("Distiller", 1, ("334", 2), ("338", 1), ("390", 10)),
        new CraftDef("EssenceJar", 1, ("338", 1), ("390", 5), ("388", 5)),
        new CraftDef("HungryChest", 1, ("388", 50), ("771", 20), ("766", 10)),
        new CraftDef("GolemBell", 1, ("334", 2), ("80", 2)),
        new CraftDef("StrawGolem", 1, ("771", 40), ("388", 20), ("M:GolemCore", 1)),
        new CraftDef("ElderwoodGolem", 1, ("M:ElderwoodWood", 20), ("M:ArcaneAlloy", 1), ("M:GolemCore", 1)),
        new CraftDef("StoneGolem", 1, ("390", 100), ("M:ArcaneAlloy", 2), ("M:GolemCore", 1)),
        new CraftDef("GatherHat", 1, ("771", 20)),
        new CraftDef("HarvestHat", 1, ("771", 20), ("262", 5)),
        new CraftDef("PorterHat", 1, ("771", 10), ("388", 15)),
        new CraftDef("WaterHat", 1, ("771", 10), ("334", 1)),
        new CraftDef("LumberHat", 1, ("771", 10), ("335", 1)),
        new CraftDef("RancherHat", 1, ("771", 10), ("178", 10)),
        new CraftDef("MinerHat", 1, ("771", 10), ("334", 2)),
        new CraftDef("GrassCutterHat", 1, ("771", 25)),
        new CraftDef("TenderHat", 1, ("771", 10), ("338", 1)),
        new CraftDef("TopHat", 1, ("M:WovenCloth", 1)), new CraftDef("RedCap", 1, ("M:WovenCloth", 1)),
        new CraftDef("BowTie", 1, ("M:WovenCloth", 1)), new CraftDef("TinySpectacles", 1, ("338", 1)),
        new CraftDef("RitualPaving", 4, ("390", 10), ("M:EssenceCrystal", 1)),
        new CraftDef("ArcaneWorkbench", 1, ("388", 30), ("M:ArcaneAlloy", 2), ("M:WovenCloth", 2)),
        new CraftDef("ChargingPedestal", 1, ("390", 30), ("M:ArcaneAlloy", 1)),
        new CraftDef("ArcaneLamp", 1, ("336", 1), ("M:ArcaneAlloy", 1), ("82", 1)),
        new CraftDef("SwiftPaving", 10, ("390", 10), ("80", 1)),
        new CraftDef("WardingPaving", 10, ("390", 10), ("86", 1)),
        new CraftDef("ImbuingAltar", 1, ("390", 100), ("M:ArcaneAlloy", 4), ("M:WovenCloth", 2)),
        new CraftDef("ImbuingPedestal", 1, ("390", 20), ("334", 1)),
        new CraftDef("TwinMirror", 2, ("338", 4), ("M:ArcaneAlloy", 2)),
        new CraftDef("SelfStirringCauldron", 1, ("335", 5), ("M:ArcaneAlloy", 3), ("787", 1)),
    };

    private static (string, int)[] I(params (string, int)[] x) => x;

    public static readonly IReadOnlyList<MagicRecipe> Magic = new[]
    {
        new MagicRecipe("witchlight", Station.Cauldron, "witchlight", "Witchlight", 1, I(("93", 1)), 5),
        new MagicRecipe("charcoal", Station.Cauldron, "charcoal", "382", 10, I(("388", 10)), 10),
        new MagicRecipe("bright-coal", Station.Cauldron, "bright-coal", "BrightCoal", 2, I(("382", 5)), 8),
        new MagicRecipe("arcane-alloy", Station.Cauldron, "arcane-alloy", "ArcaneAlloy", 1, I(("334", 1)), 13),
        new MagicRecipe("woven-cloth", Station.Cauldron, "woven-cloth", "WovenCloth", 1, I(("771", 10)), 11),
        new MagicRecipe("elderwood-seed", Station.Cauldron, "elderwood", "ElderwoodSeed", 1, I(("309", 1)), 10),
        new MagicRecipe("cinder-seed", Station.Cauldron, "cinder-flower", "CinderFlower", 2, I(("418", 1)), 8),
        new MagicRecipe("transmute-iron", Station.Cauldron, "transmute", "335", 1, I(("334", 2)), 8),
        new MagicRecipe("transmute-gold", Station.Cauldron, "transmute", "336", 1, I(("335", 2)), 18),
        new MagicRecipe("double-copper", Station.Cauldron, "ore-doubling", "378", 10, I(("378", 5)), 15),
        new MagicRecipe("double-iron", Station.Cauldron, "ore-doubling", "380", 10, I(("380", 5)), 25),
        new MagicRecipe("double-gold", Station.Cauldron, "ore-doubling", "384", 10, I(("384", 5)), 40),
        new MagicRecipe("copy-clay", Station.Cauldron, "copying", "330", 3, I(("330", 1)), 7),
        new MagicRecipe("copy-slime", Station.Cauldron, "copying", "766", 5, I(("766", 1)), 6),
        new MagicRecipe("copy-fiber", Station.Cauldron, "copying", "771", 8, I(("771", 2)), 4),
        new MagicRecipe("moonwood-seed", Station.Cauldron, "moonwood", "MoonwoodSeed", 1, I(("311", 1)), 30),
        new MagicRecipe("essence-beans", Station.Cauldron, "essence-beans", "EssenceBeanSeeds", 1, I(("M:EssenceBean", 1)), 10),

        // The first thing to make at the Workbench, and the cheapest.
        new MagicRecipe("heartstring", Station.Workbench, "focus-heartstring", "HeartstringFocus", 1, I(("M:WovenCloth", 1)), 10),
        new MagicRecipe("garden-ward", Station.Workbench, "garden-ward", "GardenWard", 1, I(("338", 5)), 40),
        new MagicRecipe("elderwood-wand", Station.Workbench, "elderwood-wand", "ElderwoodWand", 1, I(("M:ElderwoodWood", 10)), 35),
        new MagicRecipe("ember", Station.Workbench, "focus-ember", "EmberFocus", 1, I(("82", 2)), 25),
        new MagicRecipe("rime", Station.Workbench, "focus-rime", "RimeFocus", 1, I(("84", 2)), 25),
        new MagicRecipe("spark", Station.Workbench, "focus-spark", "SparkFocus", 1, I(("787", 1)), 25),
        new MagicRecipe("delve", Station.Workbench, "focus-delve", "DelveFocus", 1, I(("86", 2)), 25),
        new MagicRecipe("lantern", Station.Workbench, "focus-lantern", "LanternFocus", 1, I(("768", 3)), 25),
        new MagicRecipe("bloom", Station.Workbench, "focus-bloom", "BloomFocus", 1, I(("M:CinderFlower", 3)), 40),
        new MagicRecipe("blink", Station.Workbench, "focus-blink", "BlinkFocus", 1, I(("769", 5)), 50),
        new MagicRecipe("mason", Station.Workbench, "focus-mason", "MasonFocus", 1, I(("411", 10)), 30),
    };

    public static readonly IReadOnlyList<RitualDef> Rituals = new[]
    {
        new RitualDef("empower-axe", "empower-axe", "tool:Axe", new[] { "M:ElderwoodWood", "M:ArcaneAlloy", "M:EssenceCrystal", "M:EssenceCrystal" }, 50, "empower:axe"),
        new RitualDef("empower-pickaxe", "empower-pickaxe", "tool:Pickaxe", new[] { "337", "M:ArcaneAlloy", "M:EssenceCrystal", "M:EssenceCrystal" }, 50, "empower:pickaxe"),
        new RitualDef("empower-hoe", "empower-hoe", "tool:Hoe", new[] { "M:ElderwoodWood", "M:ArcaneAlloy", "M:EssenceCrystal", "M:EssenceCrystal" }, 40, "empower:hoe"),
        new RitualDef("empower-can", "empower-can", "tool:WateringCan", new[] { "M:MoonwoodWood", "M:ArcaneAlloy", "M:EssenceCrystal", "M:EssenceCrystal" }, 40, "empower:can"),
        new RitualDef("empower-sword", "empower-sword", "tool:Weapon", new[] { "337", "M:ArcaneAlloy", "M:EssenceCrystal", "M:EssenceCrystal" }, 50, "empower:sword"),
        new RitualDef("keen-edge", "enchants", "tool:Weapon", new[] { "72", "M:EssenceCrystal", "M:EssenceCrystal", "M:EssenceCrystal" }, 60, "enchant:keen"),
        // The heart of every golem rig: infused at the altar, so golems follow the first ritual.
        new RitualDef("golem-core", "golem-core", "M:ArcaneAlloy", new[] { "M:WovenCloth", "M:EssenceCrystal", "M:EssenceCrystal", "766" }, 30, "(O)GolemCore"),
        new RitualDef("ward-ring", "ward-ring", "336", new[] { "M:ArcaneAlloy", "86", "M:EssenceCrystal", "M:EssenceCrystal" }, 50, "(O)WardRing"),
        // The late, magical things are imbued rather than crafted: each needs essence and the altar.
        new RitualDef("wellspring-jar", "wellspring-jar", "338", new[] { "M:MoonwoodWood", "M:ArcaneAlloy", "M:EssenceCrystal", "M:EssenceCrystal" }, 40, "(BC)WellspringJar"),
        new RitualDef("growth-lamp", "growth-lamp", "336", new[] { "M:ArcaneAlloy", "M:EssenceCrystal", "465", "M:CinderFlower" }, 35, "(BC)GrowthLamp"),
        new RitualDef("fertility-lamp", "fertility-lamp", "336", new[] { "M:ArcaneAlloy", "M:EssenceCrystal", "176", "184" }, 35, "(BC)FertilityLamp"),
        new RitualDef("rig-iron", "rig-iron", "M:GolemCore", new[] { "335", "336", "M:ArcaneAlloy", "M:WovenCloth" }, 80, "(O)IronGolem"),
        new RitualDef("gem-swift", "golem-upgrades", "M:EssenceCrystal", new[] { "M:ArcaneAlloy", "M:EssenceCrystal", "395", "444" }, 40, "(O)SwiftGem"),
        new RitualDef("gem-farsighted", "golem-upgrades", "M:EssenceCrystal", new[] { "M:ArcaneAlloy", "M:EssenceCrystal", "338", "62" }, 40, "(O)FarsightedGem"),
        new RitualDef("gem-fierce", "golem-upgrades", "M:EssenceCrystal", new[] { "M:ArcaneAlloy", "M:EssenceCrystal", "64", "767" }, 25, "(O)FierceGem"),
        new RitualDef("gem-backpack", "golem-upgrades", "M:EssenceCrystal", new[] { "M:ArcaneAlloy", "M:EssenceCrystal", "M:WovenCloth", "709" }, 25, "(O)BackpackGem"),
        new RitualDef("gem-clever", "golem-upgrades", "M:EssenceCrystal", new[] { "M:ArcaneAlloy", "M:EssenceCrystal", "66", "787" }, 25, "(O)CleverGem"),
        new RitualDef("gem-sturdy", "golem-upgrades", "M:EssenceCrystal", new[] { "M:ArcaneAlloy", "M:EssenceCrystal", "335", "70" }, 25, "(O)SturdyGem"),
        new RitualDef("job-guard", "job-guard", "335", new[] { "M:ArcaneAlloy", "M:WovenCloth", "M:EssenceCrystal", "881" }, 30, "(O)GuardHat"),
        new RitualDef("job-fisher", "job-fisher", "M:WovenCloth", new[] { "685", "335", "M:EssenceCrystal", "152" }, 25, "(O)FisherHat"),
        // Wands, charms and gear (balance pass 2026-11-30): the stronger things are imbued.
        new RitualDef("moonwood-wand", "moonwood-wand", "M:MoonwoodWood", new[] { "M:MoonwoodWood", "M:ArcaneAlloy", "M:EssenceCrystal", "336" }, 100, "(W)MoonwoodWand"),
        new RitualDef("charm-stronger", "focus-upgrades", "M:ArcaneAlloy", new[] { "335", "82", "M:EssenceCrystal", "M:EssenceCrystal" }, 30, "(O)StrongerCharm"),
        new RitualDef("charm-thrifty", "focus-upgrades", "M:EssenceCrystal", new[] { "336", "338", "M:EssenceCrystal", "M:EssenceCrystal" }, 30, "(O)ThriftyCharm"),
        new RitualDef("charm-wider", "focus-upgrades", "767", new[] { "M:ArcaneAlloy", "338", "M:EssenceCrystal", "M:EssenceCrystal" }, 30, "(O)WiderCharm"),
        new RitualDef("charm-lucky", "focus-upgrades", "446", new[] { "336", "60", "M:EssenceCrystal", "M:EssenceCrystal" }, 30, "(O)LuckyCharm"),
        new RitualDef("spectacles", "spectacles", "338", new[] { "M:WovenCloth", "M:ArcaneAlloy", "M:EssenceCrystal", "M:EssenceCrystal" }, 30, "(H)SeersSpectacles"),
        new RitualDef("boots", "boots", "boots:any", new[] { "M:WovenCloth", "M:ArcaneAlloy", "M:EssenceCrystal", "M:EssenceCrystal" }, 30, "(B)WayfarerBoots"),
        new RitualDef("locket", "locket", "336", new[] { "M:ArcaneAlloy", "338", "M:EssenceCrystal", "M:EssenceCrystal" }, 40, "(O)EssenceLocket"),
        new RitualDef("ember-edge", "enchants", "tool:Weapon", new[] { "82", "82", "M:EssenceCrystal", "M:EssenceCrystal" }, 60, "enchant:ember"),
        new RitualDef("frost-edge", "enchants", "tool:Weapon", new[] { "84", "84", "M:EssenceCrystal", "M:EssenceCrystal" }, 60, "enchant:frost"),
        new RitualDef("warded-boots", "armor", "boots:any", new[] { "335", "M:ArcaneAlloy", "M:EssenceCrystal", "M:EssenceCrystal" }, 50, "armor:warded"),
        new RitualDef("wellspring-band", "armor", "ring:any", new[] { "M:MoonwoodWood", "336", "M:EssenceCrystal", "M:EssenceCrystal" }, 60, "armor:wellspring"),
        new RitualDef("golem-hide", "armor", "boots:any", new[] { "M:GolemCore", "709", "M:EssenceCrystal", "M:EssenceCrystal" }, 60, "armor:golem-hide"),
        new RitualDef("trunk", "trunk", "709", new[] { "M:WovenCloth", "M:ArcaneAlloy", "M:ArcaneAlloy", "M:EssenceCrystal" }, 50, "(O)TrottingTrunk"),
    };
}
