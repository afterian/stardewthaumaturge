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
        StationService.OpenInventory($"{Ids.Prefix}_Trunk_{who.UniqueMultiplayerID}");
        return true;
    }

    // Following, as Stardew Meow's cat does it: hang back a few tiles, walk the player's own path (so it goes
    // round what they went round), rest when close enough, hurry when far behind, and hop over when lost.
    private readonly Queue<Vector2> trail = new();
    private bool trunkMoving;
    private const float WalkSpeed = 4f, CatchUpSpeed = 7f;

    private void Follow()
    {
        trunkMoving = false;
        if (!Context.IsWorldReady || !TrunkOut(Game1.player))
            return;
        var who = Game1.player;
        var feet = who.Position;
        float keep = Math.Max(1f, config().TrunkDistanceTiles) * 64;
        if (trunkLocation != who.currentLocation.NameOrUniqueName || Vector2.Distance(trunk, feet) > 15 * 64)
        {
            // New place (or lost): appear just behind the player.
            trunkLocation = who.currentLocation.NameOrUniqueName;
            trunk = feet - Utility.DirectionsTileVectors[who.FacingDirection] * keep;
            trail.Clear();
            return;
        }
        if (trail.Count == 0 || Vector2.Distance(trail.Last(), feet) >= 8)
        {
            trail.Enqueue(feet);
            while (trail.Count > 64)
                trail.Dequeue();
        }
        float distance = Vector2.Distance(trunk, feet);
        if (distance <= keep)
        {
            // Close enough: wait, and forget the old path so it doesn't wander back along it.
            trail.Clear();
            trail.Enqueue(feet);
            return;
        }
        while (trail.Count > 1 && Vector2.Distance(trail.Peek(), trunk) < 6)
            trail.Dequeue();
        var target = trail.Count > 0 && Vector2.Distance(trail.Peek(), feet) >= keep * 0.9f
            ? trail.Peek()
            : feet + Vector2.Normalize(trunk - feet) * keep;
        var delta = target - trunk;
        float step = distance > keep + 4 * 64 ? CatchUpSpeed : WalkSpeed;
        if (delta.Length() < 0.5f)
            return;
        trunk += delta.Length() <= step ? delta : Vector2.Normalize(delta) * step;
        trunkMoving = true;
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
            bool moving = trunkMoving;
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
