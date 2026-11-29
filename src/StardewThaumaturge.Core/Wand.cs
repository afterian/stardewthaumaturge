namespace StardewThaumaturge.Core;

/// <summary>The wand tiers, upgraded like tools. Order matches the frames of wands.png.</summary>
public enum WandTier { Twig, Elderwood, Moonwood, Starmetal }

public sealed record WandSpec(WandTier Tier, int Capacity, double Speed, int Reach, int UpgradeSlots);

public static class Wands
{
    /// <summary>Essence drawn per second by a Twig Wand.</summary>
    public const double BaseDrainPerSecond = 8;
    public const int LocketBonus = 25;

    public static readonly IReadOnlyList<WandSpec> Specs = new[]
    {
        new WandSpec(WandTier.Twig, 25, 1.0, 5, 0),
        new WandSpec(WandTier.Elderwood, 75, 1.5, 5, 1),
        new WandSpec(WandTier.Moonwood, 150, 2.0, 5, 2),
        new WandSpec(WandTier.Starmetal, 300, 2.5, 7, 2),
    };

    public static WandSpec Spec(WandTier tier) => Specs[(int)tier];

    public static double DrainPerSecond(WandTier tier, bool quickDraw)
        => BaseDrainPerSecond * Spec(tier).Speed * (quickDraw ? 1.25 : 1.0);
}

/// <summary>What one wand holds of each essence.</summary>
public sealed class EssenceBag
{
    private readonly int[] amounts = new int[6];

    public EssenceBag(string? text = null)
    {
        var parts = (text ?? "").Split(',');
        for (int i = 0; i < 6 && i < parts.Length; i++)
            amounts[i] = int.TryParse(parts[i], out int n) ? Math.Max(0, n) : 0;
    }

    public int this[Essence e] => amounts[(int)e];
    public int Total => amounts.Sum();
    public string Serialize() => string.Join(',', amounts);

    /// <summary>Adds up to the capacity; returns how much did not fit.</summary>
    public int Add(Essence e, int n, int capacity)
    {
        int fit = Math.Clamp(capacity - amounts[(int)e], 0, n);
        amounts[(int)e] += fit;
        return n - fit;
    }

    public bool Has(IReadOnlyDictionary<Essence, int> cost) => cost.All(c => amounts[(int)c.Key] >= c.Value);

    public bool TrySpend(IReadOnlyDictionary<Essence, int> cost)
    {
        if (!Has(cost))
            return false;
        foreach (var (e, n) in cost)
            amounts[(int)e] -= n;
        return true;
    }

    /// <summary>Spends essence of any kind, taking from whatever there is most of.</summary>
    public bool TrySpendAny(int n)
    {
        if (Total < n)
            return false;
        for (; n > 0; n--)
            amounts[Array.IndexOf(amounts, amounts.Max())]--;
        return true;
    }

    public bool TrySpend(Essence e, int n) => TrySpend(new Dictionary<Essence, int> { [e] = n });
}

/// <summary>What happened to a wellspring and a wand during one sip.</summary>
public readonly record struct DrainResult(int Taken, int Overflow, bool Emptied, Essence Essence);

public static class DrainRules
{
    /// <summary>Essence that does not fit becomes Insight at this rate.</summary>
    public const int OverflowPerInsight = 5;
    /// <summary>Radiant wellsprings give one Insight for this much essence.</summary>
    public const int RadiantPerInsight = 8;

    /// <summary>
    /// Draws up to <paramref name="amount"/> from the wellspring into the bag. Whatever is left of the
    /// two essences is taken in turn; anything the wand can't hold is still drained (overflow).
    /// </summary>
    public static DrainResult Drain(Wellspring w, EssenceBag bag, int capacity, int amount)
    {
        bool main = w.MainAmount > 0 && (w.SecondAmount == 0 || w.MainAmount >= w.SecondAmount * 3);
        var essence = main ? w.Main : w.Second;
        int available = main ? w.MainAmount : w.SecondAmount;
        int taken = Math.Min(amount, available);
        if (main) w.MainAmount -= taken;
        else w.SecondAmount -= taken;
        int overflow = bag.Add(essence, taken, capacity);
        return new DrainResult(taken, overflow, w.MainAmount + w.SecondAmount == 0, essence);
    }
}

/// <summary>Hungry wellsprings are the only kind that gains essence: by eating.</summary>
public static class HungryRules
{
    public const int PerBite = 4;
    public const int Reach = 3;

    public static int Limit(Wellspring w) => SpawnDirector.Total(w.Size) * 2;

    /// <summary>Feeds the wellspring; returns false when it is already full.</summary>
    public static bool Feed(Wellspring w, int bites = 1)
    {
        int room = Limit(w) - w.MainAmount - w.SecondAmount;
        if (room <= 0)
            return false;
        w.MainAmount += Math.Min(room, PerBite * bites);
        // Full at its size: it swells to the next one and has room again.
        if (w.Size < WellspringSize.Large && w.MainAmount + w.SecondAmount >= Limit(w))
            w.Size++;
        return true;
    }
}
