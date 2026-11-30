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
    public int[]? Take { get; set; }            // chest tiles
    public int[]? Give { get; set; }
    public List<string> Carried { get; set; } = new();   // "id|count|quality"
    public bool Paused { get; set; }
    public int Worked { get; set; }             // actions done (for animation and goals)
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
            try { Work(golem); }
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
        int actions = GolemRules.Actions(golem.Body, golem.Upgrades);
        int radius = GolemRules.Radius(golem.Upgrades);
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

    private static IEnumerable<(int X, int Y)> Tiles<T>(IEnumerable<KeyValuePair<Vector2, T>> pairs, Golem g, int radius, Func<T, bool> wanted)
        => pairs.Where(p => wanted(p.Value)).Select(p => ((int)p.Key.X, (int)p.Key.Y)).Where(t => GolemRules.InArea(t, (g.AreaX, g.AreaY), radius));

    /// <summary>Every tile of a golem's work area.</summary>
    private static IEnumerable<(int X, int Y)> Area(Golem g, int radius)
    {
        for (int x = g.AreaX - radius; x <= g.AreaX + radius; x++)
            for (int y = g.AreaY - radius; y <= g.AreaY + radius; y++)
                yield return (x, y);
    }

    /// <summary>A harvester with nothing ripe keeps its area hoed: the nearest bare, diggable tile.</summary>
    private static bool Till(Golem g, GameLocation location, int radius)
    {
        var bare = GolemRules.Nearest((g.X, g.Y), Area(g, radius).Where(t =>
        {
            var v = new Vector2(t.X, t.Y);
            return location.doesTileHaveProperty(t.X, t.Y, "Diggable", "Back") != null && !location.isWaterTile(t.X, t.Y)
                && !location.terrainFeatures.ContainsKey(v) && !location.objects.ContainsKey(v) && location.CanItemBePlacedHere(v)
                && !location.resourceClumps.Any(c => c.occupiesTile(t.X, t.Y)) && location.getBuildingAt(v) == null;
        }));
        if (!Move(g, bare))
            return false;
        return location.makeHoeDirt(new Vector2(g.X, g.Y));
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

    private static bool Move(Golem golem, (int X, int Y)? tile)
    {
        if (tile is not { } t)
            return false;
        golem.X = t.X;
        golem.Y = t.Y;
        return true;
    }

    private void Carry(Golem golem, GameLocation location, Item item)
    {
        var last = golem.Carried.Count > 0 ? golem.Carried[^1].Split('|') : null;
        if (last != null && last[0] == item.QualifiedItemId && last[2] == item.Quality.ToString() && int.Parse(last[1]) + item.Stack <= item.maximumStackSize())
            golem.Carried[^1] = $"{last[0]}|{int.Parse(last[1]) + item.Stack}|{last[2]}";
        else
            golem.Carried.Add(Pack(item));
    }

    private static Chest? ChestAt(GameLocation location, int[]? tile)
        => tile != null && location.objects.TryGetValue(new Vector2(tile[0], tile[1]), out var o) ? o as Chest : null;

    /// <summary>The give-to chest, or the nearest chest in the work area.</summary>
    private Chest? Destination(Golem golem, GameLocation location)
        => ChestAt(location, golem.Give) ?? location.objects.Pairs
            .Where(p => p.Value is Chest c && c.playerChest.Value && GolemRules.InArea(((int)p.Key.X, (int)p.Key.Y), (golem.AreaX, golem.AreaY), GolemRules.Radius(golem.Upgrades)))
            .OrderBy(p => Vector2.Distance(p.Key, new Vector2(golem.X, golem.Y)))
            .Select(p => (Chest)p.Value).FirstOrDefault(c => golem.Take == null || ChestAt(location, golem.Take) != c);

    private bool Deliver(Golem golem, GameLocation location)
    {
        if (golem.Carried.Count == 0)
            return true;
        var chest = Destination(golem, location);
        if (chest == null)
            return false;
        for (int i = golem.Carried.Count - 1; i >= 0; i--)
        {
            var item = Unpack(golem.Carried[i]);
            var left = chest.addItem(item);
            if (left == null)
                golem.Carried.RemoveAt(i);
            else
                golem.Carried[i] = Pack(left);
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
                var grown = GolemRules.Nearest(from, Tiles(location.terrainFeatures.Pairs, g, radius, (TerrainFeature f) => f is Tree t && t.growthStage.Value >= 5 && !t.tapped.Value && !t.stump.Value));
                if (!Move(g, grown))
                    return false;
                var at = new Vector2(g.X, g.Y);
                var tree = (Tree)location.terrainFeatures[at];
                string type = tree.treeType.Value;
                var data = tree.GetData();
                var chop = data?.ChopItems?.FirstOrDefault(c => c.ItemId.Contains(Ids.Prefix));
                Carry(g, location, ItemRegistry.Create(chop?.ItemId ?? "(O)388", Game1.random.Next(8, 13)));
                location.terrainFeatures.Remove(at);
                if (clever)
                    location.terrainFeatures.Add(at, new Tree(type, 0));
                return true;
            }
            case GolemJob.Rancher:
            {
                var animals = location.animals.Values.ToList();
                foreach (var building in location.buildings)
                    if (building.GetIndoors() is { } inside)
                        animals.AddRange(inside.animals.Values);
                var animal = animals.FirstOrDefault(a => !a.wasPet.Value || Milkable(a));
                if (animal == null)
                    return false;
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
                if (animal.currentLocation == location)
                    Move(g, ((int)animal.Tile.X, (int)animal.Tile.Y + 1));
                return true;
            }
            case GolemJob.Tender:
            {
                var take = ChestAt(location, g.Take);
                foreach (var tile in Tiles(location.objects.Pairs, g, radius, (SObject o) => o.bigCraftable.Value && o is not Chest && Ids.NameOf(o) == null && o.GetMachineData() != null)
                             .OrderBy(t => Math.Abs(t.X - from.Item1) + Math.Abs(t.Y - from.Item2)))
                {
                    var machine = location.objects[new Vector2(tile.X, tile.Y)];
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
                    {
                        Move(g, (tile.X, tile.Y + 1));
                        return true;
                    }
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
                if (Game1.random.NextDouble() < 0.25)
                {
                    string[] fish = location.Name is "Beach" ? new[] { "129", "131", "147", "152" } : new[] { "145", "141", "702", "142" };
                    Carry(g, location, ItemRegistry.Create("(O)" + fish[Game1.random.Next(fish.Length)]));
                }
                return true;
            }
        }
        return false;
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
