namespace StardewThaumaturge.Core;

/// <summary>What the Distiller gets out of an item.</summary>
public static class Distilling
{
    /// <summary>Per single item. Item ids are unqualified object ids or "M:Name"; category is the game's.</summary>
    public static IReadOnlyList<(Essence Essence, int Amount)> Melt(string id, int category)
    {
        (Essence, int)[] One(Essence e, int n) => new[] { (e, n) };
        for (int i = 0; i < 6; i++)
            if (id == "M:" + Catalog.CrystalNames[i])
                return One((Essence)i, 10);
        switch (id)
        {
            case "771": return One(Essence.Air, 1);       // Fiber
            case "767": return One(Essence.Air, 5);       // Bat Wing
            case "62": case "84": return One(Essence.Water, 5);
            case "382": return One(Essence.Fire, 3);      // Coal
            case "82": return One(Essence.Fire, 8);       // Fire Quartz
            case "M:BrightCoal": return One(Essence.Fire, 8);
            case "390": return One(Essence.Earth, 1);     // Stone (5 per batch)
            case "86": return One(Essence.Earth, 8);      // Earth Crystal
            case "80": return One(Essence.Light, 3);      // Quartz
            case "768": return One(Essence.Light, 8);     // Solar Essence
            case "766": return One(Essence.Shadow, 1);    // Slime
            case "769": return One(Essence.Shadow, 8);    // Void Essence
            case "M:CinderFlower": return One(Essence.Fire, 6);
            case "M:ShimmerLeaf": return One(Essence.Light, 6);
            case "M:EssenceBean": return new[] { (Essence.Light, 2), (Essence.Shadow, 2) };
        }
        return category switch
        {
            -4 => One(Essence.Water, 4),                                       // fish
            -75 => new[] { (Essence.Earth, 2), (Essence.Water, 1) },           // vegetables
            -79 => new[] { (Essence.Earth, 2), (Essence.Light, 1) },           // fruit
            -81 => new[] { (Essence.Earth, 2), (Essence.Air, 1) },             // forage
            -80 => new[] { (Essence.Light, 2), (Essence.Earth, 1) },           // flowers
            -2 => One(Essence.Light, 4),                                       // gems
            -15 => One(Essence.Earth, 2),                                      // metals
            -28 => One(Essence.Shadow, 3),                                     // monster loot
            _ => Array.Empty<(Essence, int)>(),
        };
    }

    /// <summary>How many of a stack one overnight batch takes (stone and other small things in fives).</summary>
    public static int BatchSize(string id) => id is "390" or "771" or "766" ? 5 : 1;
}

/// <summary>An Essence Jar holds one essence.</summary>
public static class JarRules
{
    public const int Capacity = 100;
    public const int Range = 6;

    public static int Room(Essence? held, int amount, Essence incoming)
        => held == null || amount == 0 || held == incoming ? Capacity - amount : 0;

    /// <summary>The fill frame (level 0-7, two shimmer frames each).</summary>
    public static int FillFrame(int amount, int shimmer) => (amount <= 0 ? 0 : 1 + Math.Min(6, (amount - 1) * 7 / Capacity)) * 2 + shimmer;
}

/// <summary>Things near the altar steady a ritual. Different kinds count far more than many of one.</summary>
public static class Stability
{
    public const int Range = 6;
    public const int Full = 100;

    /// <summary><paramref name="decor"/> is one kind name per steadying thing in range.</summary>
    public static int Score(IEnumerable<string> decor)
        => Math.Min(Full, decor.GroupBy(k => k).Sum(g => 12 + Math.Min(3, g.Count() - 1) * 3));

    /// <summary>Chance of a mishap each check (every few seconds) for a given score.</summary>
    public static double MishapChance(int score) => Math.Max(0.02, 0.45 * (1 - score / (double)Full));
}

public enum Mishap { None, FallenItem, MurkPuff }

/// <summary>A running ritual: about half a minute, consuming the pedestals one by one.</summary>
public sealed class RitualRun
{
    public const double Seconds = 28;
    public const double CheckEvery = 3.5;
    public const double MishapPatience = 14;   // an unfixed mishap this long collapses the ritual

    private double elapsed, sinceCheck, mishapFor;

    public RitualRun(int stability) => Steadiness = stability;

    public int Steadiness { get; }
    public double Progress => Math.Min(1, elapsed / Seconds);
    public Mishap Mishap { get; private set; }
    /// <summary>Which pedestal (0-3) a fallen item came from.</summary>
    public int MishapPedestal { get; private set; }
    public bool Collapsed { get; private set; }
    public bool Complete => !Collapsed && elapsed >= Seconds && Mishap == Mishap.None;
    public int PedestalsConsumed => Math.Min(4, (int)(Progress * 5));

    /// <summary>Advances time. While a jar is dry (<paramref name="waiting"/>) nothing moves.</summary>
    public void Update(double seconds, bool waiting, Random random)
    {
        if (Collapsed || Complete || waiting)
            return;
        if (Mishap != Mishap.None)
        {
            mishapFor += seconds;
            if (mishapFor >= MishapPatience)
                Collapsed = true;
            return;
        }
        elapsed += seconds;
        sinceCheck += seconds;
        if (sinceCheck >= CheckEvery && elapsed < Seconds - 1)
        {
            sinceCheck = 0;
            if (random.NextDouble() < Stability.MishapChance(Steadiness))
            {
                bool canFall = PedestalsConsumed < 4;
                Mishap = canFall && random.Next(2) == 0 ? Mishap.FallenItem : Mishap.MurkPuff;
                MishapPedestal = canFall ? random.Next(PedestalsConsumed, 4) : 0;
                mishapFor = 0;
            }
        }
    }

