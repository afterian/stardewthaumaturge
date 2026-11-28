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

/// <summary>Made at the Cauldron or Arcane Workbench from items plus essence from the wand.</summary>
public sealed record MagicRecipe(string Id, Station Station, string Entry, string Output, int Count,
    (string Item, int N)[] Inputs, (Essence Essence, int N)[] Essences);

/// <summary>
/// An Imbuing Altar ritual: the centre item, one item on each of four pedestals, and essence from jars.
/// <see cref="Center"/> is an item id or a tool kind ("tool:Axe"). <see cref="Result"/> is an item, or
/// "empower:x" / "enchant:x" to improve the centre item.
/// </summary>
public sealed record RitualDef(string Id, string Entry, string Center, string[] Pedestals,
    (Essence Essence, int N)[] Essences, string Result);

/// <summary>Every item, recipe and ritual. Display text: i18n "item.Name.name"/".text".</summary>
public static class Catalog
{
    public static readonly IReadOnlyList<string> CrystalNames = Enum.GetNames<Essence>().Select(e => e + "Crystal").ToList();
    public static readonly IReadOnlyList<string> BeanSeedNames = Enum.GetNames<Essence>().Select(e => e + "BeanSeeds").ToList();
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
            new("SeersSpectaclesIcon", "seers-lens", 0), new("SwiftPaving", "paving", 0, 10), new("WardingPaving", "paving", 1, 10),
            new("TrottingTrunk", "icon-trunk", 0, 1000),
        };
        for (int i = 0; i < 6; i++)
            list.Add(new(Enum.GetName((Essence)i) + "Crystal", "essence-crystals", i, 40));
        for (int i = 0; i < 6; i++)
            list.Add(new(Enum.GetName((Essence)i) + "BeanSeeds", "magic-plants", 2, 40));
        var jobs = new[] { "Gather", "Harvest", "Water", "Porter", "Lumber", "Rancher", "Tender" };
        for (int i = 0; i < jobs.Length; i++)
            list.Add(new(jobs[i] + "Hat", "job-hats", i, 100));
        list.Add(new("GuardHat", "job-hats-late", 0, 200));
        list.Add(new("FisherHat", "job-hats-late", 1, 200));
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
    };

    public static readonly IReadOnlyList<CraftDef> Crafts = new[]
    {
        new CraftDef("TwigWand", 1, ("388", 10), ("771", 5), ("80", 1)),
        new CraftDef("Cauldron", 1, ("334", 3), ("390", 25), ("382", 5)),
        new CraftDef("Distiller", 1, ("334", 2), ("338", 1), ("390", 10)),
        new CraftDef("EssenceJar", 1, ("338", 1), ("390", 5), ("388", 5)),
        new CraftDef("HungryChest", 1, ("388", 50), ("771", 20), ("766", 10)),
        new CraftDef("GolemBell", 1, ("334", 2), ("80", 2)),
        new CraftDef("StrawGolem", 1, ("771", 40), ("388", 20), ("66", 1)),
        new CraftDef("ElderwoodGolem", 1, ("M:ElderwoodWood", 20), ("M:ArcaneAlloy", 1)),
        new CraftDef("StoneGolem", 1, ("390", 100), ("M:ArcaneAlloy", 2)),
        new CraftDef("IronGolem", 1, ("335", 10), ("M:ArcaneAlloy", 4), ("M:WovenCloth", 2)),
        new CraftDef("GatherHat", 1, ("771", 20)),
        new CraftDef("HarvestHat", 1, ("771", 20), ("262", 5)),
        new CraftDef("PorterHat", 1, ("771", 10), ("388", 15)),
        new CraftDef("WaterHat", 1, ("771", 10), ("334", 1)),
        new CraftDef("LumberHat", 1, ("771", 10), ("335", 1)),
        new CraftDef("RancherHat", 1, ("771", 10), ("178", 10)),
        new CraftDef("TenderHat", 1, ("771", 10), ("338", 1)),
        new CraftDef("GuardHat", 1, ("335", 3), ("M:ArcaneAlloy", 1)),
        new CraftDef("FisherHat", 1, ("771", 20), ("335", 1)),
        new CraftDef("TopHat", 1, ("M:WovenCloth", 1)), new CraftDef("RedCap", 1, ("M:WovenCloth", 1)),
        new CraftDef("BowTie", 1, ("M:WovenCloth", 1)), new CraftDef("TinySpectacles", 1, ("338", 1)),
        new CraftDef("ArcaneWorkbench", 1, ("388", 30), ("M:ArcaneAlloy", 2), ("M:WovenCloth", 2)),
        new CraftDef("ChargingPedestal", 1, ("390", 30), ("M:ArcaneAlloy", 1)),
        new CraftDef("ArcaneLamp", 1, ("336", 1), ("M:ArcaneAlloy", 1), ("82", 1)),
        new CraftDef("SwiftPaving", 10, ("390", 10), ("80", 1)),
        new CraftDef("WardingPaving", 10, ("390", 10), ("86", 1)),
        new CraftDef("ImbuingAltar", 1, ("390", 100), ("M:ArcaneAlloy", 4), ("M:WovenCloth", 2)),
        new CraftDef("ImbuingPedestal", 1, ("390", 20), ("334", 1)),
        new CraftDef("WellspringJar", 1, ("338", 3), ("M:ArcaneAlloy", 2), ("M:MoonwoodWood", 5)),
        new CraftDef("GrowthLamp", 1, ("336", 1), ("M:ArcaneAlloy", 2), ("M:EarthCrystal", 5)),
        new CraftDef("FertilityLamp", 1, ("336", 1), ("M:ArcaneAlloy", 2), ("M:LightCrystal", 5)),
        new CraftDef("SwiftGem", 1, ("M:AirCrystal", 5), ("M:ArcaneAlloy", 1)),
        new CraftDef("FarsightedGem", 1, ("M:WaterCrystal", 5), ("M:ArcaneAlloy", 1)),
        new CraftDef("FierceGem", 1, ("M:FireCrystal", 5), ("M:ArcaneAlloy", 1)),
        new CraftDef("BackpackGem", 1, ("M:EarthCrystal", 5), ("M:ArcaneAlloy", 1)),
        new CraftDef("CleverGem", 1, ("M:LightCrystal", 5), ("M:ArcaneAlloy", 1)),
        new CraftDef("SturdyGem", 1, ("M:ShadowCrystal", 5), ("M:ArcaneAlloy", 1)),
        new CraftDef("TrottingTrunk", 1, ("709", 30), ("M:ArcaneAlloy", 3), ("M:WovenCloth", 3)),
        new CraftDef("TwinMirror", 2, ("338", 4), ("M:ArcaneAlloy", 2)),
        new CraftDef("SelfStirringCauldron", 1, ("335", 5), ("M:ArcaneAlloy", 3), ("787", 1)),
    };

    private static (string, int)[] I(params (string, int)[] x) => x;
    private static (Essence, int)[] E(params (Essence, int)[] x) => x;

    public static readonly IReadOnlyList<MagicRecipe> Magic = new[]
    {
        new MagicRecipe("witchlight", Station.Cauldron, "witchlight", "Witchlight", 1, I(("388", 2), ("382", 1)), E((Essence.Light, 5))),
        new MagicRecipe("bright-coal", Station.Cauldron, "bright-coal", "BrightCoal", 2, I(("382", 5)), E((Essence.Fire, 8))),
        new MagicRecipe("arcane-alloy", Station.Cauldron, "arcane-alloy", "ArcaneAlloy", 1, I(("335", 1)), E((Essence.Earth, 8), (Essence.Fire, 5))),
        new MagicRecipe("woven-cloth", Station.Cauldron, "woven-cloth", "WovenCloth", 1, I(("771", 10)), E((Essence.Air, 8), (Essence.Light, 3))),
        new MagicRecipe("elderwood-seed", Station.Cauldron, "elderwood", "ElderwoodSeed", 1, I(("309", 1)), E((Essence.Earth, 10))),
        new MagicRecipe("cinder-seed", Station.Cauldron, "cinder-flower", "CinderFlower", 2, I(("418", 1)), E((Essence.Fire, 8))),
        new MagicRecipe("transmute-iron", Station.Cauldron, "transmute", "335", 1, I(("334", 2)), E((Essence.Fire, 8))),
        new MagicRecipe("transmute-gold", Station.Cauldron, "transmute", "336", 1, I(("335", 2)), E((Essence.Fire, 10), (Essence.Light, 8))),
        new MagicRecipe("double-copper", Station.Cauldron, "ore-doubling", "378", 10, I(("378", 5)), E((Essence.Earth, 10))),
        new MagicRecipe("double-iron", Station.Cauldron, "ore-doubling", "380", 10, I(("380", 5)), E((Essence.Earth, 15))),
        new MagicRecipe("double-gold", Station.Cauldron, "ore-doubling", "384", 10, I(("384", 5)), E((Essence.Earth, 20), (Essence.Light, 5))),
        new MagicRecipe("copy-clay", Station.Cauldron, "copying", "330", 3, I(("330", 1)), E((Essence.Earth, 4), (Essence.Water, 3))),
        new MagicRecipe("copy-slime", Station.Cauldron, "copying", "766", 5, I(("766", 1)), E((Essence.Shadow, 3), (Essence.Water, 3))),
        new MagicRecipe("copy-fiber", Station.Cauldron, "copying", "771", 8, I(("771", 2)), E((Essence.Air, 4))),
        new MagicRecipe("moonwood-seed", Station.Cauldron, "moonwood", "MoonwoodSeed", 1, I(("311", 1)), E((Essence.Light, 15), (Essence.Shadow, 15))),
        new MagicRecipe("air-beans", Station.Cauldron, "essence-beans", "AirBeanSeeds", 1, I(("M:EssenceBean", 1)), E((Essence.Air, 10))),
        new MagicRecipe("water-beans", Station.Cauldron, "essence-beans", "WaterBeanSeeds", 1, I(("M:EssenceBean", 1)), E((Essence.Water, 10))),
        new MagicRecipe("fire-beans", Station.Cauldron, "essence-beans", "FireBeanSeeds", 1, I(("M:EssenceBean", 1)), E((Essence.Fire, 10))),
        new MagicRecipe("earth-beans", Station.Cauldron, "essence-beans", "EarthBeanSeeds", 1, I(("M:EssenceBean", 1)), E((Essence.Earth, 10))),
        new MagicRecipe("light-beans", Station.Cauldron, "essence-beans", "LightBeanSeeds", 1, I(("M:EssenceBean", 1)), E((Essence.Light, 10))),
        new MagicRecipe("shadow-beans", Station.Cauldron, "essence-beans", "ShadowBeanSeeds", 1, I(("M:EssenceBean", 1)), E((Essence.Shadow, 10))),

        new MagicRecipe("elderwood-wand", Station.Workbench, "elderwood-wand", "ElderwoodWand", 1, I(("M:TwigWand", 1), ("M:ElderwoodWood", 10), ("336", 1)), E((Essence.Earth, 20), (Essence.Air, 15))),
        new MagicRecipe("moonwood-wand", Station.Workbench, "moonwood-wand", "MoonwoodWand", 1, I(("M:ElderwoodWand", 1), ("M:MoonwoodWood", 10), ("337", 2)), E((Essence.Light, 50), (Essence.Shadow, 50))),
        new MagicRecipe("ember", Station.Workbench, "focus-ember", "EmberFocus", 1, I(("82", 2), ("M:ArcaneAlloy", 1)), E((Essence.Fire, 25))),
        new MagicRecipe("rime", Station.Workbench, "focus-rime", "RimeFocus", 1, I(("84", 2), ("M:ArcaneAlloy", 1)), E((Essence.Water, 25))),
        new MagicRecipe("spark", Station.Workbench, "focus-spark", "SparkFocus", 1, I(("338", 2), ("M:ArcaneAlloy", 1)), E((Essence.Air, 25))),
        new MagicRecipe("delve", Station.Workbench, "focus-delve", "DelveFocus", 1, I(("86", 2), ("M:ArcaneAlloy", 1)), E((Essence.Earth, 25))),
        new MagicRecipe("lantern", Station.Workbench, "focus-lantern", "LanternFocus", 1, I(("768", 3), ("M:ArcaneAlloy", 1)), E((Essence.Light, 25))),
        new MagicRecipe("bloom", Station.Workbench, "focus-bloom", "BloomFocus", 1, I(("M:CinderFlower", 3), ("M:ArcaneAlloy", 1)), E((Essence.Water, 20), (Essence.Earth, 20))),
        new MagicRecipe("blink", Station.Workbench, "focus-blink", "BlinkFocus", 1, I(("769", 5), ("M:ArcaneAlloy", 2)), E((Essence.Shadow, 30), (Essence.Air, 20))),
        new MagicRecipe("mason", Station.Workbench, "focus-mason", "MasonFocus", 1, I(("390", 50), ("M:ArcaneAlloy", 2)), E((Essence.Earth, 30))),
        new MagicRecipe("stronger", Station.Workbench, "focus-upgrades", "StrongerCharm", 1, I(("M:ArcaneAlloy", 2), ("M:FireCrystal", 5)), E((Essence.Fire, 20))),
        new MagicRecipe("thrifty", Station.Workbench, "focus-upgrades", "ThriftyCharm", 1, I(("M:ArcaneAlloy", 2), ("M:EarthCrystal", 5)), E((Essence.Earth, 20))),
        new MagicRecipe("wider", Station.Workbench, "focus-upgrades", "WiderCharm", 1, I(("M:ArcaneAlloy", 2), ("M:AirCrystal", 5)), E((Essence.Air, 20))),
        new MagicRecipe("lucky", Station.Workbench, "focus-upgrades", "LuckyCharm", 1, I(("M:ArcaneAlloy", 2), ("M:LightCrystal", 5)), E((Essence.Light, 20))),
        new MagicRecipe("spectacles", Station.Workbench, "spectacles", "(H)SeersSpectacles", 1, I(("M:SeersLens", 0), ("338", 2), ("M:WovenCloth", 1)), E((Essence.Light, 15))),
        new MagicRecipe("boots", Station.Workbench, "boots", "(B)WayfarerBoots", 1, I(("M:WovenCloth", 2), ("M:ArcaneAlloy", 1)), E((Essence.Air, 25))),
        new MagicRecipe("locket", Station.Workbench, "locket", "(O)EssenceLocket", 1, I(("336", 2), ("M:ArcaneAlloy", 1)), E((Essence.Light, 15), (Essence.Shadow, 15))),
    };

    public static readonly IReadOnlyList<RitualDef> Rituals = new[]
    {
        new RitualDef("empower-axe", "empower-axe", "tool:Axe", new[] { "M:ElderwoodWood", "M:ArcaneAlloy", "M:EarthCrystal", "M:AirCrystal" }, E((Essence.Earth, 30), (Essence.Air, 20)), "empower:axe"),
        new RitualDef("empower-pickaxe", "empower-pickaxe", "tool:Pickaxe", new[] { "337", "M:ArcaneAlloy", "M:EarthCrystal", "M:LightCrystal" }, E((Essence.Earth, 30), (Essence.Light, 20)), "empower:pickaxe"),
        new RitualDef("empower-hoe", "empower-hoe", "tool:Hoe", new[] { "M:ElderwoodWood", "M:ArcaneAlloy", "M:EarthCrystal", "M:EarthCrystal" }, E((Essence.Earth, 40)), "empower:hoe"),
        new RitualDef("empower-can", "empower-can", "tool:WateringCan", new[] { "M:MoonwoodWood", "M:ArcaneAlloy", "M:WaterCrystal", "M:WaterCrystal" }, E((Essence.Water, 40)), "empower:can"),
        new RitualDef("empower-sword", "empower-sword", "tool:Weapon", new[] { "337", "M:ArcaneAlloy", "M:FireCrystal", "M:AirCrystal" }, E((Essence.Fire, 30), (Essence.Air, 20)), "empower:sword"),
        new RitualDef("keen-edge", "enchants", "tool:Weapon", new[] { "72", "M:ShadowCrystal", "M:ShadowCrystal", "M:FireCrystal" }, E((Essence.Shadow, 30), (Essence.Fire, 30)), "enchant:keen"),
        new RitualDef("ward-ring", "ward-ring", "336", new[] { "M:ArcaneAlloy", "86", "M:LightCrystal", "M:EarthCrystal" }, E((Essence.Earth, 25), (Essence.Light, 25)), "(O)WardRing"),
    };
}
