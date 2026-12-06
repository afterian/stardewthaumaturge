using System.Text.Json;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Core;
using StardewValley;
using StardewValley.Monsters;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using SObject = StardewValley.Object;

namespace StardewThaumaturge.Golems;

/// <summary>One golem: a rig with a Junimo in it.</summary>
internal sealed class Golem
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public GolemBody Body { get; set; }
    public GolemJob? Job { get; set; }
    public List<GolemUpgrade> Upgrades { get; set; } = new();
    public string? Hat { get; set; }            // cosmetic
    public string Location { get; set; } = "";
    public int X { get; set; }                  // where it last worked
    public int Y { get; set; }
    public int HomeX { get; set; }
    public int HomeY { get; set; }
    public int AreaX { get; set; }
    public int AreaY { get; set; }
    /// <summary>A Lumber golem's work areas (up to five 9x9 squares), by middle tile; null or empty means AreaX, AreaY.</summary>
    public List<int[]>? Areas { get; set; }
    public int[]? Take { get; set; }            // chest tiles
    public int[]? Give { get; set; }
    public List<string> Carried { get; set; } = new();   // "id|count|quality"
    public bool Paused { get; set; }
    public int Worked { get; set; }             // actions done (for animation and goals)
    public int CatchDay { get; set; } = -1;     // Fisher: the day its catch count is for
    public int Catches { get; set; }            // Fisher: fish caught that day
    public int CatchCap { get; set; }           // Fisher: how many it will catch that day (1-5)
    public int Face { get; set; } = -1;
    /// <summary>A smaller work area than the gems give (the showcase's bays sit side by side).</summary>
    public int? Radius { get; set; }
    /// <summary>How many old stops have been dropped from the front of <see cref="Route"/> (the renderer counts from here).</summary>
    public int RouteDropped { get; set; }         // which way it faces while working (rows: down, right, up, left)
    /// <summary>
    /// This turn's stops, in order, for the renderer to walk: "x,y,kind[,item]" with kind w (work), h (hoe),
    /// d (drop into a chest). Cleared each turn; <see cref="RouteTurn"/> counts the turns.
    /// </summary>
    public List<string> Route { get; set; } = new();
    public int RouteTurn { get; set; }
}

/// <summary>
/// Golems live in the farm's modData and do their jobs every ten game minutes, wherever the players are.
/// They are not game characters, so they can never get stuck in a save or block anyone.
/// </summary>
internal sealed class GolemService
{
    private const string Key = Ids.Prefix + "/Golems";
    private const string Message = "golem-change";

    private readonly IModHelper helper;
    private readonly IMonitor monitor;
    private readonly Func<ModConfig> config;
    private string? cachedText;
    private List<Golem> cached = new();

    public GolemService(IModHelper helper, IMonitor monitor, Func<ModConfig> config)
    {
        this.helper = helper;
        this.monitor = monitor;
        this.config = config;
        helper.Events.GameLoop.TimeChanged += (_, _) => WorkAll();
        helper.Events.GameLoop.UpdateTicked += (_, _) => { Chopping(); Paced(); };
        helper.Events.GameLoop.DayEnding += (_, _) => chops.Clear();
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => { cachedText = null; cached = new(); };
        helper.Events.Multiplayer.ModMessageReceived += (_, e) =>
        {
            if (Context.IsMainPlayer && e.FromModID == helper.ModRegistry.ModID && e.Type == Message)
            {
                var golem = e.ReadAs<Golem>();
                if (golem.Paused && golem.Location.Length == 0) Remove(golem.Id); else Save(golem);
            }
        };
    }

    public IReadOnlyList<Golem> All
    {
        get
        {
            if (!Context.IsWorldReady)
                return Array.Empty<Golem>();
            Game1.getFarm().modData.TryGetValue(Key, out string? text);
            if (text != cachedText)
            {
                cachedText = text;
                try { cached = string.IsNullOrEmpty(text) ? new() : JsonSerializer.Deserialize<List<Golem>>(text) ?? new(); }
                catch (JsonException ex) { monitor.Log($"Couldn't read the saved golems: {ex.Message}", LogLevel.Error); cached = new(); }
            }
            return cached;
        }
    }

    public Golem? At(GameLocation location, Vector2 tile)
        => All.FirstOrDefault(g => g.Location == location.NameOrUniqueName && g.X == (int)tile.X && g.Y == (int)tile.Y)
           ?? All.FirstOrDefault(g => g.Location == location.NameOrUniqueName && g.X == (int)tile.X && g.Y == (int)tile.Y + 1);

    private void Write(List<Golem> list)
    {
        cached = list;
        cachedText = JsonSerializer.Serialize(list);
        Game1.getFarm().modData[Key] = cachedText;
    }

    /// <summary>Adds or updates a golem (farmhands ask the host).</summary>
    public void Save(Golem golem)
    {
        if (!Context.IsMainPlayer)
        {
            helper.Multiplayer.SendMessage(golem, Message, new[] { helper.ModRegistry.ModID }, new[] { Game1.MasterPlayer.UniqueMultiplayerID });
            return;
        }
        var list = All.ToList();
        int i = list.FindIndex(g => g.Id == golem.Id);
        if (i < 0) list.Add(golem); else list[i] = golem;
        Write(list);
    }

