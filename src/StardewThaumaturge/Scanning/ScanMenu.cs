using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewModdingAPI;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewValley;
using StardewValley.Menus;

namespace StardewThaumaturge.Scanning;

/// <summary>
/// Scan mode: a scanner cursor moved like the building cursor (mouse, or the stick on a controller),
/// and the scanning mini game. Being a menu, it holds time still in single player.
/// The cursor and motes are drawn in the world (<see cref="DrawWorld"/>); the text on top.
/// </summary>
internal sealed class ScanMenu : IClickableMenu
{
    private const int PanSpeed = 8;
    private const int PanMargin = 48;

    private readonly ITranslationHelper text;
    private readonly ScanTargets targets;
    private readonly Func<ModConfig> config;

    private ScanTarget? hovered;
    private ScanTarget? locked;
    private double gameTime;
    private double sparkle = -1;
    private Vector2 sparkleAt;
    private string message = "";

    public ScanMenu(ITranslationHelper text, ScanTargets targets, Func<ModConfig> config)
    {
        this.text = text;
        this.targets = targets;
        this.config = config;
        Game1.playSound("bigSelect");
    }

    /// <summary>The running mini game, or null while just looking.</summary>
    public ScanMinigame? Minigame { get; private set; }

    /// <summary>Where the scanner points, in world pixels. The play-test sets <see cref="AimOverride"/>.</summary>
    public Vector2 Cursor => AimOverride ?? new Vector2(Game1.getMouseX(false) + Game1.viewport.X, Game1.getMouseY(false) + Game1.viewport.Y);

    public Vector2? AimOverride { get; set; }

    /// <summary>The point to keep the scanner on during the mini game: the target, drifting.</summary>
    public Vector2 DriftPoint => locked == null ? Cursor
        : locked.Centre + new Vector2((float)Math.Sin(gameTime * 1.4) * 18f, (float)Math.Cos(gameTime * 1.9) * 12f);

    private string T(string key) => text.Get(key);

    public override bool overrideSnappyMenuCursorMovementBan() => true;

    public override void update(GameTime time)
    {
        base.update(time);
        double seconds = time.ElapsedGameTime.TotalSeconds;
        gameTime += seconds;
        if (sparkle >= 0)
            sparkle += seconds;

        if (Minigame != null)
        {
            Minigame.Update(seconds);
            if (Minigame.Finished)
                FinishGame();
            return;
        }

        Pan();
        hovered = targets.Near(Game1.currentLocation, Cursor);
    }

    /// <summary>Move the view when the cursor nears an edge or a movement key is held.</summary>
    private void Pan()
    {
        if (AimOverride != null)
            return;
        var keys = Game1.input.GetKeyboardState();
        int mx = Game1.getMouseX(false), my = Game1.getMouseY(false);
        bool Held(InputButton[] buttons) => buttons.Any(k => keys.IsKeyDown(k.key));
        int dx = mx < PanMargin || Held(Game1.options.moveLeftButton) ? -PanSpeed
               : mx > Game1.viewport.Width - PanMargin || Held(Game1.options.moveRightButton) ? PanSpeed : 0;
        int dy = my < PanMargin || Held(Game1.options.moveUpButton) ? -PanSpeed
               : my > Game1.viewport.Height - PanMargin || Held(Game1.options.moveDownButton) ? PanSpeed : 0;
        if (dx != 0 || dy != 0)
            Game1.panScreen(dx, dy);
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true) => Act();

    /// <summary>The scan button: start on what is under the scanner, or press during the mini game.</summary>
    public void Act()
    {
        if (Minigame != null)
        {
            float aim = Vector2.Distance(Cursor, DriftPoint) / 64f;
            Game1.playSound(Minigame.Press(aim) ? "coin" : "cancel");
            return;
        }

        var target = targets.Near(Game1.currentLocation, Cursor);
        if (target == null)
            return;
        if (PlayerData.Log(Game1.player).Has(target.Key))
        {
            message = text.Get("scan.known", new { name = target.Name });
            Game1.playSound("smallSelect");
            return;
        }

        if (config().SkipScanGame)
        {
            Record(target, clean: false);
            return;
        }

        locked = target;
        Minigame = new ScanMinigame();
        gameTime = 0;
        message = "";
        Game1.playSound("breathin");
    }

    private void FinishGame()
    {
        var game = Minigame!;
        var target = locked!;
        Minigame = null;
        locked = null;
        if (game.Passed)
        {
            Record(target, game.Clean);
        }
        else
        {
            message = T("scan.missed");
            Game1.playSound("cancel");
        }
    }

    private void Record(ScanTarget target, bool clean)
    {
        var log = PlayerData.Log(Game1.player);
        int gain = log.Record(target.Key, target.Group, clean);
        PlayerData.Save(Game1.player, log);
        if (gain == 0)
            return;
        message = text.Get(clean ? "scan.clean" : "scan.success", new { name = target.Name, insight = gain });
        sparkle = 0;
        sparkleAt = target.Centre;
        Game1.playSound("discoverMineral");
    }

    public override void receiveRightClick(int x, int y, bool playSound = true) => Leave();

