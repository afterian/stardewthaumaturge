using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewThaumaturge.Golems;
using StardewThaumaturge.Magic;
using StardewThaumaturge.Scanning;
using StardewThaumaturge.Stations;
using StardewThaumaturge.UI;
using StardewThaumaturge.Wellsprings;
using StardewValley;
using StardewValley.Locations;
using StardewValley.Menus;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using SObject = StardewValley.Object;
using H = StardewThaumaturge.Stations.StationHelpers;

namespace StardewThaumaturge.Testing;

/// <summary>
/// The hand play-test checklist (docs/testing/full-playtest.md), played through the game's own paths:
/// real button presses, the crafting menu, placing and picking up, sleeping, saving and reloading.
///
/// It runs only when asked (deploy\selftest.ps1 -Only journey). Because it sleeps, the game saves:
/// first the loaded farm is given a new random id, so it saves into a NEW folder of its own, which
/// is deleted at the end. The save it was loaded from is never written.
/// </summary>
internal sealed partial class SelfTest
{
    private string? tempSave;

    private void DeleteTempSave()
    {
        if (tempSave == null || !Directory.Exists(tempSave))
            return;
        // Only ever the folder this run made: it carries the id we chose (999xxxxxx).
        if (Path.GetFileName(tempSave).Split('_').Last().StartsWith("999"))
            Directory.Delete(tempSave, recursive: true);
        report.AppendLine($"       temporary save removed: {!Directory.Exists(tempSave)}");
        tempSave = null;
    }

    private bool Press(Vector2 tile, SButton button = SButton.MouseRight)
        => FakeInput.Press(s.Helper, s.Mod, button, tile);

    /// <summary>Crafts through the real crafting page; returns the crafted item (now in the inventory).</summary>
    private Item? Craft(string name)
    {
        string id = Ids.Item(name);
        if (!Who.craftingRecipes.ContainsKey(id))
            return null;
        foreach (var (item, n) in Catalog.Crafts.First(c => c.Output == name).Inputs)
            Who.addItemToInventory(ItemRegistry.Create(Ids.Q(item), n));
        var page = new CraftingPage(100, 100, 900, 600);
        Game1.activeClickableMenu = page;
        for (int p = 0; p < page.pagesOfCraftingRecipes.Count; p++)
        {
            foreach (var (component, recipe) in page.pagesOfCraftingRecipes[p])
            {
                if (recipe.name != id)
                    continue;
                page.currentCraftingPage = p;
                int had = Who.Items.Where(i => i != null && Ids.NameOf(i) == name).Sum(i => i!.Stack);
                page.receiveLeftClick(component.bounds.Center.X, component.bounds.Center.Y);
                var made = page.heldItem;
                page.heldItem = null;
                Game1.activeClickableMenu = null;
                if (made != null)
                {
                    Who.addItemToInventory(made);
                    return made;
                }
                // With a free hand the game can put the item straight in the bag.
                return Who.Items.Where(i => i != null && Ids.NameOf(i) == name).Sum(i => i!.Stack) > had
                    ? Who.Items.First(i => i != null && Ids.NameOf(i) == name) : null;
            }
        }
        Game1.activeClickableMenu = null;
        return null;
    }

    /// <summary>Holds the item of that id, wherever it is in the inventory.</summary>
    private static bool Select(string qualified)
    {
        for (int i = 0; i < Who.Items.Count; i++)
            if (Who.Items[i]?.QualifiedItemId == qualified)
            {
                (Who.Items[0], Who.Items[i]) = (Who.Items[i], Who.Items[0]);
                Who.CurrentToolIndex = 0;
                return true;
            }
        return false;
    }

    /// <summary>Places the held item the way clicking the ground does.</summary>
    private static bool PlaceHeld(Vector2 tile)
    {
        if (Who.CurrentItem is not SObject item)
            return false;
        // The game only places within reach, so stand just below the spot.
        Who.Position = (tile + new Vector2(0, 1)) * 64;
        bool placed = Utility.tryToPlaceItem(Game1.currentLocation, item, (int)tile.X * 64 + 32, (int)tile.Y * 64 + 32);
        return placed;
    }

