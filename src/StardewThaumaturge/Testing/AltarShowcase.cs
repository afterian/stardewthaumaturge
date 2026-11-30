using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewThaumaturge.Core;
using StardewThaumaturge.Stations;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Objects;
using H = StardewThaumaturge.Stations.StationHelpers;

namespace StardewThaumaturge.Testing;

/// <summary>
/// The Imbuing Altar showcase (deploy\selftest.ps1 -AltarShowcase): a ritual room on the farm with the
/// altar and its four pedestals, full essence jars, decor to steady it, a chest of every ritual's
/// ingredients and tools, a full wand and the whole Almanac learned. The game stays open to play rituals.
/// The farm gets a new id first, so a sleep saves elsewhere; the loaded save is never written.
/// </summary>
internal sealed partial class SelfTest
{
    private Vector2 altarAt;

    private IEnumerable<int> AltarShowcase()
    {
        Game1.uniqueIDForThisGame = 997_000_000UL + (ulong)Random.Shared.Next(0, 999_999);
        report.AppendLine($"       altar showcase saves (if you sleep) into {Constants.SaveFolderName}");
        var farm = Game1.getFarm();
        if (Game1.currentLocation != farm)
        {
            Game1.warpFarmer("Farm", Yard.X, Yard.Y, 2);
            yield return 120;
        }
        Game1.timeOfDay = 900;
        Game1.isRaining = Game1.isLightning = false;
        foreach (var t in GoToYard()) yield return t;

        // Everything learned, a Moonwood Wand full of essence.
        Learn();
        s.Config().ChapterGates = false;   // every chapter open, whatever this farm's progress (not saved to config)
        s.Content.LearnRecipes(Who);
        Who.addItemByMenuIfNecessary(ItemRegistry.Create(Ids.QItem("MoonwoodWand")));
        if (!Who.Items.Any(i => i?.QualifiedItemId == Ids.QAlmanac))
            Who.addItemByMenuIfNecessary(ItemRegistry.Create(Ids.QAlmanac));
        if (!Who.Items.Any(i => i?.QualifiedItemId == Ids.QLens))
            Who.addItemByMenuIfNecessary(ItemRegistry.Create(Ids.QLens));
        FillWand(300);

        // The altar, two tiles from each pedestal.
        altarAt = At(0, 2);
        Place("ImbuingAltar", altarAt);
        foreach (var c in RitualService.Corners)
            Place("ImbuingPedestal", altarAt + c);

        // A floor of ritual stones round it.
        for (int dx = -3; dx <= 3; dx++)
            for (int dy = -3; dy <= 3; dy++)
                StardewThaumaturge.Magic.GearService.Lay(farm, altarAt + new Vector2(dx, dy), 2);

        // A shelf of full jars behind it, and decor all round so rituals hold steady.
        for (int i = 0; i < 6; i++)
            H.SetJar(Place("EssenceJar", At(-5 + i * 2, -2)), JarRules.Capacity);
        foreach (var (name, x, y) in new[] { ("ArcaneLamp", -4, 0), ("ArcaneLamp", 4, 0), ("Witchlight", -4, 4), ("Witchlight", 4, 4), ("GrowthLamp", -5, 2), ("FertilityLamp", 5, 2) })
            Place(name, At(x, y));
        Place("ChargingPedestal", At(6, -2));

        // Every ritual's ingredients, five times over, and something to improve.
        var chest = new Chest(true, At(-1, 6));
        var items = Catalog.Rituals.SelectMany(r => r.Pedestals.Append(r.Center)).Where(p => !p.Contains(':') || p.StartsWith("M:"))
            .GroupBy(p => p).Select(g => ItemRegistry.Create(Ids.Q(g.Key), Math.Min(999, g.Count() * 5)));
        foreach (var item in items)
            chest.addItem(item);
        foreach (string tool in new[] { "(T)IridiumAxe", "(T)IridiumPickaxe", "(T)IridiumHoe", "(T)IridiumWateringCan", "(W)4", "(W)4", "(B)504", "(B)504", "(B)504", "(O)529" })
            chest.addItem(ItemRegistry.Create(tool));
        farm.objects[chest.TileLocation] = chest;
        var spare = new Chest(true, At(1, 6));
        foreach (string extra in new[] { "M:ArcaneAlloy", "M:WovenCloth", "M:EssenceCrystal", "M:ElderwoodWood", "M:MoonwoodWood", "337", "336", "72", "766", "M:RitualPaving" })
            spare.addItem(ItemRegistry.Create(Ids.Q(extra), 30));
        farm.objects[spare.TileLocation] = spare;

        Check("the ritual room is set up", farm.objects.ContainsKey(altarAt) && RitualService.Corners.All(c => farm.objects.ContainsKey(altarAt + c)));
        s.Helper.Events.Display.RenderedHud += (_, e) => DrawAltarLabel(e.SpriteBatch);
        s.Helper.Events.GameLoop.TimeChanged += (_, _) =>
        {
            if (Game1.timeOfDay >= 1800)
                Game1.timeOfDay = 900;
        };
        Who.Position = At(0, 5) * 64;
        Who.faceDirection(0);
        yield return 60;
        pendingShot = "altar-showcase";
        yield return 10;
        Game1.addHUDMessage(new HUDMessage("Imbuing Altar showcase: the chests hold every ritual's ingredients.", HUDMessage.newQuest_type));
        while (true)
            yield return 600;
    }

    /// <summary>The how-to, small in the bottom-right corner of the screen, clear of the altar.</summary>
    private void DrawAltarLabel(SpriteBatch b)
    {
        if (Game1.currentLocation is not Farm || Game1.activeClickableMenu != null)
            return;
        var lines = new[]
        {
            "Imbuing Altar",
            "Item on the altar, one ingredient per pedestal,",
            "then tap the altar with your wand.",
            "Left chest: every ritual's ingredients and tools.",
            "Right chest: spares. Rituals are in the Almanac (K).",
        };
        var sizes = lines.Select(l => Game1.smallFont.MeasureString(l)).ToArray();
        int w = (int)sizes.Max(v => v.X) + 32, h = (int)sizes.Sum(v => v.Y) + 24;
        int x = Game1.uiViewport.Width - w - 16, y = Game1.uiViewport.Height - h - 120;
        IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), x, y, w, h, Color.White * 0.9f, 1f, false);
        float ly = y + 12;
        for (int i = 0; i < lines.Length; i++)
        {
            Utility.drawTextWithShadow(b, lines[i], Game1.smallFont, new Vector2(x + 16, ly), i == 0 ? Color.DarkGreen : Game1.textColor);
            ly += sizes[i].Y;
        }
    }
}
