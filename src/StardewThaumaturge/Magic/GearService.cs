using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Content;
using StardewValley;
using StardewValley.Buffs;
using StardewValley.Mods;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;

namespace StardewThaumaturge.Magic;

/// <summary>
/// Worn magic (boots, ward ring, spectacles), empowered tools from the altar, and the two paving stones.
/// </summary>
internal sealed class GearService
{
    private const string EmpowerKey = Ids.Prefix + "/Empower";
    private const string PavingKey = Ids.Prefix + "/Paving";      // location modData: "x,y,kind;..."
    private const string DeepKey = Ids.Prefix + "/Deep";          // tilled tiles kept wet

    private readonly IModHelper helper;
    private readonly Func<ModConfig> config;

    public GearService(IModHelper helper, Func<ModConfig> config)
    {
        this.helper = helper;
        this.config = config;
        helper.Events.GameLoop.OneSecondUpdateTicked += (_, _) => Wear();
        helper.Events.World.TerrainFeatureListChanged += OnTerrainChanged;
        helper.Events.Input.ButtonReleased += OnReleased;
        helper.Events.Display.RenderedWorld += OnRendered;
        helper.Events.Display.RenderedStep += OnRenderedStep;
        helper.Events.GameLoop.DayStarted += (_, _) => Morning();
    }

    /// <summary>Spectacles show wellsprings while worn.</summary>
    public static bool WearingSpectacles => Game1.player.hat.Value?.ItemId == Ids.Item("SeersSpectacles");

    public static string? Empowered(Item? tool) => tool != null && tool.modData.TryGetValue(EmpowerKey, out var v) ? v : null;

    /// <summary>Applies a ritual's improvement to the tool or weapon on the altar.</summary>
    public static void Improve(Item item, string result)
    {
        if (result.StartsWith("empower:"))
        {
            string kind = result["empower:".Length..];
            item.modData[EmpowerKey] = kind;
            if (kind == "sword" && item is MeleeWeapon sword)
            {
                sword.knockback.Value += 0.6f;
                sword.minDamage.Value += 4;
                sword.maxDamage.Value += 6;
            }
        }
        else if (result == "enchant:keen" && item is MeleeWeapon weapon && !weapon.modData.ContainsKey(Ids.Prefix + "/Keen"))
        {
            weapon.modData[Ids.Prefix + "/Keen"] = "1";
            weapon.critChance.Value += 0.08f;
            weapon.speed.Value += 2;
        }
    }

    private void Wear()
    {
        if (!Context.IsWorldReady || !config().Enabled)
            return;
        var who = Game1.player;
        void Buff(string name, BuffEffects effects)
            => who.applyBuff(new Buff($"{Ids.Prefix}_{name}", duration: 2500, effects: effects) { visible = false });

        if (who.boots.Value?.ItemId == Ids.Item("WayfarerBoots"))
            Buff("Wayfarer", new BuffEffects { Speed = { 1 } });
        if (who.leftRing.Value?.ItemId == Ids.Item("WardRing") || who.rightRing.Value?.ItemId == Ids.Item("WardRing"))
            Buff("Ward", new BuffEffects { Defense = { 3 } });
        if (PavingAt(who.currentLocation, who.Tile) == 0)
            Buff("Paving", new BuffEffects { Speed = { 0.8f } });
    }

    // ---- Empowered tools

    private void OnTerrainChanged(object? sender, TerrainFeatureListChangedEventArgs e)
    {
        if (!config().Enabled)
            return;
        foreach (var (tile, feature) in e.Removed)
        {
            // An empowered axe gathers what a felled tree drops.
            if (feature is Tree && Empowered(Game1.player.CurrentTool) == "axe" && e.Location == Game1.currentLocation)
                DelayedAction.functionAfterDelay(() => Collect(e.Location, tile), 2500);
        }
        foreach (var (_, feature) in e.Added)
            if (feature is Tree t && t.treeType.Value == Ids.Item("Elderwood"))
                PlayerData.Did(Game1.player, "planted-elderwood");
    }