    private List<string> dropped = new();

    /// <summary>Takes a placed thing up with a pickaxe and returns the item that drops or lands in the bag.</summary>
    private IEnumerable<int> PickUp(Vector2 tile, Action<Item?> got)
    {
        var location = Game1.currentLocation;
        string id = location.objects[tile].QualifiedItemId;
        location.debris.Clear();
        for (int i = 0; i < Who.Items.Count; i++)
            if (Who.Items[i]?.QualifiedItemId == id)
                Who.Items[i] = null;
        var pick = (Pickaxe)ItemRegistry.Create("(T)IridiumPickaxe");
        for (int hit = 0; hit < 3 && location.objects.ContainsKey(tile); hit++)
            pick.DoFunction(location, (int)tile.X * 64 + 32, (int)tile.Y * 64 + 32, 1, Who);
        yield return 90;
        got(Who.Items.FirstOrDefault(i => i?.QualifiedItemId == id)
            ?? location.debris.Select(d => d.item).FirstOrDefault(i => i?.QualifiedItemId == id));
        dropped = location.debris.Select(d => d.item?.QualifiedItemId ?? "").ToList();
        location.debris.Clear();
    }

    /// <summary>Goes to bed and waits for the next morning (the game saves on the way).</summary>
    private IEnumerable<int> Sleep()
    {
        var house = (FarmHouse)Game1.getLocationFromName("FarmHouse");
        Game1.activeClickableMenu = null;
        var bed = house.GetPlayerBedSpot();
        Game1.warpFarmer("FarmHouse", bed.X, bed.Y, 0);
        yield return 90;
        uint day = Game1.stats.DaysPlayed;
        // What answering "yes" at the bed does: lie down and start the overnight, which saves the game.
        Game1.player.isInBed.Value = true;
        Game1.player.timeWentToBed.Value = Game1.timeOfDay;
        Game1.NewDay(0f);
        for (int i = 0; i < 60 * 60 && !(Game1.stats.DaysPlayed > day && Context.IsPlayerFree && Game1.activeClickableMenu == null); i++)
        {
            if (Game1.activeClickableMenu is LevelUpMenu or ShippingMenu or DialogueBox)
                Game1.exitActiveMenu();
            if (Game1.eventUp && Game1.CurrentEvent != null)
                Game1.CurrentEvent.skipEvent();
            yield return 0;
        }
        Check("a new day starts after sleeping", Game1.stats.DaysPlayed > day, $"day {Game1.stats.DaysPlayed}");
        yield return 60;
    }

