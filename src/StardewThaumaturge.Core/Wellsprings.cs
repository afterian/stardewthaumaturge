namespace StardewThaumaturge.Core;

/// <summary>Kinds of wellspring. Murky ones arrive with a later milestone.</summary>
public enum WellspringType { Calm, Radiant, Gloom, Flickering, Hungry }

/// <summary>Three sizes; the order matches the rows of wellspring.png.</summary>
public enum WellspringSize { Small, Medium, Large }

/// <summary>One floating knot of magic. Wellsprings never refill.</summary>
public sealed class Wellspring
{
    public string Area { get; set; } = "";
    public string Location { get; set; } = "";
    public int X { get; set; }
    public int Y { get; set; }
    public WellspringType Type { get; set; }
    public WellspringSize Size { get; set; }
    public Essence Main { get; set; }
    public Essence Second { get; set; }
    public int MainAmount { get; set; }
    public int SecondAmount { get; set; }
    public int BornDay { get; set; }
}

/// <summary>A part of the world wellsprings can appear in: its locations and the essence it favours.</summary>
public sealed record WellspringArea(string Id, Essence Favours, IReadOnlyList<string> Locations);

/// <summary>A spot the game says a wellspring could go.</summary>
public readonly record struct SpawnSpot(string Location, int X, int Y);

/// <summary>Where and what to spawn. Spreads wellsprings evenly over the areas.</summary>
public static class SpawnDirector
{
    /// <summary>No two wellsprings in one location closer than this (tiles).</summary>
    public const int MinDistance = 15;

    public static readonly IReadOnlyList<WellspringArea> Areas = new[]
    {
        new WellspringArea("backwoods", Essence.Air, new[] { "Backwoods", "BusStop" }),
        new WellspringArea("town", Essence.Light, new[] { "Town" }),
        new WellspringArea("forest", Essence.Earth, new[] { "Forest" }),
        new WellspringArea("mountain", Essence.Air, new[] { "Mountain" }),
        new WellspringArea("beach", Essence.Water, new[] { "Beach" }),
        new WellspringArea("desert", Essence.Fire, new[] { "Desert" }),
        new WellspringArea("island", Essence.Fire, new[] { "IslandSouth", "IslandNorth", "IslandWest" }),
    };

    /// <summary>
    /// The area the next wellspring should go to: the one with the fewest, skipping
    /// <paramref name="lastEmptied"/> when there is any other choice.
    /// </summary>
    public static WellspringArea? NextArea(IReadOnlyList<WellspringArea> open, IReadOnlyList<Wellspring> existing, string? lastEmptied, Random random)
    {
        if (open.Count == 0)
            return null;
        var choices = open.Where(a => a.Id != lastEmptied).ToList();
        if (choices.Count == 0)
            choices = open.ToList();
        int fewest = choices.Min(a => existing.Count(w => w.Area == a.Id));
        var least = choices.Where(a => existing.Count(w => w.Area == a.Id) == fewest).ToList();
        return least[random.Next(least.Count)];
    }

    /// <summary>True when the spot keeps its distance from every wellspring in the same location.</summary>
    public static bool FarEnough(SpawnSpot spot, IEnumerable<Wellspring> existing, int minDistance = MinDistance)
        => existing.Where(w => w.Location == spot.Location)
                   .All(w => (w.X - spot.X) * (w.X - spot.X) + (w.Y - spot.Y) * (w.Y - spot.Y) >= minDistance * minDistance);

    /// <summary>Rolls a new wellspring at a spot. Rain favours Water, storms Air.</summary>
    public static Wellspring Create(WellspringArea area, SpawnSpot spot, int day, bool raining, bool storming, Random random)
    {
        int roll = random.Next(100);
        var type = roll < 70 ? WellspringType.Calm
                 : roll < 78 ? WellspringType.Radiant
                 : roll < 88 ? WellspringType.Gloom
                 : roll < 95 ? WellspringType.Flickering
                 : WellspringType.Hungry;

        var size = WellspringSize.Large;
        if (type != WellspringType.Flickering)
        {
            int s = random.Next(10);
            size = s < 5 ? WellspringSize.Small : s < 8 ? WellspringSize.Medium : WellspringSize.Large;
        }

        var main = area.Favours;
        if (storming && random.Next(2) == 0) main = Essence.Air;
        else if (raining && random.Next(2) == 0) main = Essence.Water;
        if (type == WellspringType.Gloom) main = Essence.Shadow;

        var second = (Essence)random.Next(5);
        if (second >= main) second++;   // any of the other five

        int total = Total(size);
        return new Wellspring
        {
            Area = area.Id, Location = spot.Location, X = spot.X, Y = spot.Y, Type = type, Size = size,
            Main = main, Second = second, MainAmount = total * 3 / 4, SecondAmount = total - total * 3 / 4, BornDay = day,
        };
    }

    public static int Total(WellspringSize size) => size switch { WellspringSize.Small => 20, WellspringSize.Medium => 50, _ => 100 };

    /// <summary>Flickering wellsprings last one day; every other kind waits until it is drained.</summary>
    public static bool HasFaded(Wellspring w, int today) => w.Type == WellspringType.Flickering && today > w.BornDay;
}
