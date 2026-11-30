using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewThaumaturge.Core;
using StardewThaumaturge.Golems;
using StardewValley;
using StardewValley.Buildings;
using StardewValley.Menus;
using StardewValley.Monsters;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using SObject = StardewValley.Object;

namespace StardewThaumaturge.Testing;

/// <summary>
/// The golem showcase (deploy\selftest.ps1 -Showcase): a row of bays on the farm, one per golem job, each
/// staged with what the job needs and a golem working it, kept stocked and labelled. The game stays open
/// to look around and take guide screenshots. The farm gets a new id first, so if anyone sleeps it saves
/// into a folder of its own; the save it was loaded from is never written.
/// </summary>
internal sealed partial class SelfTest
{
    private const int BayW = 8, BayH = 8, Reach = 3;

    private sealed record Bay(GolemJob Job, Rectangle Area, Golem Golem);
    private readonly List<Bay> bays = new();

    private IEnumerable<int> Showcase()
    {
        ulong id = 998_000_000UL + (ulong)Random.Shared.Next(0, 999_999);
        Game1.uniqueIDForThisGame = id;
        report.AppendLine($"       showcase saves (if you sleep) into {Constants.SaveFolderName}");

        var farm = Game1.getFarm();
        if (Game1.currentLocation != farm)
        {
            Game1.warpFarmer("Farm", Yard.X, Yard.Y, 2);
            yield return 120;
        }
        foreach (var g in s.Golems.All.ToList())
            s.Golems.Remove(g.Id);
        Game1.timeOfDay = 900;
        Game1.isRaining = Game1.isLightning = false;

        var jobs = Enum.GetValues<GolemJob>().Where(j => j != GolemJob.Fisher).ToList();
        if (FindBays(farm, jobs.Count) is not { } origin)
        {
            Fail("showcase", "room on the farm for the bays", "no clear stretch big enough");
            yield break;
        }
        var bodies = new[] { GolemBody.Straw, GolemBody.Elderwood, GolemBody.Stone, GolemBody.Iron };
        for (int i = 0; i < jobs.Count; i++)
        {
            var area = new Rectangle(origin.X + i % origin.Width * BayW, origin.Y + i / origin.Width * BayH, BayW, BayH);
            Clear(farm, area);
            bays.Add(new Bay(jobs[i], area, Stage(farm, jobs[i], area, bodies[i % 4])));
        }
        // Fishing needs water: a bay at the farm's own pond.
        if (Pond(farm) is { } shore)
        {
            var area = new Rectangle(shore.X - BayW / 2, shore.Y - BayH / 2, BayW, BayH);
            bays.Add(new Bay(GolemJob.Fisher, area, Stage(farm, GolemJob.Fisher, area, GolemBody.Iron, shore)));
        }
        Check("every job has a bay", bays.Count == Enum.GetValues<GolemJob>().Length, string.Join(", ", bays.Select(b => b.Job)));
        s.Helper.Events.Display.RenderedWorld += (_, e) => DrawLabels(e.SpriteBatch);
        s.Helper.Events.GameLoop.TimeChanged += (_, _) => KeepGoing(farm);
        // A look at the Fisher at the pond first, for the record.
        if (bays.FirstOrDefault(b => b.Job == GolemJob.Fisher) is { } fisher)
        {
            Game1.warpFarmer("Farm", fisher.Golem.HomeX, fisher.Golem.HomeY + 2, 0);
            yield return 60 * 6;
            pendingShot = "showcase-fisher";
            yield return 10;
        }
        Game1.warpFarmer("Farm", bays[0].Area.X + BayW / 2, bays[0].Area.Bottom, 0);
        yield return 120;
        pendingShot = "showcase";
        yield return 10;
        Game1.addHUDMessage(new HUDMessage("Golem showcase: one bay per job. Walk along the row.", HUDMessage.newQuest_type));
        // Stay open: the game is now theirs to look around.
        while (true)
            yield return 600;
    }

