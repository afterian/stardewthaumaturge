using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Core;
using StardewThaumaturge.Wellsprings;
using StardewValley;
using StardewValley.TerrainFeatures;
using SObject = StardewValley.Object;

namespace StardewThaumaturge.World;

/// <summary>
/// The new trees and plants in the wild: Elderwood and (rarer) Moonwood sprout in the forests, Cinder
/// Flowers in summer, Shimmer Leaf near Moonwood, and a grown Moonwood may hold a wellspring.
/// </summary>
internal sealed class GardenService
{
    private readonly WellspringService wellsprings;
    private readonly Func<ModConfig> config;

    public GardenService(IModHelper helper, WellspringService wellsprings, Func<ModConfig> config)
    {
        this.wellsprings = wellsprings;
        this.config = config;
        helper.Events.GameLoop.DayStarted += (_, _) => Morning();
    }

    private static readonly string[] Forests = { "Forest", "Mountain", "Woods" };

    public static int Count(string type) => Forests.Select(Game1.getLocationFromName).Where(l => l != null)
        .Sum(l => l!.terrainFeatures.Values.Count(f => f is Tree t && t.treeType.Value == Ids.Item(type)));

    /// <summary>Plants a wild tree somewhere in a forest; returns where.</summary>
    public (GameLocation, Vector2)? Sprout(string type, int stage)
    {
        var name = Forests[Game1.random.Next(Forests.Length)];
        var location = Game1.getLocationFromName(name);
        if (location == null)
            return null;
        var spots = SpotFinder.Find(name)
            .Select(s => new Vector2(s.X, s.Y))
            .Where(t => !location.terrainFeatures.Keys.Any(k => Vector2.Distance(k, t) < 2) && location.CanItemBePlacedHere(t))
            .ToList();
        if (spots.Count == 0)
            return null;
        var spot = spots[Game1.random.Next(spots.Count)];
        location.terrainFeatures.Add(spot, new Tree(Ids.Item(type), stage));
        return (location, spot);
    }

    private void Forage(string locationName, string item, double chance)
    {
        var location = Game1.getLocationFromName(locationName);
        if (location == null || Game1.random.NextDouble() > chance)
            return;
        var spots = SpotFinder.Find(locationName).ToList();
        if (spots.Count == 0)
            return;
        var spot = spots[Game1.random.Next(spots.Count)];
        var obj = ItemRegistry.Create<SObject>(Ids.QItem(item));
        obj.IsSpawnedObject = true;
        location.objects.TryAdd(new Vector2(spot.X, spot.Y), obj);
    }

    public void Morning()
    {
        if (!Context.IsMainPlayer || !config().Enabled)
            return;
        if (Count("Elderwood") < 4 && Game1.random.NextDouble() < 0.15)
            Sprout("Elderwood", Game1.random.Next(2) == 0 ? 3 : 5);
        if (Count("Moonwood") < 1 && Game1.random.NextDouble() < 0.04)
            Sprout("Moonwood", 5);

        if (Game1.season == Season.Summer)
        {
            Forage("Forest", "CinderFlower", 0.6);
            Forage("Mountain", "CinderFlower", 0.4);
        }
        if (Game1.season != Season.Winter)
            Forage("Forest", "ShimmerLeaf", 0.12);
        MoonSprings(0.08);
    }

    /// <summary>A grown Moonwood may gather a small wellspring in its branches.</summary>
    public void MoonSprings(double chance)
    {
        var list = wellsprings.All.ToList();
        bool changed = false;
        Utility.ForEachLocation(location =>
        {
            foreach (var (tile, feature) in location.terrainFeatures.Pairs)
            {
                if (feature is not Tree t || t.treeType.Value != Ids.Item("Moonwood") || t.growthStage.Value < 5 || t.stump.Value)
                    continue;
                // Shimmer Leaf grows in a Moonwood's shade.
                if (Game1.random.NextDouble() < 0.1)
                {
                    var leaf = ItemRegistry.Create<SObject>(Ids.QItem("ShimmerLeaf"));
                    leaf.IsSpawnedObject = true;
                    var near = tile + new Vector2(Game1.random.Next(-2, 3), 2);
                    if (location.CanItemBePlacedHere(near))
                        location.objects.TryAdd(near, leaf);
                }
                int x = (int)tile.X, y = (int)tile.Y - 2;
                if (Game1.random.NextDouble() >= chance || list.Any(w => w.Location == location.NameOrUniqueName && Math.Abs(w.X - x) <= 1 && Math.Abs(w.Y - y) <= 2))
                    continue;
                var spring = SpawnDirector.Create(new WellspringArea("moonwood", Essence.Light, Array.Empty<string>()),
                    new SpawnSpot(location.NameOrUniqueName, x, y), (int)Game1.stats.DaysPlayed, false, false, Game1.random);
                spring.Type = WellspringType.Calm;
                spring.Size = WellspringSize.Small;
                spring.MainAmount = 15;
                spring.SecondAmount = 5;
                list.Add(spring);
                changed = true;
            }
            return true;
        });
        if (changed)
            wellsprings.Write(list);
    }
}
