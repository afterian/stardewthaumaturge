using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewThaumaturge.Content;
using StardewValley;
using StardewValley.TerrainFeatures;
using H = StardewThaumaturge.Stations.StationHelpers;

namespace StardewThaumaturge.Stations;

/// <summary>
/// The Growth Lamp (user, 2026-12-06): over the 19x19 around it, so one beside a 17x17 Garden Ward covers the
/// whole ward. Each morning every watered crop, sapling and young fruit tree there has an even chance of an
/// extra day's growth. Little fairy lights drift up from what it is helping.
/// </summary>
internal static class GrowthLamp
{
    public const string Name = "GrowthLamp";
    public const int Reach = 9;          // 19x19
    public const double Chance = 0.5;

    /// <summary>Host, each morning: the extra day of growth.</summary>
    public static void Morning(GameLocation location, Vector2 lamp)
    {
        foreach (var (tile, feature) in Around(location, lamp))
        {
            if (Game1.random.NextDouble() >= Chance)
                continue;
            switch (feature)
            {
                case HoeDirt { crop: { } crop } dirt when dirt.state.Value == HoeDirt.watered:
                    crop.newDay(HoeDirt.watered);
                    break;
                case FruitTree fruit when fruit.daysUntilMature.Value > 0:
                    fruit.daysUntilMature.Value = Math.Max(0, fruit.daysUntilMature.Value - 1);
                    fruit.growthStage.Value = FruitTree.DaysUntilMatureToGrowthStage(fruit.daysUntilMature.Value);
                    break;
                case Tree tree when tree.growthStage.Value < Tree.treeStage && !tree.stump.Value:
                    tree.growthStage.Value++;
                    break;
            }
        }
    }

    /// <summary>The growing things within reach (crops in soil, wild trees, fruit trees).</summary>
    public static IEnumerable<(Vector2 Tile, TerrainFeature Feature)> Around(GameLocation location, Vector2 lamp)
    {
        for (int dx = -Reach; dx <= Reach; dx++)
            for (int dy = -Reach; dy <= Reach; dy++)
            {
                var t = lamp + new Vector2(dx, dy);
                if (location.terrainFeatures.TryGetValue(t, out var f) && (f is HoeDirt { crop: not null } or FruitTree or Tree))
                    yield return (t, f);
            }
    }

    // ---- Fairy lights: a few soft motes rising from the plants it is helping

    private static readonly Dictionary<Vector2, List<Vector2>> plants = new();
    private static int plantsTick = -1;

    public static void Draw(SpriteBatch b)
    {
        if (!Context.IsWorldReady || Game1.currentLocation is not { } location)
            return;
        if (Game1.ticks - plantsTick > 60 || plantsTick < 0)
        {
            plants.Clear();
            plantsTick = Game1.ticks;
            foreach (var (tile, o) in location.objects.Pairs)
                if (H.Kind(o) == Name)
                    plants[tile] = Around(location, tile).Select(p => p.Tile).ToList();
        }
        foreach (var (lamp, tiles) in plants)
            DrawMotes(b, lamp, tiles.Select(t => t * 64 + new Vector2(32, 24)).ToList());
    }

    /// <summary>Soft fairy-light motes drifting up from the given points (world pixels); shared with the Fertility Lamp.</summary>
    public static void DrawMotes(SpriteBatch b, Vector2 lamp, IReadOnlyList<Vector2> from)
    {
        if (from.Count == 0)
            return;
        double ms = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;
        var sparkle = Textures.Get("scan-sparkle");
        int motes = Math.Min(24, 4 + from.Count / 3);
        for (int i = 0; i < motes; i++)
        {
            // Each mote lives 2.4 s, then reappears over another one.
            const double life = 2400;
            double t = ms + i * (life / motes) + lamp.X * 131;
            int cycle = (int)(t / life);
            double k = t % life / life;
            var origin = from[(int)((uint)(cycle * 2654435761u + (uint)i * 40503u) % (uint)from.Count)];
            var start = origin + new Vector2(-16 + (cycle * 37 + i * 11) % 32, 0);
            var at = start + new Vector2((float)Math.Sin(k * Math.PI * 2 + i) * 10, (float)(-70 * k));
            float alpha = (float)Math.Sin(k * Math.PI) * 0.8f;
            var colour = i % 3 == 0 ? new Color(255, 236, 140) : new Color(170, 255, 190);
            b.Draw(sparkle, Game1.GlobalToLocal(Game1.viewport, at), new Rectangle((int)(k * 6) % 6 * 16, 0, 16, 16), colour * alpha, 0f, new Vector2(8, 8), 1.6f, SpriteEffects.None, 1f);
        }
    }
}
