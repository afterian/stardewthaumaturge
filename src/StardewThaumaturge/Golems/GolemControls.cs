using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Objects;

namespace StardewThaumaturge.Golems;

/// <summary>Placing rigs, dressing golems, and the Golem Bell: work areas, chests and picking up.</summary>
internal sealed class GolemControls
{
    private enum Pick { None, Area, Take, Give }

    private readonly IModHelper helper;
    private readonly GolemService golems;
    /// <summary>What the bell is marking; Count is how many Lumber areas this go has marked so far.</summary>
    private (Pick Kind, string Id, int Count) picking;

    public GolemControls(IModHelper helper, GolemService golems)
    {
        this.helper = helper;
        this.golems = golems;
        helper.Events.Display.RenderedWorld += OnRendered;
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => picking = default;
        helper.Events.GameLoop.UpdateTicked += (_, _) =>
        {
            // Putting the bell away finishes marking (a Lumber golem's areas, say), on a gamepad too.
            if (picking.Kind != Pick.None && Context.IsWorldReady && Ids.NameOf(Game1.player.CurrentItem) != "GolemBell")
                FinishAreas();
        };
    }

    /// <summary>Ends marking; after Lumber areas, says how many it has.</summary>
    private void FinishAreas()
    {
        if (picking.Kind == Pick.Area && picking.Count > 0)
            Say(helper.Translation.Get("golem.areas-set", new { count = picking.Count }));
        picking = default;
    }

    private string T(string key) => helper.Translation.Get(key);
    private void Say(string message) => Game1.addHUDMessage(new HUDMessage(message, HUDMessage.newQuest_type));

    /// <summary>Handles a press for golems; true if it did something.</summary>
    public bool Press(Farmer who, GameLocation location, Vector2 tile)
    {
        string? held = Ids.NameOf(who.CurrentItem);
        if (picking.Kind != Pick.None)
        {
            if (held != "GolemBell")
            {
                FinishAreas();
                return false;
            }
            // Ringing the golem itself while marking its areas means done.
            if (picking.Kind == Pick.Area && picking.Count > 0 && golems.At(location, tile)?.Id == picking.Id)
            {
                Game1.playSound("junimoMeep1");
                FinishAreas();
                return true;
            }
            Choose(location, tile);
            return true;
        }

        var golem = golems.At(location, tile);
        if (held != null && held.EndsWith("Golem") && golem == null)
        {
            if (!location.CanItemBePlacedHere(tile))
                return false;
            golems.Place(location, tile, Enum.Parse<GolemBody>(held[..^"Golem".Length]));
            who.reduceActiveItemByOne();
            Game1.playSound("junimoMeep1");
            Say(T("golem.placed"));
            return true;
        }
        if (golem == null)
            return false;

        if (held == "GolemBell")
        {
            Game1.playSound("trainWhistle");
            Game1.activeClickableMenu = new GolemMenu(helper.Translation, this, golem);
        }
        else if (held != null && held.EndsWith("Hat") && Enum.TryParse(held[..^"Hat".Length], out GolemJob job))
        {
            if (golem.Job is { } old)
                who.addItemByMenuIfNecessary(ItemRegistry.Create(Ids.QItem(old + "Hat")));
            golem.Job = job;
            golem.Paused = false;
            who.reduceActiveItemByOne();
            golems.Save(golem);
            Game1.playSound("junimoMeep1");
            Say(helper.Translation.Get("golem.job", new { job = T("job." + job) }));
        }
        else if (held != null && Catalog.CosmeticHats.Contains(held))
        {
            if (golem.Hat != null)
                who.addItemByMenuIfNecessary(ItemRegistry.Create(Ids.QItem(golem.Hat)));
            golem.Hat = held;
            who.reduceActiveItemByOne();
            golems.Save(golem);
            Game1.playSound("junimoMeep1");
        }
        else if (held != null && held.EndsWith("Gem") && Enum.TryParse(held[..^"Gem".Length], out GolemUpgrade upgrade))
        {
            if (golem.Upgrades.Count >= GolemRules.Spec(golem.Body).UpgradeSlots || golem.Upgrades.Contains(upgrade))
                Say(T("golem.no-slot"));
            else
            {
                golem.Upgrades.Add(upgrade);
                who.reduceActiveItemByOne();
                golems.Save(golem);
                Game1.playSound("discoverMineral");
            }
        }
        else
        {
            Game1.playSound("junimoMeep1");
            Say(helper.Translation.Get("golem.status", new { body = T($"item.{golem.Body}Golem.name"), job = golem.Job is { } j ? T("job." + j) : T("golem.no-job") }));
        }
        return true;
    }

