namespace StardewThaumaturge;

/// <summary>Every string ID in one place.</summary>
internal static class Ids
{
    private const string Prefix = "afterian.StardewThaumaturge";

    public const string Lens = Prefix + "_SeersLens";
    public const string Almanac = Prefix + "_Almanac";
    public const string QLens = "(O)" + Lens;
    public const string QAlmanac = "(O)" + Almanac;

    public const string WizardMail = Prefix + "_Wizard";

    /// <summary>Player modData: what this player has done. Saved with the game and shared in multiplayer.</summary>
    public const string Scanned = Prefix + "/Scanned";
    public const string Insight = Prefix + "/Insight";
    public const string Bought = Prefix + "/Bought";
    public const string SeenWellspring = Prefix + "/SeenWellspring";

    /// <summary>Farm modData: the wellsprings, written by the host, read by everyone.</summary>
    public const string Wellsprings = Prefix + "/Wellsprings";
    public const string LastEmptied = Prefix + "/LastEmptied";

    /// <summary>Game asset name for one of the mod's sprite sheets.</summary>
    public static string Texture(string sheet) => $"Mods/{Prefix}/{sheet}";
}
