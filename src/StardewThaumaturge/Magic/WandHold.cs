using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewValley;
using StardewValley.Monsters;

namespace StardewThaumaturge.Magic;

internal enum HoldMode { None, Pending, Drain, Charge }

/// <summary>
/// Holding the wand's button, like the slingshot. A tap swings (the zap or a focus goes with it). Held a
/// moment, the farmer plants their feet: near a wellspring with the left stick at rest they draw from it;
/// otherwise they charge a shot, aim it with the left stick (or the mouse) and fire on release. The aim
/// marker is the scanner's cursor, moved the same way.
/// </summary>
internal sealed class WandHold
{
    public const double HoldAfter = 0.28;
    public const double FullCharge = 1.0;
    private const float AimSpeed = 10 * 64 / 60f;   // pixels a tick at full tilt

    private readonly IModHelper helper;
    private readonly WandService wand;
    private readonly FocusService foci;
    private SButton button;
    private double pressedAt;
    private bool rooted;

    public WandHold(IModHelper helper, WandService wand, FocusService foci)
    {
        this.helper = helper;
        this.wand = wand;
        this.foci = foci;
        helper.Events.GameLoop.UpdateTicked += (_, _) => Tick();
        helper.Events.Display.RenderedWorld += (_, e) => Draw(e.SpriteBatch);
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => Stop();
        helper.Events.Player.Warped += (_, _) => Stop();
    }

    public HoldMode Mode { get; private set; }
    /// <summary>0 to 1: how far the shot has charged.</summary>
    public double Charge { get; private set; }
    /// <summary>The play-test aims here instead of the stick or mouse.</summary>
    public Func<Vector2>? AimOverride { get; set; }

    /// <summary>Where the shot is aimed, world pixels.</summary>
    public Vector2 Reticle { get; private set; }

    private static double Now => Game1.currentGameTime.TotalGameTime.TotalSeconds;

    /// <summary>The use button went down with a wand: a tap, unless it is still held a moment later.</summary>
    public void Press(SButton pressed)
    {
        button = pressed;
        pressedAt = Now;
        Mode = HoldMode.Pending;
    }

    /// <summary>The action button by a wellspring only ever draws.</summary>
    public void StartDrain(SButton pressed)
    {
        button = pressed;
        SetMode(HoldMode.Drain);
    }

    /// <summary>The left stick's tilt (world axes, y down), or null while it rests.</summary>
    public static Vector2? LeftStick()
    {
        if (!Game1.game1.IsActive)
            return null;
        var pad = Microsoft.Xna.Framework.Input.GamePad.GetState(PlayerIndex.One);
        if (!pad.IsConnected || pad.ThumbSticks.Left.Length() < 0.3f)
            return null;
        return new Vector2(pad.ThumbSticks.Left.X, -pad.ThumbSticks.Left.Y);
    }

    private static bool AimingWithMouse => !Game1.options.gamepadControls || Game1.lastCursorMotionWasMouse;

    /// <summary>The hold has lasted: draw if a wellspring is in reach and the stick rests, else charge.</summary>
    public void Begin(Farmer who, WandTier tier, Vector2? stick)
    {
        if (wand.Target(who, tier) != null && stick == null)
            SetMode(HoldMode.Drain);
        else
            StartCharge(who);
    }

    private void StartCharge(Farmer who)
    {
        SetMode(HoldMode.Charge);
        Charge = 0;
        // Start on the nearest monster in range, else a few tiles ahead.
        var from = who.getStandingPosition();
        var monster = who.currentLocation.characters.OfType<Monster>()
            .Where(m => m.Health > 0 && !m.IsInvisible && Vector2.Distance(m.Tile, who.Tile) <= Foci.ZapRange)
            .OrderBy(m => Vector2.Distance(m.Tile, who.Tile)).FirstOrDefault();
        Reticle = monster?.GetBoundingBox().Center.ToVector2() ?? from + Utility.DirectionsTileVectors[who.FacingDirection] * 3 * 64;
        Game1.playSound("slingshot");
    }

    private void SetMode(HoldMode mode)
    {
        Mode = mode;
        wand.DrainHeld = mode == HoldMode.Drain;
        var who = Game1.player;
        if (mode is HoldMode.Drain or HoldMode.Charge)
        {
            helper.Input.Suppress(button);   // no more swings while it is held
            // The tap that began this hold started a swing. Finish it off now: frozen halfway, the game
            // never ends the swing and the farmer stays stuck after letting go.
            if (who.UsingTool)
                who.completelyStopAnimatingOrDoingAction();
            Root(who);
        }
        else if (rooted)
        {
            if (who.UsingTool)
                who.completelyStopAnimatingOrDoingAction();
            who.CanMove = true;
            rooted = false;
        }
    }

    public void Stop() => SetMode(HoldMode.None);

    /// <summary>Feet planted while drawing or charging; the left stick aims instead of walking.</summary>
    private void Root(Farmer who)
    {
        who.Halt();
        who.CanMove = false;
        rooted = true;
    }

