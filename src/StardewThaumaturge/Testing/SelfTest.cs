using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewThaumaturge.Golems;
using StardewThaumaturge.Magic;
using StardewThaumaturge.Scanning;
using StardewThaumaturge.Stations;
using StardewThaumaturge.UI;
using StardewThaumaturge.Wellsprings;
using StardewValley;
using StardewValley.Buildings;
using StardewValley.Menus;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using SObject = StardewValley.Object;
using H = StardewThaumaturge.Stations.StationHelpers;

namespace StardewThaumaturge.Testing;

/// <summary>
/// The in-game play-test. deploy\selftest.bat starts the game with THAUM_SELFTEST=1: this loads the
/// most recent save, runs every scenario through the real game, writes a report and screenshots,
/// and quits WITHOUT saving. It never runs in a normal game. THAUM_SELFTEST_ONLY=a,b runs only those.
/// </summary>
internal sealed partial class SelfTest
{
    /// <summary>The cleared patch of farm the station and golem scenarios build on (dry, diggable ground).</summary>
    private static Point Yard = new(64, 20);

    private readonly Services s;
    private readonly StringBuilder report = new();
    private readonly Queue<(string Id, Func<IEnumerable<int>> Run)> queue = new();
    private readonly string folder = Environment.GetEnvironmentVariable("THAUM_SELFTEST_DIR") ?? "";
    private IEnumerator<int>? running;
    private string runningId = "";
    private int wait, titleTicks, readyTicks, passed, failed;
    private bool loadRequested, started;
    private string? pendingShot;

    public SelfTest(Services services)
    {
        s = services;
        if (Environment.GetEnvironmentVariable("THAUM_SELFTEST") != "1" || folder.Length == 0)
            return;
        s.Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        s.Helper.Events.Display.Rendered += OnRendered;
    }

    private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
    {
        try
        {
            Step();
        }
        catch (Exception ex)
        {
            Fail(runningId, "crashed", ex.ToString());
            running = null;
            if (!started)
                Finish();
        }
    }

    private void Step()
    {
        if (!started)
        {
            StartWhenReady();
            return;
        }
        if (pendingShot != null || wait-- > 0)
            return;
        if (running == null)
        {
            if (!queue.TryDequeue(out var next))
            {
                Finish();
                return;
            }
            runningId = next.Id;
            s.Monitor.Log($"[self-test] {runningId}", LogLevel.Info);
            Game1.exitActiveMenu();
            running = next.Run().GetEnumerator();
        }
        if (running.MoveNext())
            wait = running.Current;
        else
            running = null;
    }

    private void StartWhenReady()
    {
        if (!Context.IsWorldReady)
        {
            if (loadRequested || Game1.activeClickableMenu is not TitleMenu || TitleMenu.subMenu != null || ++titleTicks < 60)
                return;
            string? save = Directory.Exists(Constants.SavesPath)
                ? Directory.GetDirectories(Constants.SavesPath)
                    .Where(d => File.Exists(Path.Combine(d, Path.GetFileName(d))))
                    .OrderByDescending(d => File.GetLastWriteTimeUtc(Path.Combine(d, Path.GetFileName(d))))
                    .Select(d => Path.GetFileName(d))
                    .FirstOrDefault()
                : null;
            if (save == null)
            {
                Fail("boot", "a save to load", "no save found; start a farm once");
                Finish();
                return;
            }
            s.Monitor.Log($"[self-test] loading save {save} (it will not be saved)", LogLevel.Info);
            loadRequested = true;
            Game1.multiplayerMode = 0;
            SaveGame.Load(save);
            Game1.exitActiveMenu();
            return;
        }

        if (Game1.eventUp && Game1.CurrentEvent != null)
        {
            Game1.CurrentEvent.skipEvent();
            return;
        }
        if (Game1.activeClickableMenu != null && readyTicks > 120)
        {
            Game1.exitActiveMenu();
            return;
        }
        if (++readyTicks < 200 || !Context.IsPlayerFree)
            return;
        started = true;
        Yard = FindYard();
        report.AppendLine($"       yard at {Yard.X},{Yard.Y}");
        var only = (Environment.GetEnvironmentVariable("THAUM_SELFTEST_ONLY") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries);
        foreach (var (id, run) in Scenarios())
            if (only.Length == 0 || only.Contains(id))
                queue.Enqueue((id, run));
        // The journey saves the game (into a folder of its own), so it runs only when named.
        if (only.Contains("journey"))
            queue.Enqueue(("journey", Journey));
        // The golem showcase stays open to look around, so it too runs only when named.
        if (only.Contains("showcase"))
            queue.Enqueue(("showcase", Showcase));
        if (only.Contains("altar-showcase"))
            queue.Enqueue(("altar-showcase", AltarShowcase));
    }

    private IEnumerable<(string, Func<IEnumerable<int>>)> Scenarios() => new (string, Func<IEnumerable<int>>)[]
    {
        ("art", Art), ("content", ContentCheck), ("first-letter", FirstLetter), ("see-wellsprings", SeeWellsprings),
        ("scan-minigame", ScanGame), ("almanac", AlmanacBook), ("wand-drain", WandDrain), ("drain-respawn", DrainRespawn),
        ("hungry-eats", HungryEats), ("crystals-and-pages", CrystalsAndPages), ("cauldron-recipes", CauldronRecipes),
        ("distil-to-jar", Distil), ("grow-trees", GrowTrees), ("golem-jobs", GolemJobs), ("golem-pickup", GolemPickUp),
        ("foci", FocusCasts), ("gear", GearCheck), ("ritual", Ritual), ("capture-and-use", CaptureAndUse),
        ("empowered-tools", EmpoweredTools), ("murk", Murk), ("trunk-and-hoarder", TrunkAndHoarder), ("mirrors-and-stirring", MirrorsAndStirring),
        ("garden-ward", GardenWardCheck), ("tillable", TillableCheck), ("ritual-shared", RitualShared), ("fisher-cap", FisherCap), ("growth-lamp", GrowthLampCheck), ("fertility-lamp", FertilityLampCheck),
    };

    private bool Check(string name, bool ok, string detail = "")
    {
        if (ok)
        {
            passed++;
            report.AppendLine($"[PASS] {runningId}: {name}");
        }
        else
        {
            Fail(runningId, name, detail);
        }
        return ok;
    }

    private void Fail(string scenario, string name, string detail)
    {
        failed++;
        report.AppendLine($"[FAIL] {scenario}: {name} {detail}");
        s.Monitor.Log($"[self-test] FAIL {scenario}: {name} {detail}", LogLevel.Error);
    }

