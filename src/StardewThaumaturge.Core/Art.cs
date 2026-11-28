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
    public static readonly ArtSheet EssenceIcons = new("essence-icons", 96, 16);
    public static readonly ArtSheet AlmanacFrame = new("almanac-frame", 48, 48);
    public static readonly ArtSheet AlmanacChapters = new("almanac-chapters", 128, 16);
    public static readonly ArtSheet ScanCursor = new("scan-cursor", 64, 16);             // ready, new, scanned, busy
    public static readonly ArtSheet ScanMinigame = new("scan-minigame", 384, 32);        // ring 6, mote 4, hit, miss
    public static readonly ArtSheet ScanSparkle = new("scan-sparkle", 96, 16);

    public static readonly IReadOnlyList<ArtSheet> All = new[]
    {
        SeersLens, AlmanacItem, Wellspring, WellspringTypes, WellspringHungry, EssenceIcons,
        AlmanacFrame, AlmanacChapters, ScanCursor, ScanMinigame, ScanSparkle,
    };
}

/// <summary>Which in-game play-test covers each feature. A test checks every scenario named here exists.</summary>
public static class PlayTestCoverage
{
    public static readonly IReadOnlyDictionary<string, string> Features = new Dictionary<string, string>
    {
        ["art"] = "art",
        ["wizard-letter"] = "first-letter",
        ["wellsprings"] = "see-wellsprings",
        ["scanning"] = "scan-minigame",
        ["almanac"] = "almanac",
    };
}
