using StardewThaumaturge.Core;
using StardewValley;

namespace StardewThaumaturge;

/// <summary>One player's progress, kept in their modData so it is saved and synced by the game.</summary>
internal static class PlayerData
{
    public static ScanLog Log(Farmer who)
    {
        who.modData.TryGetValue(Ids.Scanned, out string? scanned);
        who.modData.TryGetValue(Ids.Insight, out string? insight);
        return new ScanLog(scanned, int.TryParse(insight, out int n) ? n : 0);
    }

    public static void Save(Farmer who, ScanLog log)
    {
        who.modData[Ids.Scanned] = log.Serialize();
        who.modData[Ids.Insight] = log.Insight.ToString();
    }

    public static HashSet<string> Bought(Farmer who)
    {
        who.modData.TryGetValue(Ids.Bought, out string? text);
        return new HashSet<string>((text ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries));
    }

    public static void SaveBought(Farmer who, IEnumerable<string> bought) => who.modData[Ids.Bought] = string.Join(',', bought);

    public static GuideState Guide(Farmer who) => new(
        HasLens: who.Items.Any(i => i?.QualifiedItemId == Ids.QLens),
        HasSeenWellspring: who.modData.ContainsKey(Ids.SeenWellspring),
        Log: Log(who));
}
