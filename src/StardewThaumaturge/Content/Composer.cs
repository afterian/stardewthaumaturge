using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewThaumaturge.Core;
using StardewValley;

namespace StardewThaumaturge.Content;

/// <summary>
/// Builds the textures the game needs in its own layouts out of the art exports: layered jar icons,
/// the bean crop rows and the wild tree sheets. Pixels are only rearranged, never redrawn
/// (the bean pods take their essence's colour).
/// </summary>
internal sealed class Composer
{
    private readonly IModHelper helper;

    public Composer(IModHelper helper) => this.helper = helper;

    private sealed class Canvas
    {
        public Canvas(int width, int height) { Width = width; Height = height; Pixels = new Color[width * height]; }
        public int Width { get; }
        public int Height { get; }
        public Color[] Pixels { get; }

        /// <summary>Lays a source rectangle over the canvas (transparent pixels leave what is there).</summary>
        public void Blit(Source source, Rectangle from, int x, int y, Color? tint = null)
        {
            for (int dy = 0; dy < from.Height; dy++)
                for (int dx = 0; dx < from.Width; dx++)
                {
                    int tx = x + dx, ty = y + dy, sx = from.X + dx, sy = from.Y + dy;
                    if (tx < 0 || ty < 0 || tx >= Width || ty >= Height || sx >= source.Width || sy >= source.Height)
                        continue;
                    var pixel = source.Pixels[sy * source.Width + sx];
                    if (pixel.A == 0)
                        continue;
                    if (tint is { } t)
                        pixel = new Color(pixel.R * t.R / 255, pixel.G * t.G / 255, pixel.B * t.B / 255, pixel.A);
                    int keep = 255 - pixel.A;
                    var under = Pixels[ty * Width + tx];
                    Pixels[ty * Width + tx] = keep == 0 ? pixel : new Color(pixel.R + under.R * keep / 255, pixel.G + under.G * keep / 255, pixel.B + under.B * keep / 255, pixel.A + under.A * keep / 255);
                }
        }

        public Texture2D ToTexture()
        {
            var texture = new Texture2D(Game1.graphics.GraphicsDevice, Width, Height);
            texture.SetData(Pixels);
            return texture;
        }
    }

    private sealed record Source(int Width, int Height, Color[] Pixels);

    private Source Load(string sheet)
    {
        var texture = helper.ModContent.Load<Texture2D>($"assets/sprites/{sheet}.png");
        var pixels = new Color[texture.Width * texture.Height];
        texture.GetData(pixels);
        return new Source(texture.Width, texture.Height, pixels);
    }

    private static Rectangle Frame(int index, int w = 16, int h = 32) => new(index * w, 0, w, h);

