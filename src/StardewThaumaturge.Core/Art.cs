namespace StardewThaumaturge.Core;

/// <summary>An art export the mod loads: file name (without .png) and its exact pixel size.</summary>
public sealed record ArtSheet(string Name, int Width, int Height);

/// <summary>Every sheet the built features use. A test checks each export against this.</summary>
public static class ArtCatalog
{
    public static readonly ArtSheet SeersLens = new("seers-lens", 16, 16);
    public static readonly ArtSheet AlmanacItem = new("almanac", 16, 16);
    public static readonly ArtSheet Wellspring = new("wellspring", 256, 96);             // 8 frames x 3 sizes, 32 px
    public static readonly ArtSheet WellspringTypes = new("wellspring-types", 128, 32);  // radiant, gloom, flickering, murky
    public static readonly ArtSheet WellspringHungry = new("wellspring-hungry", 320, 32); // idle 4, chomp 4, full 2
    public static readonly ArtSheet AlmanacFrame = new("almanac-frame", 48, 48);
    public static readonly ArtSheet AlmanacChapters = new("almanac-chapters", 128, 16);
    public static readonly ArtSheet ScanCursor = new("scan-cursor", 64, 16);             // ready, new, scanned, busy
    public static readonly ArtSheet ScanMinigame = new("scan-minigame", 384, 32);        // ring 6, mote 4, hit, miss
    public static readonly ArtSheet ScanSparkle = new("scan-sparkle", 96, 16);
    public static readonly ArtSheet Wands = new("wands", 64, 16);
    public static readonly ArtSheet EssenceCrystal = new("essence-crystal", 16, 16);
    public static readonly ArtSheet EssenceMeter = new("essence-meter", 16, 48);
    public static readonly ArtSheet EssenceIcon = new("essence-icon", 16, 16);
    public static readonly ArtSheet DrainStream = new("drain-stream", 96, 16);
    public static readonly ArtSheet WellspringPop = new("wellspring-pop", 192, 32);
    public static readonly ArtSheet LostPage = new("lost-page", 16, 16);
    public static readonly ArtSheet FocusEffects = new("focus-effects", 64, 144);
    public static readonly ArtSheet FocusWheel = new("focus-wheel", 64, 64);
    public static readonly ArtSheet Foci = new("foci", 144, 16);
    public static readonly ArtSheet FocusUpgrades = new("focus-upgrades", 64, 16);
    public static readonly ArtSheet Cauldron = new("cauldron", 64, 32);
    public static readonly ArtSheet Distiller = new("distiller", 64, 32);
    public static readonly ArtSheet EssenceJar = new("essence-jar", 48, 32);
    public static readonly ArtSheet EssenceJarFill = new("essence-jar-fill", 256, 32);
    public static readonly ArtSheet Witchlight = new("witchlight", 64, 16);
    public static readonly ArtSheet BrightCoal = new("bright-coal", 16, 16);
    public static readonly ArtSheet ArcaneAlloy = new("arcane-alloy", 16, 16);
    public static readonly ArtSheet WovenCloth = new("woven-cloth", 16, 16);
    public static readonly ArtSheet MagicPlants = new("magic-plants", 48, 16);
    public static readonly ArtSheet BeanCrop = new("bean-crop", 112, 32);
    public static readonly ArtSheet BeanCropPods = new("bean-crop-pods", 112, 32);
    public static readonly ArtSheet Saplings = new("saplings", 32, 16);
    public static readonly ArtSheet Woods = new("woods", 32, 16);
    public static readonly ArtSheet HungryChest = new("hungry-chest", 48, 32);
    public static readonly ArtSheet GolemStraw = new("golem-straw", 64, 96);
    public static readonly ArtSheet GolemElderwood = new("golem-elderwood", 64, 96);
    public static readonly ArtSheet GolemStone = new("golem-stone", 64, 96);
    public static readonly ArtSheet GolemIron = new("golem-iron", 64, 96);
    public static readonly ArtSheet GolemWorkStraw = new("golem-work-straw", 64, 96);
    public static readonly ArtSheet GolemWorkElderwood = new("golem-work-elderwood", 64, 96);
    public static readonly ArtSheet GolemWorkStone = new("golem-work-stone", 64, 96);
    public static readonly ArtSheet GolemWorkIron = new("golem-work-iron", 64, 96);
    public static readonly ArtSheet GolemItems = new("golem-items", 64, 16);
    public static readonly ArtSheet JobHats = new("job-hats", 112, 16);
    public static readonly ArtSheet JobHatsLate = new("job-hats-late", 32, 16);
    public static readonly ArtSheet JobHatsMore = new("job-hats-more", 32, 16);   // miner, grass cutter
    public static readonly ArtSheet GolemStrawAnims = new("golem-straw-anims", 288, 2592);
    public static readonly ArtSheet GolemElderwoodAnims = new("golem-elderwood-anims", 288, 2592);
    public static readonly ArtSheet GolemStoneAnims = new("golem-stone-anims", 288, 2592);
    public static readonly ArtSheet GolemIronAnims = new("golem-iron-anims", 288, 2592);
    public static readonly ArtSheet GolemStrawSeats = new("golem-straw-anims-seat", 288, 2592);
    public static readonly ArtSheet GolemElderwoodSeats = new("golem-elderwood-anims-seat", 288, 2592);
    public static readonly ArtSheet GolemStoneSeats = new("golem-stone-anims-seat", 288, 2592);
    public static readonly ArtSheet GolemIronSeats = new("golem-iron-anims-seat", 288, 2592);
    public static readonly ArtSheet FishingBobber = new("fishing-bobber", 160, 16);
    public static readonly ArtSheet GolemStrawFishing = new("golem-straw-fishing", 288, 720);
    public static readonly ArtSheet GolemElderwoodFishing = new("golem-elderwood-fishing", 288, 720);
    public static readonly ArtSheet GolemStoneFishing = new("golem-stone-fishing", 288, 720);
    public static readonly ArtSheet GolemIronFishing = new("golem-iron-fishing", 288, 720);
    public static readonly ArtSheet GolemStrawFishingTip = new("golem-straw-fishing-tip", 288, 720);
    public static readonly ArtSheet GolemElderwoodFishingTip = new("golem-elderwood-fishing-tip", 288, 720);
    public static readonly ArtSheet GolemStoneFishingTip = new("golem-stone-fishing-tip", 288, 720);
    public static readonly ArtSheet GolemIronFishingTip = new("golem-iron-fishing-tip", 288, 720);
    public static readonly ArtSheet GolemStrawFishingSeat = new("golem-straw-fishing-seat", 288, 720);
    public static readonly ArtSheet GolemElderwoodFishingSeat = new("golem-elderwood-fishing-seat", 288, 720);
    public static readonly ArtSheet GolemStoneFishingSeat = new("golem-stone-fishing-seat", 288, 720);
    public static readonly ArtSheet GolemIronFishingSeat = new("golem-iron-fishing-seat", 288, 720);
    public static readonly ArtSheet GolemBell = new("golem-bell", 16, 16);
    public static readonly ArtSheet GolemMarkers = new("golem-markers", 63, 9);
    public static readonly ArtSheet GolemSocket = new("golem-socket", 3, 3);
    public static readonly ArtSheet GolemUpgrades = new("golem-upgrades", 96, 16);
    public static readonly ArtSheet GolemCosmeticHats = new("golem-cosmetic-hats", 64, 16);
    public static readonly ArtSheet ArcaneWorkbench = new("arcane-workbench", 32, 32);
    public static readonly ArtSheet SeersSpectacles = new("seers-spectacles", 20, 80);
    public static readonly ArtSheet WayfarerBoots = new("wayfarer-boots", 16, 16);
    public static readonly ArtSheet EssenceLocket = new("essence-locket", 16, 16);
    public static readonly ArtSheet ChargingPedestal = new("charging-pedestal", 48, 32);
    public static readonly ArtSheet Paving = new("paving", 32, 16);
    public static readonly ArtSheet RitualPaving = new("ritual-paving", 64, 16);   // 4 variants
    public static readonly ArtSheet ArcaneLamp = new("arcane-lamp", 32, 32);
    public static readonly ArtSheet ImbuingAltar = new("imbuing-altar", 160, 32);
    public static readonly ArtSheet ImbuingPedestal = new("imbuing-pedestal", 48, 32);
    public static readonly ArtSheet RitualEffects = new("ritual-effects", 224, 16);
    public static readonly ArtSheet RitualMishaps = new("ritual-mishaps", 96, 16);
    public static readonly ArtSheet StabilityGauge = new("stability-gauge", 96, 8);
    public static readonly ArtSheet WellspringJar = new("wellspring-jar", 112, 32);
    public static readonly ArtSheet WellspringJarSwirls = new("wellspring-jar-swirls", 320, 16);
    public static readonly ArtSheet EmpowerMarks = new("empower-marks", 45, 9);
    public static readonly ArtSheet WardRing = new("ward-ring", 48, 16);
    public static readonly ArtSheet GardenLamps = new("garden-lamps", 32, 32);
    public static readonly ArtSheet TrottingTrunk = new("trotting-trunk", 64, 120);
    public static readonly ArtSheet TwinMirrors = new("twin-mirrors", 32, 32);
    public static readonly ArtSheet SelfStirringCauldron = new("self-stirring-cauldron", 64, 32);
    public static readonly ArtSheet Murk = new("murk", 128, 16);
    public static readonly ArtSheet Hoarder = new("hoarder", 64, 160);
    public static readonly ArtSheet HoarderPortrait = new("hoarder-portrait", 128, 64);
    public static readonly ArtSheet TreeElderwoodSpring = new("tree-elderwood-spring", 48, 160);
    public static readonly ArtSheet TreeElderwoodSummer = new("tree-elderwood-summer", 48, 160);
    public static readonly ArtSheet TreeElderwoodFall = new("tree-elderwood-fall", 48, 160);
    public static readonly ArtSheet TreeElderwoodWinter = new("tree-elderwood-winter", 48, 160);
    public static readonly ArtSheet TreeMoonwoodSpring = new("tree-moonwood-spring", 48, 160);
    public static readonly ArtSheet TreeMoonwoodSummer = new("tree-moonwood-summer", 48, 160);
    public static readonly ArtSheet TreeMoonwoodFall = new("tree-moonwood-fall", 48, 160);
    public static readonly ArtSheet TreeMoonwoodWinter = new("tree-moonwood-winter", 48, 160);

