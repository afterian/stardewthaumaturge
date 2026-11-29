using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewThaumaturge.Wellsprings;
using StardewValley;
using StardewValley.Locations;
using SObject = StardewValley.Object;

namespace StardewThaumaturge.Magic;

/// <summary>
/// The wand: holding the use button by a wellspring draws its essence; the essence meter; essence
/// crystals from mine rocks; Lost Pages.
/// </summary>
internal sealed class WandService
{
    private const int CrystalChance = 7;   // percent of mine rocks

    private readonly IModHelper helper;
    private readonly WellspringService wellsprings;
    private readonly Effects effects;
    private readonly Func<ModConfig> config;
    private double pending, insightPending, radiantPending;
    private Wellspring? draining;

    public WandService(IModHelper helper, WellspringService wellsprings, Effects effects, Func<ModConfig> config)
    {
        this.helper = helper;
        this.wellsprings = wellsprings;
        this.effects = effects;
        this.config = config;
        helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        helper.Events.Display.RenderedHud += OnRenderedHud;
        helper.Events.Display.RenderedWorld += (_, e) => { DrawChannel(e.SpriteBatch); DrawAim(e.SpriteBatch); };
        helper.Events.World.ObjectListChanged += OnObjectListChanged;
        helper.Events.Player.InventoryChanged += OnInventoryChanged;
        helper.Events.GameLoop.DayStarted += (_, _) => SpawnLostPage();
    }

    /// <summary>The wellspring being drained right now.</summary>
    public Wellspring? Draining => draining;

    /// <summary>Lets the play-test hold the button down.</summary>
    public bool ForceUse { get; set; }

    public static WandTier? TierOf(Item? item) => Ids.NameOf(item) switch
    {
        "TwigWand" => WandTier.Twig,
        "ElderwoodWand" => WandTier.Elderwood,
        "MoonwoodWand" => WandTier.Moonwood,
        _ => null,
    };

    /// <summary>The best wand the player carries: it sets how much essence they can hold.</summary>
    public static WandTier? Best(Farmer who) => who.Items.Select(TierOf).Where(t => t != null).Max();

    public static int Capacity(Farmer who)
    {
        if (Best(who) is not { } tier)
            return 0;
        bool locket = who.leftRing.Value?.ItemId == Ids.Item("EssenceLocket") || who.rightRing.Value?.ItemId == Ids.Item("EssenceLocket");
        return Wands.Spec(tier).Capacity + (locket ? Wands.LocketBonus : 0);
    }

    /// <summary>The nearest wellspring within the held wand's reach.</summary>
    public Wellspring? Target(Farmer who, WandTier tier)
    {
        int reach = Wands.Spec(tier).Reach;
        return wellsprings.In(who.currentLocation)
            .Select(w => (Spring: w, Distance: Vector2.Distance(who.Tile, new Vector2(w.X, w.Y))))
            .Where(p => p.Distance <= reach + 0.5f)
            .OrderBy(p => p.Distance)
            .Select(p => p.Spring)
            .FirstOrDefault();
    }