    public void Remove(string id)
    {
        if (!Context.IsMainPlayer)
        {
            helper.Multiplayer.SendMessage(new Golem { Id = id, Paused = true }, Message, new[] { helper.ModRegistry.ModID }, new[] { Game1.MasterPlayer.UniqueMultiplayerID });
            return;
        }
        Write(All.Where(g => g.Id != id).ToList());
    }

    public Golem Place(GameLocation location, Vector2 tile, GolemBody body)
    {
        var golem = new Golem
        {
            Body = body, Location = location.NameOrUniqueName,
            X = (int)tile.X, Y = (int)tile.Y, HomeX = (int)tile.X, HomeY = (int)tile.Y, AreaX = (int)tile.X, AreaY = (int)tile.Y,
        };
        Save(golem);
        PlayerData.Did(Game1.player, "golem-placed");
        return golem;
    }

    /// <summary>Takes a golem back as items: its rig, job hat, upgrades and anything it carried.</summary>
    public IEnumerable<Item> PickUp(Golem golem)
    {
        var items = new List<Item> { ItemRegistry.Create(Ids.QItem(golem.Body + "Golem")) };
        if (golem.Job is { } job)
            items.Add(ItemRegistry.Create(Ids.QItem(job + "Hat")));
        if (golem.Hat != null)
            items.Add(ItemRegistry.Create(Ids.QItem(golem.Hat)));
        items.AddRange(golem.Upgrades.Select(u => ItemRegistry.Create(Ids.QItem(u + "Gem"))));
        items.AddRange(golem.Carried.Select(Unpack));
        Remove(golem.Id);
        return items;
    }

    private static string Pack(Item item) => $"{item.QualifiedItemId}|{item.Stack}|{item.Quality}";

    private static Item Unpack(string text)
    {
        var p = text.Split('|');
        return ItemRegistry.Create(p[0], int.Parse(p[1]), int.Parse(p[2]), true);
    }

    // ---- Work

    public void WorkAll()
    {
        if (!Context.IsMainPlayer || !config().Enabled || All.Count == 0)
            return;
        var list = All.ToList();
        foreach (var golem in list)
        {
            if (golem.Paused || golem.Job == null)
                continue;
            try
            {
                // Someone is on its map: it works one thing at a time through the ten minutes (see Paced),
                // walking to each. Nobody there: the whole turn at once, as nothing is seen.
                var where = Game1.getLocationFromName(golem.Location);
                if (where == null || !where.farmers.Any())
                    Work(golem);
            }
            catch (Exception ex) { monitor.Log($"A {golem.Job} golem stopped: {ex.Message}", LogLevel.Warn); golem.Paused = true; }
        }
        Write(list);
    }

    /// <summary>One ten-minute turn; returns how many things the golem did.</summary>
    public int Work(Golem golem)
    {
        var location = Game1.getLocationFromName(golem.Location);
        if (location == null || golem.Job is not { } job)
            return 0;
        if (IsChopping(golem.Id))
            return 0;   // still at the tree
        golem.Face = -1;
        golem.Route.Clear();
        golem.RouteTurn++;
        int actions = GolemRules.Actions(golem.Body, golem.Upgrades);
        int radius = golem.Radius ?? GolemRules.Radius(golem.Job, golem.Upgrades);
        bool clever = golem.Upgrades.Contains(GolemUpgrade.Clever);
        int done = 0;
        for (int i = 0; i < actions; i++)
        {
            if (golem.Carried.Count >= GolemRules.Carry(golem.Body, golem.Upgrades) && !Deliver(golem, location))
                break;   // hands full and nowhere to put it
            if (!Step(golem, location, job, radius, clever))
                break;
            done++;
            golem.Worked++;
            if (IsChopping(golem.Id))
                break;   // one tree at a time while someone watches
        }
        Deliver(golem, location);
        if (done > 0)
            PlayerData.Did(Game1.player, "golem-worked-" + job);
        else
        {
            golem.X = golem.HomeX;
            golem.Y = golem.HomeY;
        }
        return done;
    }

    // ---- One thing at a time, in view

    private readonly Dictionary<string, double> nextAction = new();

    /// <summary>How long the renderer takes to walk from one tile to another and work there (ms).</summary>
    private static double Pace(Golem g, (int X, int Y) from, double workMs)
    {
        float speed = g.Body == GolemBody.Straw ? 3f : g.Body == GolemBody.Elderwood ? 2.4f : 1.8f;
        double tiles = Math.Sqrt(Math.Pow(g.X - from.X, 2) + Math.Pow(g.Y - from.Y, 2));
        return tiles * 64 / speed / 60 * 1000 + workMs;
    }

    /// <summary>
    /// Each frame: a golem on a map someone is on works one thing at a time, back to back: walk to it, do it,
    /// straight on to the next while there is work. With nothing to do it takes its load to the chest, goes
    /// home and looks again shortly.
    /// </summary>
    /// <summary>What a watched golem walked off to do, done when it gets there (w: work, d: deliver).</summary>
    private readonly Dictionary<string, char> arriving = new();