    private void Tick()
    {
        if (Mode == HoldMode.None || !Context.IsWorldReady)
            return;
        var who = Game1.player;
        if (WandService.TierOf(who.CurrentItem) is not { } tier || Game1.activeClickableMenu != null || Game1.eventUp)
        {
            Stop();
            return;
        }
        bool held = wand.Held();
        var stick = LeftStick();
        if (Mode is HoldMode.Drain or HoldMode.Charge)
            Root(who);   // a swing that ends would free the feet again
        switch (Mode)
        {
            case HoldMode.Pending:
                if (!held)
                    Mode = HoldMode.None;
                else if (Now - pressedAt >= HoldAfter)
                    Begin(who, tier, AimingWithMouse ? null : stick);
                break;
            case HoldMode.Drain:
                if (!held)
                    Stop();
                else if (stick != null && !AimingWithMouse)
                    StartCharge(who);
                break;
            case HoldMode.Charge:
                if (!held)
                {
                    Release(who, Reticle, Charge);
                    break;
                }
                Charge = Math.Min(1, Charge + 1 / 60.0 / FullCharge);
                if (Charge >= 1 && Charge - 1 / 60.0 / FullCharge < 1)
                    Game1.playSound("crystal");
                var from = who.getStandingPosition();
                var aim = AimOverride != null ? AimOverride()
                    : AimingWithMouse
                    ? new Vector2(Game1.getMouseX(false) + Game1.viewport.X, Game1.getMouseY(false) + Game1.viewport.Y)
                    : Reticle + (stick ?? Vector2.Zero) * AimSpeed;
                var offset = aim - from;
                float limit = Foci.ZapRange * 64;
                if (offset.Length() > limit)
                    offset = Vector2.Normalize(offset) * limit;
                Reticle = from + offset;
                who.faceDirection(Math.Abs(offset.X) > Math.Abs(offset.Y) ? (offset.X > 0 ? 1 : 3) : (offset.Y > 0 ? 2 : 0));
                break;
        }
    }

    /// <summary>Lets go: the chosen focus, or a charged straight bolt, flies at the aim. Then a swing.</summary>
    public void Release(Farmer who, Vector2 at, double charge)
    {
        Stop();
        var direction = at - who.getStandingPosition();
        if (direction == Vector2.Zero)
            direction = Utility.DirectionsTileVectors[who.FacingDirection];
        direction.Normalize();
        bool fired;
        var tile = new Vector2((int)(at.X / 64), (int)(at.Y / 64));
        var chosen = FocusService.Selected(who);
        // The Heartstring only flies at a villager under the marker; otherwise the bolt does.
        if (chosen == Heartstring.Focus && !(Heartstring.Find(who, tile, Foci.Reach(chosen, false)) is { } npc && Vector2.Distance(npc.Tile, tile) <= 1.5f))
            chosen = null;
        if (chosen != null)
            fired = foci.Cast(who, tile);
        else
        {
            fired = foci.PreciseZap(who, direction, (int)(Foci.ZapDamage + (Foci.PreciseDamage * 4 / 3 - Foci.ZapDamage) * charge), ignoreCooldown: true);
            if (!fired)
                foci.NoEssence();
        }
        if (fired)
        {
            try { who.BeginUsingTool(); }
            catch { /* the swing is only for show */ }
        }
    }

    private void Draw(SpriteBatch b)
    {
        if (Mode != HoldMode.Charge || !Context.IsWorldReady)
            return;
        var who = Game1.player;
        var tip = WandService.Tip(who, Reticle);
        double ms = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;
        var sparkle = Textures.Get(ArtCatalog.ScanSparkle);
        // The dotted line drifts out towards the aim.
        float length = Vector2.Distance(tip, Reticle);
        var along = length > 1 ? (Reticle - tip) / length : Vector2.Zero;
        for (float d = (float)(ms / 12 % 48); d < length - 24; d += 48)
            b.Draw(sparkle, Game1.GlobalToLocal(Game1.viewport, tip + along * d), new Rectangle(0, 0, 16, 16),
                Textures.EssenceColour * 0.8f, 0f, new Vector2(8, 8), 1.6f, SpriteEffects.None, 1f);
        // The wand drawn back, its tip glow swelling as it charges.
        if (WandService.TierOf(who.CurrentItem) is { } tier)
            WandService.DrawHeld(b, who, tier, Reticle, Charge >= 1 ? Color.Gold : Textures.EssenceColour, 2.5f + 3f * (float)Charge, (float)Charge);
        // The scanner's cursor marks the aim; gold once fully charged.
        var colour = Charge >= 1 ? Color.Gold : Color.White;
        b.Draw(Textures.Get(ArtCatalog.ScanCursor), Game1.GlobalToLocal(Game1.viewport, Reticle), new Rectangle(0, 0, 16, 16),
            colour, 0f, new Vector2(8, 8), 4f, SpriteEffects.None, 1f);
    }
}
