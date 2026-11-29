using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewThaumaturge.Core;
using StardewThaumaturge.Wellsprings;
using StardewValley;
using StardewValley.Characters;
using StardewValley.Monsters;
using StardewValley.TerrainFeatures;
using SObject = StardewValley.Object;

namespace StardewThaumaturge.Scanning;

/// <summary>Something under the scanner: what it is called, how it is remembered, and where it is drawn.</summary>
internal sealed record ScanTarget(string Key, string Name, ScanGroup Group, Rectangle Bounds)
{
    public Vector2 Centre => new(Bounds.Center.X, Bounds.Center.Y);
}

/// <summary>Works out what is at a world position. The first match wins: wellsprings, creatures, then things.</summary>
internal sealed class ScanTargets
{
    private readonly ITranslationHelper text;
    private readonly WellspringService wellsprings;

    public ScanTargets(ITranslationHelper text, WellspringService wellsprings)
    {
        this.text = text;
        this.wellsprings = wellsprings;
    }

    private string T(string key) => text.Get(key);

    /// <summary>
    /// What the scanner picks: whatever is right under it, or, when that is only ground or water or
    /// nothing, the nearest thing within about a tile, so aiming needn't be exact.
    /// </summary>
    public ScanTarget? Near(GameLocation location, Vector2 world)
    {
        static bool Scenery(ScanTarget? t) => t == null || t.Key.StartsWith("Water:") || t.Key.StartsWith("Ground:");
        var exact = At(location, world);
        if (!Scenery(exact))
            return exact;
        foreach (float reach in new[] { 40f, 80f })
            for (int step = 0; step < 8; step++)
            {
                double angle = step * Math.PI / 4;
                var found = At(location, world + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * reach);
                if (!Scenery(found))
                    return found;
            }
        return exact;
    }

    public ScanTarget? At(GameLocation location, Vector2 world)
    {
        var tile = new Vector2((int)Math.Floor(world.X / 64), (int)Math.Floor(world.Y / 64));
        var tileRect = new Rectangle((int)tile.X * 64, (int)tile.Y * 64, 64, 64);
        var pixel = new Point((int)world.X, (int)world.Y);

        foreach (var w in wellsprings.In(location))
        {
            var c = WellspringRenderer.WorldCentre(w);
            if (Vector2.Distance(c, world) <= 96)
                return new ScanTarget($"Wellspring:{w.Type}", T("wellspring." + w.Type), ScanGroup.Wonder,
                    new Rectangle((int)c.X - 48, (int)c.Y - 48, 96, 96));
        }

        foreach (var c in location.characters)
        {
            var box = c.GetBoundingBox();
            box = new Rectangle(box.X, box.Y - 64, box.Width, box.Height + 64);
            if (!box.Contains(pixel) || c.IsInvisible)
                continue;
            string kind = c is Monster ? "Monster" : c is Pet ? "Pet" : "NPC";
            string id = c is Pet pet ? pet.petType.Value : c.Name;
            return new ScanTarget($"{kind}:{id}", c.displayName, ScanGroup.Creature, box);
        }

        foreach (var animal in location.animals.Values)
        {
            var box = animal.GetBoundingBox();
            box = new Rectangle(box.X, box.Y - 48, box.Width, box.Height + 48);
            if (box.Contains(pixel))
                return new ScanTarget($"Animal:{animal.type.Value}", animal.displayType, ScanGroup.Creature, box);
        }

        // A tall object (machine, sprinkler) also covers the tile above its own.
        foreach (var at in new[] { tile, tile + new Vector2(0, 1) })
        {
            if (location.objects.TryGetValue(at, out SObject obj) && (at == tile || obj.bigCraftable.Value))
            {
                var bounds = new Rectangle((int)at.X * 64, (int)at.Y * 64 - (obj.bigCraftable.Value ? 64 : 0), 64, obj.bigCraftable.Value ? 128 : 64);
                var group = obj.bigCraftable.Value || obj.Category == SObject.GemCategory || obj.Category == SObject.FishCategory || obj.Type == "Arch"
                    ? ScanGroup.Valley : ScanGroup.Everyday;
                return new ScanTarget(obj.QualifiedItemId, obj.DisplayName, group, bounds);
            }
        }

        foreach (var furniture in location.furniture)
        {
            if (furniture.boundingBox.Value.Contains(pixel))
                return new ScanTarget(furniture.QualifiedItemId, furniture.DisplayName, ScanGroup.Everyday, furniture.boundingBox.Value);
        }

        var building = location.getBuildingAt(tile);
        if (building != null)
        {
            var bounds = new Rectangle(building.tileX.Value * 64, building.tileY.Value * 64, building.tilesWide.Value * 64, building.tilesHigh.Value * 64);
            return new ScanTarget($"Building:{building.buildingType.Value}", building.buildingType.Value, ScanGroup.Valley, bounds);
        }

        foreach (var clump in location.resourceClumps)
        {
            if (clump.getBoundingBox().Contains(pixel))
                return new ScanTarget($"Clump:{clump.parentSheetIndex.Value}", T("scan.clump"), ScanGroup.Valley, clump.getBoundingBox());
        }

        if (location.terrainFeatures.TryGetValue(tile, out TerrainFeature feature))
        {
            switch (feature)
            {
                case Tree tree:
                    return new ScanTarget($"Tree:{tree.treeType.Value}", T("scan.tree"), ScanGroup.Valley, tileRect);
                case FruitTree fruit:
                    return new ScanTarget($"FruitTree:{fruit.treeId.Value}", T("scan.fruit-tree"), ScanGroup.Valley, tileRect);
                case HoeDirt dirt when dirt.crop?.indexOfHarvest.Value is { Length: > 0 } harvest:
                    return new ScanTarget($"Crop:{harvest}", ItemRegistry.GetDataOrErrorItem("(O)" + harvest).DisplayName, ScanGroup.Everyday, tileRect);
                case HoeDirt:
                    return new ScanTarget("Ground:Tilled", T("scan.tilled"), ScanGroup.Everyday, tileRect);
                case Grass:
                    return new ScanTarget("Ground:Grass", T("scan.grass"), ScanGroup.Everyday, tileRect);
                case Flooring floor:
                    return new ScanTarget($"Floor:{floor.whichFloor.Value}", T("scan.floor"), ScanGroup.Everyday, tileRect);
            }
        }

        // Trees stand taller than their tile.
        for (int up = 1; up <= 3; up++)
        {
            var below = tile + new Vector2(0, up);
            if (location.terrainFeatures.TryGetValue(below, out var tall) && tall is Tree t && t.growthStage.Value >= 5)
                return new ScanTarget($"Tree:{t.treeType.Value}", T("scan.tree"), ScanGroup.Valley, new Rectangle((int)below.X * 64, (int)below.Y * 64, 64, 64));
        }

        if (Decor(location, tile) is { } decor)
            return decor;

        if (location.isWaterTile((int)tile.X, (int)tile.Y))
            return new ScanTarget($"Water:{location.Name}", T("scan.water"), ScanGroup.Everyday, tileRect);

        return null;
    }