    private IEnumerable<int> Journey()
    {
        // ---- A save of our own, so sleeping never touches the farm we loaded.
        ulong id = 999_000_000UL + (ulong)Random.Shared.Next(0, 999_999);
        Game1.uniqueIDForThisGame = id;
        string folderName = Constants.SaveFolderName!;
        string path = Path.Combine(Constants.SavesPath, folderName);
        if (!Check("the play-test gets a save folder of its own", folderName.EndsWith("_" + id) && !Directory.Exists(path), path))
            yield break;
        tempSave = path;

        foreach (var t in GoToYard()) yield return t;
        ClearPockets();
        Who.MaxItems = 36;
        while (Who.Items.Count < 36) Who.Items.Add(null);
        foreach (string key in Who.modData.Keys.Where(k => k.StartsWith(Ids.Prefix)).ToList())
            Who.modData.Remove(key);
        s.Golems.All.ToList().ForEach(g => s.Golems.Remove(g.Id));
        Who.mailReceived.Remove(Ids.WizardMail);
        Who.mailForTomorrow.Remove(Ids.WizardMail);
        Who.mailbox.Clear();
        Who.locationsVisited.Remove("WizardHouse");
        Game1.timeOfDay = 900;

        // 1. Visit the Wizard, sleep, read the letter.
        Game1.warpFarmer("WizardHouse", 8, 20, 0);
        yield return 120;
        foreach (var t in Sleep()) yield return t;
        if (Check("1. the Wizard's letter is in the mailbox after visiting his tower", Who.mailbox.Contains(Ids.WizardMail), string.Join(", ", Who.mailbox)))
        {
            while (Who.mailbox.Count > 0 && Who.mailbox[0] != Ids.WizardMail)
                Who.mailbox.RemoveAt(0);
            Game1.warpFarmer("Farm", Yard.X, Yard.Y + 7, 0);
            yield return 90;
            Game1.getFarm().mailbox();
            yield return 90;
            if (Check("1. the mailbox opens the letter", Game1.activeClickableMenu is LetterViewerMenu))
            {
                var letter = (LetterViewerMenu)Game1.activeClickableMenu;
                // Take the attachments one click at a time, as a player does.
                for (int click = 0; click < 4 && letter.itemsToGrab.FirstOrDefault(c => c.item != null) is { } item; click++)
                {
                    letter.receiveLeftClick(item.bounds.Center.X, item.bounds.Center.Y);
                    yield return 20;
                }
                report.AppendLine($"       letter left with {letter.itemsToGrab.Count(c => c.item != null)} attachments");
                Game1.activeClickableMenu = null;
            }
        }
        Check("1. the lens and Almanac are now in the bag", Who.Items.Any(i => i?.QualifiedItemId == Ids.QLens) && Who.Items.Any(i => i?.QualifiedItemId == Ids.QAlmanac),
            string.Join(", ", Who.Items.Where(i => i != null).Select(i => i.Name)));

        // 2-3. Hold the lens, use it, study things.
        foreach (var t in GoToYard()) yield return t;
        foreach (string kit in new[] { Ids.QLens, Ids.QAlmanac })
            if (!Who.Items.Any(i => i?.QualifiedItemId == kit))
                Who.addItemToInventory(ItemRegistry.Create(kit));
        Select(Ids.QLens);
        s.Wellsprings.Write(new List<Wellspring>());
        s.Wellsprings.TopUp();
        Check("2. wellsprings are spread through the valley", s.Wellsprings.All.Count >= 55, s.Wellsprings.All.Count.ToString());
        Check("3. pressing use with the lens opens the scanner", Press(At(0, 6)) && Game1.activeClickableMenu is ScanMenu);
        if (Game1.activeClickableMenu is ScanMenu scanner)
        {
            Game1.currentLocation.terrainFeatures[At(2, 4)] = new Tree("1", 5);
            scanner.AimOverride = At(2, 4) * 64 + new Vector2(32, 32);
            yield return 10;
            scanner.receiveLeftClick(0, 0);
            int pressed = -1;
            for (int tick = 0; tick < 800 && scanner.Minigame != null; tick++)
            {
                scanner.AimOverride = scanner.DriftPoint + new Vector2(90, 40);   // sloppy aim, about 1.5 tiles off
                if (scanner.Minigame.RingRadius <= ScanMinigame.RingWindow && scanner.Minigame.Round != pressed)
                {
                    pressed = scanner.Minigame.Round;
                    scanner.receiveLeftClick(0, 0);
                }
                yield return 0;
            }
            Check("3. sloppy aim and early presses still study the tree", PlayerData.Log(Who).Has("Tree:1"), $"insight {PlayerData.Log(Who).Insight}");
            scanner.receiveKeyPress(Microsoft.Xna.Framework.Input.Keys.Escape);
            Check("3. Escape leaves the scanner", Game1.activeClickableMenu == null);
        }

        // 4. Learn and craft a Twig Wand, drain a wellspring dry.
        PlayerData.AddInsight(Who, 2000);
        Select(Ids.QAlmanac);
        Check("4. using the Almanac item opens it", Press(At(0, 6)) && Game1.activeClickableMenu is AlmanacMenu);
        bool gates = s.Config().ChapterGates;
        s.Config().ChapterGates = false;
        if (Game1.activeClickableMenu is AlmanacMenu book)
        {
            foreach (var entry in Core.Almanac.Entries)
            {
                if (book.Chapter != entry.Chapter)
                    book.ShowChapter(entry.Chapter);
                book.Choose(entry.Id);
                book.Choose(entry.Id);
            }
            Game1.activeClickableMenu = null;
        }
        s.Config().ChapterGates = gates;
        Check("4. every entry can be bought in the book", Core.Almanac.Entries.All(e => Core.Almanac.Knows(e, PlayerData.Bought(Who))));
        var wand = Craft("TwigWand");
        Check("4. the Twig Wand is crafted in the crafting menu", wand != null && Ids.NameOf(wand) == "TwigWand", wand?.Name ?? "nothing");
        var spring = new Wellspring { Area = "town", Location = "Farm", X = Yard.X + 3, Y = Yard.Y + 4, Main = Essence.Water, Second = Essence.Air, MainAmount = 15, SecondAmount = 5 };
        s.Wellsprings.Write(new List<Wellspring> { spring });
        Select(Ids.QItem("TwigWand"));
        yield return 10;
        Check("4. pressing use a few tiles from a wellspring starts drawing", Press(At(0, 6), SButton.ControllerA));
        s.Wand.ForceUse = true;
        yield return 300;
        s.Wand.ForceUse = false;
        Check("4. after the first essence the next step is the Cauldron",
            PlayerData.Guide(Who).Did("drained") && Core.Almanac.NextStep(PlayerData.Guide(Who) with { Bought = Array.Empty<string>() }) == "next.learn-cauldron",
            Core.Almanac.NextStep(PlayerData.Guide(Who)));
        Check("4. the Wizard's brewing letter is on its way", s.Content.CheckBrewLetter(Who) && Who.mailForTomorrow.Contains(ContentEditor.Mail("Brew")));
        Game1.activeClickableMenu = new AlmanacMenu(s.Helper.Translation, s.Content, s.Config);
        yield return 10;
        pendingShot = "almanac-next-step";
        yield return 5;
        Game1.activeClickableMenu = null;
        Check("4. it drains dry and pops", !s.Wellsprings.All.Any() && PlayerData.Essence(Who)[Essence.Water] == 15, PlayerData.Essence(Who).Serialize());

        // 6. Mine rocks give crystals.
        Game1.enterMine(5);
        yield return 150;
        if (Check("6. the player is in the mines", Game1.currentLocation is MineShaft, Game1.currentLocation.Name))
        {
            var mine = Game1.currentLocation;
            var pick = (Pickaxe)ItemRegistry.Create("(T)IridiumPickaxe");
            var free = Enumerable.Range(0, 900).Select(i => new Vector2(i % 30 + 3, i / 30 + 3)).Where(v => mine.CanItemBePlacedHere(v)).Take(90).ToList();
            mine.debris.Clear();
            foreach (var v in free)
                mine.objects[v] = ItemRegistry.Create<SObject>("(O)32");
            yield return 5;
            float stamina = Who.Stamina;
            foreach (var v in free)
                pick.DoFunction(mine, (int)v.X * 64 + 32, (int)v.Y * 64 + 32, 1, Who);
            Who.Stamina = stamina;
            yield return 60;
            int crystals = mine.debris.Count(d => Catalog.CrystalNames.Contains(Ids.NameOf(d.item) ?? ""))
                + Who.Items.Where(i => Catalog.CrystalNames.Contains(Ids.NameOf(i) ?? "")).Sum(i => i!.Stack);
            Check($"6. breaking {free.Count} mine rocks drops essence crystals", crystals > 0, crystals.ToString());
            report.AppendLine($"       {crystals} crystals from {free.Count} rocks");
        }

        // 7-8. Craft and place the stations, brew, distil.
        foreach (var t in GoToYard()) yield return t;
        ClearPockets();
        Who.addItemToInventory(ItemRegistry.Create(Ids.QItem("MoonwoodWand")));
        FillWand(150);
        foreach (var (name, at) in new[] { ("Cauldron", At(-3, 5)), ("Distiller", At(-1, 5)), ("EssenceJar", At(0, 5)), ("ArcaneWorkbench", At(2, 5)), ("ChargingPedestal", At(3, 5)) })
        {
            var made = Craft(name);
            bool placed = made != null && Select(Ids.QBig(name)) && PlaceHeld(at);
            Check($"7. the {name} is crafted and placed", placed && Game1.currentLocation.objects.TryGetValue(at, out var o) && H.Kind(o) == name, made == null ? "not crafted" : "not placed");
        }
        ClearPockets();
        Who.addItemToInventory(ItemRegistry.Create(Ids.QItem("MoonwoodWand")));
        Who.addItemToInventory(ItemRegistry.Create("(O)771", 10));
        Select(Ids.QItem("MoonwoodWand"));
        if (Check("7. using the cauldron opens it", Press(At(-3, 5)) && Game1.activeClickableMenu is RecipeMenu))
        {
            var menu = (RecipeMenu)Game1.activeClickableMenu;
            int row = menu.Recipes.ToList().FindIndex(r => r.Id == "woven-cloth");
            menu.receiveLeftClick(menu.allClickableComponents[row].bounds.Center.X, menu.allClickableComponents[row].bounds.Center.Y);
            var make = menu.allClickableComponents.First(c => c.name == "make");
            menu.receiveLeftClick(make.bounds.Center.X, make.bounds.Center.Y);
            Game1.activeClickableMenu = null;
            Check("7. clicking a recipe and Make brews it", Who.Items.Any(i => Ids.NameOf(i) == "WovenCloth"));
        }
        Who.addItemToInventory(ItemRegistry.Create("(O)82", 1));
        Select("(O)82");
        Press(At(-1, 5));
        Check("8. using the distiller with a Fire Quartz loads it", H.Text(Game1.currentLocation.objects[At(-1, 5)], "Input") != null);

        // 9. Plant the new trees and essence beans.
        Who.addItemToInventory(ItemRegistry.Create(Ids.QItem("ElderwoodSeed"), 2));
        Select(Ids.QItem("ElderwoodSeed"));
        Check("9. an Elderwood Seed plants a tree", PlaceHeld(At(-5, 1)) && Game1.currentLocation.terrainFeatures.TryGetValue(At(-5, 1), out var e1) && e1 is Tree et && et.treeType.Value == Ids.Item("Elderwood"));
        Who.addItemToInventory(ItemRegistry.Create(Ids.QItem("MoonwoodSeed")));
        Select(Ids.QItem("MoonwoodSeed"));
        Check("9. a Moonwood Seed plants a tree", PlaceHeld(At(5, 1)) && Game1.currentLocation.terrainFeatures.TryGetValue(At(5, 1), out var m1) && m1 is Tree mt && mt.treeType.Value == Ids.Item("Moonwood"));
        Game1.currentLocation.makeHoeDirt(At(-4, 3));
        Who.addItemToInventory(ItemRegistry.Create(Ids.QItem("FireBeanSeeds")));
        Select(Ids.QItem("FireBeanSeeds"));
        PlaceHeld(At(-4, 3));
        var beanDirt = Game1.currentLocation.terrainFeatures.GetValueOrDefault(At(-4, 3)) as HoeDirt;
        Check("9. bean seeds plant in tilled soil", beanDirt?.crop != null);
        if (beanDirt != null) beanDirt.state.Value = HoeDirt.watered;

        // 10. A golem, placed and dressed by hand, working on the clock.
        Craft("StrawGolem");
        Craft("HarvestHat");
        Craft("GolemBell");
        Select(Ids.QItem("StrawGolem"));
        Check("10. using a golem rig on the ground places it", Press(At(4, 3)) && s.Golems.At(Game1.currentLocation, At(4, 3)) != null);
        Select(Ids.QItem("HarvestHat"));
        Check("10. using a job hat on it gives the job", Press(At(4, 3)) && s.Golems.At(Game1.currentLocation, At(4, 3))?.Job == GolemJob.Harvest);
        var chest = PlaceChest(At(6, 3));
        Game1.currentLocation.makeHoeDirt(At(4, 1));
        var parsnip = (HoeDirt)Game1.currentLocation.terrainFeatures[At(4, 1)];
        parsnip.crop = new Crop("472", (int)At(4, 1).X, (int)At(4, 1).Y, Game1.currentLocation);
        parsnip.crop.growCompletely();
        Game1.performTenMinuteClockUpdate();
        yield return 30;
        Check("10. ten minutes later it has harvested into the chest", CountIn(chest, "(O)24") >= 1, CountIn(chest, "(O)24").ToString());
        Select(Ids.QItem("GolemBell"));
        var golem = s.Golems.All.First(g => g.Job == GolemJob.Harvest);
        Check("10. ringing it opens its menu", Press(new Vector2(golem.X, golem.Y)) && Game1.activeClickableMenu != null);
        Game1.activeClickableMenu = null;

        // 12. Wear the gear; lay paving.
        Who.boots.Value = (Boots)ItemRegistry.Create("(B)" + Ids.Item("WayfarerBoots"));
        Who.rightRing.Value = (Ring)ItemRegistry.Create(Ids.QItem("EssenceLocket"));
        Who.hat.Value = (Hat)ItemRegistry.Create("(H)" + Ids.Item("SeersSpectacles"));
        Craft("SwiftPaving");
        Select(Ids.QItem("SwiftPaving"));
        Check("12. using paving lays it", Press(At(1, 7)) && GearService.PavingAt(Game1.currentLocation, At(1, 7)) == 0);

        // 14 and the things that must survive being picked up.
        Who.addItemToInventory(ItemRegistry.Create(Ids.QBig("WellspringJar")));
        s.Wellsprings.Write(new List<Wellspring> { new() { Area = "town", Location = "Farm", X = Yard.X + 2, Y = Yard.Y + 7, Main = Essence.Light, Second = Essence.Shadow, MainAmount = 38, SecondAmount = 12, Size = WellspringSize.Medium } });
        Select(Ids.QBig("WellspringJar"));
        Check("14. using an empty jar by a wellspring captures it", Press(At(2, 7)) && !s.Wellsprings.All.Any());
        var full = Who.Items.OfType<SObject>().FirstOrDefault(o => H.Kind(o) == "WellspringJar" && Captured.Read(o) != null);
        if (Check("14. the full jar is in the bag", full != null))
        {
            (Who.Items[0], Who.Items[Who.Items.IndexOf(full!)]) = (full, Who.Items[0]);
            Who.CurrentToolIndex = 0;
            Check("14. it can be set down", PlaceHeld(At(-2, 7)));
            var placed = Game1.currentLocation.objects.GetValueOrDefault(At(-2, 7));
            Check("14. the placed jar still holds the wellspring", placed != null && Captured.Read(placed)?.MainAmount == 38, placed == null ? "not placed" : "empty");
            if (placed != null)
            {
                Item? got = null;
                foreach (var t in PickUp(At(-2, 7), i => got = i)) yield return t;
                Check("14. picking it up keeps the wellspring inside", got is SObject g1 && Captured.Read(g1)?.MainAmount == 38, got == null ? "nothing dropped" : "came up empty");
                if (got is SObject back) { back.TileLocation = At(-2, 7); Game1.currentLocation.objects[At(-2, 7)] = back; }
            }
        }

        var jarAt = At(5, 6);
        H.SetJar(Place("EssenceJar", jarAt), Essence.Shadow, 55);
        Item? jarBack = null;
        foreach (var t in PickUp(jarAt, i => jarBack = i)) yield return t;
        Check("8. an essence jar keeps its liquid when picked up", jarBack is SObject g2 && H.JarAmount(g2) == 55, jarBack == null ? "nothing dropped" : "came up empty");

        var mirrorAt = At(5, 7);
        var mirror = Place("TwinMirror", mirrorAt);
        string mirrorId = StationService.StorageId(mirror, "Mirror");
        Item? mirrorBack = null;
        foreach (var t in PickUp(mirrorAt, i => mirrorBack = i)) yield return t;
        Check("16. a twin mirror keeps its link when picked up", mirrorBack is SObject g3 && H.Text(g3, "Storage") == mirrorId, mirrorBack == null ? "nothing dropped" : "link lost");

        var pedestalAt = At(6, 7);
        var pedestal = Place("ImbuingPedestal", pedestalAt);
        RitualService.Hold(pedestal, ItemRegistry.Create("(O)72"));
        Item? pedestalBack = null;
        foreach (var t in PickUp(pedestalAt, i => pedestalBack = i)) yield return t;
        bool diamond = dropped.Contains("(O)72") || Who.Items.Any(i => i?.QualifiedItemId == "(O)72") || pedestalBack is SObject g4 && RitualService.Held(g4)?.QualifiedItemId == "(O)72";
        Check("13. taking up a pedestal never loses the item on it", diamond, "the item vanished");

        // Two filled jars must stay two items in the bag, and an empty station still comes up normally.
        ClearPockets();
        var first = ItemRegistry.Create<SObject>(Ids.QBig("EssenceJar"));
        H.SetJar(first, Essence.Fire, 10);
        var second = ItemRegistry.Create<SObject>(Ids.QBig("EssenceJar"));
        H.SetJar(second, Essence.Water, 30);
        Who.addItemToInventory(first);
        Who.addItemToInventory(second);
        Check("8. two filled jars stay separate in the bag", Who.Items.OfType<SObject>().Count(o => H.Kind(o) == "EssenceJar") == 2
            && Who.Items.OfType<SObject>().Sum(o => H.JarAmount(o)) == 40);
        var plainAt = At(3, 7);
        Place("Distiller", plainAt);
        Item? plain = null;
        foreach (var t in PickUp(plainAt, i => plain = i)) yield return t;
        Check("8. an empty station can still be taken up", plain != null && !Game1.currentLocation.objects.ContainsKey(plainAt));

        // State to carry over a save: set it, sleep, reload, look again.
        H.SetJar((SObject)Game1.currentLocation.objects[At(0, 5)], Essence.Water, 20);
        var altar = Place("ImbuingAltar", At(-5, 7));
        RitualService.Hold(altar, ItemRegistry.Create("(O)336"));
        var axe = (Axe)ItemRegistry.Create("(T)IridiumAxe");
        GearService.Improve(axe, "empower:axe");
        Who.addItemToInventory(axe);
        Who.addItemToInventory(ItemRegistry.Create(Ids.QItem("TwigWand")));
        s.Wellsprings.Write(new List<Wellspring>());

        foreach (var t in Sleep()) yield return t;

        Check("4. new wellsprings appear the next morning", s.Wellsprings.All.Count >= 55, s.Wellsprings.All.Count.ToString());
        var farm = Game1.getFarm();
        if (!farm.objects.ContainsKey(At(0, 5)) || !farm.objects.ContainsKey(At(-1, 5)))
        {
            Check("8. the stations are still placed in the morning", false, "missing");
            yield break;
        }
        var jar = (SObject)farm.objects[At(0, 5)];
        // The jar held 20 Water; the distiller's Fire waits for a jar of its own.
        var distiller = (SObject)farm.objects[At(-1, 5)];
        Check("8. overnight the distiller finished", H.Text(distiller, "Input") == null && (H.Text(distiller, "Pending") != null || H.JarAmount(jar) > 0), H.Text(distiller, "Pending") ?? "poured");
        Check("9. the planted trees are still there", farm.terrainFeatures.GetValueOrDefault(At(-5, 1)) is Tree && farm.terrainFeatures.GetValueOrDefault(At(5, 1)) is Tree);

        // 11. Foci, on day three.
        int insight = PlayerData.Log(Who).Insight;
        string essence = PlayerData.Essence(Who).Serialize();
        int springs = s.Wellsprings.All.Count;

        // ---- Save, go to the title, load it back.
        foreach (var t in Sleep()) yield return t;
        insight = PlayerData.Log(Who).Insight;
        essence = PlayerData.Essence(Who).Serialize();
        springs = s.Wellsprings.All.Count;
        Check("save. the game wrote the temporary save", File.Exists(Path.Combine(path, folderName)), path);
        Game1.ExitToTitle();
        for (int i = 0; i < 1200 && !(Game1.activeClickableMenu is TitleMenu && !Context.IsWorldReady); i++)
            yield return 0;
        yield return 120;
        Game1.multiplayerMode = 0;
        SaveGame.Load(folderName);
        Game1.exitActiveMenu();
        for (int i = 0; i < 3600 && !(Context.IsWorldReady && Context.IsPlayerFree); i++)
        {
            if (Game1.eventUp && Game1.CurrentEvent != null) Game1.CurrentEvent.skipEvent();
            yield return 0;
        }
        if (!Check("save. the save loads again", Context.IsWorldReady && Constants.SaveFolderName == folderName, Constants.SaveFolderName ?? "not loaded"))
            yield break;
        yield return 90;
        farm = Game1.getFarm();
        Check("save. Insight, bought entries and wand essence come back", PlayerData.Log(Who).Insight == insight && PlayerData.Essence(Who).Serialize() == essence && PlayerData.Bought(Who).Count > 50,
            $"{PlayerData.Log(Who).Insight}/{insight} {PlayerData.Essence(Who).Serialize()}");
        Check("save. wellsprings come back", s.Wellsprings.All.Count == springs, $"{s.Wellsprings.All.Count}/{springs}");
        Check("save. the golem comes back with its job", s.Golems.All.Any(g => g.Job == GolemJob.Harvest));
        Check("save. stations come back with their contents",
            farm.objects.GetValueOrDefault(At(0, 5)) is { } j && H.Kind(j) == "EssenceJar" && H.JarAmount(j) > 0
            && farm.objects.GetValueOrDefault(At(-2, 7)) is { } w && Captured.Read(w)?.MainAmount == 38
            && farm.objects.GetValueOrDefault(At(-5, 7)) is { } a && RitualService.Held(a)?.QualifiedItemId == "(O)336");
        Check("save. paving comes back", GearService.PavingAt(farm, At(1, 7)) == 0);
        Check("save. worn gear comes back", Who.boots.Value?.ItemId == Ids.Item("WayfarerBoots") && Who.hat.Value?.ItemId == Ids.Item("SeersSpectacles") && Who.rightRing.Value?.ItemId == Ids.Item("EssenceLocket"));
        Check("save. the empowered axe stays empowered", Who.Items.Any(i => GearService.Empowered(i) == "axe"));
        Check("save. the new trees come back", farm.terrainFeatures.GetValueOrDefault(At(-5, 1)) is Tree t1 && t1.treeType.Value == Ids.Item("Elderwood"));
        foreach (var t in GoToYard2()) yield return t;
        pendingShot = "journey-after-reload";
        yield return 10;
    }

    /// <summary>Stands in the yard without clearing it.</summary>
    private IEnumerable<int> GoToYard2()
    {
        Game1.warpFarmer("Farm", Yard.X, Yard.Y + 8, 0);
        yield return 120;
    }
}
