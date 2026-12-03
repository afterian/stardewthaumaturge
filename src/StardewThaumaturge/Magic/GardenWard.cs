using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewThaumaturge.Content;
using StardewValley;
using H = StardewThaumaturge.Stations.StationHelpers;

namespace StardewThaumaturge.Magic;

/// <summary>
/// The Garden Ward: a faint bubble over the 17x17 around it. Crops inside stay in season (so they live through
/// the change of season, and keep growing), and crows keep off (the ward is a scarecrow by its context tags).
/// The bubble is drawn from garden-ward-bubble.png when it exists, else as a plain faint ring.
/// </summary>
internal static class GardenWard
{
    public const string Name = "GardenWard";
    public const int Reach = 8;   // tiles each way: 17x17 (doubled 2026-12-03)

    private static IMonitor? monitor;
    private static int cachedTick = -1;
    private static readonly Dictionary<GameLocation, List<Vector2>> wards = new();

    public static void Apply(Harmony harmony, IModHelper helper, IMonitor log)
    {
        monitor = log;
        harmony.Patch(
            AccessTools.Method(typeof(Crop), nameof(Crop.IsInSeason), new[] { typeof(GameLocation) }),
            postfix: new HarmonyMethod(typeof(GardenWard), nameof(AfterIsInSeason)));
        helper.Events.Display.RenderedWorld += (_, e) => Draw(e.SpriteBatch);
    }

    /// <summary>The wards placed in a location (cached for the tick).</summary>
    public static IReadOnlyList<Vector2> In(GameLocation location)
    {
        if (cachedTick != Game1.ticks)
        {
            wards.Clear();
            cachedTick = Game1.ticks;
        }
        if (!wards.TryGetValue(location, out var list))
            wards[location] = list = location.objects.Pairs.Where(p => H.Kind(p.Value) == Name).Select(p => p.Key).ToList();
        return list;
    }

    public static bool Covers(GameLocation location, Vector2 tile)
        => In(location).Any(w => Math.Abs(w.X - tile.X) <= Reach && Math.Abs(w.Y - tile.Y) <= Reach);

    private static void AfterIsInSeason(Crop __instance, GameLocation location, ref bool __result)
    {
        try
        {
            if (!__result && location != null && Covers(location, __instance.tilePosition))
                __result = true;
        }
        catch (Exception ex)
        {
            monitor?.Log($"Garden Ward season check failed: {ex}", LogLevel.Trace);
        }
    }

    /// <summary>Now and then a small glint runs round the rim: one every few seconds, somewhere new each time.</summary>
    private static void Glint(SpriteBatch b, Vector2 tile, Vector2 centre, float radius, double ms)
    {
        if (!Textures.Has("garden-ward-glint"))
            return;
        const double every = 3400, length = 600;
        double t = (ms + tile.X * 977 + tile.Y * 613) % every;
        if (t >= length)
            return;
        int cycle = (int)((ms + tile.X * 977 + tile.Y * 613) / every);
        double angle = cycle * 2.399;   // the golden angle, so it never lands in the same place twice running
        var at = centre + new Vector2((float)Math.Cos(angle) * radius, (float)Math.Sin(angle) * radius * 0.92f);
        int frame = Math.Min(5, (int)(t / (length / 6)));
        b.Draw(Textures.Get("garden-ward-glint"), at, new Rectangle(frame * 16, 0, 16, 16), Color.White * 0.8f, 0f, new Vector2(8, 8), 4f, SpriteEffects.None, 1f);
    }

    /// <summary>The bubble: very faint, a slow shimmer over the area.</summary>
    private static void Draw(SpriteBatch b)
    {
        if (!Context.IsWorldReady || Game1.currentLocation is not { } location || In(location).Count == 0)
            return;
        double ms = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;
        bool art = Textures.Has("garden-ward-bubble");
        foreach (var tile in In(location))
        {
            var centre = Game1.GlobalToLocal(Game1.viewport, tile * 64 + new Vector2(32, 32));
            float size = (Reach * 2 + 1) * 64;
            if (art)
            {
                var sheet = Textures.Get("garden-ward-bubble");
                int frames = Math.Max(1, sheet.Width / sheet.Height);
                int frame = (int)(ms / 600) % frames;
                b.Draw(sheet, centre, new Rectangle(frame * sheet.Height, 0, sheet.Height, sheet.Height), Color.White * 0.9f, 0f,
                    new Vector2(sheet.Height / 2f), size / sheet.Height, SpriteEffects.None, 1f);
                Glint(b, tile, centre, size / 2f, ms);
                continue;
            }
            // Stand-in: the faintest green wash over the area, a soft rim, and a slow glint running round it.
            float rx = size / 2f, ry = size / 2f * 0.92f;
            var tint = new Color(200, 255, 220);
            float breathe = 0.04f + 0.015f * (float)Math.Sin(ms / 1400);
            for (int y = -(int)ry; y < (int)ry; y += 4)
            {
                float half = rx * (float)Math.Sqrt(Math.Max(0, 1 - (y * y) / (ry * ry)));
                b.Draw(Game1.staminaRect, new Rectangle((int)(centre.X - half), (int)centre.Y + y, (int)(half * 2), 4), tint * breathe);
            }
            double glint = ms / 2600 % (Math.PI * 2);
            for (int i = 0; i < 128; i++)
            {
                double a = i * Math.PI * 2 / 128;
                double near = Math.Abs(Math.IEEERemainder(a - glint, Math.PI * 2));
                float alpha = 0.2f + (near < 0.4 ? (float)(0.4 * (1 - near / 0.4)) : 0f);
                var at = centre + new Vector2((float)Math.Cos(a) * rx, (float)Math.Sin(a) * ry);
                b.Draw(Game1.staminaRect, new Rectangle((int)at.X - 3, (int)at.Y - 3, 6, 6), tint * alpha);
            }
        }
    }
}