    public override void receiveKeyPress(Keys key)
    {
        if (key == Keys.Escape || Game1.options.menuButton.Any(b => b.key == key))
            Leave();
    }

    public override void receiveGamePadButton(Buttons b)
    {
        if (b == Buttons.B)
            Leave();
    }

    private void Leave()
    {
        if (Minigame != null)
        {
            Minigame = null;   // stop the game, stay in scan mode
            locked = null;
            return;
        }
        Game1.playSound("bigDeSelect");
        exitThisMenuNoSound();
    }

    /// <summary>World-space drawing, called while this menu is open (RenderedWorld).</summary>
    public void DrawWorld(SpriteBatch b)
    {
        var cursorSheet = Textures.Get(ArtCatalog.ScanCursor);
        Vector2 Local(Vector2 world) => Game1.GlobalToLocal(Game1.viewport, world);

        if (sparkle >= 0 && sparkle < 0.6)
            b.Draw(Textures.Get(ArtCatalog.ScanSparkle), Local(sparkleAt), new Rectangle((int)(sparkle * 10) * 16, 0, 16, 16), Color.White, 0f, new Vector2(8, 8), 6f, SpriteEffects.None, 1f);

        if (Minigame != null && locked != null)
        {
            var sheet = Textures.Get(ArtCatalog.ScanMinigame);
            var point = Local(DriftPoint);
            for (int i = 0; i < 4; i++)
            {
                double a = gameTime * 2 + i * Math.PI / 2;
                var offset = new Vector2((float)Math.Cos(a) * 44, (float)Math.Sin(a * 1.3) * 30);
                var colour = Textures.Tint((Essence)((Math.Abs(locked.Key.GetHashCode()) + i % 2) % 6));
                b.Draw(sheet, point + offset, new Rectangle((6 + i) * 32, 0, 32, 32), colour, 0f, new Vector2(16, 16), 2f, SpriteEffects.None, 1f);
            }
            // The ring closes on the drifting point; press when it is nearly shut.
            float radius = (float)Minigame.RingRadius * 64f;
            var ringColour = Minigame.RingRadius <= ScanMinigame.RingWindow ? Color.Gold : Color.White;
            float ringScale = Math.Max(0.6f, radius / 14f);
            b.Draw(sheet, point + new Vector2(3, 3), new Rectangle(0, 0, 32, 32), Color.Black * 0.7f, 0f, new Vector2(16, 16), ringScale, SpriteEffects.None, 1f);
            b.Draw(sheet, point, new Rectangle(0, 0, 32, 32), ringColour, 0f, new Vector2(16, 16), ringScale, SpriteEffects.None, 1f);
            b.Draw(sheet, point, new Rectangle(0, 0, 32, 32), ringColour, 0f, new Vector2(16, 16), ringScale * 0.96f, SpriteEffects.None, 1f);
            if (Minigame.LastPressHit is bool hit)
                b.Draw(sheet, point + new Vector2(0, -96), new Rectangle((hit ? 10 : 11) * 32, 0, 32, 32), Color.White, 0f, new Vector2(16, 16), 2f, SpriteEffects.None, 1f);
        }

        var log = PlayerData.Log(Game1.player);
        int frame = Minigame != null ? 3 : hovered == null ? 0 : log.Has(hovered.Key) ? 2 : 1;
        if (hovered != null && Minigame == null)
        {
            var bounds = hovered.Bounds;
            var shade = log.Has(hovered.Key) ? Color.Gray * 0.25f : Color.Gold * 0.3f;
            var at = Local(new Vector2(bounds.X, bounds.Y));
            b.Draw(Game1.staminaRect, new Rectangle((int)at.X, (int)at.Y, bounds.Width, bounds.Height), shade);
        }
        b.Draw(cursorSheet, Local(Cursor), new Rectangle(frame * 16, 0, 16, 16), Color.White, 0f, new Vector2(8, 8), 4f, SpriteEffects.None, 1f);
    }

    public override void draw(SpriteBatch b)
    {
        var log = PlayerData.Log(Game1.player);
        var lines = new List<string> { text.Get("scan.insight", new { insight = log.Insight }) };
        if (Minigame != null)
            lines.Add(text.Get("scan.game", new { round = Math.Min(ScanMinigame.Rounds, Minigame.Round + 1), rounds = ScanMinigame.Rounds, hits = Minigame.Hits }));
        else if (hovered != null)
            lines.Add(text.Get(log.Has(hovered.Key) ? "scan.hover-known" : "scan.hover-new", new { name = hovered.Name }));
        else
            lines.Add(T("scan.help"));
        if (message.Length > 0)
            lines.Add(message);

        int width = (int)lines.Max(l => Game1.smallFont.MeasureString(l).X) + 48;
        int height = lines.Count * 36 + 32;
        var origin = new Vector2((Game1.uiViewport.Width - width) / 2, Game1.uiViewport.Height - height - 24);
        drawTextureBox(b, (int)origin.X, (int)origin.Y, width, height, Color.White);
        for (int i = 0; i < lines.Count; i++)
            Utility.drawTextWithShadow(b, lines[i], Game1.smallFont, origin + new Vector2(24, 20 + i * 36), Game1.textColor);
    }
}
