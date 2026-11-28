using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewThaumaturge.Magic;
using StardewValley;
using StardewValley.Objects;
using StardewValley.Tools;
using SObject = StardewValley.Object;
using H = StardewThaumaturge.Stations.StationHelpers;

namespace StardewThaumaturge.Stations;

/// <summary>
/// The Imbuing Altar: set the item on the altar and an ingredient on each corner pedestal, then tap the
/// altar with the wand. The ritual plays out live; mishaps have to be put right while it runs.
/// The ritual is run by the player who started it; leaving or sleeping cancels it with nothing lost.
/// </summary>
internal sealed class RitualService
{
    public static readonly Vector2[] Corners = { new(-2, -2), new(2, -2), new(2, 2), new(-2, 2) };

    private sealed class Active
    {
        public GameLocation Location = null!;
        public Vector2 Tile;
        public SObject Altar = null!;
        public RitualDef Ritual = null!;
        public RitualRun Run = null!;
        public SObject?[] Pedestals = new SObject?[4];
        public int Consumed;
        public double SinceStream;
        public bool Waiting;
        public double[] Drawn = new double[6];   // essence taken so far
    }

    private readonly IModHelper helper;
    private readonly Effects effects;
    private Active? active;

    public RitualService(IModHelper helper, Effects effects)
    {
        this.helper = helper;
        this.effects = effects;
        helper.Events.GameLoop.UpdateTicked += (_, _) => Update();
        helper.Events.Display.RenderedWorld += OnRendered;
        helper.Events.GameLoop.DayEnding += (_, _) => Cancel();
        helper.Events.GameLoop.Saving += (_, _) => Cancel();
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => active = null;
    }

    /// <summary>The running ritual's state, for the play-test.</summary>
    public RitualRun? Running => active?.Run;
    public bool Waiting => active?.Waiting ?? false;

    private string T(string key) => helper.Translation.Get(key);
    private void Say(string message) => Game1.addHUDMessage(new HUDMessage(message, HUDMessage.newQuest_type));

    // ---- Items held on the altar and pedestals (saved in the station's modData)

    public static Item? Held(SObject station)
    {
        if (H.Text(station, "Held") is not { } text)
            return null;
        var parts = text.Split('|');
        var item = ItemRegistry.Create(parts[0], 1, parts.Length > 1 && int.TryParse(parts[1], out int q) ? q : 0, true);
        if (item != null && parts.Length > 2 && int.TryParse(parts[2], out int level) && item is Tool tool)
            tool.UpgradeLevel = level;
        if (item != null && H.Text(station, "HeldData") is { } data)
            foreach (var pair in data.Split('\n'))
            {
                var kv = pair.Split('\t');
                if (kv.Length == 2)
                    item.modData[kv[0]] = kv[1];
            }
        return item;
    }

    public static void Hold(SObject station, Item? item)
    {
        if (item == null)
        {
            H.Clear(station, "Held");
            H.Clear(station, "HeldData");
            return;
        }
        H.Set(station, "Held", $"{item.QualifiedItemId}|{item.Quality}|{(item as Tool)?.UpgradeLevel ?? 0}");
        var data = string.Join('\n', item.modData.Pairs.Select(p => p.Key + "\t" + p.Value));
        if (data.Length > 0)
            H.Set(station, "HeldData", data);
    }

    /// <summary>Tools keep their state (enchantments, water) better if the very item is kept while in play.</summary>
    private readonly Dictionary<string, Item> keptTools = new();

    private static bool CanHold(Item item) => item is SObject { bigCraftable.Value: false } or Tool or Ring;

    private bool PlaceOrTake(Farmer who, SObject station, bool onAltar)
    {
        var held = Held(station);
        if (held != null)
        {
            if (H.Text(station, "Kept") is { } key && keptTools.TryGetValue(key, out var original))
            {
                held = original;
                keptTools.Remove(key);
            }
            if (!who.addItemToInventoryBool(held))
                return true;
            Hold(station, null);
            H.Clear(station, "Kept");
            Game1.playSound("coin");
            return true;
        }
        var item = who.CurrentItem;
        if (item == null || !CanHold(item) || WandService.TierOf(item) != null || !onAltar && item is Tool)
            return false;
        var one = item is Tool ? item : item.getOne();
        Hold(station, one);
        if (item is Tool)
        {
            string key = Guid.NewGuid().ToString("N");
            keptTools[key] = item;
            H.Set(station, "Kept", key);
            who.removeItemFromInventory(item);
        }
        else
            who.reduceActiveItemByOne();
        Game1.playSound("woodyStep");
        return true;
    }

