using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewThaumaturge.Magic;
using StardewValley;
using StardewValley.Menus;

namespace StardewThaumaturge.UI;

/// <summary>
/// The Cauldron and Arcane Workbench: the recipes the player has learned, what each needs, and a
/// button to make it from the inventory and the wand's essence.
/// </summary>
internal sealed class RecipeMenu : IClickableMenu
{
    private const int Rows = 7, CloseId = 100, MakeId = 101, UpId = 102, DownId = 103;

    private readonly ITranslationHelper text;
    private readonly Station station;
    private readonly Action<MagicRecipe>? pick;   // set: choose a recipe (self-stirring cauldron) instead of making it
    private readonly List<MagicRecipe> recipes;
    private readonly List<ClickableComponent> rows = new();
    private ClickableComponent make = null!, up = null!, down = null!;
    private int scroll, selected;
    private string message = "";

    public RecipeMenu(ITranslationHelper text, Station station, Action<MagicRecipe>? pick = null)
        : base((Game1.uiViewport.Width - 900) / 2, (Game1.uiViewport.Height - 600) / 2, 900, 600, true)
    {
        this.text = text;
        this.station = station;
        this.pick = pick;
        recipes = Available(Game1.player, station);
        Layout();
        if (Game1.options.SnappyMenus)
            snapToDefaultClickableComponent();
    }

    public IReadOnlyList<MagicRecipe> Recipes => recipes;

    public static List<MagicRecipe> Available(Farmer who, Station station)
    {
        var bought = PlayerData.Bought(who);
        // Entries that cost nothing (Charcoal) are known from the start.
        var known = Almanac.Entries.Where(e => Almanac.Knows(e, bought)).Select(e => e.Id).ToHashSet();
        return Catalog.Magic.Where(r => r.Station == station && known.Contains(r.Entry)).ToList();
    }

    private void Layout()
    {
        rows.Clear();
        for (int i = 0; i < Rows; i++)
            rows.Add(new ClickableComponent(new Rectangle(xPositionOnScreen + 32, yPositionOnScreen + 96 + i * 64, 380, 60), i.ToString())
            { myID = i, upNeighborID = i == 0 ? UpId : i - 1, downNeighborID = i == Rows - 1 ? DownId : i + 1, rightNeighborID = MakeId });
        make = new ClickableComponent(new Rectangle(xPositionOnScreen + 560, yPositionOnScreen + 500, 200, 64), "make") { myID = MakeId, leftNeighborID = 0, upNeighborID = CloseId };
        up = new ClickableComponent(new Rectangle(xPositionOnScreen + 420, yPositionOnScreen + 96, 44, 48), "up") { myID = UpId, downNeighborID = 0, leftNeighborID = 0 };
        down = new ClickableComponent(new Rectangle(xPositionOnScreen + 420, yPositionOnScreen + 480, 44, 48), "down") { myID = DownId, upNeighborID = Rows - 1, leftNeighborID = Rows - 1 };
        upperRightCloseButton.myID = CloseId;
        upperRightCloseButton.downNeighborID = MakeId;
        upperRightCloseButton.leftNeighborID = 0;
        allClickableComponents = rows.Append(make).Append(up).Append(down).Append(upperRightCloseButton).ToList();
    }

    public override void snapToDefaultClickableComponent()
    {
        currentlySnappedComponent = getComponentWithID(0);
        snapCursorToCurrentSnappedComponent();
    }

    public static string OutputName(string output) => ItemRegistry.GetDataOrErrorItem(Ids.Q(output)).DisplayName;

    private static int Count(Farmer who, string reference) => who.Items.CountId(Ids.Q(reference));

    /// <summary>Whether the player has the items and essence.</summary>
    public static bool CanMake(Farmer who, MagicRecipe recipe)
        => recipe.Inputs.All(i => i.N == 0 ? Count(who, i.Item) > 0 : Count(who, i.Item) >= i.N)
           && PlayerData.Essence(who).Has(recipe.Essence);

    /// <summary>Makes one of the recipe. Inputs with a count of 0 are only needed, not used up.</summary>
    public static bool Make(Farmer who, MagicRecipe recipe)
    {
        if (!CanMake(who, recipe))
            return false;
        var made = ItemRegistry.Create(Ids.Q(recipe.Output), recipe.Count);
        foreach (var input in recipe.Inputs)
            if (input.N > 0)
                who.Items.ReduceId(Ids.Q(input.Item), input.N);
        var bag = PlayerData.Essence(who);
        bag.TrySpend(recipe.Essence);
        PlayerData.SaveEssence(who, bag);
        who.addItemByMenuIfNecessary(made);
        PlayerData.Did(who, recipe.Station == Station.Cauldron ? "cauldron" : "workbench");
        return true;
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        base.receiveLeftClick(x, y, playSound);
        for (int i = 0; i < rows.Count; i++)
        {
            if (rows[i].containsPoint(x, y) && scroll + i < recipes.Count)
            {
                selected = scroll + i;
                message = "";
                Game1.playSound("smallSelect");
                return;
            }
        }
        if (up.containsPoint(x, y)) Scroll(-1);
        else if (down.containsPoint(x, y)) Scroll(1);
        else if (make.containsPoint(x, y) && selected < recipes.Count)
        {
            var recipe = recipes[selected];
            if (pick != null)
            {
                pick(recipe);
                exitThisMenu();
            }
            else if (Make(Game1.player, recipe))
            {
                Game1.playSound("bubbles");
                message = text.Get("recipe.made", new { name = OutputName(recipe.Output) });
            }
            else
            {
                Game1.playSound("cancel");
                message = text.Get("recipe.missing");
            }
        }
    }

