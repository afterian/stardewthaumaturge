using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Content;
using StardewThaumaturge.Stations;
using StardewThaumaturge.Wellsprings;
using StardewValley;
using StardewValley.Mods;

namespace StardewThaumaturge.Magic;

/// <summary>The Trotting Trunk that follows its owner, and the Hoarder, a night trader in town.</summary>
internal sealed class CompanionService
{
    private const string TrunkKey = Ids.Prefix + "/TrunkOut";
    private const string HoarderKey = Ids.Prefix + "/Hoarder";   // farm modData: "x,y" on visiting nights

    private readonly IModHelper helper;
    private readonly Func<ModConfig> config;
    private Vector2 trunk;
    private int facing;
    private double openUntil, hoarderArrived = -1;
    private string trunkLocation = "";

    public CompanionService(IModHelper helper, Func<ModConfig> config)
    {
        this.helper = helper;
        this.config = config;
        helper.Events.GameLoop.UpdateTicked += (_, _) => Follow();
        helper.Events.Display.RenderedStep += OnRenderedStep;
        helper.Events.GameLoop.DayStarted += (_, _) => PlanVisit();
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => { trunkLocation = ""; hoarderArrived = -1; };
    }

    private static bool TrunkOut(Farmer who) => who.modData.ContainsKey(TrunkKey);
    public Vector2 TrunkTile => new((int)((trunk.X + 32) / 64), (int)((trunk.Y + 32) / 64));

    /// <summary>The trunk item calls the trunk out, or sends it home.</summary>
    public void ToggleTrunk(Farmer who)
    {
        if (!who.modData.Remove(TrunkKey))
        {
            who.modData[TrunkKey] = "1";
            trunkLocation = "";
        }
        Game1.playSound("openChest");
    }

    public bool OpenTrunk(Farmer who, Vector2 tile)
    {
        if (!TrunkOut(who) || trunkLocation != who.currentLocation.NameOrUniqueName || Vector2.Distance(tile, TrunkTile) > 0.9f)
            return false;
        openUntil = Game1.currentGameTime.TotalGameTime.TotalMilliseconds + 600;
        var inventory = who.team.GetOrCreateGlobalInventory($"{Ids.Prefix}_Trunk_{who.UniqueMultiplayerID}");
        StationService.OpenInventory(inventory);
        return true;
    }

    private void Follow()
    {
        if (!Context.IsWorldReady || !TrunkOut(Game1.player))
            return;
        var who = Game1.player;
        var goal = who.Position - Utility.DirectionsTileVectors[who.FacingDirection] * 72;
        if (trunkLocation != who.currentLocation.NameOrUniqueName || Vector2.Distance(trunk, who.Position) > 640)
        {
            trunkLocation = who.currentLocation.NameOrUniqueName;
            trunk = goal;
            return;
        }
        var delta = goal - trunk;
        if (delta.Length() < 40)
            return;
        trunk += Vector2.Normalize(delta) * Math.Min(delta.Length(), who.getMovementSpeed() * 0.95f);
        facing = Math.Abs(delta.X) > Math.Abs(delta.Y) ? (delta.X > 0 ? 1 : 3) : (delta.Y > 0 ? 0 : 2);
    }

    // ---- The Hoarder

    /// <summary>Host: on some nights, once anyone has learned of it, the Hoarder will come to town.</summary>
    public void PlanVisit(bool certain = false)
    {
        hoarderArrived = -1;
        if (!Context.IsMainPlayer)
            return;
        var farm = Game1.getFarm();
        farm.modData.Remove(HoarderKey);
        if (!config().Enabled || !Game1.getAllFarmers().Any(f => PlayerData.Knows(f, "hoarder")) || !certain && Game1.random.NextDouble() > 0.25)
            return;
        var town = Game1.getLocationFromName("Town");
        var spots = SpotFinder.Find("Town").Where(s => town != null && InTheOpen(town, s.X, s.Y)).OrderBy(s => Math.Abs(s.X - 45) + Math.Abs(s.Y - 72)).Take(20).ToList();
        if (town == null || spots.Count == 0)
            return;
        var spot = spots[Game1.random.Next(spots.Count)];
        farm.modData[HoarderKey] = $"{spot.X},{spot.Y}";
    }

    /// <summary>Not hidden behind roofs, trees or bushes.</summary>
    private static bool InTheOpen(GameLocation town, int x, int y)
    {
        var area = new Rectangle((x - 1) * 64, (y - 2) * 64, 192, 320);
        if (town.largeTerrainFeatures.Any(f => f.getBoundingBox().Intersects(area)))
            return false;
        for (int dy = -1; dy <= 1; dy++)
            if (town.getTileIndexAt(x, y + dy, "Front") != -1 || town.getTileIndexAt(x, y + dy, "AlwaysFront") != -1)
                return false;
        return true;
    }

    /// <summary>Where the Hoarder stands tonight, if it is here (from 8 pm).</summary>
    public static Vector2? Hoarder
    {
        get
        {
            if (Game1.timeOfDay < 2000 || !Game1.getFarm().modData.TryGetValue(HoarderKey, out var text))
                return null;
            var p = text.Split(',');
            return new Vector2(int.Parse(p[0]), int.Parse(p[1]));
        }
    }

    public bool Trade(Farmer who, Vector2 tile)
    {
        if (who.currentLocation.Name != "Town" || Hoarder is not { } spot || Math.Abs(tile.X - spot.X) > 0.5f || tile.Y < spot.Y - 1.5f || tile.Y > spot.Y + 0.5f)
            return false;
        PlayerData.Did(who, "met-hoarder");
        return Utility.TryOpenShopMenu(ContentEditor.HoarderShop, (string?)null);
    }

    private void OnRenderedStep(object? sender, RenderedStepEventArgs e)
    {
        if (e.Step != RenderSteps.World_Sorted || !Context.IsWorldReady || !config().Enabled)
            return;
        var b = e.SpriteBatch;
        double ms = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;

        if (TrunkOut(Game1.player) && trunkLocation == Game1.currentLocation.NameOrUniqueName)
        {
            bool moving = Vector2.Distance(trunk, Game1.player.Position) > 80;
            Rectangle source = ms < openUntil
                ? new Rectangle(ms < openUntil - 300 ? 16 : 0, 96, 16, 24)
                : new Rectangle(moving ? (int)(ms / 130) % 4 * 16 : 0, facing * 24, 16, 24);
            b.Draw(Textures.Get("trotting-trunk"), Game1.GlobalToLocal(Game1.viewport, trunk + new Vector2(0, -32)), source, Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, (trunk.Y + 40) / 10000f);
        }

        if (Game1.currentLocation.Name == "Town" && Hoarder is { } spot)
        {
            if (hoarderArrived < 0)
                hoarderArrived = ms;
            // Walks in from the side for a few seconds, then waits and rummages.
            float walk = (float)Math.Max(0, 1 - (ms - hoarderArrived) / 3000);
            var position = spot * 64 + new Vector2(walk * 192, -64);
            var source = walk > 0 ? new Rectangle((int)(ms / 180) % 4 * 16, 96, 16, 32) : new Rectangle((int)(ms / 420) % 4 * 16, 128, 16, 32);
            b.Draw(Textures.Get("hoarder"), Game1.GlobalToLocal(Game1.viewport, position), source, Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, (spot.Y * 64 + 48) / 10000f);
        }
    }
}
