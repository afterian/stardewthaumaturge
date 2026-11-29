using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewThaumaturge.Scanning;
using StardewValley;

namespace StardewThaumaturge.Wellsprings;

/// <summary>
/// Draws wellsprings while the Seer's Lens is held (or scan mode is open). Without the lens,
/// nearby ones only give a faint glimmer.
/// </summary>
internal sealed class WellspringRenderer
{
    private const int GlimmerRange = 8;

    private readonly WellspringService service;
    private readonly Func<ModConfig> config;

    public WellspringRenderer(IModHelper helper, WellspringService service, Func<ModConfig> config)
    {
        this.service = service;
        this.config = config;
        helper.Events.Display.RenderedWorld += OnRenderedWorld;
    }

    /// <summary>How many wellsprings were drawn in the last frame (used by the play-test).</summary>
    public int DrawnLastFrame { get; private set; }

    public static bool HoldingLens => Context.IsWorldReady && Game1.player.CurrentItem?.QualifiedItemId == Ids.QLens;

    public static Vector2 WorldCentre(Wellspring w) => new(w.X * 64 + 32, w.Y * 64 + 16);

    private void OnRenderedWorld(object? sender, RenderedWorldEventArgs e)
    {
        DrawnLastFrame = 0;
        if (!Context.IsWorldReady || !config().Enabled || Game1.eventUp)
            return;
        bool revealed = HoldingLens || Magic.GearService.WearingSpectacles || Game1.activeClickableMenu is ScanMenu;
        bool wand = Magic.WandService.TierOf(Game1.player.CurrentItem) != null;
        int glimmerRange = PlayerData.Knows(Game1.player, "glimmer-sense") ? GlimmerRange * 2 : GlimmerRange;
        foreach (var w in service.In(Game1.currentLocation))
        {
            var centre = Game1.GlobalToLocal(Game1.viewport, WorldCentre(w));
            bool onScreen = centre.X > -128 && centre.Y > -128 && centre.X < Game1.viewport.Width + 128 && centre.Y < Game1.viewport.Height + 128;
            if (!onScreen)
                continue;
            // A wand in hand also shows the wellsprings close enough to draw from.
            if (revealed || wand && Vector2.Distance(Game1.player.Tile, new Vector2(w.X, w.Y)) <= 7)
            {
                Draw(e.SpriteBatch, w, centre);
                DrawnLastFrame++;
                if (!Game1.player.modData.ContainsKey(Ids.SeenWellspring))
                    Game1.player.modData[Ids.SeenWellspring] = "1";
            }
            else if (Vector2.Distance(Game1.player.Tile, new Vector2(w.X, w.Y)) <= glimmerRange)
            {
                Glimmer(e.SpriteBatch, w, centre);
            }
        }
    }

    private static void Draw(SpriteBatch b, Wellspring w, Vector2 centre)
    {
        double ms = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;
        centre.Y += (float)Math.Sin(ms / 400 + w.X) * 6f;
        var origin = new Vector2(16, 16);
        var colour = Textures.Tint(w.Main);

        if (w.Type == WellspringType.Hungry)
        {
            int frame = (int)(ms / 160) % 4;
            b.Draw(Textures.Get(ArtCatalog.WellspringHungry), centre, new Rectangle(frame * 32, 0, 32, 32), Color.White, 0f, origin, 2f + (int)w.Size, SpriteEffects.None, 1f);
            return;
        }

        int swirl = (int)(ms / 120 + w.Y) % 8;
        var sheet = Textures.Get(ArtCatalog.Wellspring);
        var source = new Rectangle(swirl * 32, (int)w.Size * 32, 32, 32);
        // A soft pale halo first, so a tinted swirl still stands out on grass and water.
        b.Draw(sheet, centre, source, Color.White * 0.55f, 0f, origin, 4.6f, SpriteEffects.None, 1f);
        b.Draw(sheet, centre, source, Color.Lerp(colour, Color.White, 0.2f), 0f, origin, 4f, SpriteEffects.None, 1f);
        // A smaller counter-swirl in the second essence's colour.
        b.Draw(sheet, centre, new Rectangle((7 - swirl) * 32, 0, 32, 32), Textures.Tint(w.Second) * 0.8f, 0f, origin, 2f, SpriteEffects.FlipHorizontally, 1f);

        int overlay = w.Type switch { WellspringType.Radiant => 0, WellspringType.Gloom => 1, WellspringType.Flickering => 2, _ => -1 };
        if (overlay >= 0)
        {
            float alpha = w.Type == WellspringType.Flickering && (int)(ms / 250) % 3 == 0 ? 0.35f : 1f;
            b.Draw(Textures.Get(ArtCatalog.WellspringTypes), centre, new Rectangle(overlay * 32, 0, 32, 32), Color.White * alpha, 0f, origin, 4f, SpriteEffects.None, 1f);
        }
    }

    private static void Glimmer(SpriteBatch b, Wellspring w, Vector2 centre)
    {
        double ms = Game1.currentGameTime.TotalGameTime.TotalMilliseconds + w.X * 700;
        int cycle = (int)(ms % 2400 / 100);   // sparkles for 0.6s every 2.4s
        if (cycle >= 6)
            return;
        b.Draw(Textures.Get(ArtCatalog.ScanSparkle), centre, new Rectangle(cycle * 16, 0, 16, 16), Textures.Tint(w.Main) * 0.7f, 0f, new Vector2(8, 8), 3f, SpriteEffects.None, 1f);
    }
}