    public bool Fix(Mishap kind)
    {
        if (Mishap != kind || kind == Mishap.None)
            return false;
        Mishap = Mishap.None;
        return true;
    }
}

/// <summary>The gentle stand-in for warp and taint.</summary>
public static class MurkRules
{
    public const int Max = 100;
    public const int PatchCap = 8;
    /// <summary>Above this the haze shows and the farmer is a touch slower.</summary>
    public const int Noticeable = 30;

    public static int Add(int murk, int amount) => Math.Clamp(murk + amount, 0, Max);

    /// <summary>Chance a new patch appears in the house overnight.</summary>
    public static double PatchChance(int murk) => murk < Noticeable ? 0 : Math.Min(0.8, murk / 120.0);
}

public enum GolemBody { Straw, Elderwood, Stone, Iron }
public enum GolemJob { Gather, Harvest, Water, Porter, Lumber, Rancher, Tender, Guard, Fisher }
public enum GolemUpgrade { Swift, Farsighted, Fierce, Backpack, Clever, Sturdy }   // golem-upgrades.png order

public sealed record GolemSpec(GolemBody Body, int ActionsPerTenMinutes, int CarryStacks, int UpgradeSlots);

public static class GolemRules
{
    public const int BaseRadius = 6;

    public static readonly IReadOnlyList<GolemSpec> Specs = new[]
    {
        new GolemSpec(GolemBody.Straw, 4, 1, 0),
        new GolemSpec(GolemBody.Elderwood, 3, 3, 1),
        new GolemSpec(GolemBody.Stone, 2, 9, 1),
        new GolemSpec(GolemBody.Iron, 2, 18, 2),
    };

    public static GolemSpec Spec(GolemBody body) => Specs[(int)body];

    public static int Actions(GolemBody body, IReadOnlyCollection<GolemUpgrade> up)
        => Spec(body).ActionsPerTenMinutes + (up.Contains(GolemUpgrade.Swift) ? 2 : 0);

    public static int Radius(IReadOnlyCollection<GolemUpgrade> up) => BaseRadius + (up.Contains(GolemUpgrade.Farsighted) ? 4 : 0);

    public static int Carry(GolemBody body, IReadOnlyCollection<GolemUpgrade> up)
        => Spec(body).CarryStacks + (up.Contains(GolemUpgrade.Backpack) ? 6 : 0);

    /// <summary>The nearest tile first, then the next nearest from there, like a sensible helper.</summary>
    public static (int X, int Y)? Nearest((int X, int Y) from, IEnumerable<(int X, int Y)> tiles)
    {
        (int X, int Y)? best = null;
        int bestDistance = int.MaxValue;
        foreach (var t in tiles)
        {
            int d = Math.Abs(t.X - from.X) + Math.Abs(t.Y - from.Y);
            if (d < bestDistance) { best = t; bestDistance = d; }
        }
        return best;
    }

    public static bool InArea((int X, int Y) tile, (int X, int Y) centre, int radius)
        => Math.Abs(tile.X - centre.X) <= radius && Math.Abs(tile.Y - centre.Y) <= radius;
}

/// <summary>Focus costs and power, with upgrades applied.</summary>
public static class Foci
{
    public static (Essence, int)[] Cost(string focus, bool thrifty)
    {
        (Essence, int)[] cost = focus switch
        {
            "Ember" => new[] { (Essence.Fire, 3) },
            "Rime" => new[] { (Essence.Water, 3) },
            "Spark" => new[] { (Essence.Air, 4) },
            "Delve" => new[] { (Essence.Earth, 2) },
            "Bloom" => new[] { (Essence.Water, 2), (Essence.Earth, 2) },
            "Lantern" => new[] { (Essence.Light, 3) },
            "Blink" => new[] { (Essence.Shadow, 4), (Essence.Air, 2) },
            "Mason" => new[] { (Essence.Earth, 1) },
            _ => Array.Empty<(Essence, int)>(),
        };
        return thrifty ? cost.Select(c => (c.Item1, Math.Max(1, c.Item2 - 1))).ToArray() : cost;
    }

    public static int Reach(string focus, bool wider) => (focus switch { "Blink" => 4, "Delve" => 4, "Ember" or "Spark" or "Rime" => 5, _ => 3 }) + (wider ? 2 : 0);

    // The combat foci are upgrades on the bare wand's zap, so none hits softer than it does.
    public static int Damage(string focus, bool stronger) => (focus switch { "Ember" => 34, "Rime" => 40, "Spark" => 32, _ => 0 }) * (stronger ? 2 : 1);

    public static bool IsCombat(string? focus) => focus is "Ember" or "Rime" or "Spark";

    /// <summary>The bare wand's homing bolt. 30 damage drops a green slime (24 health) in one.</summary>
    public const int ZapDamage = 30;
    public const int ZapCost = 3;
    public const int ZapRange = 8;
}
