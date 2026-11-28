using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewValley;
using StardewValley.Buffs;
using StardewValley.Locations;

namespace StardewThaumaturge.Magic;

/// <summary>
/// Murk: a faint haze and a tiny slow-down, dusty patches that may creep into the house (wipe them with
/// a click), washed off by soaking in the town spa. It never touches crops, animals or items.
/// </summary>
internal sealed class MurkService
{
    private const string Key = Ids.Prefix + "/Murk";
    private const string PatchKey = Ids.Prefix + "/MurkPatches";   // farmhouse modData: "x,y;..."
    private static Func<ModConfig> settings = () => new ModConfig();

    private readonly IModHelper helper;

    public MurkService(IModHelper helper, Func<ModConfig> config)
    {
        this.helper = helper;
        settings = config;
        helper.Events.GameLoop.OneSecondUpdateTicked += (_, _) => EverySecond();
        helper.Events.GameLoop.DayStarted += (_, _) => Overnight();
        helper.Events.Display.RenderedWorld += OnRendered;
        helper.Events.Display.RenderedStep += OnRenderedStep;
    }

    public static int Level(Farmer who) => who.modData.TryGetValue(Key, out var v) && int.TryParse(v, out int n) ? n : 0;

    public static void Add(Farmer who, int amount)
    {
        if (settings().MurkEnabled)
            who.modData[Key] = MurkRules.Add(Level(who), amount).ToString();
    }

    public static List<Vector2> Patches(GameLocation house)
    {
        var list = new List<Vector2>();
        if (house.modData.TryGetValue(PatchKey, out var text))
            foreach (var part in text.Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                var p = part.Split(',');
                list.Add(new Vector2(int.Parse(p[0]), int.Parse(p[1])));
            }
        return list;
    }

    private static void SavePatches(GameLocation house, List<Vector2> patches)
        => house.modData[PatchKey] = string.Join(';', patches.Select(p => $"{(int)p.X},{(int)p.Y}"));

    /// <summary>Wipes a patch at the tile, if there is one.</summary>
    public bool Wipe(GameLocation location, Vector2 tile)
    {
        var patches = Patches(location);
        if (!patches.Remove(tile))
            return false;
        SavePatches(location, patches);
        PlayerData.Did(Game1.player, "wiped-murk");
        Game1.playSound("cut");
        return true;
    }

    private void EverySecond()
    {
        if (!Context.IsWorldReady || !settings().Enabled || !settings().MurkEnabled)
            return;
        var who = Game1.player;
        int level = Level(who);
        if (level > 0 && who.currentLocation is BathHousePool && who.swimming.Value)
        {
            Add(who, -3);
            if (Level(who) == 0)
                Game1.addHUDMessage(new HUDMessage(helper.Translation.Get("murk.clean"), HUDMessage.newQuest_type));
        }
        if (level >= MurkRules.Noticeable)
            who.applyBuff(new Buff(Ids.Prefix + "_Murk", duration: 2500, effects: new BuffEffects { Speed = { -0.4f } }) { visible = false });
    }

    /// <summary>Host: a patch may creep into the house; Shimmer Leaf placed nearby tidies them.</summary>
    public void Overnight(bool certain = false)
    {
        if (!Context.IsMainPlayer || !settings().Enabled)
            return;
        var house = Game1.getLocationFromName("FarmHouse");
        if (house == null)
            return;
        var patches = Patches(house);
        patches.RemoveAll(p => house.objects.Pairs.Any(o => Ids.NameOf(o.Value) == "ShimmerLeaf" && Vector2.Distance(o.Key, p) <= 4));

        int worst = Game1.getAllFarmers().Select(Level).DefaultIfEmpty(0).Max();
        if (settings().MurkEnabled && patches.Count < MurkRules.PatchCap && (certain || Game1.random.NextDouble() < MurkRules.PatchChance(worst)))
        {
            var free = new List<Vector2>();
            int w = house.map.Layers[0].LayerWidth, h = house.map.Layers[0].LayerHeight;
            for (int x = 1; x < w - 1; x++)
                for (int y = 1; y < h - 1; y++)
                {
                    var t = new Vector2(x, y);
                    // Open floor only, and never right by the door.
                    if (house.CanItemBePlacedHere(t) && !patches.Contains(t) && !house.warps.Any(d => Math.Abs(d.X - x) + Math.Abs(d.Y - y) <= 3))
                        free.Add(t);
                }
            if (free.Count > 0)
                patches.Add(free[Game1.random.Next(free.Count)]);
        }
        SavePatches(house, patches);
    }

    private void OnRenderedStep(object? sender, RenderedStepEventArgs e)
    {
        if (e.Step != StardewValley.Mods.RenderSteps.World_Sorted || !Context.IsWorldReady || !Game1.currentLocation.modData.ContainsKey(PatchKey))
            return;
        var sheet = Textures.Get("murk");
        foreach (var p in Patches(Game1.currentLocation))
            e.SpriteBatch.Draw(sheet, Game1.GlobalToLocal(Game1.viewport, p * 64), new Rectangle((int)(p.X + p.Y) % 4 * 16, 0, 16, 16), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 0.000003f);
    }

    private void OnRendered(object? sender, RenderedWorldEventArgs e)
    {
        if (!Context.IsWorldReady || !settings().MurkEnabled || Level(Game1.player) < MurkRules.Noticeable || Game1.eventUp)
            return;
        double ms = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;
        int frame = 4 + (int)(ms / 260) % 4;
        e.SpriteBatch.Draw(Textures.Get("murk"), Game1.GlobalToLocal(Game1.viewport, Game1.player.Position + new Vector2(-8, -80)),
            new Rectangle(frame * 16, 0, 16, 16), Color.White * 0.7f, 0f, Vector2.Zero, 5f, SpriteEffects.None, 1f);
    }
}