    /// <summary>
    /// The top-left tile and columns (Width) of the clearest stretch for the bays, trying wide rows first.
    /// Fences, debris and crops in the way are cleared (this is a copy of the farm); water, buildings, cliffs
    /// and chests are not, so a stretch needs nearly all its tiles free of those.
    /// </summary>
    private static Rectangle? FindBays(Farm farm, int count)
    {
        var map = farm.map.Layers[0];
        bool Ok(int x, int y) => !farm.isWaterTile(x, y) && farm.getBuildingAt(new Vector2(x, y)) == null
            && farm.isTilePassable(new xTile.Dimensions.Location(x, y), Game1.viewport)
            && !(farm.Objects.TryGetValue(new Vector2(x, y), out var o) && (o is Chest || o.bigCraftable.Value));
        var free = new bool[map.LayerWidth, map.LayerHeight];
        var built = new bool[map.LayerWidth, map.LayerHeight];
        for (int y = 0; y < map.LayerHeight; y++)
            for (int x = 0; x < map.LayerWidth; x++)
            {
                free[x, y] = Ok(x, y);
                built[x, y] = farm.getBuildingAt(new Vector2(x, y)) != null;
            }
        Rectangle? best = null;
        double bestShare = 0;
        foreach (int cols in new[] { 6, 5, 4, 3, 2 })
        {
            int rows = (count + cols - 1) / cols, w = cols * BayW, h = rows * BayH;
            for (int y = 2; y + h < map.LayerHeight - 1; y += 2)
                for (int x = 1; x + w < map.LayerWidth - 1; x += 2)
                {
                    int ok = 0;
                    bool house = false;
                    for (int dy = 0; dy < h && !house; dy++)
                        for (int dx = 0; dx < w; dx++)
                        {
                            if (free[x + dx, y + dy]) ok++;
                            house |= built[x + dx, y + dy];
                        }
                    if (house)
                        continue;   // never build a bay over a house or barn
                    double share = ok / (double)(w * h);
                    if (share > bestShare)
                    {
                        bestShare = share;
                        best = new Rectangle(x, y, cols, rows);
                    }
                }
            if (bestShare >= 0.97)
                break;
        }
        return bestShare >= 0.7 ? best : null;
    }

    /// <summary>A dry tile beside the farm's water with room around it.</summary>
    private static Point? Pond(Farm farm)
    {
        var map = farm.map.Layers[0];
        for (int y = 4; y < map.LayerHeight - 4; y++)
            for (int x = 4; x < map.LayerWidth - 4; x++)
                if (!farm.isWaterTile(x, y) && farm.isWaterTile(x, y - 1) && farm.isWaterTile(x, y - 2)
                    && farm.isTilePassable(new xTile.Dimensions.Location(x, y), Game1.viewport) && farm.getBuildingAt(new Vector2(x, y)) == null)
                    return new Point(x, y);
        return null;
    }

    private static void Clear(Farm farm, Rectangle area)
    {
        for (int x = area.Left; x < area.Right; x++)
            for (int y = area.Top; y < area.Bottom; y++)
            {
                var t = new Vector2(x, y);
                if (farm.objects.TryGetValue(t, out var o) && o is not Chest)
                    farm.objects.Remove(t);
                farm.terrainFeatures.Remove(t);
            }
        farm.resourceClumps.RemoveWhere(c => area.Contains((int)c.Tile.X, (int)c.Tile.Y));
        farm.largeTerrainFeatures.RemoveWhere(l => area.Contains((int)l.Tile.X, (int)l.Tile.Y));
    }

    private static Vector2 T(Rectangle a, int dx, int dy) => new(a.X + dx, a.Y + dy);

    private static void Fence(Farm farm, Vector2 tile)
    {
        if (!farm.objects.ContainsKey(tile))
            farm.objects[tile] = new Fence(tile, "322", false);
    }

    private static Chest Box(Farm farm, Vector2 tile, params Item[] items)
    {
        var chest = new Chest(true, tile);
        foreach (var item in items)
            chest.addItem(item);
        farm.objects[tile] = chest;
        return chest;
    }

