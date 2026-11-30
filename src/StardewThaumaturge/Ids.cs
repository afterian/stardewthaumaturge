namespace StardewThaumaturge;

/// <summary>Every string ID in one place.</summary>
internal static class Ids
{
    public const string Prefix = "afterian.StardewThaumaturge";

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

    public const string Flags = Prefix + "/Flags";
    public const string Essence = Prefix + "/Essence";

    /// <summary>The mod's item id for a short name, e.g. Item("TwigWand").</summary>
    public static string Item(string name) => Prefix + "_" + name;

    /// <summary>Wands are weapons, so they are swung like one; everything else small is an object.</summary>
    public static bool IsWand(string name) => name is "TwigWand" or "ElderwoodWand" or "MoonwoodWand";

    public static string QItem(string name) => (IsWand(name) ? "(W)" : "(O)") + Item(name);
    public static string QBig(string name) => "(BC)" + Item(name);

    /// <summary>A catalogue reference ("388", "M:Name", "(H)Name", or a big craftable's name) as a qualified id.</summary>
    /// <summary>A real item for a ritual reference: a tool or "any" centre becomes an example vanilla item.</summary>
    public static string Sample(string reference) => reference switch
    {
        "tool:Axe" => "(T)IridiumAxe", "tool:Pickaxe" => "(T)IridiumPickaxe", "tool:Hoe" => "(T)IridiumHoe",
        "tool:WateringCan" => "(T)IridiumWateringCan", "tool:Weapon" => "(W)4",
        "boots:any" => "(B)504", "ring:any" => "(O)529",
        _ => Q(reference),
    };

    public static string Q(string reference)
    {
        if (reference.StartsWith("M:")) return QItem(reference[2..]);
        if (reference.StartsWith("(")) { int end = reference.IndexOf(')') + 1; return reference[..end] + Item(reference[end..]); }
        if (reference.Length > 0 && char.IsDigit(reference[0])) return "(O)" + reference;
        return Core.Catalog.Bigs.Any(b => b.Name == reference) ? QBig(reference) : QItem(reference);
    }

    /// <summary>The short name of one of the mod's items, or null.</summary>
    public static string? NameOf(StardewValley.Item? item)
        => item != null && item.ItemId.StartsWith(Prefix + "_", StringComparison.Ordinal) ? item.ItemId[(Prefix.Length + 1)..] : null;

    /// <summary>Farm modData: the wellsprings, written by the host, read by everyone.</summary>
    public const string Wellsprings = Prefix + "/Wellsprings";
    public const string LastEmptied = Prefix + "/LastEmptied";

    /// <summary>Game asset name for one of the mod's sprite sheets.</summary>
    public static string Texture(string sheet) => $"Mods/{Prefix}/{sheet}";
}