    private void Finish()
    {
        s.Helper.Events.GameLoop.UpdateTicked -= OnUpdateTicked;
        DeleteTempSave();
        string result = failed == 0 && passed > 0 ? "PASS" : "FAIL";
        report.Insert(0, $"THAUM-SELFTEST RESULT: {result} ({passed} passed, {failed} failed, version {s.Manifest.Version})\n");
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "report.txt"), report.ToString());
        s.Monitor.Log(report.ToString(), LogLevel.Info);
        Environment.Exit(failed == 0 ? 0 : 1);   // quit without saving
    }

    // ---- Helpers

    private static Farmer Who => Game1.player;
    private static Vector2 At(int dx, int dy) => new(Yard.X + dx, Yard.Y + dy);

    /// <summary>A stretch of farm that is all dry ground the hoe can dig, with no buildings.</summary>
    private static Point FindYard()
    {
        var farm = Game1.getFarm();
        var map = farm.map.Layers[0];
        bool Good(int x, int y) => !farm.isWaterTile(x, y) && farm.getBuildingAt(new Vector2(x, y)) == null
            && farm.doesTileHaveProperty(x, y, "Diggable", "Back") != null
            && farm.isTilePassable(new xTile.Dimensions.Location(x, y), Game1.viewport);
        for (int y = 6; y < map.LayerHeight - 12; y++)
            for (int x = 10; x < map.LayerWidth - 10; x++)
            {
                bool all = true;
                for (int dx = -6; dx <= 6 && all; dx++)
                    for (int dy = -2; dy <= 8 && all; dy++)
                        all = Good(x + dx, y + dy);
                if (all)
                    return new Point(x, y);
            }
        return Yard;
    }

    private static void Learn() => PlayerData.SaveBought(Who, Core.Almanac.Entries.Select(e => e.Id));

    private static Item Hold(string qualified, int count = 1)
    {
        var item = ItemRegistry.Create(qualified, count);
        Who.Items[0] = item;
        Who.CurrentToolIndex = 0;
        return item;
    }

    private static void ClearPockets()
    {
        for (int i = 0; i < Who.Items.Count; i++)
            Who.Items[i] = null;
    }

    private static void FillWand(int amount = 300)
        => PlayerData.SaveEssence(Who, new EssenceBag(amount.ToString()));

    /// <summary>Empties a square of the farm and stands the player below it.</summary>
    private IEnumerable<int> GoToYard()
    {
        var farm = Game1.getFarm();
        var area = new Rectangle(Yard.X - 12, Yard.Y - 10, 25, 23);
        for (int x = area.Left; x < area.Right; x++)
            for (int y = area.Top; y < area.Bottom; y++)
            {
                var t = new Vector2(x, y);
                farm.objects.Remove(t);
                farm.terrainFeatures.Remove(t);
            }
        for (int i = farm.resourceClumps.Count - 1; i >= 0; i--)
            if (area.Contains((int)farm.resourceClumps[i].Tile.X, (int)farm.resourceClumps[i].Tile.Y))
                farm.resourceClumps.RemoveAt(i);
        for (int i = farm.largeTerrainFeatures.Count - 1; i >= 0; i--)
            if (area.Contains((int)farm.largeTerrainFeatures[i].Tile.X, (int)farm.largeTerrainFeatures[i].Tile.Y))
                farm.largeTerrainFeatures.RemoveAt(i);
        farm.debris.Clear();
        farm.characters.Clear();
        if (Game1.currentLocation != farm || Vector2.Distance(Who.Tile, At(0, 7)) > 1)
        {
            Game1.warpFarmer("Farm", Yard.X, Yard.Y + 7, 0);
            yield return 120;
        }
        yield return 2;
    }

    private static SObject Place(string name, Vector2 tile, GameLocation? location = null)
    {
        location ??= Game1.currentLocation;
        var o = ItemRegistry.Create<SObject>(Ids.QBig(name));
        o.TileLocation = tile;
        location.objects[tile] = o;
        o.initializeLightSource(tile);
        return o;
    }

    private static Chest PlaceChest(Vector2 tile, params Item[] items)
    {
        var chest = new Chest(true, tile);
        foreach (var item in items)
            chest.addItem(item);
        Game1.currentLocation.objects[tile] = chest;
        return chest;
    }

    private static int CountIn(Chest chest, string qualified) => chest.Items.Where(i => i?.QualifiedItemId == qualified).Sum(i => i!.Stack);

    // ---- Scenarios. Each yields the number of ticks to wait.

    private IEnumerable<int> Art()
    {
        var bad = new List<string>();
        foreach (var sheet in ArtCatalog.All)
        {
            var texture = Textures.Get(sheet);
            if (texture.Width != sheet.Width || texture.Height != sheet.Height)
                bad.Add($"{sheet.Name} {texture.Width}x{texture.Height}");
        }
        Check($"all {ArtCatalog.All.Count} art sheets load at size", bad.Count == 0, string.Join(", ", bad));
        foreach (var name in new[] { "icon-essence-jar", "icon-wellspring-jar", "icon-witchlight", "icon-altar", "icon-trunk", "bean-crops", "elderwood-spring", "moonwood-winter" })
            Check($"{name} is composed", Textures.Get(name).Width > 0);
        yield return 1;
    }

    private IEnumerable<int> ContentCheck()
    {
        var ids = Catalog.Things.Select(t => Ids.QItem(t.Name))
            .Concat(Catalog.Bigs.Select(b => Ids.QBig(b.Name)))
            .Concat(new[] { "(H)" + Ids.Item("SeersSpectacles"), "(B)" + Ids.Item("WayfarerBoots"), Ids.QItem("EssenceLocket"), Ids.QItem("WardRing") }).ToList();
        var bad = new List<string>();
        foreach (var id in ids)
        {
            var item = ItemRegistry.Create(id, 1, 0, true);
            if (item == null || item.DisplayName.StartsWith("(no translation") || item.DisplayName.Contains("Error"))
                bad.Add(id + "=" + item?.DisplayName);
        }
        Check($"all {ids.Count} items exist with names", bad.Count == 0, string.Join(", ", bad.Take(8)));
        Check("rings are rings", ItemRegistry.Create(Ids.QItem("WardRing")) is Ring);

        var broken = new List<string>();
        foreach (var craft in Catalog.Crafts)
        {
            var made = new CraftingRecipe(Ids.Item(craft.Output), false).createItem();
            if (made == null || made.ItemId != Ids.Item(craft.Output))
                broken.Add(craft.Output);
        }
        Check($"all {Catalog.Crafts.Count} crafting recipes make their item", broken.Count == 0, string.Join(", ", broken));
        var inputs = Catalog.Crafts.SelectMany(c => c.Inputs.Select(i => i.Item))
            .Concat(Catalog.Magic.SelectMany(r => r.Inputs.Select(i => i.Item)))
            .Concat(Catalog.Rituals.SelectMany(r => r.Pedestals)).Distinct()
            .Where(i => ItemRegistry.GetData(Ids.Q(i)) == null).ToList();
        Check("every ingredient is a real item", inputs.Count == 0, string.Join(", ", inputs));
        Check("bean crops, trees and the shop are in the data",
            Game1.content.Load<Dictionary<string, StardewValley.GameData.Crops.CropData>>("Data/Crops").ContainsKey(Ids.Item(Catalog.BeanSeeds))
            && Game1.content.Load<Dictionary<string, StardewValley.GameData.WildTrees.WildTreeData>>("Data/WildTrees").ContainsKey(Ids.Item("Moonwood"))
            && Game1.content.Load<Dictionary<string, StardewValley.GameData.Shops.ShopData>>("Data/Shops").ContainsKey(ContentEditor.HoarderShop));
        yield return 1;
    }

    private IEnumerable<int> FirstLetter()
    {
        var lens = ItemRegistry.Create(Ids.QLens);
        Check("the lens is a named item", lens.DisplayName == s.Helper.Translation.Get("item.SeersLens.name").ToString(), lens.DisplayName);
        Who.mailReceived.Remove(Ids.WizardMail);
        Who.mailbox.Remove(Ids.WizardMail);
        Who.mailForTomorrow.Remove(Ids.WizardMail);
        Who.locationsVisited.Add("WizardHouse");
        Check("visiting the tower sends the letter", s.Content.CheckLetter(Who) && Who.mailForTomorrow.Contains(Ids.WizardMail));
        Check("it is only sent once", !s.Content.CheckLetter(Who));
        var mail = Game1.content.Load<Dictionary<string, string>>("Data/mail");
        if (Check("the letter is in the mail data", mail.ContainsKey(Ids.WizardMail)))
        {
            var letter = new LetterViewerMenu(mail[Ids.WizardMail], Ids.WizardMail);
            Game1.activeClickableMenu = letter;
            yield return 60;
            var attached = letter.itemsToGrab.Select(c => c.item?.QualifiedItemId).ToList();
            Check("the letter carries the lens and the Almanac", attached.Contains(Ids.QLens) && attached.Contains(Ids.QAlmanac), string.Join(", ", attached));
            Game1.activeClickableMenu = null;
        }
        Check("each chapter has a gift letter", Enumerable.Range(1, Core.Almanac.BuiltChapters).All(c => mail.ContainsKey(ContentEditor.Mail("Gift" + c))));
    }

    private IEnumerable<int> SeeWellsprings()
    {
        s.Wellsprings.Write(new List<Wellspring>());
        s.Wellsprings.TopUp();
        var all = s.Wellsprings.All.ToList();
        Check($"{s.Config().WellspringsInWorld} wellsprings spawn", all.Count == s.Config().WellspringsInWorld, all.Count.ToString());
        var open = WellspringService.OpenAreas();
        var counts = open.Select(a => all.Count(w => w.Area == a.Id)).ToList();
        Check("they are spread evenly over the open areas", counts.Max() - counts.Min() <= 1, string.Join(", ", open.Select((a, i) => $"{a.Id}={counts[i]}")));
        Check("none crowd each other", all.All(w => SpawnDirector.FarEnough(new SpawnSpot(w.Location, w.X, w.Y), all.Where(o => o != w))));
        Check("each is on open ground in a real place", all.All(w => Game1.getLocationFromName(w.Location) is { } l && SpotFinder.IsGood(l, new Point(w.X, w.Y))));

        report.AppendLine("       per place: " + string.Join(", ", all.GroupBy(w => w.Location).Select(g => g.Key + " " + g.Count())));
        var target = all.FirstOrDefault(w => w.Location == "Forest") ?? all[0];
        ClearPockets();
        Hold(Ids.QLens);
        Game1.warpFarmer(target.Location, target.X - 2, target.Y + 1, 1);
        yield return 150;
        Check("the player reaches it", Game1.currentLocation.Name == target.Location, Game1.currentLocation.Name);
        Check("the lens shows it", s.Renderer.DrawnLastFrame > 0, s.Renderer.DrawnLastFrame.ToString());
        pendingShot = "wellspring-with-lens";
        yield return 10;
    }

    private IEnumerable<int> ScanGame()
    {
        // Furnishings painted into the map count too: count how many different pieces one house has.
        var house = Game1.getLocationFromName("HaleyHouse");
        var pieces = new HashSet<string>();
        if (house?.map?.GetLayer("Buildings") is { } layer)
            for (int x = 0; x < layer.LayerWidth; x++)
                for (int y = 0; y < layer.LayerHeight; y++)
                    if (s.Targets.At(house, new Vector2(x * 64 + 32, y * 64 + 32)) is { } found && found.Key.StartsWith("Decor:"))
                        pieces.Add(found.Key);
        Check("furnishings in a villager's house can be studied", pieces.Count >= 8, pieces.Count.ToString());

        var spring = s.Wellsprings.In(Game1.currentLocation).FirstOrDefault();
        if (!Check("a wellspring is here to scan", spring != null))
            yield break;
        Who.modData.Remove(Ids.Scanned);
        Who.modData.Remove(Ids.Insight);
        var menu = new ScanMenu(s.Helper.Translation, s.Targets, s.Config) { AimOverride = WellspringRenderer.WorldCentre(spring!) };
        Game1.activeClickableMenu = menu;
        yield return 10;
        menu.Act();
        if (!Check("picking a wellspring starts the mini game", menu.Minigame != null))
            yield break;
        yield return 30;
        pendingShot = "scan-minigame";
        yield return 2;
        int pressed = -1;
        for (int tick = 0; tick < 600 && menu.Minigame != null; tick++)
        {
            menu.AimOverride = menu.DriftPoint;
            if (menu.Minigame.RingRadius <= ScanMinigame.RingWindow * 0.8 && menu.Minigame.Round != pressed)
            {
                pressed = menu.Minigame.Round;
                menu.Act();
            }
            yield return 0;
        }
        var log = PlayerData.Log(Who);
        Check("a clean run records the scan with its bonus", log.Has($"Wellspring:{spring!.Type}") && log.Insight == (int)ScanGroup.Wonder + 1, $"insight {log.Insight}");
        menu.AimOverride = WellspringRenderer.WorldCentre(spring!);
        menu.Act();
        Check("a known thing does not start the game again", menu.Minigame == null);
        var tile = Who.Tile + new Vector2(0, 1);
        Game1.currentLocation.objects[tile] = ItemRegistry.Create<SObject>("(O)390");
        var stone = s.Targets.At(Game1.currentLocation, tile * 64 + new Vector2(32, 32));
        Check("an object under the scanner is recognised", stone?.Key == "(O)390", stone?.Key ?? "nothing");
        var near = s.Targets.Near(Game1.currentLocation, tile * 64 + new Vector2(100, 32));
        Check("aiming a little to one side still picks it", near?.Key == "(O)390", near?.Key ?? "nothing");
        Game1.currentLocation.objects.Remove(tile);
        Game1.activeClickableMenu = null;
    }

    /// <summary>Golems (and the empowered hoe) dig only ground a hoe could: never water, shores or cliff faces.</summary>
    /// <summary>A running ritual is written to the altar, so other players in co-op see it; and cleared after.</summary>
    /// <summary>A Fisher golem fishes all day but lands one to five fish.</summary>
    /// <summary>The Growth Lamp helps crops and trees over its 19x19, and not beyond.</summary>
    private IEnumerable<int> GrowthLampCheck()
    {
        foreach (var t in GoToYard()) yield return t;
        var farm = Game1.getFarm();
        var lampAt = At(0, 2);
        Place("GrowthLamp", lampAt);
        var near = lampAt + new Vector2(0, 8);      // inside, at the edge
        var far = lampAt + new Vector2(0, 10);      // outside
        var sapling = lampAt + new Vector2(-8, 0);
        var fruit = lampAt + new Vector2(8, 0);
        foreach (var t in new[] { near, far, sapling, fruit })
        {
            farm.terrainFeatures.Remove(t);
            farm.objects.Remove(t);
        }
        Crop Sow(Vector2 tile)
        {
            var dirt = new HoeDirt(HoeDirt.watered, farm);
            farm.terrainFeatures[tile] = dirt;
            // A seed in season, or it dies overnight: parsnip, corn (summer and fall) or winter seeds.
            string seed = Game1.season switch { Season.Spring => "472", Season.Winter => "498", _ => "487" };
            dirt.crop = new Crop(seed, (int)tile.X, (int)tile.Y, farm);
            return dirt.crop;
        }
        var inside = Sow(near);
        var outside = Sow(far);
        var tree = new Tree("1", 1);
        farm.terrainFeatures[sapling] = tree;
        var cherry = new FruitTree("628", 0) { daysUntilMature = { Value = 28 } };
        farm.terrainFeatures[fruit] = cherry;
        for (int i = 0; i < 12; i++)   // a 50% roll each morning: 12 makes a miss about 1 in 4000
        {
            foreach (var d in new[] { near, far })
                ((HoeDirt)farm.terrainFeatures[d]).state.Value = HoeDirt.watered;
            Stations.GrowthLamp.Morning(farm, lampAt);
        }
        Check("a watered crop at the edge of the 19x19 grows faster", inside.currentPhase.Value > 0 || inside.dayOfCurrentPhase.Value > 0, $"phase {inside.currentPhase.Value} day {inside.dayOfCurrentPhase.Value}");
        Check("one just outside does not", outside.currentPhase.Value == 0 && outside.dayOfCurrentPhase.Value == 0);
        Check("a sapling grows", tree.growthStage.Value > 1, tree.growthStage.Value.ToString());
        Check("a young fruit tree gets closer to grown", cherry.daysUntilMature.Value < 28, cherry.daysUntilMature.Value.ToString());
        yield return 60;
        pendingShot = "growth-lamp";
        yield return 5;
        foreach (var t in new[] { near, far, sapling, fruit })
            farm.terrainFeatures.Remove(t);
        farm.objects.Remove(lampAt);
    }

    /// <summary>The Fertility Lamp: +100 friendship a night (once, however many lamps) and a sure birth with two adults and room.</summary>
    private IEnumerable<int> FertilityLampCheck()
    {
        foreach (var t in GoToYard()) yield return t;
        var farm = Game1.getFarm();
        var barn = new Building("Barn", At(12, -12));
        barn.daysOfConstructionLeft.Value = 0;
        farm.buildings.Add(barn);
        if (barn.GetIndoors() == null)
            barn.load();
        var house = (AnimalHouse)barn.GetIndoors();
        FarmAnimal Cow(int age)
        {
            var cow = new FarmAnimal("White Cow", Game1.Multiplayer.getNewID(), Who.UniqueMultiplayerID);
            cow.age.Value = age;
            cow.friendshipTowardFarmer.Value = 0;
            house.adoptAnimal(cow);
            return cow;
        }
        var lamps = new[] { new Vector2(5, 5), new Vector2(10, 5) };
        foreach (var l in lamps)
            Place("FertilityLamp", l, house);
        var first = Cow(30);
        var born = Stations.FertilityLamp.Night(house, lamps);
        Check("each animal in the barn gains 100 friendship, once with two lamps", first.friendshipTowardFarmer.Value == 100, first.friendshipTowardFarmer.Value.ToString());
        Check("one grown animal alone has no baby", born.Count == 0 && house.animals.Count() == 1, $"{born.Count} born, {house.animals.Count()} animals");
        Cow(30);
        born = Stations.FertilityLamp.Night(house, lamps);
        Check("two grown animals and room always give a baby", born.Count == 1 && house.animals.Count() == 3 && house.animals.Values.Count(a => a.isBaby()) == 1,
            $"{born.Count} born, {house.animals.Count()} animals");
        Check("the baby has a name and a parent", house.animals.Values.FirstOrDefault(a => a.isBaby()) is { } baby && baby.Name.Length > 0 && baby.parentId.Value != -1,
            string.Join(", ", house.animals.Values.Select(a => $"{a.Name}({a.age.Value})")));
        while (!house.isFull())
            Cow(30);
        int full = house.animals.Count();
        born = Stations.FertilityLamp.Night(house, lamps);
        Check("a full barn has no baby", born.Count == 0 && house.animals.Count() == full, $"{born.Count} born, {house.animals.Count()}/{full}");
        farm.buildings.Remove(barn);
        yield return 2;
    }

    private IEnumerable<int> FisherCap()
    {
        foreach (var t in GoToYard()) yield return t;
        var farm = Game1.getFarm();
        // A dry, open tile beside the farm's water for it to fish from.
        Vector2? bank = null;
        var back = farm.map.GetLayer("Back");
        for (int x = 1; x < back.LayerWidth - 1 && bank == null; x++)
            for (int y = 1; y < back.LayerHeight - 1 && bank == null; y++)
                if (!farm.isWaterTile(x, y) && farm.isWaterTile(x + 1, y) && farm.isTilePassable(new xTile.Dimensions.Location(x, y), Game1.viewport) && !farm.objects.ContainsKey(new Vector2(x, y)))
                    bank = new Vector2(x, y);
        if (!Check("the farm has water to fish", bank != null))
            yield break;
        var golem = new Golem { Body = GolemBody.Iron, Job = GolemJob.Fisher, Location = farm.NameOrUniqueName, X = (int)bank!.Value.X, Y = (int)bank.Value.Y,
            HomeX = (int)bank.Value.X, HomeY = (int)bank.Value.Y, AreaX = (int)bank.Value.X, AreaY = (int)bank.Value.Y };
        s.Golems.Save(golem);
        int busy = 0;
        for (int i = 0; i < 400; i++)
            if (s.Golems.Work(golem) > 0)
                busy++;
        Check("it keeps fishing all day", busy > 300, busy.ToString());
        Check("but lands only one to five fish", golem.Catches >= 1 && golem.Catches <= 5 && golem.Catches <= golem.CatchCap, $"{golem.Catches} of {golem.CatchCap}");
        s.Golems.Remove(golem.Id);
        yield return 1;
    }

    private IEnumerable<int> RitualShared()
    {
        Learn();
        foreach (var t in GoToYard()) yield return t;
        ClearPockets();
        var farm = Game1.currentLocation;
        var altarAt = At(0, 2);
        var altar = Place("ImbuingAltar", altarAt);
        var pedestals = RitualService.Corners.Select(c => Place("ImbuingPedestal", altarAt + c)).ToList();
        for (int i = 0; i < 6; i++)
            H.SetJar(Place("EssenceJar", At(-3 + i, -1)), 100);
        var ritual = Catalog.Rituals.First(r => r.Id == "golem-core");
        Hold(Ids.Q(ritual.Center));
        s.Rituals.UseAltar(Who, farm, altarAt, altar);
        for (int i = 0; i < 4; i++)
        {
            Hold(Ids.Q(ritual.Pedestals[i]));
            s.Rituals.UsePedestal(Who, farm, altarAt + RitualService.Corners[i], pedestals[i]);
        }
        ClearPockets();
        Hold(Ids.QItem("TwigWand"));
        Check("the ritual starts", s.Rituals.Start(Who, farm, altarAt, altar));
        yield return 60 * 12;
        string key = Ids.Prefix + "/RitualRun";
        Check("while it runs, the altar carries it for other players", altar.modData.TryGetValue(key, out var shared) && shared.Split('|').Length == 7, shared ?? "none");
        for (int tick = 0; tick < 60 * 60 && s.Rituals.Running != null; tick++)
        {
            var run = s.Rituals.Running;
            if (run.Mishap == Mishap.MurkPuff) s.Rituals.UseAltar(Who, farm, altarAt, altar);
            else if (run.Mishap == Mishap.FallenItem) s.Rituals.UsePedestal(Who, farm, altarAt + RitualService.Corners[run.MishapPedestal], pedestals[run.MishapPedestal]);
            yield return 0;
        }
        Check("when it ends, the shared state is cleared", !altar.modData.ContainsKey(key));
        farm.objects.Remove(altarAt);
        foreach (var c in RitualService.Corners)
            farm.objects.Remove(altarAt + c);
    }

    private IEnumerable<int> TillableCheck()
    {
        foreach (var t in GoToYard()) yield return t;
        var farm = Game1.getFarm();
        var water = new List<Vector2>();
        var cliffs = new List<Vector2>();
        var map = farm.map.GetLayer("Back");
        for (int x = 0; x < map.LayerWidth; x++)
            for (int y = 0; y < map.LayerHeight; y++)
            {
                if (farm.isWaterTile(x, y))
                    water.Add(new Vector2(x, y));
                else if (farm.map.GetLayer("Buildings")?.Tiles[x, y] != null && farm.getBuildingAt(new Vector2(x, y)) == null)
                    cliffs.Add(new Vector2(x, y));
            }
        Check("no water tile is tillable", water.Count > 0 && water.All(t => !Golems.GolemService.Tillable(farm, t)), $"{water.Count} water tiles");
        Check("no cliff, wall or fence tile of the map is tillable", cliffs.Count > 0 && cliffs.All(t => !Golems.GolemService.Tillable(farm, t)), $"{cliffs.Count} tiles");
        var open = At(2, 4);
        farm.terrainFeatures.Remove(open);
        farm.objects.Remove(open);
        Check("open diggable ground in the yard is still tillable", Golems.GolemService.Tillable(farm, open));
    }

    private IEnumerable<int> GardenWardCheck()
    {
        foreach (var t in GoToYard()) yield return t;
        var farm = Game1.currentLocation;
        var ward = Place("GardenWard", At(0, 2));
        Check("the Garden Ward is a scarecrow over its 9x9", ward.IsScarecrow() && ward.GetRadiusForScarecrow() >= 12, $"radius {ward.GetRadiusForScarecrow()}");
        // An out-of-season crop inside and one outside: only the one inside stays in season.
        string seed = Game1.season == Season.Spring ? "487" : "472";   // corn in spring, parsnip otherwise
        Crop Sow(Vector2 tile)
        {
            farm.terrainFeatures.Remove(tile);
            farm.objects.Remove(tile);
            var dirt = new StardewValley.TerrainFeatures.HoeDirt(0, farm);
            farm.terrainFeatures[tile] = dirt;
            dirt.crop = new Crop(seed, (int)tile.X, (int)tile.Y, farm);
            return dirt.crop;
        }
        var inside = Sow(At(3, 3));
        var outside = Sow(At(10, 2));
        yield return 2;
        Check("a crop inside the ward stays in season", inside.IsInSeason(farm));
        Check("a crop outside does not", !outside.IsInSeason(farm));
        yield return 20;
        pendingShot = "garden-ward";
        yield return 5;
        farm.terrainFeatures.Remove(At(3, 3));
        farm.terrainFeatures.Remove(At(10, 2));
        farm.objects.Remove(At(0, 2));
    }

    private IEnumerable<int> AlmanacBook()
    {
        Who.modData.Remove(Ids.Bought);
        PlayerData.AddInsight(Who, 1000);
        bool gates = s.Config().ChapterGates;
        s.Config().ChapterGates = false;
        var menu = new AlmanacMenu(s.Helper.Translation, s.Content, s.Config);
        Game1.activeClickableMenu = menu;
        yield return 10;
        menu.ShowChapter(1);
        int before = PlayerData.Log(Who).Insight;
        menu.Choose("types");
        Check("choosing a locked entry does not spend yet", PlayerData.Log(Who).Insight == before);
        menu.Choose("types");
        Check("choosing it again buys it", PlayerData.Bought(Who).Contains("types") && PlayerData.Log(Who).Insight == before - 5);
        menu.ShowChapter(3);
        menu.Choose("cauldron");
        menu.Choose("cauldron");
        Check("buying teaches the crafting recipe", Who.craftingRecipes.ContainsKey(Ids.Item("Cauldron")));
        var done = Core.Almanac.Goals.Where(g => g.Done(PlayerData.Guide(Who))).Select(g => g.Id).ToList();
        Check("the goals tick off", done.Contains("see-wellspring") && done.Contains("scan-wellspring"), string.Join(", ", done));
        for (int c = 1; c <= Core.Almanac.Chapters; c++)
        {
            menu.ShowChapter(c);
            yield return 3;
        }
        menu.ShowChapter(3);
        menu.Choose("distiller");
        pendingShot = "almanac";
        yield return 5;
        // The pictures: a ritual on the altar, the altar's own layout, a cauldron recipe.
        Learn();
        foreach (var (chapter, entry, shot) in new[] { (4, "golem-core", "almanac-ritual"), (6, "altar", "almanac-altar"), (3, "charcoal", "almanac-recipe") })
        {
            menu.ShowChapter(chapter);
            menu.Choose(entry);
            yield return 5;
            pendingShot = shot;
            yield return 10;
        }
        s.Config().ChapterGates = gates;
        Game1.activeClickableMenu = null;
    }

    private IEnumerable<int> WandDrain()
    {
        foreach (var t in GoToYard()) yield return t;
        ClearPockets();
        Who.modData.Remove(Ids.Essence);
        Hold(Ids.QItem("TwigWand"));
        var spring = new Wellspring { Area = "town", Location = "Farm", X = Yard.X, Y = Yard.Y + 6, Type = WellspringType.Calm, Size = WellspringSize.Medium, Main = Hue.Water, Second = Hue.Air, Amount = 50 };
        s.Wellsprings.Write(new List<Wellspring> { spring });
        yield return 5;
        Check("the wand reaches the wellspring", s.Wand.Target(Who, WandTier.Twig) != null, $"player {Who.Tile}");
        var home = Who.Position;
        Who.Position = new Vector2(spring.X + 3, spring.Y + 4) * 64;
        Check("it reaches from five tiles off, diagonally too", s.Wand.Target(Who, WandTier.Twig) != null, $"player {Who.Tile}");
        Who.Position = new Vector2(spring.X + 7, spring.Y) * 64;
        Check("but not from across the screen", s.Wand.Target(Who, WandTier.Twig) == null);
        Who.Position = home;
        s.Wand.ForceUse = true;
        yield return 90;
        var bag = PlayerData.Essence(Who);
        Check("holding use draws essence", bag.Total > 5, bag.Serialize());
        Check("the wand is a weapon, held out while drawing", Who.CurrentItem is StardewValley.Tools.MeleeWeapon && s.Wand.Draining != null);
        pendingShot = "draining";
        yield return 800;
        s.Wand.ForceUse = false;
        bag = PlayerData.Essence(Who);
        Check("the Twig Wand holds 50", bag.Total == 50, bag.Serialize());
        Check("a full wand still empties it", !s.Wellsprings.All.Any(), s.Wellsprings.All.FirstOrDefault()?.Amount.ToString() ?? "");
    }

    private IEnumerable<int> DrainRespawn()
    {
        var farm = Game1.getFarm();
        Check("the emptied area is remembered", farm.modData.TryGetValue(Ids.LastEmptied, out var area) && area == "town", area ?? "none");
        s.Wellsprings.TopUp();
        var all = s.Wellsprings.All.ToList();
        Check("new ones appear the next morning", all.Count == s.Config().WellspringsInWorld, all.Count.ToString());
        Check("new ones are full", all.All(w => w.Amount >= SpawnDirector.Total(w.Size)));

        // A save from before 0.9.0 kept two amounts per wellspring; those are dropped and replaced.
        string saved = farm.modData[Ids.Wellsprings];
        farm.modData[Ids.Wellsprings] = "[{\"Area\":\"town\",\"Location\":\"Farm\",\"X\":" + Yard.X + ",\"Y\":" + (Yard.Y + 6) + ",\"Type\":4,\"Size\":0,\"Main\":1,\"Second\":0,\"MainAmount\":15,\"SecondAmount\":5,\"BornDay\":1}]";
        Check("old-style wellsprings are dropped", s.Wellsprings.All.Count == 0, s.Wellsprings.All.Count.ToString());
        s.Wellsprings.TopUp();
        var fresh = s.Wellsprings.All.FirstOrDefault();
        Check("and new ones that can be drained take their place", s.Wellsprings.All.Count == s.Config().WellspringsInWorld && fresh != null && fresh.Amount > 0);
        if (fresh != null)
        {
            var bag = new EssenceBag();
            DrainRules.Drain(fresh, bag, 50, 5);
            s.Wellsprings.Changed(fresh);
            Check("draining one saves the new amount", s.Wellsprings.All.Any(w => w.X == fresh.X && w.Y == fresh.Y && w.Amount == fresh.Amount) && bag.Total == 5);
        }
        farm.modData[Ids.Wellsprings] = saved;
        yield return 1;
    }

    private IEnumerable<int> HungryEats()
    {
        foreach (var t in GoToYard()) yield return t;
        var spring = new Wellspring { Area = "town", Location = "Farm", X = Yard.X, Y = Yard.Y, Type = WellspringType.Hungry, Size = WellspringSize.Small, Main = Hue.Earth, Second = Hue.Air, Amount = 20 };
        s.Wellsprings.Write(new List<Wellspring> { spring });
        Game1.currentLocation.objects[At(1, 0)] = ItemRegistry.Create<SObject>("(O)450");
        Game1.currentLocation.terrainFeatures[At(-1, 0)] = new HoeDirt(1, new Crop("472", Yard.X - 1, Yard.Y, Game1.currentLocation));
        s.Wellsprings.FeedHungry();
        var fed = s.Wellsprings.All.First();
        Check("it eats a loose stone and grows", !Game1.currentLocation.objects.ContainsKey(At(1, 0)) && fed.Amount > 20, fed.Amount.ToString());
        Check("it never eats crops", ((HoeDirt)Game1.currentLocation.terrainFeatures[At(-1, 0)]).crop != null);
    }

    private IEnumerable<int> CrystalsAndPages()
    {
        ClearPockets();
        Hold(Ids.QItem(Catalog.Crystal), 2);
        Who.Items[1] = ItemRegistry.Create(Ids.QItem("TwigWand"));
        Who.modData.Remove(Ids.Essence);
        s.Wand.UseCrystal(Who, (SObject)Who.CurrentItem);
        Check("a crystal pours into the wand", PlayerData.Essence(Who).Total == 10);
        Check("one crystal is used up", Who.Items[0]?.Stack == 1);
        int before = PlayerData.Log(Who).Insight;
        Who.addItemToInventory(ItemRegistry.Create(Ids.QItem("LostPage")));
        yield return 5;
        Check("a Lost Page gives Insight and crumbles", PlayerData.Log(Who).Insight == before + 5 && !Who.Items.Any(i => Ids.NameOf(i) == "LostPage"));
        int Pages() => Game1.locations.Sum(l => l.objects.Values.Count(o => Ids.NameOf(o) == "LostPage"));
        int had = Pages();
        s.Wand.SpawnLostPage(certain: true);
        Check("a page can turn up in the valley", Pages() == had + 1, Pages().ToString());
    }

    private IEnumerable<int> CauldronRecipes()
    {
        Learn();
        foreach (var t in GoToYard()) yield return t;
        var pot = Place("Cauldron", At(0, 5));
        var unbrewed = new List<string>();
        foreach (var recipe in Catalog.Magic.Where(r => r.Station == Station.Cauldron))
        {
            ClearPockets();
            Who.Items[0] = ItemRegistry.Create(Ids.Q(recipe.Inputs[0].Item), Math.Max(1, recipe.Inputs[0].N));
            Who.Items[11] = ItemRegistry.Create(Ids.QItem("MoonwoodWand"));
            Who.CurrentToolIndex = 0;
            FillWand();
            H.Set(pot, "Recipe", recipe.Id);
            s.Stations.Interact(Who, Game1.currentLocation, At(0, 5));
            bool loaded = H.Text(pot, "Brewing") == recipe.Id && Who.Items[0] == null && PlayerData.Essence(Who).Total == 300 - recipe.Essence;
            H.Set(pot, "ReadyAt", 0);
            s.Stations.Interact(Who, Game1.currentLocation, At(0, 5));
            if (!(loaded && H.Text(pot, "Brewing") == null && Who.Items.Any(x => x?.QualifiedItemId == Ids.Q(recipe.Output))))
                unbrewed.Add(recipe.Id);
        }
        Check("every Cauldron recipe loads like a machine, takes the wand's essence and is collected", unbrewed.Count == 0, string.Join(", ", unbrewed));
        ClearPockets();
        Hold("(O)771", 10);
        Who.Items[11] = ItemRegistry.Create(Ids.QItem("MoonwoodWand"));
        PlayerData.SaveEssence(Who, new EssenceBag("2"));
        H.Clear(pot, "Recipe");
        s.Stations.Interact(Who, Game1.currentLocation, At(0, 5));
        Check("without the essence nothing is used", H.Text(pot, "Brewing") == null && Who.Items[0]?.Stack == 10);
        FillWand();
        s.Stations.Interact(Who, Game1.currentLocation, At(0, 5));
        Check("fiber brews Woven Cloth unless the list says otherwise", H.Text(pot, "Brewing") == "woven-cloth");
        yield return 40;
        pendingShot = "cauldron-pour";
        yield return 5;
        H.Clear(pot, "Brewing");
        Hold("(O)771", 10);
        Who.Position = (At(0, 5) + new Vector2(1, 0)) * 64;
        Who.faceDirection(2);
        Check("standing beside it with fiber is enough, wherever the button aims", s.Use(Who.Tile + new Vector2(0, 1)) && H.Text(pot, "Brewing") == "woven-cloth", H.Text(pot, "Brewing") ?? "not loaded");
        var bought = PlayerData.Bought(Who).ToList();
        PlayerData.SaveBought(Who, bought.Where(b => b != "woven-cloth" && b != "copying"));
        H.Clear(pot, "Brewing");
        Hold("(O)771", 10);
        s.Stations.Interact(Who, Game1.currentLocation, At(0, 5));
        Check("an unlearned ingredient says where to learn it, not opens the list", H.Text(pot, "Brewing") == null && Game1.activeClickableMenu == null && Who.Items[0]?.Stack == 10);
        PlayerData.SaveBought(Who, bought);
        Hold("(O)771", 10);
        s.Stations.Interact(Who, Game1.currentLocation, At(0, 5));
        s.Stations.Interact(Who, Game1.currentLocation, At(0, 5));
        Check("it is not ready at once", H.Text(pot, "Brewing") != null);
        H.Set(pot, "ReadyAt", 0);
        yield return 10;
        pendingShot = "cauldron-ready";
        yield return 5;
        ClearPockets();
        Who.Position = (At(0, 5) + new Vector2(-1, 1)) * 64;
        Who.faceDirection(3);
        Check("a finished brew is collected from beside it, wherever the button aims", s.Use(Who.Tile + new Vector2(-1, 0)) && H.Text(pot, "Brewing") == null && Who.Items.Any(i => Ids.NameOf(i) == "WovenCloth"));
        H.Clear(pot, "Brewing");
        // The Workbench is loaded the same way: hold a part, the rest comes from the bag.
        var bench = Place("ArcaneWorkbench", At(3, 5));
        var unmade = new List<string>();
        foreach (var recipe in Catalog.Magic.Where(r => r.Station == Station.Workbench))
        {
            ClearPockets();
            int slot = 0;
            foreach (var (item, n) in recipe.Inputs)
                Who.Items[slot++] = ItemRegistry.Create(Ids.Q(item), Math.Max(1, n));
            if (!recipe.Inputs.Any(i => WandService.TierOf(ItemRegistry.Create(Ids.Q(i.Item))) != null))
                Who.Items[11] = ItemRegistry.Create(Ids.QItem("MoonwoodWand"));
            Who.CurrentToolIndex = 0;
            FillWand();
            H.Clear(bench, "Recipe");
            s.Stations.Interact(Who, Game1.currentLocation, At(3, 5));
            bool loaded = H.Text(bench, "Brewing") == recipe.Id && recipe.Inputs.Where(i => i.N > 0).All(i => Who.Items.CountId(Ids.Q(i.Item)) == 0);
            H.Set(bench, "ReadyAt", 0);
            s.Stations.Interact(Who, Game1.currentLocation, At(3, 5));
            if (!(loaded && H.Text(bench, "Brewing") == null && Who.Items.Any(x => x?.QualifiedItemId == Ids.Q(recipe.Output))))
                unmade.Add(recipe.Id);
        }
        Check("every Workbench recipe starts from a held part and is collected", unmade.Count == 0, string.Join(", ", unmade));
        ClearPockets();
        Hold("(O)82", 1);
        s.Stations.Interact(Who, Game1.currentLocation, At(3, 5));
        Check("too few of the part is refused", H.Text(bench, "Brewing") == null && Who.Items[0]?.Stack == 1);
        foreach (var station in new[] { Station.Workbench })
        {
            var failedRecipes = new List<string>();
            foreach (var recipe in Catalog.Magic.Where(r => r.Station == station))
            {
                ClearPockets();
                int i = 0;
                foreach (var (item, n) in recipe.Inputs)
                    Who.Items[i++] = ItemRegistry.Create(Ids.Q(item), Math.Max(1, n));
                Who.Items[11] = ItemRegistry.Create(Ids.QItem("MoonwoodWand"));
                FillWand();
                if (!(RecipeMenu.Make(Who, recipe) && Who.Items.Any(x => x?.QualifiedItemId == Ids.Q(recipe.Output))))
                    failedRecipes.Add(recipe.Id);
            }
            Check($"every {station} recipe can be made", failedRecipes.Count == 0, string.Join(", ", failedRecipes));
        }
        ClearPockets();
        Check("nothing is made without ingredients", !RecipeMenu.Make(Who, Catalog.Magic.First(r => r.Station == Station.Workbench)));
        s.Stations.Interact(Who, Game1.currentLocation, At(0, 5));
        yield return 10;
        Check("clicking the cauldron opens its recipes", Game1.activeClickableMenu is RecipeMenu { Recipes.Count: > 10 });
        pendingShot = "cauldron";
        yield return 5;
        Game1.activeClickableMenu = null;
    }

    private IEnumerable<int> Distil()
    {
        foreach (var t in GoToYard()) yield return t;
        ClearPockets();
        var distiller = Place("Distiller", At(0, 5));
        var jar = Place("EssenceJar", At(1, 5));
        Hold("(O)82", 2);   // Fire Quartz
        Who.Position = (At(0, 5) + new Vector2(1, 1)) * 64;
        Who.faceDirection(2);
        Check("the distiller takes one item from beside it, wherever the button aims", s.Use(Who.Tile + new Vector2(0, 1)) && H.Text(distiller, "Input") != null && Who.Items[0]?.Stack == 1);
        yield return 20;
        pendingShot = "distilling";
        yield return 5;
        s.Stations.Overnight();
        Check("the next morning a quarter of a jar pours in", H.JarAmount(jar) == JarRules.Capacity / 4, H.JarAmount(jar).ToString());
        H.SetJar(jar, JarRules.Capacity);
        Hold(Ids.QItem(Catalog.Crystal));
        s.Stations.UseDistiller(Who, Game1.currentLocation, At(0, 5), distiller);
        s.Stations.Overnight();
        Check("with the jar full it waits", H.Text(distiller, "Pending") != null);
        var second = Place("EssenceJar", At(-1, 5));
        s.Stations.UseDistiller(Who, Game1.currentLocation, At(0, 5), distiller);
        Check("and pours when there is room", H.JarAmount(second) == JarRules.Capacity / 4, H.JarAmount(second).ToString());
        H.SetJar(jar, 8);
        Hold(Ids.QItem("TwigWand"));
        Who.modData.Remove(Ids.Essence);
        Place("ChargingPedestal", At(0, 4));
        s.Stations.Charge(Who, Game1.currentLocation, At(0, 4));
        var bag = PlayerData.Essence(Who);
        Check("the charging pedestal fills the wand from jars", bag.Total == 8 + JarRules.Capacity / 4, bag.Serialize());
        H.SetJar(jar, 70);
        H.SetJar(second, 40);
        yield return 10;
        pendingShot = "jars";
        yield return 5;
    }

    private IEnumerable<int> GrowTrees()
    {
        foreach (var t in GoToYard()) yield return t;
        var farm = Game1.currentLocation;
        farm.terrainFeatures[At(-4, 2)] = new Tree(Ids.Item("Elderwood"), 5);
        farm.terrainFeatures[At(0, 2)] = new Tree(Ids.Item("Moonwood"), 5);
        farm.terrainFeatures[At(3, 3)] = new Tree(Ids.Item("Elderwood"), 3);
        farm.terrainFeatures[At(4, 3)] = new Tree(Ids.Item("Elderwood"), 0);
        farm.terrainFeatures[At(5, 3)] = new Tree(Ids.Item("Moonwood"), 1);
        farm.terrainFeatures[At(6, 3)] = new Tree(Ids.Item("Moonwood"), 2);
        var dirtAt = At(-6, 6);
        for (int i = 0; i < 6; i++)
        {
            var dirt = new HoeDirt(1);
            farm.terrainFeatures[dirtAt + new Vector2(i, 0)] = dirt;
            dirt.crop = new Crop(Ids.Item(Catalog.BeanSeeds), (int)dirtAt.X + i, (int)dirtAt.Y, farm);
            dirt.crop.growCompletely();
        }
        yield return 20;
        foreach (var kind in new[] { "elderwood", "moonwood" })
        {
            // A grown tree's roots must reach the bottom of the canopy piece, where the ground is.
            var sheet = Textures.Get(kind + "-spring");
            var roots = new Color[48 * 4];
            sheet.GetData(0, new Rectangle(0, 91, 48, 4), roots, 0, roots.Length);
            Check($"the {kind} trunk stands on the ground", roots.Count(c => c.A > 0) > 20, roots.Count(c => c.A > 0).ToString());
        }
        Check("the new trees exist as wild trees", ((Tree)farm.terrainFeatures[At(0, 2)]).GetData() != null);
        var first = (HoeDirt)farm.terrainFeatures[dirtAt];
        Check("bean crops ripen into crystals", first.readyForHarvest() && (first.crop?.indexOfHarvest.Value ?? "").EndsWith(Catalog.Crystal), first.crop?.indexOfHarvest.Value ?? "no crop");
        pendingShot = "trees-and-beans";
        yield return 5;
        s.Wellsprings.Write(new List<Wellspring>());
        s.Garden.MoonSprings(1.0);
        Check("a Moonwood can gather a wellspring", s.Wellsprings.All.Any(w => w.Area == "moonwood" && w.Location == "Farm"));
        Check("wild trees sprout in the forest", s.Garden.Sprout("Elderwood", 5) is { } planted && planted.Item1.terrainFeatures[planted.Item2] is Tree);
    }

    private Golem NewGolem(GolemBody body, GolemJob job, int x, int y)
    {
        var golem = s.Golems.Place(Game1.currentLocation, At(x, y), body);
        golem.Job = job;
        golem.Radius = 6;   // the play-test's yard is laid out for a wide area, whatever the rig
        s.Golems.Save(golem);
        return golem;
    }

    private IEnumerable<int> GolemJobs()
    {
        foreach (var t in GoToYard()) yield return t;
        foreach (var g in s.Golems.All.ToList())
            s.Golems.Remove(g.Id);
        var farm = Game1.currentLocation;
        var chest = PlaceChest(At(0, -2));

        var dirt = new HoeDirt(1);
        farm.terrainFeatures[At(-3, 0)] = dirt;
        dirt.crop = new Crop("472", (int)At(-3, 0).X, (int)At(-3, 0).Y, farm);
        dirt.crop.growCompletely();
        var harvester = NewGolem(GolemBody.Straw, GolemJob.Harvest, 0, 0);
        s.Golems.Work(harvester);
        s.Golems.Save(harvester);
        Check("Harvest picks the crop into a chest", CountIn(chest, "(O)24") >= 1 && dirt.crop == null, CountIn(chest, "(O)24").ToString());

        bool tilled = false;
        for (int x = -6; x <= 6 && !tilled; x++)
            for (int y = -6; y <= 6 && !tilled; y++)
                if (farm.terrainFeatures.TryGetValue(At(x, y), out var f) && f is HoeDirt { crop: null } && At(x, y) != At(-3, 0))
                    tilled = true;
        Check("with nothing ripe, Harvest keeps its area hoed", tilled);
        Check("each step is on its route for the walk, and the drop at the chest", harvester.Route.Any(r => r.EndsWith(",h")) && harvester.Route.Any(r => r.Contains(",d")), string.Join(" ", harvester.Route));
        foreach (var hoed in farm.terrainFeatures.Pairs.Where(p => p.Value is HoeDirt { crop: null }).Select(p => p.Key).ToList())
            farm.terrainFeatures.Remove(hoed);
        var diggable = Enumerable.Range(0, 121).Select(i => At(i % 11 - 5, i / 11 - 5))
            .Where(v => farm.doesTileHaveProperty((int)v.X, (int)v.Y, "Diggable", "Back") != null && !farm.objects.ContainsKey(v) && !farm.terrainFeatures.ContainsKey(v)).ToList();
        if (Check("there is diggable ground in the yard", diggable.Count >= 3, diggable.Count.ToString()))
        {
            var grassAt = diggable[0];
            var twigAt = diggable.OrderBy(v => Vector2.Distance(v, grassAt)).Skip(1).First();
            farm.terrainFeatures[grassAt] = new Grass(1, 4);
            farm.objects[twigAt] = ItemRegistry.Create<SObject>("(O)294");
            var hoer = s.Golems.Place(farm, grassAt + new Vector2(0, 1), GolemBody.Straw);
            hoer.Job = GolemJob.Harvest;
            s.Golems.Save(hoer);
            for (int turn = 0; turn < 4; turn++)
                s.Golems.Work(hoer);
            Check("it hoes bare ground but leaves grass and twigs to the other hats", farm.terrainFeatures.GetValueOrDefault(grassAt) is Grass && farm.objects.ContainsKey(twigAt) && farm.terrainFeatures.Values.Any(f => f is HoeDirt { crop: null }),
                $"{farm.terrainFeatures.GetValueOrDefault(grassAt)?.GetType().Name} {farm.terrainFeatures.GetValueOrDefault(twigAt)?.GetType().Name} grass at {grassAt} home {hoer.HomeX},{hoer.HomeY} route {string.Join(" ", hoer.Route)} worked {hoer.Worked}");
            s.Golems.Remove(hoer.Id);
        }
        foreach (var hoed in farm.terrainFeatures.Pairs.Where(p => p.Value is HoeDirt { crop: null }).Select(p => p.Key).ToList())
            farm.terrainFeatures.Remove(hoed);
        foreach (var hoed in farm.terrainFeatures.Pairs.Where(p => p.Value is HoeDirt { crop: null }).Select(p => p.Key).ToList())
            farm.terrainFeatures.Remove(hoed);

        // Miner: rocks, an ore rock and a boulder become stone and ore in the chest.
        var mineChest = PlaceChest(At(-6, 5));
        farm.objects[At(-5, 6)] = ItemRegistry.Create<SObject>("(O)450");
        farm.objects[At(-4, 6)] = ItemRegistry.Create<SObject>("(O)751");
        farm.resourceClumps.Add(new ResourceClump(672, 2, 2, At(-3, 5)));
        var miner = NewGolem(GolemBody.Stone, GolemJob.Miner, -4, 4);
        miner.Give = new[] { (int)At(-6, 5).X, (int)At(-6, 5).Y };
        s.Golems.Work(miner);
        s.Golems.Work(miner);   // a Stone rig does two things a turn

        Check("Miner breaks rocks and a boulder into stone and ore", !farm.objects.ContainsKey(At(-5, 6)) && !farm.objects.ContainsKey(At(-4, 6))
            && !farm.resourceClumps.Any(c => c.Tile == At(-3, 5)) && CountIn(mineChest, "(O)390") >= 15 && CountIn(mineChest, "(O)378") >= 1,
            $"stone {CountIn(mineChest, "(O)390")}, copper {CountIn(mineChest, "(O)378")}");
        s.Golems.Remove(miner.Id);

        // Grass Cutter: grass is cut and hay goes to a silo (or into its hands).
        for (int i = 0; i < 6; i++)
            farm.terrainFeatures[At(2 + i % 3, 5 + i / 3)] = new Grass(1, 4);
        var cutter = NewGolem(GolemBody.Straw, GolemJob.GrassCutter, 3, 4);
        s.Golems.Work(cutter);
        s.Golems.Work(cutter);
        int left = Enumerable.Range(0, 6).Count(i => farm.terrainFeatures.TryGetValue(At(2 + i % 3, 5 + i / 3), out var f) && f is Grass);
        Check("Grass Cutter cuts the grass in its area", left == 0, $"{left} tufts left");
        s.Golems.Remove(cutter.Id);

        var dry = new HoeDirt(0);
        farm.terrainFeatures[At(3, 0)] = dry;
        dry.crop = new Crop("472", (int)At(3, 0).X, (int)At(3, 0).Y, farm);
        s.Golems.Work(NewGolem(GolemBody.Straw, GolemJob.Water, 1, 0));
        Check("Water waters crops", dry.state.Value == HoeDirt.watered);

        var leek = ItemRegistry.Create<SObject>("(O)20");
        leek.IsSpawnedObject = true;
        farm.objects[At(-2, 2)] = leek;
        s.Golems.Work(NewGolem(GolemBody.Elderwood, GolemJob.Gather, -1, 0));
        Check("Gather brings forage to a chest", CountIn(chest, "(O)20") == 1);

        var from = PlaceChest(At(-4, -2), ItemRegistry.Create("(O)388", 30));
        var to = PlaceChest(At(4, -2));
        var porter = NewGolem(GolemBody.Stone, GolemJob.Porter, 2, 0);
        porter.Take = new[] { (int)At(-4, -2).X, (int)At(-4, -2).Y };
        porter.Give = new[] { (int)At(4, -2).X, (int)At(4, -2).Y };
        s.Golems.Work(porter);
        Check("Porter moves items between chests", CountIn(to, "(O)388") == 30 && CountIn(from, "(O)388") == 0);

        farm.terrainFeatures[At(5, 4)] = new Tree(Ids.Item("Elderwood"), 5);
        farm.terrainFeatures[At(4, 4)] = new FruitTree("628", 4);   // a grown cherry tree: never chopped
        var lumber = NewGolem(GolemBody.Stone, GolemJob.Lumber, 3, 0);
        lumber.Give = new[] { (int)At(0, -2).X, (int)At(0, -2).Y };
        s.Golems.Work(lumber);
        // The player is standing right here, so it chops in view: swings, the fall, then it gathers the logs.
        for (int i = 0; i < 60 * 8 && s.Golems.IsChopping(lumber.Id); i++) yield return 1;
        Check("Lumber chops in view, gathers the logs into the chest and always replants from the seed", CountIn(chest, Ids.QItem("ElderwoodWood")) >= 8 && farm.terrainFeatures[At(5, 4)] is Tree { growthStage.Value: 0 }, CountIn(chest, Ids.QItem("ElderwoodWood")).ToString());
        Check("Lumber never chops a fruit tree", farm.terrainFeatures.GetValueOrDefault(At(4, 4)) is FruitTree);
        farm.terrainFeatures.Remove(At(4, 4));

        // Up to five 9x9 areas; with no tree left it picks up wood and seeds lying in them.
        lumber = s.Golems.All.First(g => g.Id == lumber.Id);
        lumber.Radius = null;
        lumber.Areas = new() { new[] { lumber.AreaX, lumber.AreaY }, new[] { (int)At(-6, 6).X, (int)At(-6, 6).Y } };
        farm.terrainFeatures[At(-6, 7)] = new Tree("1", 5);
        Game1.createItemDebris(ItemRegistry.Create("(O)309"), At(-5, 5) * 64 + new Vector2(32, 32), -1, farm);
        int acorns = CountIn(chest, "(O)309");
        s.Golems.Save(lumber);
        s.Golems.Work(lumber);
        for (int i = 0; i < 60 * 8 && s.Golems.IsChopping(lumber.Id); i++) yield return 1;
        for (int i = 0; i < 4; i++) s.Golems.Work(s.Golems.All.First(g => g.Id == lumber.Id));
        Check("Lumber chops in its second area and replants it", farm.terrainFeatures.GetValueOrDefault(At(-6, 7)) is Tree { growthStage.Value: 0 });
        Check("Lumber carries dropped seeds to its chest", CountIn(chest, "(O)309") > acorns, $"{CountIn(chest, "(O)309")} acorns");
        Check("Lumber areas stay 9x9 with Farsighted", GolemRules.Radius(GolemJob.Lumber, new[] { GolemUpgrade.Farsighted }) == 4);
        s.Golems.Remove(lumber.Id);
        farm.terrainFeatures.Remove(At(-6, 7));

        // With no chest anywhere near, what a golem carries is set down, never lost.
        farm.terrainFeatures[At(5, 4)] = new Tree("1", 5);
        var lost = NewGolem(GolemBody.Iron, GolemJob.Lumber, 5, 6);
        lost.Give = null;
        foreach (var far in farm.objects.Pairs.Where(p => p.Value is Chest).Select(p => p.Key).ToList())
            farm.objects.Remove(far);
        farm.debris.Clear();
        s.Golems.Work(lost);
        for (int i = 0; i < 60 * 8 && s.Golems.IsChopping(lost.Id); i++) yield return 1;
        int onGround = farm.debris.Count(d => d.item?.QualifiedItemId == "(O)388" || d.itemId.Value == "(O)388");
        Check("with no chest in reach the wood is set down, not lost", onGround > 0 && s.Golems.All.First(g => g.Id == lost.Id).Carried.Count == 0, $"{onGround} on the ground");
        s.Golems.Remove(lost.Id);
        farm.debris.Clear();
        chest = PlaceChest(At(0, -2));

        var keg = ItemRegistry.Create<SObject>("(BC)12");
        keg.TileLocation = At(-5, 4);
        farm.objects[At(-5, 4)] = keg;
        keg.heldObject.Value = ItemRegistry.Create<SObject>("(O)348");
        keg.readyForHarvest.Value = true;
        keg.MinutesUntilReady = 0;
        var supply = PlaceChest(At(-6, -2), ItemRegistry.Create("(O)454", 3));
        var tender = NewGolem(GolemBody.Straw, GolemJob.Tender, -3, 1);
        tender.Take = new[] { (int)At(-6, -2).X, (int)At(-6, -2).Y };
        tender.Give = new[] { (int)At(0, -2).X, (int)At(0, -2).Y };
        s.Golems.Work(tender);
        Check("Tender collects the machine", CountIn(chest, "(O)348") == 1, CountIn(chest, "(O)348").ToString());
        Check("Tender refills it", keg.heldObject.Value != null && CountIn(supply, "(O)454") == 2, $"{keg.heldObject.Value?.Name} {CountIn(supply, "(O)454")}");

        var cow = new FarmAnimal("White Cow", Game1.Multiplayer.getNewID(), Who.UniqueMultiplayerID);
        cow.age.Value = 30;
        cow.currentProduce.Value = "184";
        cow.Position = At(-2, 3) * 64;
        cow.currentLocation = farm;
        farm.animals.Add(cow.myID.Value, cow);
        var rancher = NewGolem(GolemBody.Iron, GolemJob.Rancher, -2, 1);
        rancher.Give = new[] { (int)At(0, -2).X, (int)At(0, -2).Y };
        s.Golems.Work(rancher);
        s.Golems.Work(rancher);
        Check("Rancher pets and milks a cow in its area", cow.wasPet.Value && CountIn(chest, "(O)184") >= 1, $"pet {cow.wasPet.Value}, milk {CountIn(chest, "(O)184")}");
        farm.animals.Remove(cow.myID.Value);
        var guard = NewGolem(GolemBody.Iron, GolemJob.Guard, 4, 1);
        s.Golems.Work(NewGolem(GolemBody.Straw, GolemJob.Fisher, 5, 1));
        var slime = new StardewValley.Monsters.GreenSlime(At(4, 3) * 64);
        farm.characters.Add(slime);
        int health = slime.Health;
        s.Golems.Work(guard);
        Check("Guard hurts a monster", slime.Health < health || !farm.characters.Contains(slime), $"{health} -> {slime.Health}");
        farm.characters.Remove(slime);

        var dressed = s.Golems.All.First(g => g.Job == GolemJob.Water);
        dressed.Hat = "TopHat";
        s.Golems.Save(dressed);
        harvester.Upgrades.Add(GolemUpgrade.Swift);
        s.Golems.Save(harvester);
        s.Golems.WorkAll();
        yield return 90;
        Check("golems are drawn", s.GolemRenderer.DrawnLastFrame >= 6, s.GolemRenderer.DrawnLastFrame.ToString());
        pendingShot = "golems";
        yield return 30;
        Check("a golem's goal ticks off", PlayerData.Set(Who, Ids.Flags).Contains("golem-worked-Harvest"));

        // Watched, a golem does one thing at a time: the forage goes piece by piece, not all at once.
        foreach (var g in s.Golems.All.ToList())
            s.Golems.Remove(g.Id);
        var paced = new List<Vector2> { At(-6, 6), At(-4, 6), At(-2, 6), At(0, 6) };
        foreach (var t in paced)
        {
            var leaf = ItemRegistry.Create<SObject>("(O)20");
            leaf.IsSpawnedObject = true;
            farm.objects[t] = leaf;
        }
        var picker = NewGolem(GolemBody.Straw, GolemJob.Gather, -3, 4);
        s.Golems.WorkAll();
        yield return 20;
        int afterOne = paced.Count(t => farm.objects.ContainsKey(t));
        for (int i = 0; i < 60 * 12 && paced.Any(t => farm.objects.ContainsKey(t)); i++) yield return 1;
        int afterAll = paced.Count(t => farm.objects.ContainsKey(t));
        Check("watched, a golem walks over before anything goes, then picks one thing at a time", afterOne == 4 && afterAll == 0, $"{afterOne} left a moment after it set off, {afterAll} at the end");
        s.Golems.Remove(picker.Id);

        // The art team's animation sheets for every rig: the golems draw from them, Junimo driver included.
        foreach (var rig in new[] { "straw", "elderwood", "stone", "iron" })
            Check($"the {rig} rig's animation sheet and seat marks are in the mod", Textures.Has($"golem-{rig}-anims") && Textures.Has($"golem-{rig}-anims-seat"));
        var showcase = new[] { GolemBody.Straw, GolemBody.Elderwood, GolemBody.Stone, GolemBody.Iron }.Select((b, i) => NewGolem(b, GolemJob.Lumber, -3 + i * 2, 3)).ToList();
        // Dressed up: each cosmetic hat once, and gems, so the screenshot shows them riding along.
        for (int i = 0; i < showcase.Count; i++)
        {
            showcase[i].Hat = Catalog.CosmeticHats.ElementAt(i);
            showcase[i].Upgrades.AddRange(new[] { GolemUpgrade.Swift, GolemUpgrade.Fierce }.Take(i % 3));
            s.Golems.Save(showcase[i]);
        }
        int errorsBefore = s.GolemRenderer.Errors;
        yield return 90;
        Check("with the new animation sheets the golems draw from them", s.GolemRenderer.DrawnLastFrame >= 4 && s.GolemRenderer.Errors == errorsBefore, $"{s.GolemRenderer.DrawnLastFrame} drawn, {s.GolemRenderer.LastError}");
        pendingShot = "golems-animated";
        yield return 10;
        foreach (var g in showcase)
            s.Golems.Remove(g.Id);
    }

    private IEnumerable<int> GolemPickUp()
    {
        var golem = s.Golems.All.FirstOrDefault(g => g.Job == GolemJob.Harvest);
        if (!Check("the harvest golem is still saved", golem != null))
            yield break;
        int count = s.Golems.All.Count;
        var items = s.Golems.PickUp(golem!).Select(i => Ids.NameOf(i)).ToList();
        Check("picking up gives back the rig, hat and gem", items.Contains("StrawGolem") && items.Contains("HarvestHat") && items.Contains("SwiftGem"), string.Join(", ", items));
        Check("and it is gone", s.Golems.All.Count == count - 1);
        Game1.getFarm().modData.TryGetValue(Ids.Prefix + "/Golems", out var saved);
        Check("golems are stored with the farm", saved != null && saved.Length > 10);
        foreach (var g in s.Golems.All.ToList())
            s.Golems.Remove(g.Id);
        yield return 1;
    }

    private IEnumerable<int> ZapCheck()
    {
        var farm = Game1.currentLocation;
        var learned = PlayerData.Set(Who, Ids.Prefix + "/Foci");
        var chosen = Who.modData[Ids.Prefix + "/Focus"];
        Who.modData.Remove(Ids.Prefix + "/Foci");
        var slime = new StardewValley.Monsters.GreenSlime(Who.Position + new Vector2(4 * 64, 0));
        farm.characters.Add(slime);
        yield return 32;
        int before = PlayerData.Essence(Who).Total;
        Check("the wand is swung like a weapon", Who.CurrentItem is StardewValley.Tools.MeleeWeapon, Who.CurrentItem?.QualifiedItemId ?? "nothing");
        bool suppressed = FakeInput.Press(s.Helper, s.Mod, SButton.ControllerX, Who.Tile + new Vector2(0, 1));
        Check("tapping use zaps and lets the swing play", !suppressed && PlayerData.Essence(Who).Total == before - Foci.ZapCost, $"{before} -> {PlayerData.Essence(Who).Total}, slime health {slime.Health}");
        yield return 4;
        pendingShot = "zap";
        yield return 90;
        Check("one zap kills a green slime", !farm.characters.Contains(slime), slime.Health.ToString());
        farm.characters.Remove(slime);

        // The right stick's precision shot: straight, no homing, hits what is in line.
        var target = new StardewValley.Monsters.GreenSlime(Who.Position + new Vector2(5 * 64, 0));
        var aside = new StardewValley.Monsters.GreenSlime(Who.Position + new Vector2(2 * 64, 3 * 64));
        farm.characters.Add(target);
        farm.characters.Add(aside);
        yield return 32;
        Check("a precision shot fires along the stick", s.Foci.PreciseZap(Who, new Vector2(1, 0)), $"bolts {s.Foci.BoltsText}; player {Who.Position}; slime {target.GetBoundingBox()}");
        yield return 6;
        report.AppendLine($"       bolt {s.Foci.BoltsText}, slime {target.GetBoundingBox()}");
        yield return 54;
        Check("it hits the monster in line, not the one beside", !farm.characters.Contains(target) && farm.characters.Contains(aside) && aside.Health == aside.MaxHealth, $"{target.Health} {aside.Health}");
        farm.characters.Remove(target);
        farm.characters.Remove(aside);

        // Held, like the slingshot: draws by a wellspring, else charges a shot aimed with the left stick.
        s.Wellsprings.Write(new List<Wellspring> { new() { Area = "town", Location = "Farm", X = (int)Who.Tile.X + 2, Y = (int)Who.Tile.Y, Amount = 50 } });
        s.Hold.Begin(Who, WandTier.Moonwood, null);
        Check("held by a wellspring with the stick at rest, it draws", s.Hold.Mode == HoldMode.Drain && !Who.CanMove);
        s.Hold.Stop();
        s.Hold.Begin(Who, WandTier.Moonwood, new Vector2(1, 0));
        Check("with the stick pushed, it charges a shot instead", s.Hold.Mode == HoldMode.Charge);
        s.Hold.Stop();
        Check("letting go frees the farmer", Who.CanMove);
        // The tap's swing is still going when the hold begins; letting go must still free the farmer.
        s.Hold.Press(SButton.ControllerX);
        Who.BeginUsingTool();
        yield return 10;
        s.Hold.Begin(Who, WandTier.Moonwood, null);
        yield return 30;
        s.Hold.Stop();
        yield return 2;
        Check("drawing after a swing never leaves the farmer stuck", Who.CanMove && !Who.UsingTool, $"can move {Who.CanMove}, using tool {Who.UsingTool}");
        s.Wellsprings.Write(new List<Wellspring>());
        var charged = new StardewValley.Monsters.GreenSlime(Who.Position + new Vector2(0, 4 * 64));
        farm.characters.Add(charged);
        yield return 20;
        int essence = PlayerData.Essence(Who).Total;
        s.Wand.ForceUse = true;   // stands in for the held button
        s.Hold.AimOverride = () => charged.GetBoundingBox().Center.ToVector2();
        s.Hold.Begin(Who, WandTier.Moonwood, new Vector2(0, 1));
        Check("charging aims at the nearest monster", Vector2.Distance(s.Hold.Reticle, charged.GetBoundingBox().Center.ToVector2()) < 8, s.Hold.Reticle.ToString());
        for (int i = 0; i < 70; i++) yield return 1;
        Check("a full charge builds over a second", s.Hold.Mode == HoldMode.Charge && s.Hold.Charge >= 1 && !Who.CanMove, $"{s.Hold.Mode} {s.Hold.Charge:0.00}");
        pendingShot = "charged-shot";
        yield return 2;
        s.Wand.ForceUse = false;   // let go: the next tick fires
        yield return 1;
        s.Hold.AimOverride = null;
        yield return 60;
        Check("released, the charged bolt hits", !farm.characters.Contains(charged) && PlayerData.Essence(Who).Total == essence - Foci.ZapCost, $"{charged.Health}, essence {essence} -> {PlayerData.Essence(Who).Total}");
        farm.characters.Remove(charged);
        PlayerData.SaveSet(Who, Ids.Prefix + "/Foci", learned);
        Who.modData[Ids.Prefix + "/Focus"] = chosen;
    }

    private IEnumerable<int> FocusCasts()
    {
        foreach (var t in GoToYard()) yield return t;
        ClearPockets();
        Learn();
        Who.modData.Remove(Ids.Prefix + "/Foci");
        Who.modData.Remove(Ids.Prefix + "/FocusUpgrades");
        var farm = Game1.currentLocation;
        foreach (string focus in Catalog.FocusNames.Where(f => f != "Starfall"))
        {
            Hold(Ids.QItem(focus + "Focus"));
            s.Foci.UseItem(Who, Who.CurrentItem);
        }
        Check("all foci are learned", Catalog.FocusNames.Where(f => f != "Starfall").All(FocusService.Learned(Who).Contains), string.Join(", ", FocusService.Learned(Who)));
        Hold(Ids.QItem("StrongerCharm"));
        Who.Items[1] = ItemRegistry.Create(Ids.QItem("MoonwoodWand"));
        FocusService.Select(Who, "Delve");
        s.Foci.UseItem(Who, Who.CurrentItem);
        Check("a charm improves the chosen focus", FocusService.HasUpgrade(Who, "Delve", "Stronger"));
        Hold(Ids.QItem("MoonwoodWand"));
        FillWand(150);
        Who.faceDirection(0);

        IEnumerable<int> Cast(string focus, Vector2 target)
        {
            FocusService.Select(Who, focus);
            yield return 32;
            int before = PlayerData.Essence(Who).Total;
            s.Foci.Cast(Who, target);
            Check($"{focus} casts and costs essence", PlayerData.Essence(Who).Total < before);
        }

        var rocks = new[] { At(0, 6), At(-2, 6), At(2, 7), At(1, 5) };
        foreach (var r in rocks)
        {
            farm.terrainFeatures.Remove(r);
            farm.objects[r] = ItemRegistry.Create<SObject>("(O)450");
        }
        foreach (var t in Cast("Delve", At(0, 6))) yield return t;
        yield return 10;
        Check("Delve breaks a rock", !farm.objects.ContainsKey(At(0, 6)));
        Check("and the rocks around where it lands", rocks.All(r => !farm.objects.ContainsKey(r)), string.Join(" ", rocks.Where(r => farm.objects.ContainsKey(r))));
        farm.objects[At(0, 6)] = ItemRegistry.Create<SObject>("(O)674");
        foreach (var t in Cast("Ember", At(0, 6))) yield return t;
        Check("Ember clears weeds", !farm.objects.ContainsKey(At(0, 6)));
        var slime = new StardewValley.Monsters.GreenSlime(At(0, 5) * 64);
        farm.characters.Add(slime);
        int health = slime.Health;
        foreach (var t in Cast("Rime", At(0, 5))) yield return t;
        Check("Rime hurts a monster", slime.Health < health || !farm.characters.Contains(slime));
        foreach (var t in Cast("Spark", At(0, 5))) yield return t;
        farm.characters.Remove(slime);
        farm.terrainFeatures[At(2, 6)] = new HoeDirt(0);
        foreach (var t in ZapCheck()) yield return t;
        foreach (var t in Cast("Bloom", At(2, 6))) yield return t;
        Check("Bloom waters", ((HoeDirt)farm.terrainFeatures[At(2, 6)]).state.Value == HoeDirt.watered);
        foreach (var t in Cast("Lantern", At(-2, 6))) yield return t;
        Check("Lantern leaves a light", Ids.NameOf(farm.objects.GetValueOrDefault(At(-2, 6))) == "Witchlight");
        var from = Who.Tile;
        foreach (var t in Cast("Blink", from + new Vector2(0, -4))) yield return t;
        Check("Blink moves the farmer", Vector2.Distance(Who.Tile, from) >= 2, $"{from} -> {Who.Tile}");
        farm.terrainFeatures[At(3, 3)] = new Flooring("0");
        foreach (var t in Cast("Mason", At(3, 3))) yield return t;
        Check("Mason changes paths", ((Flooring)farm.terrainFeatures[At(3, 3)]).whichFloor.Value == "1");
        // Heartstring: learned from the Almanac, cast at a villager once a day.
        var npc = Game1.getCharacterFromName("Abigail");
        if (Check("there is a villager to test the Heartstring on", npc != null))
        {
            var home = (npc!.currentLocation, npc.TilePoint);
            Game1.warpCharacter(npc, farm, Who.Tile + new Vector2(3, 0));
            Who.modData.Remove(Ids.Prefix + "/Heartstring");
            Check("the Heartstring is the Workbench's first recipe", Catalog.Magic.First(r => r.Station == Station.Workbench).Output == "HeartstringFocus");
            var wand = Who.CurrentItem;
            Hold(Ids.QItem("HeartstringFocus"));
            s.Foci.UseItem(Who, Who.CurrentItem);
            Check("using the made focus learns it", FocusService.Learned(Who).Contains(Heartstring.Focus));
            Who.Items[0] = wand;
            FocusService.Select(Who, Heartstring.Focus);
            FillWand(150);
            if (!Who.friendshipData.ContainsKey("Abigail"))
                Who.friendshipData["Abigail"] = new Friendship();
            int points = Who.friendshipData["Abigail"].Points;
            yield return 32;
            s.Foci.Cast(Who, npc.Tile);
            Check("cast at a villager it costs 50 essence and gives friendship", Heartstring.Target(Who) == "Abigail" && PlayerData.Essence(Who).Total == 100 && Who.friendshipData["Abigail"].Points > points,
                $"{Heartstring.Target(Who)} essence {PlayerData.Essence(Who).Total} points {points} -> {Who.friendshipData["Abigail"].Points}");
            yield return 32;
            s.Foci.Cast(Who, npc.Tile);
            Check("only once a day", PlayerData.Essence(Who).Total == 100);
            // It lasts into tomorrow, and lets go when another focus is chosen.
            Who.modData[Ids.Prefix + "/Heartstring"] = $"Abigail|{Game1.Date.TotalDays - 1}|-1";
            Check("it lasts across days", Heartstring.Target(Who) == "Abigail");
            yield return 20;
            pendingShot = "heartstring";
            yield return 5;
            FocusService.Select(Who, "Delve");
            yield return 35;
            Check("choosing another focus lets it go", !Who.modData.ContainsKey(Ids.Prefix + "/Heartstring"));
            Who.modData.Remove(Ids.Prefix + "/Heartstring");
            Game1.warpCharacter(npc, home.currentLocation, home.TilePoint.ToVector2());
        }

        FocusService.Select(Who, "Delve");
        s.Foci.OpenWheel();
        yield return 20;
        pendingShot = "focus-wheel";
        yield return 5;
        // The pad drives it: the shoulder moves round, Y lights the bare wand, A chooses.
        var wheel = Game1.activeClickableMenu;
        wheel?.receiveGamePadButton(Microsoft.Xna.Framework.Input.Buttons.RightShoulder);
        wheel?.receiveGamePadButton(Microsoft.Xna.Framework.Input.Buttons.A);
        Check("the pad moves round the wheel and A chooses", Game1.activeClickableMenu == null && FocusService.Selected(Who) is { } moved && moved != "Delve", FocusService.Selected(Who) ?? "none");
        s.Foci.OpenWheel();
        Game1.activeClickableMenu?.receiveGamePadButton(Microsoft.Xna.Framework.Input.Buttons.Y);
        Game1.activeClickableMenu?.receiveGamePadButton(Microsoft.Xna.Framework.Input.Buttons.A);
        Check("Y then A goes back to the bare wand", FocusService.Selected(Who) == null);
        Game1.activeClickableMenu = null;
        yield return 10;
        pendingShot = "focus-hud";
        yield return 5;
    }

    private IEnumerable<int> GearCheck()
    {
        foreach (var t in GoToYard()) yield return t;
        ClearPockets();
        var oldBoots = Who.boots.Value;
        var oldHat = Who.hat.Value;
        var oldLeft = Who.leftRing.Value;
        var oldRight = Who.rightRing.Value;
        Who.boots.Value = (Boots)ItemRegistry.Create("(B)" + Ids.Item("WayfarerBoots"));
        Who.hat.Value = (Hat)ItemRegistry.Create("(H)" + Ids.Item("SeersSpectacles"));
        Who.leftRing.Value = (Ring)ItemRegistry.Create(Ids.QItem("WardRing"));
        Who.rightRing.Value = (Ring)ItemRegistry.Create(Ids.QItem("EssenceLocket"));
        Who.Items[0] = ItemRegistry.Create(Ids.QItem("TwigWand"));
        Who.CurrentToolIndex = 1;
        yield return 90;
        Check("boots and ring give their buffs", Who.hasBuff(Ids.Prefix + "_Wayfarer") && Who.hasBuff(Ids.Prefix + "_Ward"));
        Check("the locket adds capacity", WandService.Capacity(Who) == 100, WandService.Capacity(Who).ToString());
        s.Wellsprings.Write(new List<Wellspring> { new() { Area = "town", Location = "Farm", X = Yard.X, Y = Yard.Y + 4, Main = Hue.Light, Second = Hue.Air, Amount = 20 } });
        yield return 30;
        Check("spectacles show wellsprings bare-handed", s.Renderer.DrawnLastFrame > 0);
        Hold(Ids.QItem("SwiftPaving"), 3);
        for (int i = 0; i < 3; i++)
            s.Gear.Pave(Who, Game1.currentLocation, At(i - 1, 6));
        Check("paving is laid", GearService.PavingAt(Game1.currentLocation, At(0, 6)) == 0);
        yield return 30;
        pendingShot = "gear-and-paving";
        yield return 5;
        Hold("(T)Pickaxe");
        s.Gear.Pave(Who, Game1.currentLocation, At(0, 6));
        Check("a pickaxe lifts it", GearService.PavingAt(Game1.currentLocation, At(0, 6)) == -1);
        Who.boots.Value = oldBoots;
        Who.hat.Value = oldHat;
        Who.leftRing.Value = oldLeft;
        Who.rightRing.Value = oldRight;
    }

    private IEnumerable<int> Ritual()
    {
        Learn();
        foreach (var ritual in Catalog.Rituals)
        {
            foreach (var t in GoToYard()) yield return t;
            ClearPockets();
            var farm = Game1.currentLocation;
            var altarAt = At(0, 2);
            var altar = Place("ImbuingAltar", altarAt);
            var pedestals = RitualService.Corners.Select(c => Place("ImbuingPedestal", altarAt + c)).ToList();
            for (int i = 0; i < 6; i++)
                H.SetJar(Place("EssenceJar", At(-3 + i, -1)), 100);
            Place("ArcaneLamp", At(-3, 2));
            Place("Witchlight", At(3, 2));
            Item center = ItemRegistry.Create(Ids.Sample(ritual.Center));
            Who.Items[0] = center;
            Who.CurrentToolIndex = 0;
            s.Rituals.UseAltar(Who, farm, altarAt, altar);
            for (int i = 0; i < 4; i++)
            {
                Hold(Ids.Q(ritual.Pedestals[i]));
                s.Rituals.UsePedestal(Who, farm, altarAt + RitualService.Corners[i], pedestals[i]);
            }
            ClearPockets();
            Hold(Ids.QItem("TwigWand"));
            if (!Check($"{ritual.Id}: the ritual starts", s.Rituals.Start(Who, farm, altarAt, altar),
                    $"altar {RitualService.Held(altar)?.QualifiedItemId}; {string.Join(" ", pedestals.Select(p => RitualService.Held(p)?.QualifiedItemId))}"))
            {
                s.Rituals.Cancel();
                continue;
            }
            bool shot = false;
            int mishaps = 0;
            for (int tick = 0; tick < 60 * 90 && s.Rituals.Running != null; tick++)
            {
                var run = s.Rituals.Running;
                if (run.Mishap == Mishap.MurkPuff) { mishaps++; s.Rituals.UseAltar(Who, farm, altarAt, altar); }
                else if (run.Mishap == Mishap.FallenItem) { mishaps++; s.Rituals.UsePedestal(Who, farm, altarAt + RitualService.Corners[run.MishapPedestal], pedestals[run.MishapPedestal]); }
                if (!shot && ritual.Id == Catalog.Rituals[0].Id && run.Progress > 0.35)
                {
                    shot = true;
                    pendingShot = "ritual";
                }
                yield return 0;
            }
            bool done = ritual.Result.StartsWith("(")
                ? RitualService.Held(altar)?.QualifiedItemId == Ids.Q(ritual.Result)
                : Who.Items.Any(i => i == center) && GearService.Improved(center);
            Check($"{ritual.Id}: it completes ({mishaps} mishaps fixed)", done, $"altar {RitualService.Held(altar)?.QualifiedItemId}; items {string.Join(" ", Who.Items.Where(i => i != null).Select(i => i.QualifiedItemId))}");
        }
        int steadiness = Stability.Score(RitualService.Decor(Game1.currentLocation, At(0, 2)));
        Check("decor steadies rituals", steadiness >= 30, steadiness.ToString());
    }

    private IEnumerable<int> CaptureAndUse()
    {
        foreach (var t in GoToYard()) yield return t;
        ClearPockets();
        s.Wellsprings.Write(new List<Wellspring> { new() { Area = "town", Location = "Farm", X = Yard.X, Y = Yard.Y + 6, Type = WellspringType.Radiant, Main = Hue.Light, Second = Hue.Air, Amount = 50, Size = WellspringSize.Medium } });
        Hold(Ids.QBig("WellspringJar"));
        Check("using an empty jar on a wellspring catches it", s.Use(At(0, 6)) && !s.Wellsprings.All.Any());
        var jar = Who.Items.OfType<SObject>().FirstOrDefault(o => H.Kind(o) == "WellspringJar" && Captured.Read(o) != null);
        if (!Check("the jar holds it", jar != null))
            yield break;
        jar!.TileLocation = At(1, 5);
        Game1.currentLocation.objects[At(1, 5)] = jar;
        Hold(Ids.QItem("ElderwoodWand"));
        Who.modData.Remove(Ids.Essence);
        yield return 30;
        pendingShot = "wellspring-jar";
        yield return 5;
        s.Stations.Interact(Who, Game1.currentLocation, At(1, 5));
        Check("drawing from it fills the wand and empties the jar", PlayerData.Essence(Who).Total == 50 && Captured.Read(jar) == null, PlayerData.Essence(Who).Serialize());

        Captured.Write(jar, new Wellspring { Type = WellspringType.Hungry, Size = WellspringSize.Small, Main = Hue.Earth, Second = Hue.Air });
        Hold("(O)390", 5);
        s.Stations.Interact(Who, Game1.currentLocation, At(1, 5));
        Check("a hungry one can be fed at home", Captured.Read(jar)?.Amount == HungryRules.PerBite && Who.Items[0]?.Stack == 4);
    }

    private IEnumerable<int> EmpoweredTools()
    {
        foreach (var t in GoToYard()) yield return t;
        var farm = Game1.currentLocation;
        GearService.TillAround(farm, At(0, 4));
        List<HoeDirt> Dirt() => farm.terrainFeatures.Pairs.Where(p => Vector2.Distance(p.Key, At(0, 4)) < 2).Select(p => p.Value).OfType<HoeDirt>().ToList();
        Check("an empowered hoe tills a patch", Dirt().Count == 9, Dirt().Count.ToString());
        foreach (var dirt in Dirt())
            dirt.state.Value = HoeDirt.watered;
        GearService.DeepWater(farm, At(0, 4));
        foreach (var dirt in Dirt())
            dirt.state.Value = HoeDirt.dry;
        s.Gear.Morning();
        Check("empowered watering lasts a second day", Dirt().All(d => d.state.Value == HoeDirt.watered));
        var pick = (Tool)ItemRegistry.Create("(T)IridiumPickaxe");
        GearService.Improve(pick, "empower:pickaxe");
        Who.Items[0] = pick;
        Who.CurrentToolIndex = 0;
        farm.objects[At(2, 6)] = ItemRegistry.Create<SObject>("(O)751");
        yield return 30;
        pendingShot = "empowered-pickaxe";
        yield return 5;
        var sword = (MeleeWeapon)ItemRegistry.Create("(W)4");
        int damage = sword.minDamage.Value;
        GearService.Improve(sword, "empower:sword");
        Check("an empowered weapon hits harder", sword.minDamage.Value > damage && GearService.Empowered(sword) == "sword");
    }

    private IEnumerable<int> Murk()
    {
        var house = Game1.getLocationFromName("FarmHouse");
        Who.modData.Remove(Ids.Prefix + "/Murk");
        MurkService.Add(Who, 80);
        int before = MurkService.Patches(house).Count;
        s.Murk.Overnight(certain: true);
        var patches = MurkService.Patches(house);
        Check("murk can creep into the house", patches.Count == before + 1, patches.Count.ToString());
        Game1.warpFarmer("FarmHouse", house.warps[0].X, house.warps[0].Y - 1, 0);
        yield return 150;
        pendingShot = "murk";
        yield return 5;
        Check("a click wipes a patch", patches.Count > 0 && s.Murk.Wipe(house, patches[0]) && MurkService.Patches(house).Count == patches.Count - 1);
        Game1.warpFarmer("BathHouse_Pool", 13, 24, 0);
        yield return 120;
        Who.swimming.Value = true;
        yield return 200;
        Check("soaking in the spa washes it off", MurkService.Level(Who) < 80, MurkService.Level(Who).ToString());
        Who.swimming.Value = false;
        Who.modData.Remove(Ids.Prefix + "/Murk");
    }

    private IEnumerable<int> TrunkAndHoarder()
    {
        foreach (var t in GoToYard()) yield return t;
        ClearPockets();
        Hold(Ids.QItem("TrottingTrunk"));
        s.Companions.ToggleTrunk(Who);
        yield return 60;
        Check("the trunk comes out and opens", s.Companions.OpenTrunk(Who, s.Companions.TrunkTile) && Game1.activeClickableMenu is ItemGrabMenu);
        // What goes in stays in, and what is taken out stays out: the game's own chest menu does the moving.
        var trunkItems = Who.team.GetOrCreateGlobalInventory($"{Ids.Prefix}_Trunk_{Who.UniqueMultiplayerID}");
        trunkItems.Clear();
        trunkItems.Add(ItemRegistry.Create("(O)388", 7));
        Game1.activeClickableMenu = null;
        s.Companions.OpenTrunk(Who, s.Companions.TrunkTile);
        if (Game1.activeClickableMenu is ItemGrabMenu grab && grab.ItemsToGrabMenu.inventory.Count > 0)
        {
            var slot = grab.ItemsToGrabMenu.inventory[0].bounds.Center;
            grab.receiveLeftClick(slot.X, slot.Y);
            yield return 5;
            Check("taking an item out of the trunk keeps it out", Who.Items.Any(i => i?.QualifiedItemId == "(O)388" && i.Stack == 7) && trunkItems.All(i => i == null),
                $"bag {Who.Items.Where(i => i?.QualifiedItemId == "(O)388").Sum(i => i!.Stack)}, trunk {trunkItems.Where(i => i != null).Sum(i => i!.Stack)}");
        }
        Game1.activeClickableMenu = null;
        // It waits a couple of tiles off rather than on your heels.
        Who.Position += new Vector2(6 * 64, 0);
        yield return 240;
        float gap = Vector2.Distance(s.Companions.TrunkTile * 64, Who.Tile * 64) / 64f;
        Check("the trunk follows and waits a little way back", gap >= 1.5f && gap <= s.Config().TrunkDistanceTiles + 1.2f, $"{gap:0.0} tiles");
        yield return 45;
        pendingShot = "trunk";
        yield return 5;
        s.Companions.ToggleTrunk(Who);

        Learn();
        s.Companions.PlanVisit(certain: true);
        int time = Game1.timeOfDay;
        Game1.timeOfDay = 2100;
        if (Check("the Hoarder plans a visit", CompanionService.Hoarder != null))
        {
            var spot = CompanionService.Hoarder!.Value;
            Game1.warpFarmer("Town", (int)spot.X - 2, (int)spot.Y, 1);
            yield return 320;
            pendingShot = "hoarder";
            yield return 5;
            Check("talking to it opens the shop", s.Companions.Trade(Who, spot) && Game1.activeClickableMenu is ShopMenu { forSale.Count: >= 7 });
            yield return 20;
            pendingShot = "hoarder-shop";
            yield return 5;
            Game1.activeClickableMenu = null;
        }
        Game1.timeOfDay = time;
    }

    private IEnumerable<int> MirrorsAndStirring()
    {
        foreach (var t in GoToYard()) yield return t;
        Learn();
        Check("mirrors are crafted in pairs", new CraftingRecipe(Ids.Item("TwinMirror"), false).createItem().Stack == 2);
        var mirror = Place("TwinMirror", At(-1, 5));
        var other = Place("TwinMirror", At(1, 5));
        H.Set(other, "Storage", StationService.StorageId(mirror, "Mirror"));
        Who.team.GetOrCreateGlobalInventory(StationService.StorageId(mirror, "Mirror")).Add(ItemRegistry.Create("(O)74"));
        Check("both mirrors reach the same storage", Who.team.GetOrCreateGlobalInventory(StationService.StorageId(other, "Mirror")).Any(i => i?.QualifiedItemId == "(O)74"));

        var stir = Place("SelfStirringCauldron", At(0, 2));
        H.Set(stir, "Recipe", "woven-cloth");
        var chest = PlaceChest(At(1, 2), ItemRegistry.Create("(O)771", 10));
        H.SetJar(Place("EssenceJar", At(-2, 2)), 8);
        H.SetJar(Place("EssenceJar", At(-3, 2)), 8);
        s.Stations.Stir(Game1.currentLocation, At(0, 2), stir);
        Check("the self-stirring cauldron brews from the chest and jars", CountIn(chest, Ids.QItem("WovenCloth")) == 1 && CountIn(chest, "(O)771") == 0);

        var hungry = Place("HungryChest", At(3, 4));
        Game1.createItemDebris(ItemRegistry.Create("(O)388", 3), At(3, 5) * 64, -1, Game1.currentLocation);
        s.Stations.Gather();
        Check("a hungry chest gathers loose items", Who.team.GetOrCreateGlobalInventory(StationService.StorageId(hungry, "HungryChest")).Any(i => i != null));
        yield return 20;
        pendingShot = "stations";
        yield return 5;
    }

    // ---- Screenshots: the world and the UI are separate targets until after Rendered.

    private void OnRendered(object? sender, RenderedEventArgs e)
    {
        if (pendingShot == null)
            return;
        string name = pendingShot;
        pendingShot = null;
        Game1.hudMessages.Clear();
        try
        {
            var device = Game1.graphics.GraphicsDevice;
            int w = device.PresentationParameters.BackBufferWidth, h = device.PresentationParameters.BackBufferHeight;
            Color[] result;
            var screen = Game1.game1.screen;
            if (screen != null && !screen.IsDisposed && Game1.game1.ShouldDrawOnBuffer())
            {
                result = Scale(screen, w, h);
            }
            else
            {
                result = new Color[w * h];
                device.GetBackBufferData(result);
            }
            var ui = Game1.game1.uiScreen;
            if (ui != null && !ui.IsDisposed)
            {
                var layer = Scale(ui, w, h);
                for (int i = 0; i < result.Length; i++)
                {
                    var u = layer[i];
                    if (u.A == 0)
                        continue;
                    int keep = 255 - u.A;
                    var c = result[i];
                    result[i] = new Color(Math.Min(255, u.R + c.R * keep / 255), Math.Min(255, u.G + c.G * keep / 255), Math.Min(255, u.B + c.B * keep / 255), 255);
                }
            }
            for (int i = 0; i < result.Length; i++)
                result[i].A = 255;
            using var texture = new Texture2D(device, w, h);
            texture.SetData(result);
            Directory.CreateDirectory(folder);
            using var stream = File.Create(Path.Combine(folder, name + ".png"));
            texture.SaveAsPng(stream, w, h);
        }
        catch (Exception ex)
        {
            s.Monitor.Log($"[self-test] screenshot {name} failed: {ex.Message}", LogLevel.Warn);
        }
    }

    private static Color[] Scale(RenderTarget2D target, int w, int h)
    {
        var src = new Color[target.Width * target.Height];
        target.GetData(src);
        if (target.Width == w && target.Height == h)
            return src;
        var dst = new Color[w * h];
        for (int y = 0; y < h; y++)
        {
            int sy = Math.Min(target.Height - 1, y * target.Height / h);
            for (int x = 0; x < w; x++)
                dst[y * w + x] = src[sy * target.Width + Math.Min(target.Width - 1, x * target.Width / w)];
        }
        return dst;
    }
}