    public static readonly IReadOnlyList<ArtSheet> All = new[]
    {
        SeersLens, AlmanacItem, Wellspring, WellspringTypes, WellspringHungry, AlmanacFrame,
        AlmanacChapters, ScanCursor, ScanMinigame, ScanSparkle, Wands, EssenceCrystal,
        EssenceMeter, EssenceIcon, DrainStream, WellspringPop, LostPage, FocusEffects,
        FocusWheel, Foci, FocusUpgrades, Cauldron, Distiller,
        EssenceJar, EssenceJarFill, Witchlight, BrightCoal, ArcaneAlloy,
        WovenCloth, MagicPlants, BeanCrop, BeanCropPods, Saplings, Woods,
        HungryChest, GolemStraw, GolemElderwood, GolemStone, GolemIron, GolemWorkStraw,
        GolemWorkElderwood, GolemWorkStone, GolemWorkIron, GolemItems, JobHats, JobHatsLate,
        JobHatsMore, GolemStrawAnims, GolemElderwoodAnims, GolemStoneAnims, GolemIronAnims,
        GolemStrawSeats, GolemElderwoodSeats, GolemStoneSeats, GolemIronSeats,
        FishingBobber, GolemStrawFishing, GolemElderwoodFishing, GolemStoneFishing, GolemIronFishing,
        GolemStrawFishingTip, GolemElderwoodFishingTip, GolemStoneFishingTip, GolemIronFishingTip,
        GolemStrawFishingSeat, GolemElderwoodFishingSeat, GolemStoneFishingSeat, GolemIronFishingSeat,
        GolemBell, GolemMarkers, GolemSocket, GolemUpgrades, GolemCosmeticHats, ArcaneWorkbench,
        SeersSpectacles, WayfarerBoots, EssenceLocket, ChargingPedestal, Paving, RitualPaving, ArcaneLamp,
        ImbuingAltar, ImbuingPedestal, RitualEffects, RitualMishaps, StabilityGauge, WellspringJar,
        WellspringJarSwirls, EmpowerMarks, WardRing, GardenLamps, TrottingTrunk, TwinMirrors,
        SelfStirringCauldron, Murk, Hoarder, HoarderPortrait, TreeElderwoodSpring, TreeElderwoodSummer,
        TreeElderwoodFall, TreeElderwoodWinter, TreeMoonwoodSpring, TreeMoonwoodSummer, TreeMoonwoodFall, TreeMoonwoodWinter,
    };
}

/// <summary>Which in-game play-test covers each feature. A test checks every scenario named here exists.</summary>
public static class PlayTestCoverage
{
    public static readonly IReadOnlyDictionary<string, string> Features = new Dictionary<string, string>
    {
        ["art"] = "art",
        ["content"] = "content",
        ["wizard-letter"] = "first-letter",
        ["wellsprings"] = "see-wellsprings",
        ["scanning"] = "scan-minigame",
        ["almanac"] = "almanac",
        ["wand"] = "wand-drain",
        ["respawn"] = "drain-respawn",
        ["hungry"] = "hungry-eats",
        ["crystals"] = "crystals-and-pages",
        ["cauldron"] = "cauldron-recipes",
        ["distiller"] = "distil-to-jar",
        ["growing"] = "grow-trees",
        ["golems"] = "golem-jobs",
        ["golem-save"] = "golem-pickup",
        ["foci"] = "foci",
        ["gear"] = "gear",
        ["ritual"] = "ritual",
        ["wellspring-jar"] = "capture-and-use",
        ["empowered-tools"] = "empowered-tools",
        ["murk"] = "murk",
        ["companions"] = "trunk-and-hoarder",
        ["storage"] = "mirrors-and-stirring",
    };
}
