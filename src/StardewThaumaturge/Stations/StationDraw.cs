using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewValley;
using SObject = StardewValley.Object;
using H = StardewThaumaturge.Stations.StationHelpers;

namespace StardewThaumaturge.Stations;

/// <summary>
/// Draws each placed station's moving parts over the game's own drawing: working frames, the liquid and
/// tag in an essence jar, the swirl in a wellspring jar, the full-size altar.
/// </summary>
internal static class StationDraw
{
    private static IMonitor? monitor;
    public static int Drawn { get; private set; }
    public static int Errors { get; private set; }

    public static void Apply(Harmony harmony, IMonitor log)
    {
        monitor = log;
        harmony.Patch(
            AccessTools.Method(typeof(SObject), nameof(SObject.draw), new[] { typeof(SpriteBatch), typeof(int), typeof(int), typeof(float) }),
            postfix: new HarmonyMethod(typeof(StationDraw), nameof(After)));
    }

    private static void After(SObject __instance, SpriteBatch spriteBatch, int x, int y, float alpha)
    {
        try
        {
            if (H.Kind(__instance) is { } kind)
                Draw(spriteBatch, __instance, kind, x, y, alpha);
        }
        catch (Exception ex)
        {
            if (Errors++ == 0)
                monitor?.Log($"Couldn't draw a station: {ex}", LogLevel.Error);
        }
    }

    private static void Draw(SpriteBatch b, SObject o, string kind, int x, int y, float alpha)
    {
        double ms = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;
        var position = Game1.GlobalToLocal(Game1.viewport, new Vector2(x * 64, y * 64 - 64));
        // Just in front of the game's own sprite for a big craftable at this tile.
        float depth = Math.Max(0f, ((y + 1) * 64 - 24) / 10000f) + x * 1E-05f + 0.00002f;

        void Layer(string sheet, Rectangle source, Vector2? offset = null, Color? colour = null, float order = 0)
        {
            b.Draw(Textures.Get(sheet), position + (offset ?? Vector2.Zero), source, (colour ?? Color.White) * alpha, 0f, Vector2.Zero, 4f, SpriteEffects.None, depth + order);
            Drawn++;
        }
        Rectangle Frame(int index) => new(index * 16, 0, 16, 32);

        switch (kind)
        {
            case "Cauldron":
                if (H.Text(o, "Brewing") is { } brewing)
                {
                    bool ready = StationService.IsReady(o);
                    Layer("cauldron", ready ? Frame(3) : Frame(1 + (int)(ms / 300) % 2));   // simmering, then the ready pot
                    if (ready && Catalog.Magic.FirstOrDefault(r => r.Id == brewing) is { } recipe)
                        ReadyBubble(b, position, recipe.Output, ms, alpha, depth);
                }
                break;
            case "GardenWard":
                // The glow inside the glass turns over slowly (frame 0 is the placed sprite itself).
                if (Textures.Get("garden-ward").Width >= 64 && (int)(ms / 260) % 4 is var f and > 0)
                    Layer("garden-ward", Frame(f));
                break;
            case "Distiller":
                if (H.Text(o, "Pending") != null)
                    Layer("distiller", Frame(3));
                else if (H.Text(o, "Input") != null)
                    Layer("distiller", Frame(1 + (int)(ms / 350) % 2));
                break;
            case "SelfStirringCauldron":
                if (H.Text(o, "Recipe") != null)
                    Layer("self-stirring-cauldron", Frame((int)(ms / 250) % 4));
                break;
            case "ArcaneWorkbench":
                if (H.Text(o, "Brewing") is { } making)
                {
                    bool done = StationService.IsReady(o);
                    if (!done && (int)(ms / 250) % 2 == 0)
                        Layer("arcane-workbench", Frame(1));
                    if (done && Catalog.Magic.FirstOrDefault(r => r.Id == making) is { } made)
                        ReadyBubble(b, position, made.Output, ms, alpha, depth);
                }
                else if (Near(o, x, y))
                    Layer("arcane-workbench", Frame(1));
                break;
            case "ChargingPedestal":
                if (Near(o, x, y))
                    Layer("charging-pedestal", Frame(1 + (int)(ms / 300) % 2));
                break;
            case "HungryChest":
                if (Near(o, x, y))
                    Layer("hungry-chest", Frame(1));
                break;
            case "TwinMirror":
                if (Near(o, x, y))
                    Layer("twin-mirrors", Frame(1));
                break;
            case "EssenceJar":
            {
                int amount = H.JarAmount(o);
                if (amount > 0)
                {
                    // Back glass is the base sprite; then liquid, front glass and lid.
                    Layer("essence-jar-fill", Frame(JarRules.FillFrame(amount, (int)(ms / 500) % 2)), colour: Textures.EssenceColour, order: 0.000001f);
                    Layer("essence-jar", Frame(1), order: 0.000002f);
                    Layer("essence-jar", Frame(2), order: 0.000003f);
                }
                break;
            }
            case "WellspringJar":
            {
                if (Captured.Read(o) is { } spring)
                {
                    int set = spring.Type switch { WellspringType.Radiant => 1, WellspringType.Gloom => 2, WellspringType.Hungry => 3, _ => 0 };
                    var colour = spring.Type == WellspringType.Hungry ? Color.White : Textures.Tint(spring.Main);
                    float bob = (float)Math.Sin(ms / 400 + x) * 4;
                    Layer("wellspring-jar-swirls", new Rectangle((set * 4 + (int)(ms / 160) % 4) * 16, 0, 16, 16), new Vector2(0, 8 * 4 + bob), colour, 0.000001f);
                    Layer("wellspring-jar", Frame(1), order: 0.000002f);
                }
                break;
            }
            case "ImbuingAltar":
            {
                // The altar art is 32 x 32: centred on its tile, standing on its base.
                int frame = H.Text(o, "Held") != null ? 1 : 0;
                var at = Game1.GlobalToLocal(Game1.viewport, new Vector2(x * 64 - 32, y * 64 - 64));
                b.Draw(Textures.Get("imbuing-altar"), at, new Rectangle(frame * 32, 0, 32, 32), Color.White * alpha, 0f, Vector2.Zero, 4f, SpriteEffects.None, depth);
                Drawn++;
                break;
            }
            case "ImbuingPedestal":
                if (H.Text(o, "Held") != null)
                    Layer("imbuing-pedestal", Frame(1));
                break;
        }
    }

    /// <summary>The game's "ready" bubble with what was made, like any machine.</summary>
    private static void ReadyBubble(SpriteBatch b, Vector2 position, string output, double ms, float alpha, float depth)
    {
        float lift = (float)Math.Sin(ms / 400) * 4;
        var bubble = position + new Vector2(-8, -52 + lift);
        b.Draw(Game1.mouseCursors, bubble, new Rectangle(141, 465, 20, 24), Color.White * 0.75f * alpha, 0f, Vector2.Zero, 4f, SpriteEffects.None, depth + 0.00005f);
        Output(output).drawInMenu(b, bubble + new Vector2(8, 4), 0.75f, alpha, depth + 0.00006f, StackDrawType.Hide);
        Drawn++;
    }

    private static readonly Dictionary<string, Item> outputs = new();
    private static Item Output(string output) => outputs.TryGetValue(output, out var item) ? item : outputs[output] = ItemRegistry.Create(Ids.Q(output));

    private static bool Near(SObject o, int x, int y) => Vector2.Distance(Game1.player.Tile, new Vector2(x, y)) <= 1.5f;
}
