namespace StardewThaumaturge.Core;

/// <summary>
/// Something bought with Insight. Cost 0 is known from the start. <see cref="Recipes"/> are crafting
/// recipes (item names) taught by buying it; magic recipes and rituals name their entry instead.
/// </summary>
public sealed record AlmanacEntry(string Id, int Chapter, int Cost, params string[] Recipes);

/// <summary>A goal that ticks itself off, per player.</summary>
public sealed record AlmanacGoal(string Id, int Chapter, Func<GuideState, bool> Done);

/// <summary>What the goals and chapter gates look at.</summary>
public sealed record GuideState
{
    public ScanLog Log { get; init; } = new();
    public IReadOnlyCollection<string> Bought { get; init; } = Array.Empty<string>();
    /// <summary>Milestone flags the game sets as things happen ("seen-wellspring", "drained", ...).</summary>
    public IReadOnlyCollection<string> Done { get; init; } = Array.Empty<string>();
    public IReadOnlyCollection<string> Items { get; init; } = Array.Empty<string>();
    public int MineLevel { get; init; }
    public bool JunimosSeen { get; init; }

    public bool Has(string item) => Items.Contains(item);
    public bool Did(string flag) => Done.Contains(flag);
    public bool Knows(string entry) => Bought.Contains(entry);
}

/// <summary>
/// The Almanac's chapters, entries and goals. Text is in i18n/default.json under almanac.*.
/// </summary>
public static class Almanac
{
    public const int Chapters = 8;
    /// <summary>Chapters 1 to this are playable; The Beyond waits for its art.</summary>
    public const int BuiltChapters = 7;
    public const int ScansForChapterTwo = 15;
    // Mine levels that open the later chapters: the wand is for the Mines, so it starts early.
    public const int FociMineLevel = 10;
    public const int ImbuingMineLevel = 40;
    public const int DeepMineLevel = 80;
    public const string LetterGiftFlag = "chapter-gift-";

    private static AlmanacEntry A(string id, int chapter, int cost, params string[] recipes) => new(id, chapter, cost, recipes);

    public static readonly IReadOnlyList<AlmanacEntry> Entries = new[]
    {
        A("lens", 1, 0), A("scanning", 1, 0), A("wellsprings", 1, 0), A("types", 1, 5), A("lost-pages", 1, 5),

        A("twig-wand", 2, 5, "TwigWand"), A("wand-zap", 2, 0), A("draining", 2, 0), A("quick-draw", 2, 10), A("crystals", 2, 5), A("glimmer-sense", 2, 10),

        A("cauldron", 3, 10, "Cauldron"), A("charcoal", 3, 0), A("witchlight", 3, 5), A("bright-coal", 3, 5), A("arcane-alloy", 3, 10), A("woven-cloth", 3, 10),
        A("elderwood", 3, 10), A("cinder-flower", 3, 5), A("transmute", 3, 15), A("ore-doubling", 3, 20), A("copying", 3, 15),
        A("distiller", 3, 15, "Distiller"), A("essence-jar", 3, 10, "EssenceJar"), A("hungry-chest", 3, 10, "HungryChest"),

        A("golem-bell", 4, 10, "GolemBell", "StrawGolem"), A("golem-core", 4, 10), A("job-gather", 4, 5, "GatherHat"), A("job-harvest", 4, 10, "HarvestHat"),
        A("job-porter", 4, 10, "PorterHat"), A("job-water", 4, 10, "WaterHat"), A("rig-elderwood", 4, 15, "ElderwoodGolem"),
        A("job-lumber", 4, 10, "LumberHat"), A("job-rancher", 4, 15, "RancherHat"), A("job-tender", 4, 15, "TenderHat"),
        A("rig-stone", 4, 20, "StoneGolem"), A("job-miner", 4, 10, "MinerHat"), A("job-grass", 4, 5, "GrassCutterHat"), A("golem-hats", 4, 5, "TopHat", "RedCap", "BowTie", "TinySpectacles"),

        A("workbench", 5, 15, "ArcaneWorkbench"), A("elderwood-wand", 5, 20), A("focus-ember", 5, 10), A("focus-rime", 5, 10),
        A("focus-delve", 5, 10), A("focus-spark", 5, 10), A("focus-lantern", 5, 10), A("focus-bloom", 5, 10), A("focus-upgrades", 5, 20), A("focus-heartstring", 5, 5),
        A("spectacles", 5, 15), A("boots", 5, 15), A("locket", 5, 15), A("charging-pedestal", 5, 15, "ChargingPedestal"),
        A("paving", 5, 5, "SwiftPaving", "WardingPaving"), A("arcane-lamp", 5, 10, "ArcaneLamp"),

        A("altar", 6, 25, "ImbuingAltar", "ImbuingPedestal"), A("ritual-paving", 6, 10, "RitualPaving"), A("moonwood", 6, 20), A("wellspring-jar", 6, 30, "WellspringJar"),
        A("empower-axe", 6, 15), A("empower-pickaxe", 6, 15), A("empower-hoe", 6, 15), A("empower-can", 6, 15), A("empower-sword", 6, 15),
        A("enchants", 6, 20), A("ward-ring", 6, 20), A("growth-lamp", 6, 15, "GrowthLamp"), A("fertility-lamp", 6, 15, "FertilityLamp"),
        A("rig-iron", 6, 25, "IronGolem"), A("golem-upgrades", 6, 20, "SwiftGem", "FarsightedGem", "FierceGem", "BackpackGem", "CleverGem", "SturdyGem"),
        A("job-guard", 6, 10, "GuardHat"), A("job-fisher", 6, 10, "FisherHat"), A("trunk", 6, 25, "TrottingTrunk"),

        A("moonwood-wand", 7, 30), A("focus-blink", 7, 15), A("focus-mason", 7, 15), A("twin-mirrors", 7, 25, "TwinMirror"),
        A("self-stirring", 7, 25, "SelfStirringCauldron"), A("murk", 7, 10), A("essence-beans", 7, 20), A("hoarder", 7, 15),
    };