    private void Paced()
    {
        if (!Context.IsWorldReady || !Context.IsMainPlayer || !config().Enabled)
            return;
        double now = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;
        List<Golem>? changed = null;
        foreach (var golem in All)
        {
            if (golem.Paused || golem.Job is not { } job || IsChopping(golem.Id)
                || nextAction.TryGetValue(golem.Id, out double at) && now < at)
                continue;
            var location = Game1.getLocationFromName(golem.Location);
            if (location == null || !location.farmers.Any())
                continue;
            var from = (golem.X, golem.Y);
            int radius = golem.Radius ?? GolemRules.Radius(golem.Job, golem.Upgrades);
            bool clever = golem.Upgrades.Contains(GolemUpgrade.Clever);
            double wait;
            if (arriving.Remove(golem.Id, out char what))
            {
                // It has walked there and played its move: now the crop, tree or item actually goes.
                if (what == 'd')
                    Deliver(golem, location);
                else if (Step(golem, location, job, radius, clever))
                {
                    golem.Worked++;
                    PlayerData.Did(Game1.player, "golem-worked-" + job);
                }
                wait = 50;
            }
            else
            {
                // Decide the next thing and walk to it; the work happens on arrival.
                bool full = golem.Carried.Count >= GolemRules.Carry(golem.Body, golem.Upgrades);
                char plan = full ? 'd' : Plan(golem, location, job, radius, clever) ? 'w' : golem.Carried.Count > 0 ? 'd' : 'n';
                if (plan == 'd' && !PlanDeliver(golem, location))
                {
                    Deliver(golem, location);   // nowhere to walk to: set it down where it stands
                    plan = 'n';
                }
                if (plan == 'n')
                {
                    if (golem.X != golem.HomeX || golem.Y != golem.HomeY)
                    {
                        golem.X = golem.HomeX;
                        golem.Y = golem.HomeY;
                        golem.Route.Add($"{golem.X},{golem.Y},r");
                    }
                    wait = Pace(golem, from, 3000);
                }
                else
                {
                    arriving[golem.Id] = plan;
                    wait = Pace(golem, from, plan == 'd' ? 600 : 1100);
                }
            }
            // Keep the route short: drop stops the renderer has long since walked.
            if (golem.Route.Count > 40)
            {
                golem.Route.RemoveRange(0, 20);
                golem.RouteDropped += 20;
            }
            nextAction[golem.Id] = now + wait;
            (changed ??= new()).Add(golem);
        }
        if (changed != null)
            foreach (var golem in changed)
                Save(golem);
    }

    /// <summary>Runs a step only as far as its walk. True if there is something to walk to.</summary>
    private bool Plan(Golem golem, GameLocation location, GolemJob job, int radius, bool clever)
    {
        planning = true;
        try { return Step(golem, location, job, radius, clever); }
        catch (Planned) { return true; }
        finally { planning = false; }
    }

    /// <summary>Walks a load towards its chest without dropping it in yet. False if there is no chest.</summary>
    private bool PlanDeliver(Golem golem, GameLocation location)
    {
        planning = true;
        try { Deliver(golem, location); return false; }
        catch (Planned) { return true; }
        finally { planning = false; }
    }

    private static IEnumerable<(int X, int Y)> Tiles<T>(IEnumerable<KeyValuePair<Vector2, T>> pairs, Golem g, int radius, Func<T, bool> wanted)
    {
        var centres = Centres(g);
        return pairs.Where(p => wanted(p.Value)).Select(p => ((int)p.Key.X, (int)p.Key.Y)).Where(t => GolemRules.InAnyArea(t, centres, radius));
    }

    /// <summary>The middle of each of a golem's work areas: a Lumber golem may have several, the rest one.</summary>
    public static IReadOnlyList<(int X, int Y)> Centres(Golem g)
        => g.Job == GolemJob.Lumber && g.Areas is { Count: > 0 } areas
            ? areas.Select(a => (a[0], a[1])).ToList()
            : new[] { (g.AreaX, g.AreaY) };

    private static HashSet<string>? forestDrops;

    /// <summary>What chopping trees leaves lying about: wood, hardwood, sap, tree seeds and any tree's chop items.</summary>
    private static HashSet<string> ForestDrops()
    {
        if (forestDrops != null)
            return forestDrops;
        var set = new HashSet<string> { "(O)388", "(O)709", "(O)92" };
        foreach (var data in Tree.GetWildTreeDataDictionary().Values)
        {
            if (data.SeedItemId is { Length: > 0 } seed)
                set.Add(ItemRegistry.QualifyItemId(seed) ?? seed);
            foreach (var chop in data.ChopItems ?? new())
                if (chop.ItemId is { Length: > 0 } id)
                    set.Add(ItemRegistry.QualifyItemId(id) ?? id);
        }
        return forestDrops = set;
    }

    // ---- Chopping a tree in view: swings, the fall, gathering the logs

    private sealed class Chop
    {
        public string Golem = "";
        public GameLocation Location = null!;
        public Vector2 Tile;
        public string Wood = "", Type = "";
        public string? Seed;
        public float SeedChance;
        public bool Fallen;
        public int Hits, Timer;
    }

    private const int ChopHits = 5;
    private readonly List<Chop> chops = new();

    public bool IsChopping(string golem) => chops.Any(c => c.Golem == golem);

