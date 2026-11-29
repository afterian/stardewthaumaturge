using System.Text.Json;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Core;
using StardewValley;
using xTile.Dimensions;
using SObject = StardewValley.Object;

namespace StardewThaumaturge.Wellsprings;

/// <summary>A farmhand's change to a wellspring, sent to the host.</summary>
internal sealed record SpringChange(string Location, int X, int Y, int Amount, bool Removed);

/// <summary>
/// The wellsprings in this save. The host spawns them and writes them to the farm's modData;
/// everyone reads them from there.
/// </summary>
internal sealed class WellspringService
{
    private const string Message = "spring-change";

    private readonly IModHelper helper;
    private readonly IMonitor monitor;
    private readonly Func<ModConfig> config;
    private string? cachedText;
    private List<Wellspring> cached = new();

    public WellspringService(IModHelper helper, IMonitor monitor, Func<ModConfig> config)
    {
        this.helper = helper;
        this.monitor = monitor;
        this.config = config;
        helper.Events.GameLoop.SaveLoaded += (_, _) => TopUp();
        helper.Events.GameLoop.DayStarted += (_, _) => TopUp();
        helper.Events.GameLoop.TimeChanged += (_, _) => FeedHungry();
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => { cachedText = null; cached = new(); };
        helper.Events.Multiplayer.ModMessageReceived += (_, e) =>
        {
            if (Context.IsMainPlayer && e.FromModID == helper.ModRegistry.ModID && e.Type == Message)
                Apply(e.ReadAs<SpringChange>());
        };
    }

    public IReadOnlyList<Wellspring> All
    {
        get
        {
            if (!Context.IsWorldReady)
                return Array.Empty<Wellspring>();
            Game1.getFarm().modData.TryGetValue(Ids.Wellsprings, out string? text);
            if (text != cachedText)
            {
                cachedText = text;
                try { cached = string.IsNullOrEmpty(text) ? new() : JsonSerializer.Deserialize<List<Wellspring>>(text) ?? new(); }
                catch (JsonException ex) { monitor.Log($"Couldn't read the saved wellsprings; making new ones. {ex.Message}", LogLevel.Warn); cached = new(); }
                // Ones saved before essence was merged hold nothing now; drop them so new ones spawn.
                int before = cached.Count;
                cached.RemoveAll(w => w.Amount <= 0);
                if (cached.Count < before)
                    monitor.Log($"Dropped {before - cached.Count} wellsprings saved before 0.9.0; new ones will appear.", LogLevel.Debug);
            }
            return cached;
        }
    }

    public IEnumerable<Wellspring> In(GameLocation location) => All.Where(w => w.Location == location.NameOrUniqueName);

    public void Write(List<Wellspring> list)
    {
        if (Context.IsMainPlayer)
            Game1.getFarm().modData[Ids.Wellsprings] = JsonSerializer.Serialize(list);
    }

    /// <summary>Saves what was drained from a wellspring; an empty one disappears (a new one comes tomorrow).</summary>
    public void Changed(Wellspring w)
    {
        var change = new SpringChange(w.Location, w.X, w.Y, w.Amount, w.Amount <= 0);
        if (Context.IsMainPlayer)
            Apply(change);
        else
            helper.Multiplayer.SendMessage(change, Message, new[] { helper.ModRegistry.ModID }, new[] { Game1.MasterPlayer.UniqueMultiplayerID });
    }

    private void Apply(SpringChange change)
    {
        var list = All.ToList();
        var w = list.FirstOrDefault(s => s.Location == change.Location && s.X == change.X && s.Y == change.Y);
        if (w == null)
            return;
        if (change.Removed)
        {
            list.Remove(w);
            Game1.getFarm().modData[Ids.LastEmptied] = w.Area;
        }
        else
        {
            w.Amount = change.Amount;
        }
        cachedText = null;
        Write(list);
    }

    /// <summary>Hungry wellsprings pull in dropped items, forage, weeds and loose stones. Never crops or anything built.</summary>
    public void FeedHungry()
    {
        if (!Context.IsMainPlayer || !config().Enabled)
            return;
        bool changed = false;
        foreach (var w in All.Where(w => w.Type == WellspringType.Hungry).ToList())
        {
            var location = Game1.getLocationFromName(w.Location);
            if (location == null)
                continue;
            var centre = new Vector2(w.X, w.Y);

            for (int i = location.debris.Count - 1; i >= 0; i--)
            {
                var debris = location.debris[i];
                if (debris.item != null && debris.Chunks.Count > 0 && Vector2.Distance(debris.Chunks[0].position.Value / 64f, centre) <= HungryRules.Reach && HungryRules.Feed(w))
                {
                    location.debris.RemoveAt(i);
                    changed = true;
                }
            }

            var food = location.objects.Pairs
                .Where(p => Vector2.Distance(p.Key, centre) <= HungryRules.Reach && Edible(p.Value))
                .Select(p => p.Key).Take(2).ToList();
            foreach (var tile in food)
            {
                if (HungryRules.Feed(w))
                {
                    location.objects.Remove(tile);
                    changed = true;
                }
            }
        }
        if (changed)
        {
            var list = All.ToList();
            cachedText = null;
            Write(list);
        }
    }