    public void UsePedestal(Farmer who, GameLocation location, Vector2 tile, SObject pedestal)
    {
        if (active is { } a && a.Location == location)
        {
            int corner = Array.FindIndex(Corners, c => a.Tile + c == tile);
            if (corner >= 0)
            {
                if (a.Run.Mishap == Mishap.FallenItem && a.Run.MishapPedestal == corner && a.Run.Fix(Mishap.FallenItem))
                    Game1.playSound("coin");
                return;   // pedestals are in use
            }
        }
        if (!PlaceOrTake(who, pedestal, onAltar: false))
            Say(T("pedestal.help"));
    }

    public void UseAltar(Farmer who, GameLocation location, Vector2 tile, SObject altar)
    {
        if (active is { } a && a.Altar == altar)
        {
            if (a.Run.Fix(Mishap.MurkPuff))
                Game1.playSound("cut");
            return;
        }
        if (WandService.TierOf(who.CurrentItem) != null)
        {
            Start(who, location, tile, altar);
            return;
        }
        if (!PlaceOrTake(who, altar, onAltar: true))
            Say(T("altar.help"));
    }

    // ---- Matching

    private static bool CenterMatches(string center, Item item) => center switch
    {
        "tool:Axe" => item is Axe,
        "tool:Pickaxe" => item is Pickaxe,
        "tool:Hoe" => item is Hoe,
        "tool:WateringCan" => item is WateringCan,
        "tool:Weapon" => item is MeleeWeapon,
        _ => item.QualifiedItemId == Ids.Q(center),
    };

    /// <summary>The ritual the altar is set up for, among those the player knows.</summary>
    public static RitualDef? Match(Farmer who, Item? center, IReadOnlyList<Item?> pedestals)
    {
        if (center == null || pedestals.Any(p => p == null))
            return null;
        var bought = PlayerData.Bought(who);
        return Catalog.Rituals.FirstOrDefault(r => bought.Contains(r.Entry) && CenterMatches(r.Center, center)
            && r.Pedestals.Select(Ids.Q).OrderBy(x => x).SequenceEqual(pedestals.Select(p => p!.QualifiedItemId).OrderBy(x => x)));
    }

    public static SObject?[] Pedestals(GameLocation location, Vector2 tile)
        => Corners.Select(c => location.objects.TryGetValue(tile + c, out var o) && H.Kind(o) == "ImbuingPedestal" ? o : null).ToArray();

    /// <summary>What steadies a ritual within range: lights, plants, decor, crystals.</summary>
    public static List<string> Decor(GameLocation location, Vector2 centre)
    {
        var found = new List<string>();
        for (int dx = -Stability.Range; dx <= Stability.Range; dx++)
            for (int dy = -Stability.Range; dy <= Stability.Range; dy++)
            {
                var tile = centre + new Vector2(dx, dy);
                if (location.objects.TryGetValue(tile, out var o))
                {
                    string? mine = Ids.NameOf(o);
                    if (o is Torch || o.bigCraftable.Value && o.isLamp.Value || mine is "Witchlight" or "ArcaneLamp" or "GrowthLamp" or "FertilityLamp")
                        found.Add(o.QualifiedItemId);
                    else if (mine is "ShimmerLeaf" or "EssenceJar")
                        found.Add(mine);
                    else if (o.Category is SObject.flowersCategory or SObject.GemCategory || o.ParentSheetIndex is 80 or 82 or 84 or 86 && !o.bigCraftable.Value)
                        found.Add(o.QualifiedItemId);
                    else if (o.bigCraftable.Value && mine == null && o.Name.Contains("Statue"))
                        found.Add(o.QualifiedItemId);
                }
                if (location.terrainFeatures.TryGetValue(tile, out var f) && f is StardewValley.TerrainFeatures.Grass)
                    found.Add("Grass");
            }
        foreach (var furniture in location.furniture)
            if (Vector2.Distance(furniture.TileLocation, centre) <= Stability.Range)
                found.Add(furniture.QualifiedItemId);
        return found;
    }