    private void Chopping()
    {
        if (chops.Count == 0 || !Context.IsWorldReady || !Context.IsMainPlayer)
            return;
        for (int i = chops.Count - 1; i >= 0; i--)
        {
            var c = chops[i];
            if (--c.Timer > 0)
                continue;
            var golem = All.FirstOrDefault(g => g.Id == c.Golem);
            if (golem == null)
            {
                chops.RemoveAt(i);
                continue;
            }
            if (!c.Fallen)
            {
                if (c.Location.terrainFeatures.GetValueOrDefault(c.Tile) is not Tree tree || tree.stump.Value)
                {
                    chops.RemoveAt(i);
                    continue;
                }
                c.Hits++;
                tree.shake(c.Tile, true);
                c.Location.playSound("axchop", c.Tile);
                Game1.createRadialDebris(c.Location, 12, (int)c.Tile.X, (int)c.Tile.Y, 4, false);
                c.Timer = 26;
                if (c.Hits < ChopHits)
                    continue;
                // The last swing: it comes down and the logs and sap spill out.
                c.Fallen = true;
                c.Location.terrainFeatures.Remove(c.Tile);
                c.Location.playSound("treethud", c.Tile);
                Game1.createRadialDebris(c.Location, 12, (int)c.Tile.X, (int)c.Tile.Y - 1, 14, false);
                Game1.createMultipleObjectDebris(c.Wood, (int)c.Tile.X, (int)c.Tile.Y, Game1.random.Next(8, 13), c.Location);
                Game1.createMultipleObjectDebris("(O)92", (int)c.Tile.X, (int)c.Tile.Y, Game1.random.Next(1, 3), c.Location);
                if (c.Seed != null && Game1.random.NextDouble() < c.SeedChance)
                    Game1.createMultipleObjectDebris(c.Seed, (int)c.Tile.X, (int)c.Tile.Y, 1, c.Location);
                // It always gets the tree's seed back and plants it where the tree stood.
                c.Location.terrainFeatures.Add(c.Tile, new Tree(c.Type, 0));
                c.Timer = 70;
                continue;
            }
            // Gather up what fell nearby and take it to the chest.
            for (int d = c.Location.debris.Count - 1; d >= 0; d--)
            {
                var drop = c.Location.debris[d];
                if (drop.Chunks.Count == 0)
                    continue;
                var where = drop.Chunks[0].position.Value / 64f;
                if (Vector2.Distance(where, c.Tile) > 3f)
                    continue;
                var item = drop.item ?? (drop.itemId.Value is { } id ? ItemRegistry.Create(id, Math.Max(1, drop.Chunks.Count)) : null);
                if (item == null)
                    continue;
                Carry(golem, c.Location, item);
                c.Location.debris.RemoveAt(d);
            }
            golem.Face = -1;
            Deliver(golem, c.Location);
            Save(golem);
            chops.RemoveAt(i);
        }
    }

    /// <summary>Every tile of a golem's work area.</summary>
    private static IEnumerable<(int X, int Y)> Area(Golem g, int radius)
    {
        for (int x = g.AreaX - radius; x <= g.AreaX + radius; x++)
            for (int y = g.AreaY - radius; y <= g.AreaY + radius; y++)
                yield return (x, y);
    }

    /// <summary>
    /// A harvester with nothing ripe keeps its area hoed: the nearest diggable tile with nothing on it. Grass
    /// is the Grass Cutter's job and rocks the Miner's, so a harvester leaves them be.
    /// </summary>
    private bool Till(Golem g, GameLocation location, int radius)
    {
        // Nearest the middle of its area first, so the field grows outwards in a tidy patch.
        var spot = GolemRules.Nearest((g.AreaX, g.AreaY), Area(g, radius).Where(t =>
        {
            var v = new Vector2(t.X, t.Y);
            return Tillable(location, v)
                && !location.terrainFeatures.ContainsKey(v) && !location.objects.ContainsKey(v)
                && !location.resourceClumps.Any(c => c.occupiesTile(t.X, t.Y)) && location.getBuildingAt(v) == null
                && !location.largeTerrainFeatures.Any(l => l.getBoundingBox().Intersects(new Rectangle(t.X * 64, t.Y * 64, 64, 64)))
                && !(new Vector2(g.HomeX, g.HomeY) == v);
        }));
        if (spot is not { } s)
            return false;
        var at = new Vector2(s.X, s.Y);
        Move(g, s, 'h');
        return location.makeHoeDirt(at, ignoreChecks: true);
    }

    /// <summary>
    /// Ground a hoe could really dig: marked diggable, walkable, not water or next to it, nothing of the map's
    /// own built layer on it (cliff faces, fences, walls), and not under a cliff top or a building's roof.
    /// </summary>
    public static bool Tillable(GameLocation location, Vector2 tile)
    {
        int x = (int)tile.X, y = (int)tile.Y;
        if (location.doesTileHaveProperty(x, y, "Diggable", "Back") == null || location.isWaterTile(x, y))
            return false;
        if (location.map.GetLayer("Buildings")?.Tiles[x, y] != null || location.map.GetLayer("Front")?.Tiles[x, y] != null)
            return false;
        if (location.doesTileHaveProperty(x, y, "NoSpawn", "Back") is "All" or "True" || location.doesTileHaveProperty(x, y, "Passable", "Back") == "F")
            return false;
        foreach (var d in Utility.DirectionsTileVectors)
            if (location.isWaterTile(x + (int)d.X, y + (int)d.Y))
                return false;
        return location.isTilePassable(new xTile.Dimensions.Location(x, y), Game1.viewport);
    }

