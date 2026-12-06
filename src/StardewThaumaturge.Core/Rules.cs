namespace StardewThaumaturge.Core;

/// <summary>What the Distiller gets out of an item.</summary>
public static class Distilling
{
    /// <summary>Per single item. Item ids are unqualified object ids or "M:Name"; category is the game's.</summary>
    public static int Melt(string id, int category)
    {
        switch (id)
        {
            case "M:EssenceCrystal": return 10;
            case "771": return 1;                          // Fiber (in fives)
            case "390": return 1;                          // Stone (in fives)
            case "766": return 2;                          // Slime (in fives)
            case "382": case "80": return 5;               // Coal, Quartz
            case "62": case "84": case "767": return 8;    // Aquamarine, Frozen Tear, Bat Wing
            case "M:CinderFlower": case "M:ShimmerLeaf": return 9;
            case "M:EssenceBean": return 6;
            case "82": case "86": case "768": case "769": case "M:BrightCoal": return 10;
        }
        return category switch
        {
            -4 or -2 => 7,                       // fish, gems
            -75 or -79 or -81 or -80 or -28 => 5,   // vegetables, fruit, forage, flowers, monster loot
            -15 => 4,                            // metals
            _ => 0,
        };
    }

    /// <summary>One item at a time (user, 2026-12-03).</summary>
    public static int BatchSize(string id) => 1;

    /// <summary>What one item gives, whatever it is: a quarter of an Essence Jar, ready the next morning.</summary>
    public const int Yield = JarRules.Capacity / 4;
}

/// <summary>An Essence Jar stores essence for the stations near it.</summary>
public static class JarRules
{
    public const int Capacity = 100;
    public const int Range = 6;


    /// <summary>The fill frame (level 0-7, two shimmer frames each).</summary>
    public static int FillFrame(int amount, int shimmer) => (amount <= 0 ? 0 : 1 + Math.Min(6, (amount - 1) * 7 / Capacity)) * 2 + shimmer;
}

/// <summary>Things near the altar steady a ritual. Different kinds count far more than many of one.</summary>
public static class Stability
{
    public const int Range = 6;
    public const int Full = 100;

    /// <summary>The kind name for a tile of ritual paving in range.</summary>
    public const string Paving = "RitualPaving";

    /// <summary>The most ritual paving adds: two a stone, up to 40 (a 5x5 floor round the altar, less its pedestals).</summary>
    public const int PavingMost = 40;

    /// <summary>
    /// <paramref name="decor"/> is one kind name per steadying thing in range. Each kind adds 12, more of a
    /// kind a little; ritual paving adds 2 a stone instead, up to <see cref="PavingMost"/>.
    /// </summary>
    public static int Score(IEnumerable<string> decor)
        => Math.Min(Full, decor.GroupBy(k => k).Sum(g => g.Key == Paving ? Math.Min(PavingMost, g.Count() * 2) : 12 + Math.Min(3, g.Count() - 1) * 3));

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
public enum GolemJob { Gather, Harvest, Water, Porter, Lumber, Rancher, Tender, Guard, Fisher, Miner, GrassCutter }   // new jobs go on the end: saved golems store the number
public enum GolemUpgrade { Swift, Farsighted, Fierce, Backpack, Clever, Sturdy }   // golem-upgrades.png order

public sealed record GolemSpec(GolemBody Body, int ActionsPerTenMinutes, int CarryStacks, int UpgradeSlots);

public static class GolemRules
{
    /// <summary>
    /// Tiles each way from the middle of a golem's work area, by rig: Straw 3x3, Elderwood 5x5, Stone 7x7,
    /// Iron 9x9 (an iridium sprinkler waters 5x5). The Farsighted gem adds one ring.
    /// </summary>
    /// <summary>
    /// Tiles each way a golem works, set by its job (user, 2026-12-03), not its rig: farm jobs share the
    /// Garden Ward's 17x17 so they stack over one plot; lumber 9x9; mining 13x13; a porter reaches the whole farm.
    /// </summary>
    public static int BaseRadius(GolemJob? job) => job switch
    {
        GolemJob.Lumber or GolemJob.Fisher => 4,
        GolemJob.Miner => 6,
        GolemJob.Porter => PorterRadius,
        null => 4,
        _ => 8,
    };

    public const int PorterRadius = 80;

    /// <summary>How many fish a Fisher golem lands in a day: one to five (user, 2026-12-04).</summary>
    public static int FishPerDay(Random random) => random.Next(1, 6);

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

    /// <summary>A Lumber golem's areas stay 9x9 (user, 2026-12-06): it gets up to five of them instead.</summary>
    public static int Radius(GolemJob? job, IReadOnlyCollection<GolemUpgrade> up)
        => BaseRadius(job) + (job is not (GolemJob.Porter or GolemJob.Lumber) && up.Contains(GolemUpgrade.Farsighted) ? 1 : 0);

    /// <summary>How many 9x9 work areas one Lumber golem may have (user, 2026-12-06).</summary>
    public const int MaxLumberAreas = 5;

    public static bool InAnyArea((int X, int Y) tile, IEnumerable<(int X, int Y)> centres, int radius)
        => centres.Any(c => InArea(tile, c, radius));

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
    public static int Cost(string focus, bool thrifty)
    {
        int cost = focus switch
        {
            "Ember" or "Rime" or "Lantern" => 3,
            "Spark" or "Bloom" => 4,
            "Delve" => 2,
            "Blink" => 6,
            "Mason" => 1,
            "Heartstring" => 50,
            _ => 0,
        };
        return thrifty ? Math.Max(1, cost - 1) : cost;
    }

    public static int Reach(string focus, bool wider) => (focus switch { "Heartstring" => 8, "Blink" => 4, "Delve" => 4, "Ember" or "Spark" or "Rime" => 5, _ => 3 }) + (wider ? 2 : 0);

    // The combat foci are upgrades on the bare wand's zap, so none hits softer than it does.
    public static int Damage(string focus, bool stronger) => (focus switch { "Ember" => 34, "Rime" => 40, "Spark" => 32, _ => 0 }) * (stronger ? 2 : 1);

    public static bool IsCombat(string? focus) => focus is "Ember" or "Rime" or "Spark";

    /// <summary>The bare wand's homing bolt. 30 damage drops a green slime (24 health) in one.</summary>
    public const int ZapDamage = 30;
    public const int ZapCost = 3;
    public const int ZapRange = 8;
    /// <summary>A precision shot (aimed with the right stick) flies straight and hits harder.</summary>
    public const int PreciseDamage = 45;
}