    private void Choose(GameLocation location, Vector2 tile)
    {
        var golem = golems.All.FirstOrDefault(g => g.Id == picking.Id);
        var kind = picking.Kind;
        int count = picking.Count;
        picking = default;
        if (golem == null || golem.Location != location.NameOrUniqueName)
        {
            Say(T("golem.elsewhere"));
            return;
        }
        if (kind == Pick.Area && golem.Job == GolemJob.Lumber)
        {
            // A Lumber golem gets up to five 9x9 areas. Setting areas again starts afresh: the first ring
            // replaces the old ones, then each ring adds one until five, or the bell is put away.
            if (count == 0)
                golem.Areas = new();
            golem.Areas ??= new();
            golem.Areas.Add(new[] { (int)tile.X, (int)tile.Y });
            golem.AreaX = golem.Areas[0][0];
            golem.AreaY = golem.Areas[0][1];
            golems.Save(golem);
            Game1.playSound("coin");
            count++;
            if (count < GolemRules.MaxLumberAreas)
            {
                picking = (Pick.Area, golem.Id, count);
                Say(helper.Translation.Get("golem.area-marked", new { count, max = GolemRules.MaxLumberAreas }));
            }
            else
                Say(helper.Translation.Get("golem.areas-set", new { count }));
            return;
        }
        if (kind == Pick.Area)
        {
            golem.AreaX = (int)tile.X;
            golem.AreaY = (int)tile.Y;
            golem.Areas = null;
        }
        else
        {
            if (!location.objects.TryGetValue(tile, out var o) || o is not Chest)
            {
                Say(T("golem.not-chest"));
                return;
            }
            if (kind == Pick.Take) golem.Take = new[] { (int)tile.X, (int)tile.Y };
            else golem.Give = new[] { (int)tile.X, (int)tile.Y };
        }
        golems.Save(golem);
        Game1.playSound("coin");
        Say(T("golem.marked"));
    }

    public void BeginPick(string golemId, string kind)
    {
        picking = (Enum.Parse<Pick>(kind), golemId, 0);
        bool lumber = kind == "Area" && golems.All.FirstOrDefault(g => g.Id == golemId)?.Job == GolemJob.Lumber;
        Say(lumber ? helper.Translation.Get("golem.pick-area-lumber", new { max = GolemRules.MaxLumberAreas }) : T("golem.pick-" + kind.ToLowerInvariant()));
    }

    public void Pause(Golem golem)
    {
        golem.Paused = !golem.Paused;
        golems.Save(golem);
    }

    public void PickUp(Golem golem)
    {
        foreach (var item in golems.PickUp(golem))
            Game1.player.addItemByMenuIfNecessary(item);
        Game1.playSound("junimoMeep1");
    }