    /// <summary>What a mined rock gives, by the rock: ore rocks their ore, gem rocks their gem, any rock stone.</summary>
    private static IEnumerable<Item> RockDrops(string rock)
    {
        string? ore = rock switch
        {
            "751" or "849" => "378", "290" or "850" => "380", "764" => "384", "765" => "386",
            "2" => "72", "4" => "64", "6" => "70", "8" => "66", "10" => "68", "12" => "60", "14" => "62",
            _ => null,
        };
        if (ore != null)
            yield return ItemRegistry.Create("(O)" + ore, ore.Length == 3 && ore.StartsWith('3') ? Game1.random.Next(1, 4) : 1);
        yield return ItemRegistry.Create("(O)390", Game1.random.Next(1, 3));
        if (Game1.random.NextDouble() < 0.05)
            yield return ItemRegistry.Create("(O)382");
        if (Game1.random.NextDouble() < 0.03)
            yield return ItemRegistry.Create("(O)535");
    }

    /// <summary>A miner breaks the nearest rock, or else a boulder, and carries what it gives.</summary>
    private bool Mine(Golem g, GameLocation location, int radius)
    {
        var rock = GolemRules.Nearest((g.X, g.Y), Tiles(location.objects.Pairs, g, radius, (SObject o) => o.IsBreakableStone()));
        if (Move(g, rock))
        {
            var at = new Vector2(g.X, g.Y);
            string id = location.objects[at].ItemId;
            location.objects.Remove(at);
            foreach (var item in RockDrops(id))
                Carry(g, location, item);
            location.playSound("hammer");
            return true;
        }
        // Boulders and the big mine rocks (not stumps or logs, and not meteorites).
        var boulder = location.resourceClumps.FirstOrDefault(c => c.parentSheetIndex.Value is 672 or 752 or 754 or 756 or 758
            && GolemRules.InArea(((int)c.Tile.X, (int)c.Tile.Y), (g.AreaX, g.AreaY), radius));
        if (boulder == null)
            return false;
        Move(g, ((int)boulder.Tile.X, (int)boulder.Tile.Y));
        location.resourceClumps.Remove(boulder);
        Carry(g, location, ItemRegistry.Create("(O)390", boulder.parentSheetIndex.Value == 672 ? 15 : 10));
        location.playSound("boulderBreak");
        return true;
    }

    /// <summary>Thrown by <see cref="Move"/> while only planning: the walk is decided, the work not yet done.</summary>
    private sealed class Planned : Exception { }

    /// <summary>While set, a step ends as soon as it has moved: the golem walks there first.</summary>
    [ThreadStatic] private static bool planning;

    private static bool Move(Golem golem, (int X, int Y)? tile, char kind = 'w')
    {
        if (tile is not { } t)
            return false;
        golem.X = t.X;
        golem.Y = t.Y;
        Stop(golem, kind);
        if (planning)
            throw new Planned();
        return true;
    }

    /// <summary>Notes a stop on this turn's route (what it holds after a work stop, for the renderer).</summary>
    private static void Stop(Golem golem, char kind)
    {
        if (golem.Route.Count > 0 && golem.Route[^1].StartsWith($"{golem.X},{golem.Y},", StringComparison.Ordinal))
            return;   // already there: this is the work after the walk
        string held = kind == 'w' && golem.Carried.Count > 0 ? "," + golem.Carried[^1].Split('|')[0] : "";
        golem.Route.Add($"{golem.X},{golem.Y},{kind}{held}");
    }

    private void Carry(Golem golem, GameLocation location, Item item)
    {
        // The last stop now shows what it picked up there.
        if (golem.Route.Count > 0 && golem.Route[^1].Split(',') is { Length: 3 } stop && stop[2] == "w")
            golem.Route[^1] += "," + item.QualifiedItemId;
        var last = golem.Carried.Count > 0 ? golem.Carried[^1].Split('|') : null;
        if (last != null && last[0] == item.QualifiedItemId && last[2] == item.Quality.ToString() && int.Parse(last[1]) + item.Stack <= item.maximumStackSize())
            golem.Carried[^1] = $"{last[0]}|{int.Parse(last[1]) + item.Stack}|{last[2]}";
        else
            golem.Carried.Add(Pack(item));
    }

    private static Chest? ChestAt(GameLocation location, int[]? tile)
        => tile != null && location.objects.TryGetValue(new Vector2(tile[0], tile[1]), out var o) ? o as Chest : null;