    /// <summary>The composed texture with this name, or null if the name is a plain export.</summary>
    public Texture2D? Compose(string name)
    {
        switch (name)
        {
            case "icon-essence-jar":
            {
                var jar = Load("essence-jar");
                var c = new Canvas(16, 32);
                for (int i = 0; i < 3; i++) c.Blit(jar, Frame(i), 0, 0);
                return c.ToTexture();
            }
            case "icon-wellspring-jar":
            {
                var jar = Load("wellspring-jar");
                var c = new Canvas(16, 32);
                for (int i = 0; i < 3; i++) c.Blit(jar, Frame(i), 0, 0);
                return c.ToTexture();
            }
            case "icon-witchlight":
            {
                var c = new Canvas(16, 32);
                c.Blit(Load("witchlight"), new Rectangle(0, 0, 16, 16), 0, 14);
                return c.ToTexture();
            }
            case "icon-altar":
            {
                // The altar is 32 x 32; its icon is that at half size, standing on the bottom tile.
                var altar = Load("imbuing-altar");
                var c = new Canvas(16, 32);
                for (int y = 0; y < 16; y++)
                    for (int x = 0; x < 16; x++)
                        c.Pixels[(y + 16) * 16 + x] = altar.Pixels[(y * 2 + 1) * altar.Width + x * 2];
                return c.ToTexture();
            }
            case "ritual-paving":
            {
                // Until the ritual stones are drawn: the warding stone in essence violet, with a small rune at its centre.
                var c = new Canvas(16, 16);
                c.Blit(Load("paving"), new Rectangle(16, 0, 16, 16), 0, 0, new Color(200, 170, 255));
                foreach (var (x, y) in new[] { (7, 5), (8, 5), (6, 7), (9, 7), (7, 9), (8, 9), (7, 7), (8, 7) })
                    c.Pixels[y * 16 + x] = new Color(230, 210, 255);
                return c.ToTexture();
            }
            case "garden-ward":
            {
                // Until the Garden Ward is drawn: the Arcane Lamp in leaf green.
                var c = new Canvas(16, 32);
                c.Blit(Load("arcane-lamp"), new Rectangle(16, 0, 16, 32), 0, 0, new Color(170, 255, 190));
                return c.ToTexture();
            }
            case "icon-golem-core":
            {
                // Until its own icon is drawn: the essence crystal in warm gold, a heart of light.
                var c = new Canvas(16, 16);
                c.Blit(Load("essence-crystal"), new Rectangle(0, 0, 16, 16), 0, 0, new Color(255, 210, 120));
                return c.ToTexture();
            }
            case "icon-heartstring":
            {
                // The focus is the game's own friendship heart, doubled up to item size.
                var cursors = Game1.content.Load<Texture2D>("LooseSprites\\Cursors");
                var heart = new Color[7 * 6];
                cursors.GetData(0, new Rectangle(211, 428, 7, 6), heart, 0, heart.Length);
                var c = new Canvas(16, 16);
                for (int y = 0; y < 12; y++)
                    for (int x = 0; x < 14; x++)
                        c.Pixels[(y + 2) * 16 + x + 1] = heart[y / 2 * 7 + x / 2];
                return c.ToTexture();
            }
            case "icon-trunk":
            {
                var c = new Canvas(16, 16);
                c.Blit(Load("trotting-trunk"), new Rectangle(0, 8, 16, 16), 0, 0);
                return c.ToTexture();
            }
            case "bean-crops":
                return BeanCrops();
        }
        foreach (string kind in new[] { "elderwood", "moonwood" })
            foreach (string season in new[] { "spring", "summer", "fall", "winter" })
                if (name == $"{kind}-{season}")
                    return Tree($"tree-{kind}-{season}");
        return null;
    }

    /// <summary>The essence bean crop in the game's layout (one half of a 256 x 32 line).</summary>
    private Texture2D BeanCrops()
    {
        var crop = Load("bean-crop");
        var pods = Load("bean-crop-pods");
        var c = new Canvas(256, 32);
        // Game frames: seed, seed, sprout, low, tall, ready, ready again, regrowing.
        var order = new[] { 0, 1, 2, 3, 4, 5, 5, 6 };
        for (int i = 0; i < order.Length; i++)
        {
            c.Blit(crop, Frame(order[i]), i * 16, 0);
            if (order[i] == 5)
                c.Blit(pods, Frame(5), i * 16, 0, Textures.EssenceColour);
        }
        return c.ToTexture();
    }

    /// <summary>The art's parts atlas rearranged into the game's wild tree layout.</summary>
    private Texture2D Tree(string sheet)
    {
        var art = Load(sheet);
        var c = new Canvas(144, 160);
        // The game anchors this 48 x 96 piece to the bottom of the tile, over the stump; the art's roots
        // are already at its bottom edge, so it must not be moved.
        var canopy = new Rectangle(0, 0, 48, 96);
        c.Blit(art, canopy, 0, 0);
        c.Blit(art, canopy, 96, 0);                              // mossy copy
        // Lantern fruit is a separate registered sprite, shared by the normal and mossy crowns.
        var ornament = Load(sheet + "-ornament");
        c.Blit(ornament, canopy, 0, 0);
        c.Blit(ornament, canopy, 96, 0);
        var stump = new Rectangle(0, 96, 16, 32);
        c.Blit(art, stump, 32, 96);
        c.Blit(art, stump, 128, 96);
        for (int i = 0; i < 3; i++)
            c.Blit(art, new Rectangle(0, 112, 16, 16), i * 16, 144);
        c.Blit(art, new Rectangle(16, 96, 16, 32), 0, 96);       // young tree
        c.Blit(art, new Rectangle(32, 96, 16, 16), 16, 96);      // falling leaves
        c.Blit(art, new Rectangle(0, 144, 16, 16), 32, 128);     // seed
        c.Blit(art, new Rectangle(16, 144, 16, 16), 0, 128);     // sprout
        c.Blit(art, new Rectangle(32, 144, 16, 16), 16, 128);    // sapling
        return c.ToTexture();
    }
}
