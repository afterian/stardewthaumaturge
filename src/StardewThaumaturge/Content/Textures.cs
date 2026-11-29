using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewThaumaturge.Core;
using StardewValley;

namespace StardewThaumaturge.Content;

/// <summary>The loaded art sheets and the colour each essence tints white art with.</summary>
internal static class Textures
{
    public static Texture2D Get(ArtSheet sheet) => Get(sheet.Name);

    public static Texture2D Get(string sheet) => Game1.content.Load<Texture2D>(Ids.Texture(sheet));

    /// <summary>The colour of essence itself: the liquid in jars, bean pods.</summary>
    public static readonly Color EssenceColour = new(106, 175, 197);

    /// <summary>Wellspring swirl colours from the approved "Wizard's Stillroom" art direction.</summary>
    public static Color Tint(Hue hue) => hue switch
    {
        Hue.Air => new Color(242, 205, 126),
        Hue.Water => new Color(106, 175, 197),
        Hue.Fire => new Color(212, 112, 86),
        Hue.Earth => new Color(134, 162, 107),
        Hue.Light => new Color(244, 223, 158),
        _ => new Color(149, 115, 160),
    };
}