    private static AlmanacGoal G(string id, int chapter, Func<GuideState, bool> done) => new(id, chapter, done);

    public static readonly IReadOnlyList<AlmanacGoal> Goals = new[]
    {
        G("get-lens", 1, s => s.Has("SeersLens")),
        G("see-wellspring", 1, s => s.Did("seen-wellspring")),
        G("first-scan", 1, s => s.Log.Count >= 1),
        G("scan-wellspring", 1, s => s.Log.HasPrefix("Wellspring:")),
        G("scan-creature", 1, s => s.Log.HasPrefix("NPC:") || s.Log.HasPrefix("Animal:") || s.Log.HasPrefix("Monster:") || s.Log.HasPrefix("Pet:")),
        G("scan-fifteen", 1, s => s.Log.Count >= ScansForChapterTwo),

        G("make-wand", 2, s => s.Did("held-wand")),
        G("first-drain", 2, s => s.Did("drained")),
        G("empty-wellspring", 2, s => s.Did("emptied")),
        G("find-crystal", 2, s => s.Did("found-crystal")),

        G("use-cauldron", 3, s => s.Did("cauldron")),
        G("distil", 3, s => s.Did("distilled")),
        G("plant-elderwood", 3, s => s.Did("planted-elderwood")),

        G("ring-bell", 4, s => s.Did("golem-placed")),
        G("golem-harvest", 4, s => s.Did("golem-worked-Harvest")),
        G("golem-porter", 4, s => s.Did("golem-worked-Porter")),

        G("upgrade-wand", 5, s => s.Did("held-elderwood-wand")),
        G("cast-focus", 5, s => s.Did("cast")),

        G("first-ritual", 6, s => s.Did("ritual")),
        G("bottle-wellspring", 6, s => s.Did("captured")),

        G("wipe-murk", 7, s => s.Did("wiped-murk")),
        G("meet-hoarder", 7, s => s.Did("met-hoarder")),
    };

    /// <summary>Whether a chapter is open to this player.</summary>
    public static bool ChapterOpen(int chapter, GuideState s) => chapter switch
    {
        1 => true,
        2 => s.Log.Count >= ScansForChapterTwo,
        // Opens as soon as the wand has held essence, so there is always something to spend it on.
        3 => ChapterOpen(2, s) && s.Did("drained"),
        // Golems change a farm a lot, so they come after the first Imbuing ritual (chapter 6).
        4 => ChapterOpen(6, s) && s.Did("ritual"),
        5 => ChapterOpen(3, s) && s.MineLevel >= FociMineLevel,
        6 => ChapterOpen(5, s) && s.MineLevel >= ImbuingMineLevel,
        7 => ChapterOpen(6, s) && s.MineLevel >= DeepMineLevel,
        _ => false,
    };

    /// <summary>
    /// The one thing to do next, for the Almanac's "Next step" line: an i18n key under next.*.
    /// </summary>
    public static string NextStep(GuideState s)
    {
        if (!s.Has("SeersLens") && s.Log.Count == 0) return "next.lens";
        if (!s.Did("held-wand"))
        {
            if (!ChapterOpen(2, s)) return "next.study";
            return s.Knows("twig-wand") ? "next.craft-wand" : "next.learn-wand";
        }
        if (!s.Did("drained")) return "next.drain";
        if (!s.Did("cauldron")) return s.Knows("cauldron") ? "next.use-cauldron" : "next.learn-cauldron";
        if (!s.Did("distilled")) return "next.distil";
        if (!s.Did("held-elderwood-wand")) return ChapterOpen(5, s) ? "next.upgrade-wand" : "next.artifice";
        if (!s.Did("ritual")) return ChapterOpen(6, s) ? "next.ritual" : "next.imbuing";
        if (!s.Did("golem-placed")) return "next.golem";
        return ChapterOpen(7, s) ? "next.deep" : "next.deep-locked";
    }

    public static bool Knows(AlmanacEntry entry, IReadOnlyCollection<string> bought) => entry.Cost == 0 || bought.Contains(entry.Id);

    public static bool ChapterComplete(int chapter, GuideState s) => Goals.Where(g => g.Chapter == chapter) is var goals && goals.Any() && goals.All(g => g.Done(s));

    /// <summary>Buys an entry if it is not already known and the Insight is there.</summary>
    public static bool TryBuy(AlmanacEntry entry, ISet<string> bought, ScanLog log)
    {
        if (entry.Cost == 0 || bought.Contains(entry.Id) || !log.TrySpend(entry.Cost))
            return false;
        bought.Add(entry.Id);
        return true;
    }
}
