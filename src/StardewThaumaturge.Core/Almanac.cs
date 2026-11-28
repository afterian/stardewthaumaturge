namespace StardewThaumaturge.Core;

/// <summary>Something bought with Insight. Cost 0 is known from the start.</summary>
public sealed record AlmanacEntry(string Id, int Chapter, int Cost);

/// <summary>A goal that ticks itself off, per player.</summary>
public sealed record AlmanacGoal(string Id, int Chapter, Func<GuideState, bool> Done);

/// <summary>What the goals look at.</summary>
public sealed record GuideState(bool HasLens, bool HasSeenWellspring, ScanLog Log);

/// <summary>
/// The Almanac's contents as built so far: chapter 1, First Sight. Titles and text are in
/// i18n/default.json under almanac.entry.* and almanac.goal.*.
/// </summary>
public static class Almanac
{
    public const int Chapters = 8;
    public const int ScansForChapterTwo = 15;

    public static readonly IReadOnlyList<AlmanacEntry> Entries = new[]
    {
        new AlmanacEntry("lens", 1, 0),
        new AlmanacEntry("scanning", 1, 0),
        new AlmanacEntry("wellsprings", 1, 0),
        new AlmanacEntry("types", 1, 5),
    };

    public static readonly IReadOnlyList<AlmanacGoal> Goals = new[]
    {
        new AlmanacGoal("get-lens", 1, s => s.HasLens),
        new AlmanacGoal("see-wellspring", 1, s => s.HasSeenWellspring),
        new AlmanacGoal("first-scan", 1, s => s.Log.Count >= 1),
        new AlmanacGoal("scan-wellspring", 1, s => s.Log.HasPrefix("Wellspring:")),
        new AlmanacGoal("scan-creature", 1, s => s.Log.HasPrefix("NPC:") || s.Log.HasPrefix("Animal:") || s.Log.HasPrefix("Monster:") || s.Log.HasPrefix("Pet:")),
        new AlmanacGoal("scan-fifteen", 1, s => s.Log.Count >= ScansForChapterTwo),
    };

    public static bool Knows(AlmanacEntry entry, IReadOnlyCollection<string> bought) => entry.Cost == 0 || bought.Contains(entry.Id);

    /// <summary>Buys an entry if it is not already known and the Insight is there.</summary>
    public static bool TryBuy(AlmanacEntry entry, ISet<string> bought, ScanLog log)
    {
        if (entry.Cost == 0 || bought.Contains(entry.Id) || !log.TrySpend(entry.Cost))
            return false;
        bought.Add(entry.Id);
        return true;
    }
}