    private static bool Edible(SObject o)
        => !o.bigCraftable.Value && Ids.NameOf(o) == null && (o.IsSpawnedObject || o.IsWeeds() || o.IsBreakableStone() && o.ItemId is "343" or "450");

    /// <summary>The areas the players can currently reach.</summary>
    public static List<WellspringArea> OpenAreas()
    {
        var mail = Game1.MasterPlayer.mailReceived;
        return SpawnDirector.Areas.Where(a => a.Id switch
        {
            "desert" => mail.Contains("ccVault") || mail.Contains("jojaVault"),
            "island" => mail.Contains("willyBoatFixed"),
            _ => true,
        }).ToList();
    }

    /// <summary>Host only: drops faded wellsprings and spawns until there are enough again.</summary>
    public void TopUp()
    {
        if (!Context.IsMainPlayer || !config().Enabled)
            return;
        int today = (int)Game1.stats.DaysPlayed;
        var list = All.ToList();
        list.RemoveAll(w => SpawnDirector.HasFaded(w, today));

        var open = OpenAreas();
        var farm = Game1.getFarm();
        farm.modData.TryGetValue(Ids.LastEmptied, out string? lastEmptied);
        var random = Utility.CreateRandom(Game1.uniqueIDForThisGame, today, list.Count);
        var spots = new Dictionary<string, List<SpawnSpot>>();
        int target = Math.Clamp(config().WellspringsInWorld, 1, 150);

        while (list.Count < target)
        {
            var area = SpawnDirector.NextArea(open, list, lastEmptied, random);
            if (area == null)
                break;
            if (!spots.TryGetValue(area.Id, out var candidates))
                spots[area.Id] = candidates = area.Locations.SelectMany(SpotFinder.Find).ToList();
            var free = candidates.Where(s => SpawnDirector.FarEnough(s, list)).ToList();
            if (free.Count == 0)
            {
                open.Remove(area);   // full, or nowhere to stand
                continue;
            }
            var spot = free[random.Next(free.Count)];
            list.Add(SpawnDirector.Create(area, spot, today, Game1.isRaining, Game1.isLightning, random));
        }

        cachedText = null;
        Write(list);
        if (config().VerboseLogging)
            monitor.Log("Wellsprings: " + string.Join(", ", list.Select(w => $"{w.Type} {w.Size} at {w.Location} {w.X},{w.Y}")), LogLevel.Debug);
    }
}

/// <summary>Tiles in a location where a wellspring can float: open ground the player can walk to.</summary>
internal static class SpotFinder
{
    private const int Edge = 3;

    public static IEnumerable<SpawnSpot> Find(string locationName)
    {
        GameLocation? location = Game1.getLocationFromName(locationName);
        if (location?.map == null)
            yield break;
        foreach (var tile in Reachable(location))
        {
            if (IsGood(location, tile))
                yield return new SpawnSpot(location.NameOrUniqueName, tile.X, tile.Y);
        }
    }

    public static bool IsGood(GameLocation location, Point tile)
    {
        int width = location.map.Layers[0].LayerWidth, height = location.map.Layers[0].LayerHeight;
        if (tile.X < Edge || tile.Y < Edge || tile.X >= width - Edge || tile.Y >= height - Edge)
            return false;
        var at = new Vector2(tile.X, tile.Y);
        return location.CanItemBePlacedHere(at)
            && location.getBuildingAt(at) == null
            && !location.warps.Any(w => Math.Abs(w.X - tile.X) <= 3 && Math.Abs(w.Y - tile.Y) <= 3);
    }

    /// <summary>Flood fill from the map's exits over walkable ground.</summary>
    public static HashSet<Point> Reachable(GameLocation location)
    {
        int width = location.map.Layers[0].LayerWidth, height = location.map.Layers[0].LayerHeight;
        var seen = new HashSet<Point>();
        var queue = new Queue<Point>();

        bool Walkable(Point p) => p.X >= 0 && p.Y >= 0 && p.X < width && p.Y < height
            && location.isTilePassable(new Location(p.X, p.Y), Game1.viewport)
            && !location.isWaterTile(p.X, p.Y);

        foreach (var warp in location.warps)
        {
            // Exits often sit just off the map: start from the walkable tiles next to them.
            for (int dx = -2; dx <= 2; dx++)
                for (int dy = -2; dy <= 2; dy++)
                {
                    var p = new Point(warp.X + dx, warp.Y + dy);
                    if (Walkable(p) && seen.Add(p))
                        queue.Enqueue(p);
                }
        }

        var steps = new[] { new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1) };
        while (queue.Count > 0)
        {
            var p = queue.Dequeue();
            foreach (var step in steps)
            {
                var next = new Point(p.X + step.X, p.Y + step.Y);
                if (!seen.Contains(next) && Walkable(next))
                {
                    seen.Add(next);
                    queue.Enqueue(next);
                }
            }
        }
        return seen;
    }
}