    /// <summary>While the bell is held: each golem's home, area and chest marks.</summary>
    private void OnRendered(object? sender, RenderedWorldEventArgs e)
    {
        if (!Context.IsWorldReady || Ids.NameOf(Game1.player.CurrentItem) != "GolemBell")
            return;
        var sheet = Textures.Get("golem-markers");
        void Mark(int x, int y, int frame)
            => e.SpriteBatch.Draw(sheet, Game1.GlobalToLocal(Game1.viewport, new Vector2(x * 64 + 14, y * 64 + 14)), new Rectangle(frame * 9, 0, 9, 9), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 1f);

        foreach (var g in golems.All.Where(g => g.Location == Game1.currentLocation.NameOrUniqueName))
        {
            int radius = g.Radius ?? GolemRules.Radius(g.Job, g.Upgrades);
            int size = (radius * 2 + 1) * 64;
            foreach (var (ax, ay) in GolemService.Centres(g))
            {
                var corner = Game1.GlobalToLocal(Game1.viewport, new Vector2((ax - radius) * 64, (ay - radius) * 64));
                e.SpriteBatch.Draw(Game1.staminaRect, new Rectangle((int)corner.X, (int)corner.Y, size, size), Color.Gold * 0.07f);
                Mark(ax, ay, 1);
            }
            Mark(g.HomeX, g.HomeY, 0);
            if (g.Take != null) Mark(g.Take[0], g.Take[1], 2);
            if (g.Give != null) Mark(g.Give[0], g.Give[1], 3);
            Mark(g.X, g.Y - 2, g.Job == null || g.Paused ? 5 : g.Carried.Count >= GolemRules.Carry(g.Body, g.Upgrades) ? 6 : 1);
        }
    }

    /// <summary>The bell's menu for one golem.</summary>
    private sealed class GolemMenu : IClickableMenu
    {
        private readonly ITranslationHelper text;
        private readonly GolemControls controls;
        private readonly Golem golem;
        private readonly List<ClickableComponent> buttons = new();

        public GolemMenu(ITranslationHelper text, GolemControls controls, Golem golem)
            : base((Game1.uiViewport.Width - 560) / 2, (Game1.uiViewport.Height - 520) / 2, 560, 520, true)
        {
            this.text = text;
            this.controls = controls;
            this.golem = golem;
            var ids = new[] { "Area", "Take", "Give", "Pause", "PickUp" };
            for (int i = 0; i < ids.Length; i++)
                buttons.Add(new ClickableComponent(new Rectangle(xPositionOnScreen + 80, yPositionOnScreen + 170 + i * 64, 400, 56), ids[i])
                { myID = i, upNeighborID = i - 1, downNeighborID = i + 1 == ids.Length ? -1 : i + 1 });
            allClickableComponents = buttons.Append(upperRightCloseButton).ToList();
            if (Game1.options.SnappyMenus)
            {
                currentlySnappedComponent = buttons[0];
                snapCursorToCurrentSnappedComponent();
            }
        }

        public override void receiveLeftClick(int x, int y, bool playSound = true)
        {
            base.receiveLeftClick(x, y, playSound);
            var button = buttons.FirstOrDefault(b => b.containsPoint(x, y));
            if (button == null)
                return;
            Game1.playSound("smallSelect");
            if (button.name == "Pause")
            {
                controls.Pause(golem);
                return;
            }
            exitThisMenuNoSound();
            if (button.name == "PickUp")
                controls.PickUp(golem);
            else
                controls.BeginPick(golem.Id, button.name);
        }

        public override void draw(SpriteBatch b)
        {
            b.Draw(Game1.fadeToBlackRect, new Rectangle(0, 0, Game1.uiViewport.Width, Game1.uiViewport.Height), Color.Black * 0.4f);
            Game1.drawDialogueBox(xPositionOnScreen, yPositionOnScreen, width, height, false, true);
            string body = text.Get($"item.{golem.Body}Golem.name");
            string job = golem.Job is { } j ? text.Get("job." + j) : text.Get("golem.no-job");
            Utility.drawTextWithShadow(b, $"{body}: {job}", Game1.smallFont, new Vector2(xPositionOnScreen + 56, yPositionOnScreen + 108), Game1.textColor);
            foreach (var button in buttons)
            {
                drawTextureBox(b, button.bounds.X, button.bounds.Y, button.bounds.Width, button.bounds.Height, Color.White);
                string label = button.name == "Pause" && golem.Paused ? text.Get("golem.button-resume") : text.Get("golem.button-" + button.name.ToLowerInvariant());
                var size = Game1.smallFont.MeasureString(label);
                Utility.drawTextWithShadow(b, label, Game1.smallFont, new Vector2(button.bounds.Center.X - size.X / 2, button.bounds.Center.Y - size.Y / 2), Game1.textColor);
            }
            base.draw(b);
            drawMouse(b);
        }
    }
}