    /// <summary>Most furnishings are painted into the map (beds, shelves, stoves, benches, lamps).</summary>
    private const int MaxDecorTiles = 16;

    /// <summary>
    /// A furnishing drawn into the map: the small cluster of tiles under the scanner on the Front or
    /// Buildings layer. Walls, cliffs and roofs are far bigger, so they don't count. The same piece
    /// (by its art) counts once, wherever it stands.
    /// </summary>
    private ScanTarget? Decor(GameLocation location, Vector2 tile)
    {
        foreach (string layerId in new[] { "Front", "Buildings" })
        {
            var layer = location.map?.GetLayer(layerId);
            if (layer == null)
                continue;
            int x0 = (int)tile.X, y0 = (int)tile.Y;
            if (x0 < 0 || y0 < 0 || x0 >= layer.LayerWidth || y0 >= layer.LayerHeight || layer.Tiles[x0, y0] is not { } start)
                continue;
            var sheet = start.TileSheet;
            var seen = new HashSet<(int, int)> { (x0, y0) };
            var queue = new Queue<(int X, int Y)>();
            queue.Enqueue((x0, y0));
            bool tooBig = false;
            while (queue.Count > 0 && !tooBig)
            {
                var (x, y) = queue.Dequeue();
                foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                {
                    int nx = x + dx, ny = y + dy;
                    if (nx < 0 || ny < 0 || nx >= layer.LayerWidth || ny >= layer.LayerHeight || seen.Contains((nx, ny)))
                        continue;
                    if (layer.Tiles[nx, ny] is { } t && t.TileSheet == sheet)
                    {
                        seen.Add((nx, ny));
                        queue.Enqueue((nx, ny));
                        if (seen.Count > MaxDecorTiles)
                        {
                            tooBig = true;
                            break;
                        }
                    }
                }
            }
            if (tooBig)
                continue;
            int left = seen.Min(p => p.Item1), top = seen.Min(p => p.Item2);
            int right = seen.Max(p => p.Item1), bottom = seen.Max(p => p.Item2);
            var anchor = seen.Where(p => p.Item2 == top).OrderBy(p => p.Item1).First();
            int art = layer.Tiles[anchor.Item1, anchor.Item2].TileIndex;
            string place = location.DisplayName ?? location.Name;
            return new ScanTarget($"Decor:{sheet.Id}:{art}:{seen.Count}", text.Get("scan.decor", new { place }), ScanGroup.Everyday,
                new Rectangle(left * 64, top * 64, (right - left + 1) * 64, (bottom - top + 1) * 64));
        }
        return null;
    }
}
