using StardewModdingAPI.Utilities;

namespace StardewThaumaturge;

/// <summary>Player settings, saved in the mod folder's config.json (kept across Deck updates).</summary>
public sealed class ModConfig
{
    /// <summary>Turns the whole mod on or off without uninstalling it.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Opens the Almanac (you can also use the book itself).</summary>
    public KeybindList AlmanacKey { get; set; } = KeybindList.Parse("K");

    /// <summary>Scanning something new succeeds at once, with no mini game.</summary>
    public bool SkipScanGame { get; set; } = false;

    /// <summary>How many wellsprings exist in the world at once.</summary>
    public int WellspringsInWorld { get; set; } = 60;

    /// <summary>Opens the focus wheel while a wand is in hand.</summary>
    public KeybindList FocusKey { get; set; } = KeybindList.Parse("R, RightStick");

    /// <summary>Murk: a haze, a tiny slow-down and dusty patches at home.</summary>
    public bool MurkEnabled { get; set; } = true;

    /// <summary>Almanac chapters also need progress in the game (mine floors, hearts).</summary>
    public bool ChapterGates { get; set; } = true;

    /// <summary>Lets the thaum_ console commands hand out items and Insight.</summary>
    public bool TestMode { get; set; } = false;

    /// <summary>Writes extra detail to the SMAPI console.</summary>
    public bool VerboseLogging { get; set; } = false;

    /// <summary>How many tiles behind you the Trotting Trunk waits.</summary>
    public float TrunkDistanceTiles { get; set; } = 2.5f;
}