    public static void Collect(GameLocation location, Vector2 tile)
    {
        for (int i = location.debris.Count - 1; i >= 0; i--)
        {
            var d = location.debris[i];
            if (d.item != null && d.Chunks.Count > 0 && Vector2.Distance(d.Chunks[0].position.Value / 64f, tile) <= 7 && Game1.player.addItemToInventoryBool(d.item))
                location.debris.RemoveAt(i);
        }
    }

    private void OnReleased(object? sender, ButtonReleasedEventArgs e)
    {
        if (!Context.IsWorldReady || !config().Enabled || !e.Button.IsUseToolButton())
            return;
        var who = Game1.player;
        string? kind = Empowered(who.CurrentTool);
        if (kind == null)
            return;
        var target = who.GetToolLocation() / 64f;
        var tile = new Vector2((int)target.X, (int)target.Y);
        if (kind == "hoe")
            DelayedAction.functionAfterDelay(() => TillAround(who.currentLocation, tile), 600);
        else if (kind == "can")
            DelayedAction.functionAfterDelay(() => DeepWater(who.currentLocation, tile), 800);
    }

    public static void TillAround(GameLocation location, Vector2 centre)
    {
        for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
            {
                var t = centre + new Vector2(dx, dy);
                if (!location.terrainFeatures.ContainsKey(t))
                    location.makeHoeDirt(t);
            }
    }

    /// <summary>Soil watered with an empowered can stays wet a second day.</summary>
    public static void DeepWater(GameLocation location, Vector2 centre)
    {
        for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
                if (location.terrainFeatures.TryGetValue(centre + new Vector2(dx, dy), out var f) && f is HoeDirt { state.Value: HoeDirt.watered } dirt)
                    dirt.modData[DeepKey] = "1";
    }

    /// <summary>While holding an empowered pickaxe, ore and gem rocks glint.</summary>
    private void OnRendered(object? sender, RenderedWorldEventArgs e)
    {
        if (!Context.IsWorldReady)
            return;
        string? kind = Empowered(Game1.player.CurrentTool);
        if (kind == null)
            return;
        double ms = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;
        if (kind == "pickaxe")
        {
            foreach (var (tile, o) in Game1.currentLocation.objects.Pairs)
            {
                if (!o.IsBreakableStone() || o.ItemId is "343" or "450" or "668" or "670" || Vector2.Distance(tile, Game1.player.Tile) > 9)
                    continue;
                int frame = (int)(ms / 120 + tile.X) % 6;
                e.SpriteBatch.Draw(Textures.Get("scan-sparkle"), Game1.GlobalToLocal(Game1.viewport, tile * 64 + new Vector2(8, 0)), new Rectangle(frame * 16, 0, 16, 16), Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 1f);
            }
        }
        int mark = Array.IndexOf(new[] { "axe", "pickaxe", "hoe", "can", "sword" }, kind);
        if (mark >= 0)
            e.SpriteBatch.Draw(Textures.Get("empower-marks"), Game1.GlobalToLocal(Game1.viewport, Game1.player.Position + new Vector2(14, -150)), new Rectangle(mark * 9, 0, 9, 9), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 1f);
    }

    // ---- Paving: swift (0) and warding (1), on its own floor layer so it never clashes with vanilla paths

    private static Dictionary<(int, int), int> Paving(GameLocation location)
    {
        var result = new Dictionary<(int, int), int>();
        if (location.modData.TryGetValue(PavingKey, out var text))
            foreach (var part in text.Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                var p = part.Split(',');
                result[(int.Parse(p[0]), int.Parse(p[1]))] = int.Parse(p[2]);
            }
        return result;
    }

    private static void SavePaving(GameLocation location, Dictionary<(int, int), int> paving)
        => location.modData[PavingKey] = string.Join(';', paving.Select(p => $"{p.Key.Item1},{p.Key.Item2},{p.Value}"));