    public bool Start(Farmer who, GameLocation location, Vector2 tile, SObject altar)
    {
        if (active != null)
            return false;
        var pedestals = Pedestals(location, tile);
        if (pedestals.Any(p => p == null))
        {
            Say(T("altar.need-pedestals"));
            return false;
        }
        var ritual = Match(who, Held(altar), pedestals.Select(p => Held(p!)).ToList());
        if (ritual == null)
        {
            Say(T("altar.no-ritual"));
            return false;
        }
        var short_ = ritual.Essences.Where(e => H.Available(location, tile, e.Essence) < e.N).ToList();
        if (short_.Count > 0)
        {
            Say(helper.Translation.Get("altar.need-essence", new { essence = string.Join(", ", short_.Select(e => $"{e.N} {T("essence." + e.Essence)}")) }));
            return false;
        }
        int stability = Stability.Score(Decor(location, tile));
        active = new Active { Location = location, Tile = tile, Altar = altar, Ritual = ritual, Run = new RitualRun(stability), Pedestals = pedestals };
        Say(helper.Translation.Get("altar.start", new { stability }));
        Game1.playSound("wand");
        return true;
    }

    /// <summary>Stops a running ritual; nothing is used up.</summary>
    public void Cancel() => active = null;

    private void Update()
    {
        if (active is not { } a || !Context.IsWorldReady)
            return;
        if (Game1.currentLocation != a.Location)
        {
            Say(T("altar.abandoned"));
            Cancel();
            return;
        }
        if (Game1.activeClickableMenu != null && !Game1.IsMultiplayer)
            return;

        // Essence flows from the jars over the course of the ritual; a dry jar makes it wait.
        a.Waiting = false;
        foreach (var (essence, n) in a.Ritual.Essences)
        {
            double due = n * Math.Min(1, (a.Run.Progress + 0.02));
            int whole = (int)(due - a.Drawn[(int)essence]);
            if (whole <= 0)
                continue;
            int got = H.Draw(a.Location, a.Tile, essence, whole);
            a.Drawn[(int)essence] += got;
            if (got < whole)
                a.Waiting = true;
            else if (a.SinceStream > 0.25)
                effects.Add(a.Location, "ritual-effects", new Rectangle(0, 0, 16, 16), 6, Jar(a, essence) * 64 + new Vector2(32, 0),
                    a.Tile * 64 + new Vector2(32, -16), Textures.Tint(essence), 3f, 0.12);
        }
        a.SinceStream = a.SinceStream > 0.25 ? 0 : a.SinceStream + 1 / 60.0;

        var before = a.Run.Mishap;
        a.Run.Update(1 / 60.0, a.Waiting, Game1.random);
        if (before == Mishap.None && a.Run.Mishap != Mishap.None)
        {
            Game1.playSound(a.Run.Mishap == Mishap.FallenItem ? "thudStep" : "shadowDie");
            Say(T(a.Run.Mishap == Mishap.FallenItem ? "altar.fallen" : "altar.puff"));
        }

        while (a.Consumed < a.Run.PedestalsConsumed)
        {
            var corner = a.Tile + Corners[a.Consumed];
            effects.Add(a.Location, "ritual-effects", new Rectangle(96, 0, 16, 16), 4, corner * 64 + new Vector2(32, -32), a.Tile * 64 + new Vector2(32, -32), null, 3f, 0.15);
            a.Consumed++;
            Game1.playSound("crystal");
        }

        if (a.Run.Collapsed)
            Collapse(a);
        else if (a.Run.Complete)
            Complete(a);
    }

    private Vector2 Jar(Active a, Essence essence)
        => H.Nearby(a.Location, a.Tile, JarRules.Range, "EssenceJar").Where(p => H.JarEssence(p.Object) == essence).Select(p => p.Tile).DefaultIfEmpty(a.Tile + new Vector2(0, -3)).First();

    private void Collapse(Active a)
    {
        // One ingredient is lost and a little Murk is left behind; the item on the altar is safe.
        int lost = Math.Min(3, a.Run.MishapPedestal);
        Hold(a.Pedestals[lost]!, null);
        MurkService.Add(Game1.player, 15);
        Say(T("altar.collapsed"));
        Game1.playSound("serpentDie");
        active = null;
    }