    /// <summary>
    /// The give-to chest, else the nearest chest in (or just outside) the work area. A Porter or Tender keeps
    /// its take-from chest for taking, but any other job may fill it.
    /// </summary>
    private Chest? Destination(Golem golem, GameLocation location)
    {
        if (ChestAt(location, golem.Give) is { } give)
            return give;
        int reach = (golem.Radius ?? GolemRules.Radius(golem.Job, golem.Upgrades)) * 2;
        var take = golem.Job is GolemJob.Porter or GolemJob.Tender ? ChestAt(location, golem.Take) : null;
        return location.objects.Pairs
            .Where(p => p.Value is Chest c && c.playerChest.Value && c != take && GolemRules.InAnyArea(((int)p.Key.X, (int)p.Key.Y), Centres(golem), reach))
            .OrderBy(p => Vector2.Distance(p.Key, new Vector2(golem.X, golem.Y)))
            .Select(p => (Chest)p.Value).FirstOrDefault()
            ?? (golem.Job is GolemJob.Porter or GolemJob.Tender ? null : ChestAt(location, golem.Take));
    }

    private bool Deliver(Golem golem, GameLocation location)
    {
        if (golem.Carried.Count == 0)
            return true;
        var chest = Destination(golem, location);
        if (chest != null)
        {
            // Walk to the chest (the tile in front of it) and drop the load in.
            golem.X = (int)chest.TileLocation.X;
            golem.Y = (int)chest.TileLocation.Y + 1;
            Stop(golem, 'd');
            if (planning)
                throw new Planned();
        }
        if (chest == null)
        {
            // Nowhere to put it: set it down where the golem stands rather than lose it. (A gatherer keeps
            // hold, or it would only pick it up again.)
            if (golem.Job == GolemJob.Gather)
                return false;
            foreach (var item in golem.Carried.Select(Unpack))
                Game1.createItemDebris(item, new Vector2(golem.X, golem.Y) * 64 + new Vector2(32, 32), -1, location);
            golem.Carried.Clear();
            return true;
        }
        for (int i = golem.Carried.Count - 1; i >= 0; i--)
        {
            var item = Unpack(golem.Carried[i]);
            var left = chest.addItem(item);
            if (left == null)
                golem.Carried.RemoveAt(i);
            else
                golem.Carried[i] = Pack(left);
        }
        if (golem.Carried.Count >= GolemRules.Carry(golem.Body, golem.Upgrades) && golem.Job != GolemJob.Gather)
        {
            // The chest is full and so are its hands: set the rest down beside the chest.
            foreach (var item in golem.Carried.Select(Unpack))
                Game1.createItemDebris(item, chest.TileLocation * 64 + new Vector2(32, 96), -1, location);
            golem.Carried.Clear();
        }
        return golem.Carried.Count < GolemRules.Carry(golem.Body, golem.Upgrades);
    }