    /// <summary>
    /// Whether the use or action button is held. The press that starts drawing is suppressed (so the wand
    /// doesn't swing), and SMAPI then reports that button as up, so suppressed buttons count as held too.
    /// The game's button lists hold only keys and the mouse: the controller's X and A are checked here,
    /// and the pad itself is read as well, so a Steam Deck's Square and Cross always work.
    /// </summary>
    private bool UseHeld()
    {
        if (ForceUse)
            return true;
        var buttons = Game1.options.useToolButton.Concat(Game1.options.actionButton).Select(b => b.ToSButton())
            .Concat(new[] { SButton.ControllerX, SButton.ControllerA });
        if (buttons.Any(b => helper.Input.IsDown(b) || helper.Input.IsSuppressed(b)))
            return true;
        if (!Game1.game1.IsActive)
            return false;
        var pad = Microsoft.Xna.Framework.Input.GamePad.GetState(PlayerIndex.One);
        return pad.IsConnected && (pad.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.X) || pad.IsButtonDown(Microsoft.Xna.Framework.Input.Buttons.A));
    }

    private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
    {
        draining = null;
        if (!Context.IsWorldReady || !config().Enabled || Game1.activeClickableMenu != null || Game1.eventUp)
            return;
        var who = Game1.player;
        if (TierOf(who.CurrentItem) is not { } tier)
            return;
        PlayerData.Did(who, "held-wand");
        if (tier >= WandTier.Elderwood)
            PlayerData.Did(who, "held-elderwood-wand");
        if (!UseHeld() || Target(who, tier) is not { } spring)
            return;

        draining = spring;
        // Channelling: stand still, face the wellspring and hold the wand out to it.
        who.Halt();
        var towards = WellspringRenderer.WorldCentre(spring) - who.getStandingPosition();
        who.faceDirection(Math.Abs(towards.X) > Math.Abs(towards.Y) ? (towards.X > 0 ? 1 : 3) : (towards.Y > 0 ? 2 : 0));
        pending += Wands.DrainPerSecond(tier, PlayerData.Knows(who, "quick-draw")) / 60.0;
        if (e.IsMultipleOf(3))
        {
            // Motes spiral from the wellspring into the wand tip, each on its own twist.
            var from = WellspringRenderer.WorldCentre(spring);
            var to = Tip(who, from);
            var colour = e.IsMultipleOf(6) ? Textures.Tint(spring.Main) : Textures.Tint(spring.Second);
            effects.Add(who.currentLocation, "drain-stream", new Rectangle(0, 0, 16, 16), 6, from, to,
                colour, 2.5f + (float)Game1.random.NextDouble(), 0.14, swirl: 18 + Game1.random.Next(18), phase: Game1.random.NextDouble() * Math.PI * 2);
        }
        if (e.IsMultipleOf(45))
            Game1.playSound("bubbles");
        if (pending < 1)
            return;
        int amount = (int)pending;
        pending -= amount;
        Drain(who, spring, tier, amount);
    }

    /// <summary>
    /// The right stick's direction while it is tilted (world axes, y down), for a precision shot; null when
    /// it rests. Clicking the stick still opens the focus wheel.
    /// </summary>
    public static Vector2? Aim()
    {
        if (!Game1.game1.IsActive)
            return null;
        var pad = Microsoft.Xna.Framework.Input.GamePad.GetState(PlayerIndex.One);
        if (!pad.IsConnected)
            return null;
        var stick = pad.ThumbSticks.Right;
        if (stick.Length() < 0.45f)
            return null;
        return Vector2.Normalize(new Vector2(stick.X, -stick.Y));
    }

    /// <summary>The aiming line: dots out from the wand along the right stick.</summary>
    private void DrawAim(SpriteBatch b)
    {
        if (draining != null || !Context.IsPlayerFree || TierOf(Game1.player.CurrentItem) == null || Aim() is not { } dir)
            return;
        var who = Game1.player;
        var start = Hand(who);
        double ms = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;
        for (int i = 1; i <= Foci.ZapRange; i++)
        {
            var at = start + dir * (i * 64 - (float)(ms / 20 % 64));
            if (Vector2.Distance(at, start) < 40)
                continue;
            float fade = 1f - i / (float)(Foci.ZapRange + 1);
            b.Draw(Textures.Get(ArtCatalog.ScanSparkle), Game1.GlobalToLocal(Game1.viewport, at), new Rectangle(0, 0, 16, 16),
                Textures.EssenceColour * fade, 0f, new Vector2(8, 8), 2f, SpriteEffects.None, 1f);
        }
        who.faceDirection(Math.Abs(dir.X) > Math.Abs(dir.Y) ? (dir.X > 0 ? 1 : 3) : (dir.Y > 0 ? 2 : 0));
    }

    /// <summary>Where the held wand's tip is when it points at <paramref name="target"/> (world pixels).</summary>
    public static Vector2 Tip(Farmer who, Vector2 target)
    {
        var hand = Hand(who);
        var direction = target - hand;
        if (direction == Vector2.Zero)
            direction = new Vector2(0, 1);
        direction.Normalize();
        return hand + direction * 46;
    }

    private static Vector2 Hand(Farmer who) => who.Position + new Vector2(32, -22) + who.FacingDirection switch
    {
        1 => new Vector2(18, 0), 3 => new Vector2(-18, 0), 0 => new Vector2(14, -6), _ => new Vector2(-14, 4),
    };

    /// <summary>While drawing, the wand is held out towards the wellspring with a glow at its tip.</summary>
    private void DrawChannel(SpriteBatch b)
    {
        if (draining is not { } spring || !Context.IsWorldReady || TierOf(Game1.player.CurrentItem) is not { } tier)
            return;
        var who = Game1.player;
        var target = WellspringRenderer.WorldCentre(spring);
        var hand = Hand(who);
        var tip = Tip(who, target);
        var mid = (hand + tip) / 2;
        // The art points up and to the right (45 degrees); turn it to point at the wellspring.
        float angle = (float)Math.Atan2(tip.Y - hand.Y, tip.X - hand.X) + MathHelper.PiOver4;
        double ms = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;
        float bob = (float)Math.Sin(ms / 140) * 2;
        float depth = Math.Max(0f, who.getStandingPosition().Y / 10000f + (who.FacingDirection == 0 ? -0.0001f : 0.0001f));
        b.Draw(Textures.Get(ArtCatalog.Wands), Game1.GlobalToLocal(Game1.viewport, mid + new Vector2(0, bob)), new Rectangle((int)tier * 16, 0, 16, 16),
            Color.White, angle, new Vector2(8, 8), 4f, SpriteEffects.None, depth);
        int glow = (int)(ms / 90) % 6;
        b.Draw(Textures.Get(ArtCatalog.ScanSparkle), Game1.GlobalToLocal(Game1.viewport, tip + new Vector2(0, bob)), new Rectangle(glow * 16, 0, 16, 16),
            Textures.Tint(spring.Main), 0f, new Vector2(8, 8), 3f, SpriteEffects.None, depth + 0.00001f);
    }

    /// <summary>Takes up to <paramref name="amount"/> essence from the wellspring into the player's wand.</summary>
    public void Drain(Farmer who, Wellspring spring, WandTier tier, int amount)
    {
        var bag = PlayerData.Essence(who);
        int capacity = Capacity(who);
        var result = DrainRules.Drain(spring, bag, capacity, amount);
        PlayerData.SaveEssence(who, bag);
        if (!PlayerData.Set(who, Ids.Flags).Contains("drained"))
        {
            // The first essence: say what it is for.
            PlayerData.Did(who, "drained");
            Game1.addHUDMessage(new HUDMessage(helper.Translation.Get("wand.first-essence"), HUDMessage.newQuest_type));
        }

        insightPending += result.Overflow / (double)DrainRules.OverflowPerInsight;
        if (spring.Type == WellspringType.Radiant)
            radiantPending += result.Taken / (double)DrainRules.RadiantPerInsight;
        if (spring.Type == WellspringType.Gloom && Game1.random.NextDouble() < 0.02)
            MurkService.Add(who, 2);
        int insight = (int)insightPending + (int)radiantPending;
        insightPending -= (int)insightPending;
        radiantPending -= (int)radiantPending;
        PlayerData.AddInsight(who, insight);

        wellsprings.Changed(spring);
        if (result.Emptied)
        {
            PlayerData.Did(who, "emptied");
            effects.Add(who.currentLocation, "wellspring-pop", new Rectangle(0, 0, 32, 32), 6,
                WellspringRenderer.WorldCentre(spring), colour: Textures.Tint(spring.Main), scale: 5f);
            Game1.playSound("wand");
            draining = null;
        }
    }

    private void OnRenderedHud(object? sender, RenderedHudEventArgs e)
    {
        if (!Context.IsWorldReady || !config().Enabled || TierOf(Game1.player.CurrentItem) == null || Game1.eventUp)
            return;
        var b = e.SpriteBatch;
        var bag = PlayerData.Essence(Game1.player);
        int capacity = Math.Max(1, Capacity(Game1.player));
        var sheet = Textures.Get(ArtCatalog.EssenceMeter);
        var at = new Vector2(16, 16);
        b.Draw(sheet, at, new Rectangle(0, 0, 8, 48), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 1f);
        int filled = Math.Min(40, (int)Math.Round(40f * bag.Total / capacity));
        if (filled > 0)
            b.Draw(sheet, at + new Vector2(0, (48 - 4 - filled) * 4), new Rectangle(8, 48 - 4 - filled, 8, filled),
                Textures.EssenceColour, 0f, Vector2.Zero, 4f, SpriteEffects.None, 1f);
        b.Draw(Textures.Get(ArtCatalog.EssenceIcon), at + new Vector2(0, 196), null, Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 1f);
        Utility.drawTextWithShadow(b, bag.Total.ToString(), Game1.tinyFont, at + new Vector2(4, 230), Color.White);
    }

    // ---- Essence crystals

    /// <summary>Using a crystal while a wand is carried pours its essence into the wand.</summary>
    public bool UseCrystal(Farmer who, SObject item)
    {
        if (Ids.NameOf(item) != Catalog.Crystal || Best(who) == null)
            return false;
        var bag = PlayerData.Essence(who);
        if (bag.Total >= Capacity(who))
        {
            Game1.playSound("cancel");
            return true;
        }
        bag.Add(10, Capacity(who));
        PlayerData.SaveEssence(who, bag);
        who.reduceActiveItemByOne();
        Game1.playSound("powerup");
        return true;
    }

    private void OnObjectListChanged(object? sender, ObjectListChangedEventArgs e)
    {
        if (!config().Enabled || e.Location is not MineShaft mine || !Context.IsMainPlayer)
            return;
        foreach (var (tile, obj) in e.Removed)
        {
            if (!obj.IsBreakableStone() || Game1.random.Next(100) >= CrystalChance)
                continue;
            Game1.createItemDebris(ItemRegistry.Create(Ids.QItem(Catalog.Crystal)), tile * 64, -1, mine);
        }
    }

    private void OnInventoryChanged(object? sender, InventoryChangedEventArgs e)
    {
        if (!e.IsLocalPlayer)
            return;
        foreach (var item in e.Added)
        {
            string? name = Ids.NameOf(item);
            if (name == Catalog.Crystal)
                PlayerData.Did(e.Player, "found-crystal");
            if (name == "LostPage")
            {
                // Reading a page: it gives Insight and crumbles.
                int gain = 5 * item.Stack;
                PlayerData.AddInsight(e.Player, gain);
                e.Player.removeItemFromInventory(item);
                Game1.addHUDMessage(new HUDMessage(helper.Translation.Get("lost-page.read", new { insight = gain }), HUDMessage.newQuest_type));
            }
        }
    }

    /// <summary>Now and then a Lost Page lies somewhere in the valley.</summary>
    public void SpawnLostPage(bool certain = false)
    {
        if (!Context.IsMainPlayer || !config().Enabled || !certain && Game1.random.NextDouble() > 0.2)
            return;
        var areas = WellspringService.OpenAreas();
        if (areas.Count == 0)
            return;
        var area = areas[Game1.random.Next(areas.Count)];
        var location = Game1.getLocationFromName(area.Locations[Game1.random.Next(area.Locations.Count)]);
        if (location == null)
            return;
        var spots = SpotFinder.Find(location.Name).ToList();
        if (spots.Count == 0)
            return;
        var spot = spots[Game1.random.Next(spots.Count)];
        var page = ItemRegistry.Create<SObject>(Ids.QItem("LostPage"));
        page.IsSpawnedObject = true;
        location.objects.TryAdd(new Vector2(spot.X, spot.Y), page);
    }
}
