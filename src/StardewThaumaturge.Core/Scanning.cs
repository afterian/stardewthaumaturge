namespace StardewThaumaturge.Core;

/// <summary>How much a first scan is worth.</summary>
public enum ScanGroup { Everyday = 1, Valley = 2, Creature = 3, Wonder = 5 }

/// <summary>What one player has scanned and the Insight they hold. Stored as two strings.</summary>
public sealed class ScanLog
{
    private readonly HashSet<string> scanned;

    public ScanLog(string? scannedText = null, int insight = 0)
    {
        scanned = new HashSet<string>((scannedText ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries), StringComparer.Ordinal);
        Insight = Math.Max(0, insight);
    }

    public int Insight { get; private set; }
    public int Count => scanned.Count;
    public IReadOnlyCollection<string> Keys => scanned;
    public bool Has(string key) => scanned.Contains(key);
    public bool HasPrefix(string prefix) => scanned.Any(k => k.StartsWith(prefix, StringComparison.Ordinal));
    public string Serialize() => string.Join('\n', scanned.OrderBy(k => k, StringComparer.Ordinal));

    /// <summary>Records a scan; returns the Insight gained (0 if already known).</summary>
    public int Record(string key, ScanGroup group, bool clean)
    {
        if (key.Length == 0 || !scanned.Add(key))
            return 0;
        int gain = (int)group + (clean ? 1 : 0);
        Insight += gain;
        return gain;
    }

    public void Add(int insight) => Insight = Math.Max(0, Insight + insight);

    public bool TrySpend(int cost)
    {
        if (cost < 0 || cost > Insight)
            return false;
        Insight -= cost;
        return true;
    }
}

/// <summary>
/// The few seconds of the scanning game: motes drift around the target while a ring closes on it,
/// three times. A press counts when the ring is nearly closed and the scanner is over the target.
/// Distances are in tiles.
/// </summary>
public sealed class ScanMinigame
{
    public const int Rounds = 3;
    public const int HitsToPass = 2;
    public const double RoundSeconds = 2.2;
    public const double RingStart = 2.0;
    public const double RingWindow = 1.2;    // a press counts once the ring radius is this small (the last 60% of a round)
    public const double AimRadius = 2.0;     // how far from the target the scanner may be

    private double elapsed;
    private bool pressed;

    public int Round { get; private set; }
    public int Hits { get; private set; }
    public bool Finished => Round >= Rounds;
    public bool Passed => Finished && Hits >= HitsToPass;
    public bool Clean => Finished && Hits == Rounds;
    public bool? LastPressHit { get; private set; }

    /// <summary>Ring radius now: closes from <see cref="RingStart"/> to 0 over a round.</summary>
    public double RingRadius => RingStart * Math.Max(0, 1 - elapsed / RoundSeconds);

    public void Update(double seconds)
    {
        if (Finished)
            return;
        elapsed += seconds;
        if (elapsed >= RoundSeconds)
        {
            Round++;
            elapsed = 0;
            pressed = false;
        }
    }

    /// <summary>One press per round. <paramref name="aim"/> is how far the scanner is from the target.</summary>
    public bool Press(double aim)
    {
        if (Finished || pressed)
            return false;
        pressed = true;
        bool hit = RingRadius <= RingWindow && aim <= AimRadius;
        if (hit)
            Hits++;
        LastPressHit = hit;
        return hit;
    }
}
