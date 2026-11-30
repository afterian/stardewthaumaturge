using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewValley;

namespace StardewThaumaturge.Stations;

/// <summary>
/// The storm of a ritual: while the altar works, a ring of dark essence cloud rolls in from far out and
/// circles the whole ritual, the sky darkens and lightning flashes; when it ends the clouds roll back out.
/// Drawn with the wellspring swirl art, much bigger, until the storm gets its own sheet (art list).
/// </summary>
internal sealed class RitualStorm
{
    private GameLocation? location;
    private Vector2 tile;
    private float level;          // 0 clear sky, 1 full storm
    private double nextBolt = 2;
    private float flash;

    /// <summary>One tick: rolls in while a ritual runs at this altar, back out when it stops.</summary>
    public void Update(GameLocation? running, Vector2 at)
    {
        if (running != null)
        {
            location = running;
            tile = at;
        }
        float target = running != null ? 1f : 0f;
        level = MathHelper.Clamp(level + Math.Sign(target - level) / 90f, 0f, 1f);   // 1.5 s each way
        flash = Math.Max(0, flash - 1 / 20f);
        if (level < 0.8f || location != Game1.currentLocation)
            return;
        nextBolt -= 1 / 60.0;
        if (nextBolt <= 0)
        {
            nextBolt = 2.5 + Game1.random.NextDouble() * 3;
            flash = 1f;
            Game1.playSound(Game1.random.NextDouble() < 0.5 ? "thunder" : "thunder_small");
        }
    }

    public void Draw(SpriteBatch b)
    {
        if (level <= 0 || location != Game1.currentLocation)
            return;
        double ms = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;
        float ease = level * level * (3 - 2 * level);
        var centre = Game1.GlobalToLocal(Game1.viewport, tile * 64 + new Vector2(32, 0));

        // The sky darkens.
        var screen = new Rectangle(0, 0, Game1.viewport.Width, Game1.viewport.Height);
        b.Draw(Game1.staminaRect, screen, new Color(20, 14, 40) * (0.38f * ease));

        var sheet = Textures.Get(ArtCatalog.Wellspring);
        var origin = new Vector2(16, 16);
        var essence = Textures.EssenceColour;
        var cloud = Color.Lerp(new Color(52, 44, 78), essence, 0.25f);

        // A slow giant swirl over the whole ritual, faint, like a wellspring seen from far above.
        int big = (int)(ms / 160) % 8;
        b.Draw(sheet, centre, new Rectangle(big * 32, 64, 32, 32), essence * (0.18f * ease), (float)(ms / 4000), origin, 26f * ease, SpriteEffects.None, 1f);

        // Two rings of cloud: falling in from far out to just past the pedestals, turning opposite ways.
        Ring(b, sheet, centre, ms, ease, count: 22, radius: 504, spin: 1 / 5000.0, scale: 6.5f, cloud * 0.8f, 0);
        Ring(b, sheet, centre, ms, ease, count: 16, radius: 395, spin: -1 / 3500.0, scale: 4.5f, Color.Lerp(cloud, essence, 0.5f) * 0.6f, 3);

        // Lightning: the cloud lights up for a moment.
        if (flash > 0)
            b.Draw(Game1.staminaRect, screen, Color.White * (0.35f * flash * ease));
    }

    private static void Ring(SpriteBatch b, Texture2D sheet, Vector2 centre, double ms, float ease, int count, float radius, double spin, float scale, Color colour, int offset)
    {
        float r = MathHelper.Lerp(radius * 4, radius, ease);   // rolls in from four times as far
        for (int i = 0; i < count; i++)
        {
            double angle = i * Math.PI * 2 / count + ms * spin;
            float wobble = (float)Math.Sin(ms / 700 + i * 1.7) * 18;
            var at = centre + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle) * 0.75f) * (r + wobble);
            int frame = (int)(ms / 130 + i + offset) % 8;
            var source = new Rectangle(frame * 32, 64, 32, 32);
            b.Draw(sheet, at, source, colour * ease, (float)angle, new Vector2(16, 16), scale, i % 2 == 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 1f);
        }
    }
}
