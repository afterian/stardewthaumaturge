namespace StardewThaumaturge.Core;

/// <summary>The wand tiers, upgraded like tools. Order matches the frames of wands.png.</summary>
public enum WandTier { Twig, Elderwood, Moonwood, Starmetal }

public sealed record WandSpec(WandTier Tier, int Capacity, double Speed, int Reach, int UpgradeSlots);

public static class Wands
{
    /// <summary>Essence drawn per second by a Twig Wand.</summary>
    public const double BaseDrainPerSecond = 8;
    public const int LocketBonus = 50;

    public static readonly IReadOnlyList<WandSpec> Specs = new[]
    {
        new WandSpec(WandTier.Twig, 50, 1.0, 5, 0),
        new WandSpec(WandTier.Elderwood, 150, 1.5, 5, 1),
        new WandSpec(WandTier.Moonwood, 300, 2.0, 5, 2),
        new WandSpec(WandTier.Starmetal, 600, 2.5, 7, 2),
    };

    public static WandSpec Spec(WandTier tier) => Specs[(int)tier];

    public static double DrainPerSecond(WandTier tier, bool quickDraw)
        => BaseDrainPerSecond * Spec(tier).Speed * (quickDraw ? 1.25 : 1.0);
}

/// <summary>The essence a player's wand holds.</summary>
public sealed class EssenceBag
{
    public EssenceBag(string? text = null) => Total = int.TryParse(text, out int n) ? Math.Max(0, n) : 0;

    public int Total { get; private set; }
    public string Serialize() => Total.ToString();

    /// <summary>Adds up to the capacity; returns how much did not fit.</summary>
    public int Add(int n, int capacity)
    {
        int fit = Math.Clamp(capacity - Total, 0, n);
        Total += fit;
        return n - fit;
    }

    public bool Has(int n) => Total >= n;

    public bool TrySpend(int n)
    {
        if (Total < n)
            return false;
        Total -= n;
        return true;
    }
}

/// <summary>What happened to a wellspring and a wand during one sip.</summary>
public readonly record struct DrainResult(int Taken, int Overflow, bool Emptied);

public static class DrainRules
{
    /// <summary>Essence that does not fit becomes Insight at this rate.</summary>
    public const int OverflowPerInsight = 5;
    /// <summary>Radiant wellsprings give one Insight for this much essence.</summary>
    public const int RadiantPerInsight = 8;

    /// <summary>
    /// Draws up to <paramref name="amount"/> from the wellspring into the bag; anything the wand can't
    /// hold is still drained (overflow).
    /// </summary>
    public static DrainResult Drain(Wellspring w, EssenceBag bag, int capacity, int amount)
    {
        int taken = Math.Min(amount, w.Amount);
        w.Amount -= taken;
        int overflow = bag.Add(taken, capacity);
        return new DrainResult(taken, overflow, w.Amount == 0);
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
        int room = Limit(w) - w.Amount;
        if (room <= 0)
            return false;
        w.Amount += Math.Min(room, PerBite * bites);
        // Full at its size: it swells to the next one and has room again.
        if (w.Size < WellspringSize.Large && w.Amount >= Limit(w))
            w.Size++;
        return true;
    }
}