    public override void receiveScrollWheelAction(int direction) => Scroll(direction > 0 ? -1 : 1);

    private void Scroll(int by)
    {
        scroll = Math.Clamp(scroll + by, 0, Math.Max(0, recipes.Count - Rows));
        Game1.playSound("shwip");
    }

    public override void draw(SpriteBatch b)
    {
        b.Draw(Game1.fadeToBlackRect, new Rectangle(0, 0, Game1.uiViewport.Width, Game1.uiViewport.Height), Color.Black * 0.5f);
        Game1.drawDialogueBox(xPositionOnScreen, yPositionOnScreen - 64, width, height + 64, false, true);
        string title = text.Get(station == Station.Cauldron ? "item.Cauldron.name" : "item.ArcaneWorkbench.name");
        Utility.drawTextWithShadow(b, title, Game1.dialogueFont, new Vector2(xPositionOnScreen + 48, yPositionOnScreen + 40), Game1.textColor);

        for (int i = 0; i < Rows && scroll + i < recipes.Count; i++)
        {
            var recipe = recipes[scroll + i];
            var row = rows[i].bounds;
            if (scroll + i == selected)
                b.Draw(Game1.staminaRect, row, Color.SaddleBrown * 0.2f);
            var item = ItemRegistry.Create(Ids.Q(recipe.Output));
            item.drawInMenu(b, new Vector2(row.X, row.Y - 2), 0.9f);
            Utility.drawTextWithShadow(b, item.DisplayName, Game1.smallFont, new Vector2(row.X + 72, row.Y + 16),
                CanMake(Game1.player, recipe) ? Game1.textColor : Game1.textColor * 0.5f);
        }
        if (recipes.Count == 0)
            Utility.drawTextWithShadow(b, Game1.parseText(text.Get("recipe.none"), Game1.smallFont, 360), Game1.smallFont, new Vector2(xPositionOnScreen + 48, yPositionOnScreen + 110), Game1.textColor);
        if (recipes.Count > Rows)
        {
            b.Draw(Game1.mouseCursors, up.bounds, new Rectangle(421, 459, 11, 12), Color.White);
            b.Draw(Game1.mouseCursors, down.bounds, new Rectangle(421, 472, 11, 12), Color.White);
        }

        if (selected < recipes.Count)
        {
            var recipe = recipes[selected];
            int x = xPositionOnScreen + 490, y = yPositionOnScreen + 100;
            Utility.drawTextWithShadow(b, OutputName(recipe.Output) + (recipe.Count > 1 ? $" x{recipe.Count}" : ""), Game1.smallFont, new Vector2(x, y), Game1.textColor);
            y += 40;
            foreach (var input in recipe.Inputs)
            {
                var item = ItemRegistry.Create(Ids.Q(input.Item));
                item.drawInMenu(b, new Vector2(x - 8, y - 12), 0.75f);
                int have = Count(Game1.player, input.Item);
                Utility.drawTextWithShadow(b, $"{item.DisplayName}  {have}/{Math.Max(1, input.N)}", Game1.smallFont, new Vector2(x + 56, y + 4),
                    have >= Math.Max(1, input.N) ? Game1.textColor : Color.DarkRed);
                y += 52;
            }
            var bag = PlayerData.Essence(Game1.player);
            if (recipe.Essence > 0)
            {
                b.Draw(Textures.Get(ArtCatalog.EssenceIcon), new Vector2(x, y), null, Color.White, 0f, Vector2.Zero, 2.5f, SpriteEffects.None, 1f);
                Utility.drawTextWithShadow(b, $"{text.Get("essence")}  {bag.Total}/{recipe.Essence}", Game1.smallFont, new Vector2(x + 56, y + 6),
                    bag.Total >= recipe.Essence ? Game1.textColor : Color.DarkRed);
                y += 46;
            }
            if (WandService.Capacity(Game1.player) == 0 && recipe.Essence > 0)
                Utility.drawTextWithShadow(b, text.Get("recipe.need-wand"), Game1.smallFont, new Vector2(x, y), Color.DarkRed);

            drawTextureBox(b, make.bounds.X, make.bounds.Y, make.bounds.Width, make.bounds.Height, Color.White);
            string label = text.Get(pick != null ? "recipe.choose" : "recipe.make");
            var size = Game1.dialogueFont.MeasureString(label);
            Utility.drawTextWithShadow(b, label, Game1.dialogueFont, new Vector2(make.bounds.Center.X - size.X / 2, make.bounds.Center.Y - size.Y / 2), Game1.textColor);
        }
        if (message.Length > 0)
            Utility.drawTextWithShadow(b, message, Game1.smallFont, new Vector2(xPositionOnScreen + 48, yPositionOnScreen + height - 44), Game1.textColor);

        base.draw(b);
        drawMouse(b);
    }
}
