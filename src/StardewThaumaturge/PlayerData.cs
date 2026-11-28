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

    public static void AddInsight(Farmer who, int amount)
    {
        if (amount <= 0)
            return;
        var log = Log(who);
        log.Add(amount);
        Save(who, log);
    }

    public static HashSet<string> Set(Farmer who, string key)
    {
        who.modData.TryGetValue(key, out string? text);
        return new HashSet<string>((text ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries));
    }

    public static void SaveSet(Farmer who, string key, IEnumerable<string> values) => who.modData[key] = string.Join(',', values);

    public static HashSet<string> Bought(Farmer who) => Set(who, Ids.Bought);
    public static void SaveBought(Farmer who, IEnumerable<string> bought) => SaveSet(who, Ids.Bought, bought);
    public static bool Knows(Farmer who, string entry) => Bought(who).Contains(entry);

    /// <summary>Milestone flags for goals ("drained", "found-crystal", ...).</summary>
    public static void Did(Farmer who, string flag)
    {
        var flags = Set(who, Ids.Flags);
        if (flags.Add(flag))
            SaveSet(who, Ids.Flags, flags);
    }

    public static EssenceBag Essence(Farmer who)
    {
        who.modData.TryGetValue(Ids.Essence, out string? text);
        return new EssenceBag(text);
    }

    public static void SaveEssence(Farmer who, EssenceBag bag) => who.modData[Ids.Essence] = bag.Serialize();

    public static GuideState Guide(Farmer who)
    {
        var items = new HashSet<string>();
        foreach (var item in who.Items)
            if (item != null && item.ItemId.StartsWith(Ids.Prefix + "_", StringComparison.Ordinal))
                items.Add(item.ItemId[(Ids.Prefix.Length + 1)..]);
        var flags = Set(who, Ids.Flags);
        if (who.modData.ContainsKey(Ids.SeenWellspring))
            flags.Add("seen-wellspring");
        return new GuideState
        {
            Log = Log(who),
            Bought = Bought(who),
            Done = flags,
            Items = items,
            MineLevel = Math.Min(120, who.deepestMineLevel),
            SkullDepth = Math.Max(0, who.deepestMineLevel - 120),
            WizardHearts = who.getFriendshipHeartLevelForNPC("Wizard"),
            JunimosSeen = Game1.MasterPlayer.mailReceived.Any(m => m.StartsWith("cc", StringComparison.Ordinal))
                || (Game1.MasterPlayer.mailReceived.Contains("JojaMember") && who.getFriendshipHeartLevelForNPC("Wizard") >= 3),
        };
    }
}