    private void Complete(Active a)
    {
        var center = Held(a.Altar)!;
        if (H.Text(a.Altar, "Kept") is { } key && keptTools.TryGetValue(key, out var original))
        {
            center = original;
            keptTools.Remove(key);
        }
        H.Clear(a.Altar, "Kept");
        foreach (var pedestal in a.Pedestals)
            Hold(pedestal!, null);

        string result = a.Ritual.Result;
        if (result.StartsWith("empower:") || result.StartsWith("enchant:"))
        {
            GearService.Improve(center, result);
            Hold(a.Altar, null);
            if (!Game1.player.addItemToInventoryBool(center))
                Game1.createItemDebris(center, a.Tile * 64, -1, a.Location);
        }
        else
        {
            Hold(a.Altar, ItemRegistry.Create(Ids.Q(result)));
        }
        PlayerData.Did(Game1.player, "ritual");
        effects.Add(a.Location, "wellspring-pop", new Rectangle(0, 0, 32, 32), 6, a.Tile * 64 + new Vector2(32, -16), colour: Color.Gold, scale: 6f);
        Say(T("altar.complete"));
        Game1.playSound("newArtifact");
        active = null;
    }

    // ---- Drawing: items on the altar and pedestals, the gauge and mishaps

    private void OnRendered(object? sender, RenderedWorldEventArgs e)
    {
        if (!Context.IsWorldReady)
            return;
        var b = e.SpriteBatch;
        double ms = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;
        foreach (var (tile, o) in Game1.currentLocation.objects.Pairs)
        {
            string? kind = H.Kind(o);
            if (kind is not ("ImbuingAltar" or "ImbuingPedestal") || Held(o) is not { } item)
                continue;
            float lift = kind == "ImbuingAltar" ? 72 : 76;
            if (active is { } a)
            {
                int corner = Array.FindIndex(Corners, c => a.Tile + c == tile);
                if (corner >= 0 && corner < a.Consumed)
                    continue;
                if (corner >= 0 && a.Run.Mishap == Mishap.FallenItem && a.Run.MishapPedestal == corner)
                    lift = 8;
                else if (a.Altar == o || corner >= 0)
                    lift += 8 + (float)Math.Sin(ms / 200 + tile.X) * 8;
            }
            var at = Game1.GlobalToLocal(Game1.viewport, tile * 64 + new Vector2(0, -lift));
            item.drawInMenu(b, at, 0.75f, 1f, 0.9f, StackDrawType.Hide, Color.White, false);
        }

        if (active is { } run && run.Location == Game1.currentLocation)
        {
            var top = Game1.GlobalToLocal(Game1.viewport, run.Tile * 64 + new Vector2(-64, -176));
            var gauge = Textures.Get("stability-gauge");
            b.Draw(gauge, top, new Rectangle(0, 0, 48, 8), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 1f);
            int width = Math.Clamp(48 * run.Run.Steadiness / Stability.Full, 2, 48);
            b.Draw(gauge, top, new Rectangle(48, 0, width, 8), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 1f);
            b.Draw(Game1.staminaRect, new Rectangle((int)top.X, (int)top.Y + 34, (int)(192 * run.Run.Progress), 8), Color.Gold);
            var marks = Textures.Get("ritual-mishaps");
            int frame = (int)(ms / 150) % 4;
            if (run.Run.Mishap == Mishap.MurkPuff)
                b.Draw(marks, Game1.GlobalToLocal(Game1.viewport, run.Tile * 64 + new Vector2(0, -96)), new Rectangle(frame * 16, 0, 16, 16), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 1f);
            else if (run.Run.Mishap == Mishap.FallenItem)
                b.Draw(marks, Game1.GlobalToLocal(Game1.viewport, (run.Tile + Corners[run.Run.MishapPedestal]) * 64 + new Vector2(0, -112)), new Rectangle(80, 0, 16, 16), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 1f);
            if (run.Waiting)
                b.Draw(marks, Game1.GlobalToLocal(Game1.viewport, run.Tile * 64 + new Vector2(0, -240)), new Rectangle(64, 0, 16, 16), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 1f);
        }
    }
}
