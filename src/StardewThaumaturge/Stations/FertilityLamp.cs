using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewValley;
using H = StardewThaumaturge.Stations.StationHelpers;

namespace StardewThaumaturge.Stations;

/// <summary>
/// The Fertility Lamp (user, 2026-12-10): every animal it reaches gains 100 friendship each night and wakes happy.
/// Inside a barn or coop it reaches every animal there; outdoors, those within 8 tiles. In a building with two
/// grown animals that can have babies and room to spare, one of them always gives birth overnight (once a night
/// per building, however many lamps). The same fairy lights as the Growth Lamp rise from the animals it helps.
/// </summary>
internal static class FertilityLamp
{
    public const string Name = "FertilityLamp";
    public const int Reach = 8;
    public const int Friendship = 100;

    /// <summary>The animals one lamp reaches.</summary>
    public static IEnumerable<FarmAnimal> Around(GameLocation location, Vector2 lamp) =>
        location is AnimalHouse
            ? location.animals.Values
            : location.animals.Values.Where(a => Vector2.Distance(a.Tile, lamp) <= Reach);

    /// <summary>Host, each morning: friendship for every lamp in the location, and at most one birth per building.</summary>
    public static List<string> Night(GameLocation location, IEnumerable<Vector2> lamps)
    {
        var born = new List<string>();
        var helped = new HashSet<long>();
        foreach (var lamp in lamps)
            foreach (var animal in Around(location, lamp).ToList())
                if (helped.Add(animal.myID.Value))
                {
                    animal.friendshipTowardFarmer.Value = Math.Min(1000, animal.friendshipTowardFarmer.Value + Friendship);
                    animal.happiness.Value = 255;
                }
        if (location is AnimalHouse house && Birth(house) is { } baby)
            born.Add(baby);
        return born;
    }

    /// <summary>A baby, if the building has two grown animals that can have one and an open slot; the parent's and baby's names.</summary>
    public static string? Birth(AnimalHouse house)
    {
        if (house.isFull())
            return null;
        var parents = house.animals.Values.Where(a => !a.isBaby() && a.allowReproduction.Value && a.CanHavePregnancy()).ToList();
        if (parents.Count < 2)
            return null;
        // A pair of the same kind is the natural parent; otherwise any of them.
        var pairs = parents.GroupBy(a => a.type.Value).Where(g => g.Count() >= 2).SelectMany(g => g).ToList();
        var pool = pairs.Count > 0 ? pairs : parents;
        var parent = pool[Game1.random.Next(pool.Count)];
        long owner = house.ParentBuilding?.owner.Value is > 0 and var o ? o : Game1.player.UniqueMultiplayerID;
        var baby = new FarmAnimal(parent.type.Value, Game1.Multiplayer.getNewID(), owner);
        string name = Dialogue.randomName();
        baby.Name = name;
        baby.displayName = name;
        baby.parentId.Value = parent.myID.Value;
        house.adoptAnimal(baby);
        return $"{parent.displayName}|{name}";
    }

    // ---- The Growth Lamp's fairy lights, rising from the animals instead

    private static readonly Dictionary<Vector2, List<FarmAnimal>> herds = new();
    private static int herdsTick = -1;

    public static void Draw(SpriteBatch b)
    {
        if (!Context.IsWorldReady || Game1.currentLocation is not { } location)
            return;
        if (Game1.ticks - herdsTick > 60 || herdsTick < 0)
        {
            herds.Clear();
            herdsTick = Game1.ticks;
            foreach (var (tile, o) in location.objects.Pairs)
                if (H.Kind(o) == Name)
                    herds[tile] = Around(location, tile).ToList();
        }
        foreach (var (lamp, animals) in herds)
            GrowthLamp.DrawMotes(b, lamp, animals.Where(a => a.currentLocation == location)
                .Select(a => { var box = a.GetBoundingBox(); return new Vector2(box.Center.X, box.Top - 8); }).ToList());
    }
}