    /// <summary>Sets up one bay: what its job needs, a chest, and a golem working it.</summary>
    private Golem Stage(Farm farm, GolemJob job, Rectangle a, GolemBody body, Point? at = null)
    {
        var home = at.HasValue ? new Vector2(at.Value.X, at.Value.Y) : T(a, 4, 5);
        var golem = s.Golems.Place(farm, home, body);
        golem.Job = job;
        golem.Radius = Reach;
        golem.Upgrades.Add(GolemUpgrade.Swift);
        var chest = Box(farm, at.HasValue ? home + new Vector2(-2, 1) : T(a, 1, 7));
        golem.Give = new[] { (int)chest.TileLocation.X, (int)chest.TileLocation.Y };
        switch (job)
        {
            case GolemJob.Porter:
                var from = Box(farm, T(a, 2, 3), ItemRegistry.Create("(O)388", 200), ItemRegistry.Create("(O)390", 200));
                var to = Box(farm, T(a, 6, 3));
                golem.Take = new[] { (int)from.TileLocation.X, (int)from.TileLocation.Y };
                golem.Give = new[] { (int)to.TileLocation.X, (int)to.TileLocation.Y };
                break;
            case GolemJob.Tender:
                var supply = Box(farm, T(a, 6, 7), ItemRegistry.Create("(O)262", 60));
                golem.Take = new[] { (int)supply.TileLocation.X, (int)supply.TileLocation.Y };
                foreach (int x in new[] { 2, 4, 6 })
                {
                    var keg = ItemRegistry.Create<SObject>("(BC)12");
                    keg.TileLocation = T(a, x, 3);
                    farm.objects[T(a, x, 3)] = keg;
                }
                break;
            case GolemJob.Rancher:
                // A fenced paddock so the animals stay where the golem can reach them.
                for (int x = 0; x < a.Width; x++)
                    foreach (int y in new[] { 1, a.Height - 2 })
                        Fence(farm, T(a, x, y));
                for (int y = 1; y < a.Height - 1; y++)
                    foreach (int x in new[] { 0, a.Width - 1 })
                        Fence(farm, T(a, x, y));
                foreach (var (kind, x) in new[] { ("White Cow", 2), ("Sheep", 5) })
                {
                    var animal = new FarmAnimal(kind, Game1.Multiplayer.getNewID(), Game1.player.UniqueMultiplayerID);
                    animal.age.Value = 30;   // grown, so it gives milk and wool
                    animal.Position = T(a, x, 4) * 64;
                    animal.currentLocation = farm;
                    farm.animals.Add(animal.myID.Value, animal);
                }
                break;
            case GolemJob.GrassCutter:
                var silo = new Building("Silo", T(a, 5, 1));
                silo.daysOfConstructionLeft.Value = 0;
                farm.buildings.Add(silo);
                break;
            case GolemJob.Lumber:
                golem.Upgrades.Add(GolemUpgrade.Clever);
                break;
        }
        Restock(farm, new Bay(job, a, golem));
        s.Golems.Save(golem);
        return golem;
    }