    /// <summary>Lays paving of a kind on a tile directly (for the showcase).</summary>
    public static void Lay(GameLocation location, Vector2 tile, int kind)
    {
        var paving = Paving(location);
        paving[((int)tile.X, (int)tile.Y)] = kind;
        SavePaving(location, paving);
    }

    public static int PavingAt(GameLocation location, Vector2 tile)
        => Paving(location).TryGetValue(((int)tile.X, (int)tile.Y), out int kind) ? kind : -1;

    /// <summary>The paving kinds, in the order they are saved: swift 0, warding 1, ritual 2.</summary>
    public static readonly string[] PavingKinds = { "SwiftPaving", "WardingPaving", "RitualPaving" };

    /// <summary>Lays the held paving, or lifts paving with a pickaxe or axe. True if it did.</summary>
    public bool Pave(Farmer who, GameLocation location, Vector2 tile)
    {
        string? held = Ids.NameOf(who.CurrentItem);
        var key = ((int)tile.X, (int)tile.Y);
        if (held is "SwiftPaving" or "WardingPaving" or "RitualPaving")
        {
            var paving = Paving(location);
            if (paving.ContainsKey(key) || location.objects.ContainsKey(tile) || !location.isTilePassable(new xTile.Dimensions.Location(key.Item1, key.Item2), Game1.viewport) || location.isWaterTile(key.Item1, key.Item2))
                return false;
            paving[key] = Array.IndexOf(PavingKinds, held);
            SavePaving(location, paving);
            who.reduceActiveItemByOne();
            Game1.playSound("thudStep");
            return true;
        }
        if (who.CurrentItem is Pickaxe or Axe)
        {
            var paving = Paving(location);
            if (!paving.Remove(key, out int kind) || location.objects.ContainsKey(tile))
                return false;
            SavePaving(location, paving);
            Game1.createItemDebris(ItemRegistry.Create(Ids.QItem(PavingKinds[Math.Clamp(kind, 0, PavingKinds.Length - 1)])), tile * 64, -1, location);
            Game1.playSound("hammer");
            return true;
        }
        return false;
    }

    private void OnRenderedStep(object? sender, RenderedStepEventArgs e)
    {
        if (e.Step != RenderSteps.World_Sorted || !Context.IsWorldReady || !Game1.currentLocation.modData.ContainsKey(PavingKey))
            return;
        var sheet = Textures.Get("paving");
        var ritual = Textures.Get("ritual-paving");
        int variants = Math.Max(1, ritual.Width / 16);
        foreach (var ((x, y), kind) in Paving(Game1.currentLocation))
        {
            var at = Game1.GlobalToLocal(Game1.viewport, new Vector2(x * 64, y * 64));
            if (kind == 2)
                // Ritual stones: one tile, or a strip of variants picked per tile so a floor of them is not all alike.
                e.SpriteBatch.Draw(ritual, at, new Rectangle((x * 7 + y * 13) % variants * 16, 0, 16, 16), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 0.000002f);
            else
                e.SpriteBatch.Draw(sheet, at, new Rectangle(kind * 16, 0, 16, 16), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 0.000002f);
        }
    }

    /// <summary>Host: deep-watered soil stays wet; warding paving keeps weeds and grass off itself.</summary>
    public void Morning()
    {
        if (!Context.IsMainPlayer || !config().Enabled)
            return;
        Utility.ForEachLocation(location =>
        {
            foreach (var f in location.terrainFeatures.Values)
                if (f is HoeDirt dirt && dirt.modData.Remove(DeepKey))
                    dirt.state.Value = HoeDirt.watered;
            if (location.modData.ContainsKey(PavingKey))
                foreach (var ((x, y), kind) in Paving(location))
                {
                    var t = new Vector2(x, y);
                    if (kind != 1)
                        continue;
                    if (location.objects.TryGetValue(t, out var o) && o.IsWeeds())
                        location.objects.Remove(t);
                    if (location.terrainFeatures.TryGetValue(t, out var g) && g is Grass)
                        location.terrainFeatures.Remove(t);
                }
            return true;
        });
    }
}