    private bool Step(Golem g, GameLocation location, GolemJob job, int radius, bool clever)
    {
        var from = (g.X, g.Y);
        switch (job)
        {
            case GolemJob.Gather:
            {
                var forage = GolemRules.Nearest(from, Tiles(location.objects.Pairs, g, radius, (SObject o) => o.IsSpawnedObject && !o.bigCraftable.Value));
                if (Move(g, forage))
                {
                    var at = new Vector2(g.X, g.Y);
                    Carry(g, location, location.objects[at].getOne());
                    location.objects.Remove(at);
                    return true;
                }
                for (int i = 0; i < location.debris.Count; i++)
                {
                    var d = location.debris[i];
                    if (d.item == null || d.Chunks.Count == 0)
                        continue;
                    var t = ((int)(d.Chunks[0].position.X / 64), (int)(d.Chunks[0].position.Y / 64));
                    if (!GolemRules.InArea(t, (g.AreaX, g.AreaY), radius))
                        continue;
                    Move(g, t);
                    Carry(g, location, d.item);
                    location.debris.RemoveAt(i);
                    return true;
                }
                return false;
            }
            case GolemJob.Harvest:
            {
                var ripe = GolemRules.Nearest(from, Tiles(location.terrainFeatures.Pairs, g, radius, (TerrainFeature f) => f is HoeDirt { crop: not null } d && d.readyForHarvest() && !d.crop.dead.Value));
                if (ripe == null)
                    return Till(g, location, radius);
                Move(g, ripe);
                var dirt = (HoeDirt)location.terrainFeatures[new Vector2(g.X, g.Y)];
                var crop = dirt.crop;
                var data = crop.GetData();
                Carry(g, location, ItemRegistry.Create("(O)" + crop.indexOfHarvest.Value, Math.Max(1, data?.HarvestMinStack ?? 1)));
                if (data is { RegrowDays: > 0 })
                {
                    crop.fullyGrown.Value = true;
                    crop.dayOfCurrentPhase.Value = data.RegrowDays;
                    crop.updateDrawMath(new Vector2(g.X, g.Y));
                }
                else
                {
                    string seed = crop.netSeedIndex.Value;
                    dirt.destroyCrop(false);
                    if (clever && seed != null && data != null && data.Seasons.Contains(location.GetSeason()))
                        dirt.crop = new Crop(seed, g.X, g.Y, location);
                }
                return true;
            }
            case GolemJob.Water:
            {
                var dry = GolemRules.Nearest(from, Tiles(location.terrainFeatures.Pairs, g, radius, (TerrainFeature f) => f is HoeDirt { crop: not null } d && d.state.Value != HoeDirt.watered && d.needsWatering()));
                if (!Move(g, dry))
                    return false;
                ((HoeDirt)location.terrainFeatures[new Vector2(g.X, g.Y)]).state.Value = HoeDirt.watered;
                return true;
            }
            case GolemJob.Porter:
            {
                var take = ChestAt(location, g.Take);
                var give = ChestAt(location, g.Give);
                if (take == null || give == null || take == give)
                    return false;
                var item = take.Items.FirstOrDefault(i => i != null && (!clever || give.Items.Any(x => x?.QualifiedItemId == i.QualifiedItemId)));
                if (item == null)
                    return false;
                Move(g, (g.Take![0], g.Take[1] + 1));
                take.Items.Remove(item);
                var left = give.addItem(item);
                if (left != null)
                {
                    take.addItem(left);
                    return false;
                }
                return true;
            }
            case GolemJob.Lumber:
            {
                // Fruit trees are FruitTree, not Tree, so a Lumber golem never touches them.
                var grown = GolemRules.Nearest(from, Tiles(location.terrainFeatures.Pairs, g, radius, (TerrainFeature f) => f is Tree t && t.growthStage.Value >= 5 && !t.tapped.Value && !t.stump.Value));
                if (grown is not { } trunk)
                    return PickUpForest(g, location, radius);
                var at = new Vector2(trunk.X, trunk.Y);
                var tree = (Tree)location.terrainFeatures[at];
                string type = tree.treeType.Value;
                var data = tree.GetData();
                var chop = data?.ChopItems?.FirstOrDefault(c => c.ItemId.Contains(Ids.Prefix));
                string? seed = data?.SeedItemId is { Length: > 0 } s ? ItemRegistry.QualifyItemId(s) ?? s : null;
                float seedChance = data?.SeedOnChopChance ?? 0f;
                if (location.farmers.Any())
                {
                    // Someone is watching: stand beside the trunk and swing at it; it falls, the logs drop and
                    // the golem gathers them up (see Chopping).
                    bool fromLeft = g.X <= trunk.X;
                    Move(g, (trunk.X + (fromLeft ? -1 : 1), trunk.Y));
                    g.Face = fromLeft ? 1 : 3;
                    chops.Add(new Chop { Golem = g.Id, Location = location, Tile = at, Wood = chop?.ItemId ?? "(O)388", Type = type, Seed = seed, SeedChance = seedChance, Timer = 30 });
                    return true;
                }
                Move(g, trunk);
                Carry(g, location, ItemRegistry.Create(chop?.ItemId ?? "(O)388", Game1.random.Next(8, 13)));
                Carry(g, location, ItemRegistry.Create("(O)92", Game1.random.Next(1, 3)));
                if (seed != null && Game1.random.NextDouble() < seedChance)
                    Carry(g, location, ItemRegistry.Create(seed));
                location.terrainFeatures.Remove(at);
                // It always gets the tree's seed back and plants it where the tree stood.
                location.terrainFeatures.Add(at, new Tree(type, 0));
                return true;
            }
            case GolemJob.Rancher:
            {
                // Only animals in its work area, or in a barn or coop whose door is in it; nearest first.
                var animals = location.animals.Values.Where(a => GolemRules.InArea(((int)a.Tile.X, (int)a.Tile.Y), (g.AreaX, g.AreaY), radius)).ToList();
                foreach (var building in location.buildings)
                    if (building.GetIndoors() is { } inside
                        && GolemRules.InArea((building.tileX.Value + building.humanDoor.X, building.tileY.Value + building.humanDoor.Y), (g.AreaX, g.AreaY), radius))
                        animals.AddRange(inside.animals.Values);
                var animal = animals.Where(a => !a.wasPet.Value || Milkable(a))
                    .OrderBy(a => a.currentLocation == location ? Vector2.Distance(a.Tile, new Vector2(g.X, g.Y)) : 999).FirstOrDefault();
                if (animal == null)
                    return false;
                if (animal.currentLocation == location)
                    Move(g, ((int)animal.Tile.X, (int)animal.Tile.Y + 1));
                if (!animal.wasPet.Value)
                {
                    animal.wasPet.Value = true;
                    animal.friendshipTowardFarmer.Value = Math.Min(1000, animal.friendshipTowardFarmer.Value + 15);
                }
                if (Milkable(animal) && animal.currentProduce.Value is { } produce)
                {
                    Carry(g, location, ItemRegistry.Create("(O)" + produce, 1, animal.produceQuality.Value));
                    animal.currentProduce.Value = null;
                    animal.ReloadTextureIfNeeded();
                }
                return true;
            }
            case GolemJob.Tender:
            {
                var take = ChestAt(location, g.Take);
                foreach (var tile in Tiles(location.objects.Pairs, g, radius, (SObject o) => o.bigCraftable.Value && o is not Chest && Ids.NameOf(o) == null && o.GetMachineData() != null)
                             .OrderBy(t => Math.Abs(t.X - from.Item1) + Math.Abs(t.Y - from.Item2)))
                {
                    var machine = location.objects[new Vector2(tile.X, tile.Y)];
                    if (!(machine.readyForHarvest.Value && machine.heldObject.Value != null || take != null && machine.heldObject.Value == null && take.Items.Any(i => i != null)))
                        continue;
                    Move(g, (tile.X, tile.Y + 1));
                    bool did = false;
                    if (machine.readyForHarvest.Value && machine.heldObject.Value is { } output)
                    {
                        Carry(g, location, output.getOne() is { } one ? WithStack(one, output.Stack) : output);
                        machine.heldObject.Value = null;
                        machine.readyForHarvest.Value = false;
                        machine.showNextIndex.Value = false;
                        did = true;
                    }
                    if (take != null && machine.heldObject.Value == null && machine.AttemptAutoLoad(take.Items, Game1.MasterPlayer))
                        did = true;
                    if (did)
                        return true;
                }
                return false;
            }
            case GolemJob.Guard:
            {
                var monster = location.characters.OfType<Monster>().FirstOrDefault(m => GolemRules.InArea(((int)m.Tile.X, (int)m.Tile.Y), (g.AreaX, g.AreaY), radius));
                if (monster == null)
                    return false;
                Move(g, ((int)monster.Tile.X, (int)monster.Tile.Y));
                int damage = g.Upgrades.Contains(GolemUpgrade.Fierce) ? 40 : 20;
                location.damageMonster(monster.GetBoundingBox(), damage, damage + 5, false, 0f, 100, 0f, 1f, false, Game1.MasterPlayer);
                return true;
            }
            case GolemJob.Miner:
                return Mine(g, location, radius);
            case GolemJob.GrassCutter:
            {
                var grass = GolemRules.Nearest(from, Tiles(location.terrainFeatures.Pairs, g, radius, (TerrainFeature f) => f is Grass));
                if (!Move(g, grass))
                    return false;
                location.terrainFeatures.Remove(new Vector2(g.X, g.Y));
                // As with a scythe: half the tufts give hay, which goes to the silos; any that won't fit is carried.
                if (Game1.random.NextDouble() < 0.5 && GameLocation.StoreHayInAnySilo(1, Game1.getFarm()) > 0)
                    Carry(g, location, ItemRegistry.Create("(O)178"));
                return true;
            }
            case GolemJob.Fisher:
            {
                var water = Water(location, g, radius);
                if (water is not { } spot)
                    return false;
                Move(g, (spot.X, spot.Y));
                // A Fisher sits fishing all day, but lands only one to five fish a day.
                if (g.CatchDay != Game1.Date.TotalDays)
                {
                    g.CatchDay = Game1.Date.TotalDays;
                    g.Catches = 0;
                    g.CatchCap = GolemRules.FishPerDay(Game1.random);
                }
                if (g.Catches < g.CatchCap && Game1.random.NextDouble() < 0.06)
                {
                    g.Catches++;
                    string[] fish = location.Name is "Beach" ? new[] { "129", "131", "147", "152" } : new[] { "145", "141", "702", "142" };
                    Carry(g, location, ItemRegistry.Create("(O)" + fish[Game1.random.Next(fish.Length)]));
                }
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// With no tree to chop, a Lumber golem picks up wood, sap and tree seeds lying in its areas for its chest.
    /// Only with a chest to take them to, or it would set them down and pick them up again forever.
    /// </summary>
    private bool PickUpForest(Golem g, GameLocation location, int radius)
    {
        if (Destination(g, location) == null)
            return false;
        var centres = Centres(g);
        var wanted = ForestDrops();
        int best = -1;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < location.debris.Count; i++)
        {
            var d = location.debris[i];
            if (d.Chunks.Count == 0)
                continue;
            string? id = d.item?.QualifiedItemId ?? (d.itemId.Value is { } raw ? ItemRegistry.QualifyItemId(raw) ?? raw : null);
            if (id == null || !wanted.Contains(id))
                continue;
            var tile = ((int)(d.Chunks[0].position.X / 64), (int)(d.Chunks[0].position.Y / 64));
            if (!GolemRules.InAnyArea(tile, centres, radius))
                continue;
            float distance = Vector2.Distance(new Vector2(tile.Item1, tile.Item2), new Vector2(g.X, g.Y));
            if (distance < bestDistance) { best = i; bestDistance = distance; }
        }
        if (best < 0)
            return false;
        var drop = location.debris[best];
        Move(g, ((int)(drop.Chunks[0].position.X / 64), (int)(drop.Chunks[0].position.Y / 64)));
        var item = drop.item ?? ItemRegistry.Create(drop.itemId.Value, Math.Max(1, drop.Chunks.Count));
        location.debris.Remove(drop);
        Carry(g, location, item);
        return true;
    }

    /// <summary>Grown and holding milk or wool (something a tool collects).</summary>
    private static bool Milkable(FarmAnimal a) => a.currentProduce.Value != null && a.isAdult()
        && a.GetAnimalData()?.HarvestType == StardewValley.GameData.FarmAnimals.FarmAnimalHarvestType.HarvestWithTool;

    private static Item WithStack(Item item, int stack)
    {
        item.Stack = stack;
        return item;
    }

    /// <summary>A dry tile in the area next to water.</summary>
    private static (int X, int Y)? Water(GameLocation location, Golem g, int radius)
    {
        for (int dx = -radius; dx <= radius; dx++)
            for (int dy = -radius; dy <= radius; dy++)
            {
                int x = g.AreaX + dx, y = g.AreaY + dy;
                if (location.isWaterTile(x, y + 1) && !location.isWaterTile(x, y))
                    return (x, y);
            }
        return null;
    }
}