    /// <summary>Puts back what a bay's golem used up, so each keeps working.</summary>
    private static void Restock(Farm farm, Bay bay)
    {
        var a = bay.Area;
        var r = Game1.random;
        switch (bay.Job)
        {
            case GolemJob.Gather:
                for (int i = 0; i < 6; i++)
                {
                    var t = T(a, 1 + r.Next(7), 2 + r.Next(5));
                    if (farm.objects.ContainsKey(t)) continue;
                    var forage = ItemRegistry.Create<SObject>(new[] { "(O)20", "(O)18", "(O)22", "(O)16" }[r.Next(4)]);
                    forage.IsSpawnedObject = true;
                    farm.objects[t] = forage;
                }
                break;
            case GolemJob.Harvest:
            case GolemJob.Water:
                for (int x = 2; x <= 6; x++)
                    for (int y = 2; y <= 4; y++)
                    {
                        var t = T(a, x, y);
                        if (farm.terrainFeatures.GetValueOrDefault(t) is not HoeDirt dirt)
                        {
                            farm.makeHoeDirt(t, ignoreChecks: true);
                            dirt = (HoeDirt)farm.terrainFeatures[t];
                        }
                        if (dirt.crop == null)
                        {
                            dirt.crop = new Crop("472", (int)t.X, (int)t.Y, farm);
                            if (bay.Job == GolemJob.Harvest)
                                dirt.crop.growCompletely();
                        }
                        if (bay.Job == GolemJob.Water)
                            dirt.state.Value = HoeDirt.dry;
                    }
                break;
            case GolemJob.Porter:
                var from = ChestIn(farm, bay.Golem.Take);
                var to = ChestIn(farm, bay.Golem.Give);
                if (from != null && to != null && from.Items.All(i => i == null))
                {
                    foreach (var item in to.Items.Where(i => i != null).ToList())
                        from.addItem(item);
                    to.Items.Clear();
                }
                break;
            case GolemJob.Lumber:
                foreach (int x in new[] { 2, 4, 6 })
                {
                    var t = T(a, x, 4);
                    if (farm.terrainFeatures.GetValueOrDefault(t) is Tree tree)
                        tree.growthStage.Value = 5;
                    else if (!farm.terrainFeatures.ContainsKey(t))
                        farm.terrainFeatures[t] = new Tree("1", 5);
                }
                break;
            case GolemJob.Rancher:
                foreach (var animal in farm.animals.Values.Where(x => a.Contains((int)x.Tile.X, (int)x.Tile.Y)))
                {
                    animal.wasPet.Value = false;
                    animal.currentProduce.Value = animal.type.Value == "Sheep" ? "440" : "184";
                }
                break;
            case GolemJob.Tender:
                foreach (int x in new[] { 2, 4, 6 })
                    if (farm.objects.GetValueOrDefault(T(a, x, 3)) is { heldObject.Value: not null } keg)
                    {
                        keg.MinutesUntilReady = 0;
                        keg.readyForHarvest.Value = true;
                    }
                if (ChestIn(farm, bay.Golem.Take) is { } supply && supply.Items.All(i => i == null))
                    supply.addItem(ItemRegistry.Create("(O)262", 60));
                break;
            case GolemJob.Guard:
                if (!farm.characters.OfType<Monster>().Any(m => a.Contains((int)m.Tile.X, (int)m.Tile.Y)))
                    foreach (int x in new[] { 3, 6 })
                        farm.characters.Add(new GreenSlime(T(a, x, 3) * 64) { DamageToFarmer = 0 });
                break;
            case GolemJob.Miner:
                for (int x = 1; x <= 7; x += 2)
                    for (int y = 2; y <= 4; y += 2)
                        if (!farm.objects.ContainsKey(T(a, x, y)))
                            farm.objects[T(a, x, y)] = ItemRegistry.Create<SObject>(r.Next(3) == 0 ? "(O)751" : "(O)450");
                if (!farm.resourceClumps.Any(c => c.Tile == T(a, 5, 5)))
                    farm.resourceClumps.Add(new ResourceClump(672, 2, 2, T(a, 5, 5)));
                break;
            case GolemJob.GrassCutter:
                for (int x = 1; x <= 4; x++)
                    for (int y = 2; y <= 6; y++)
                        if (!farm.terrainFeatures.ContainsKey(T(a, x, y)))
                            farm.terrainFeatures[T(a, x, y)] = new Grass(1, 4);
                break;
        }
    }

    private static Chest? ChestIn(Farm farm, int[]? tile) => tile != null && farm.objects.TryGetValue(new Vector2(tile[0], tile[1]), out var o) ? o as Chest : null;

    /// <summary>Each hour the bays are restocked; the clock loops through the day so it never gets dark.</summary>
    private void KeepGoing(Farm farm)
    {
        if (Game1.timeOfDay % 100 == 0)
            foreach (var bay in bays)
                Restock(farm, bay);
        if (Game1.timeOfDay >= 1800)
            Game1.timeOfDay = 900;
    }

    private void DrawLabels(SpriteBatch b)
    {
        if (Game1.currentLocation is not Farm)
            return;
        foreach (var bay in bays)
        {
            string name = s.Helper.Translation.Get("job." + bay.Job);
            string line = s.Helper.Translation.Get($"item.{bay.Job}Hat.text").ToString().Replace("Give it to a golem. ", "");
            var top = Game1.GlobalToLocal(Game1.viewport, new Vector2(bay.Area.X * 64 + bay.Area.Width * 32, bay.Area.Y * 64 + 8));
            var nameSize = Game1.dialogueFont.MeasureString(name);
            var lineSize = Game1.smallFont.MeasureString(line);
            int w = (int)Math.Max(nameSize.X, lineSize.X) + 40, h = (int)(nameSize.Y + lineSize.Y) + 24;
            IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), (int)top.X - w / 2, (int)top.Y, w, h, Color.White, 1f, false);
            Utility.drawTextWithShadow(b, name, Game1.dialogueFont, new Vector2(top.X - nameSize.X / 2, top.Y + 10), Game1.textColor);
            Utility.drawTextWithShadow(b, line, Game1.smallFont, new Vector2(top.X - lineSize.X / 2, top.Y + 10 + nameSize.Y), Game1.textColor);
        }
    }
}
