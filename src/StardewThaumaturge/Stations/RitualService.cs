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
        public double Drawn;   // essence taken so far
    }

    private readonly IModHelper helper;
    private readonly Effects effects;
    private Active? active;
    private readonly RitualStorm storm = new();

    /// <summary>An ingredient on its way from its pedestal into the item on the altar.</summary>
    private sealed record Flight(GameLocation Location, Item Item, Vector2 From, Vector2 To, double Start);
    private readonly List<Flight> flights = new();
    private double pulseAt = -10;
    private const double FlightSeconds = 1.6;

    public RitualService(IModHelper helper, Effects effects)
    {
        this.helper = helper;
        this.effects = effects;
        helper.Events.GameLoop.UpdateTicked += (_, _) => Update();
        helper.Events.Display.RenderedWorld += OnRendered;
        helper.Events.GameLoop.DayEnding += (_, _) => Cancel();
        helper.Events.GameLoop.Saving += (_, _) => Cancel();
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => { active = null; seen.Clear(); };
        helper.Events.Multiplayer.ModMessageReceived += OnMessage;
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

    private static bool CanHold(Item item) => item is SObject { bigCraftable.Value: false } or Tool or Ring or Boots;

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
        foreach (var v in Views().Where(v => v.Altar != active?.Altar))
        {
            int corner = Array.FindIndex(Corners, c => v.Tile + c == tile);
            if (corner < 0)
                continue;
            if (v.Mishap == Mishap.FallenItem && v.MishapPedestal == corner)
                AskFix(v, "fallen");
            return;   // in use by another player's ritual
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
        if (Views().FirstOrDefault(v => v.Altar == altar && v.Runner != who.UniqueMultiplayerID) is { } other)
        {
            if (other.Mishap == Mishap.MurkPuff)
                AskFix(other, "puff");
            return;   // another player's ritual is running here
        }
        if (active?.Altar != altar)
            altar.modData.Remove(RunKey);   // left over from a player who has gone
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
        "boots:any" => item is Boots,
        "ring:any" => item is Ring and not CombinedRing,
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
                if (GearService.PavingAt(location, tile) == 2)
                    found.Add(Stability.Paving);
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
        if (H.Available(location, tile) < ritual.Essence)
        {
            Say(helper.Translation.Get("altar.need-essence", new { amount = ritual.Essence }));
            return false;
        }
        // Gear takes one armor rite; a second would waste the ingredients.
        if (ritual.Result.StartsWith("armor:") && Held(altar) is { } gear && GearService.Armor(gear) != null)
        {
            Say(T("altar.already-armored"));
            return false;
        }
        int stability = Stability.Score(Decor(location, tile));
        active = new Active { Location = location, Tile = tile, Altar = altar, Ritual = ritual, Run = new RitualRun(stability), Pedestals = pedestals };
        Say(helper.Translation.Get("altar.start", new { stability }));
        Game1.playSound("wand");
        return true;
    }

    /// <summary>Stops a running ritual; nothing is used up.</summary>
    public void Cancel()
    {
        if (active != null)
            active.Altar.modData.Remove(RunKey);
        active = null;
    }

    // ---- Co-op: the running ritual is shared through the altar's own data, so every player sees it

    /// <summary>Altar modData while a ritual runs: "progress|consumed|mishap|pedestal|steadiness|waiting|runner".</summary>
    private const string RunKey = Ids.Prefix + "/RitualRun";
    private const string FixMessage = "RitualFix";

    /// <summary>A ritual as everyone sees it, whoever is running it.</summary>
    private sealed record View(GameLocation Location, Vector2 Tile, SObject Altar, double Progress, int Consumed, Mishap Mishap,
        int MishapPedestal, int Steadiness, bool Waiting, long Runner);

    /// <summary>What this player has already shown of other players' rituals (ingredients flown, last stream).</summary>
    private sealed class Seen { public int Consumed; public double SinceStream; }
    private readonly Dictionary<SObject, Seen> seen = new();
    private int shareTick;

    private static void Share(Active a)
        => a.Altar.modData[RunKey] = string.Join('|', a.Run.Progress.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture), a.Consumed,
            (int)a.Run.Mishap, a.Run.MishapPedestal, a.Run.Steadiness, a.Waiting ? 1 : 0, Game1.player.UniqueMultiplayerID);

    private static View? Read(GameLocation location, Vector2 tile, SObject altar)
    {
        if (!altar.modData.TryGetValue(RunKey, out var text))
            return null;
        var p = text.Split('|');
        if (p.Length < 7)
            return null;
        double.TryParse(p[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double progress);
        return new View(location, tile, altar, progress, int.Parse(p[1]), (Mishap)int.Parse(p[2]), int.Parse(p[3]), int.Parse(p[4]), p[5] == "1", long.Parse(p[6]));
    }

    /// <summary>Every ritual running where this player is: their own, and other players'.</summary>
    private IEnumerable<View> Views()
    {
        if (!Context.IsWorldReady)
            yield break;
        if (active is { } a && a.Location == Game1.currentLocation)
            yield return new View(a.Location, a.Tile, a.Altar, a.Run.Progress, a.Consumed, a.Run.Mishap, a.Run.MishapPedestal, a.Run.Steadiness, a.Waiting, Game1.player.UniqueMultiplayerID);
        foreach (var (tile, o) in Game1.currentLocation.objects.Pairs)
            if (H.Kind(o) == "ImbuingAltar" && o != active?.Altar && Read(Game1.currentLocation, tile, o) is { } view
                && Game1.getOnlineFarmers().Any(f => f.UniqueMultiplayerID == view.Runner && f.currentLocation == Game1.currentLocation))
                yield return view;
    }

    /// <summary>Other players' rituals: their essence streams and flying ingredients, played here too.</summary>
    private void Watch()
    {
        var views = Views().Where(v => v.Altar != active?.Altar).ToList();
        foreach (var gone in seen.Keys.Where(k => views.All(v => v.Altar != k)).ToList())
            seen.Remove(gone);
        foreach (var v in views)
        {
            if (!seen.TryGetValue(v.Altar, out var mine))
                seen[v.Altar] = mine = new Seen { Consumed = v.Consumed };
            var pedestals = Pedestals(v.Location, v.Tile);
            while (mine.Consumed < Math.Min(4, v.Consumed))
            {
                if (pedestals[mine.Consumed] is { } ped && Held(ped) is { } ingredient)
                    FlyIn(v.Location, v.Tile, mine.Consumed, ingredient);
                mine.Consumed++;
            }
            if (!v.Waiting && v.Progress < 1 && (mine.SinceStream += 1 / 60.0) > 0.25)
            {
                mine.SinceStream = 0;
                Streams(v.Location, v.Tile);
            }
        }
    }

    /// <summary>Another player fixes a mishap on a ritual they are not running: the runner applies it.</summary>
    private bool AskFix(View v, string what)
    {
        helper.Multiplayer.SendMessage($"{v.Location.NameOrUniqueName}|{v.Tile.X}|{v.Tile.Y}|{what}", FixMessage,
            new[] { helper.ModRegistry.ModID }, new[] { v.Runner });
        Game1.playSound(what == "puff" ? "cut" : "coin");
        return true;
    }

    private void OnMessage(object? sender, ModMessageReceivedEventArgs e)
    {
        if (e.FromModID != helper.ModRegistry.ModID || e.Type != FixMessage || active is not { } a)
            return;
        var p = e.ReadAs<string>().Split('|');
        if (p.Length < 4 || p[0] != a.Location.NameOrUniqueName || (int)a.Tile.X != (int)float.Parse(p[1]) || (int)a.Tile.Y != (int)float.Parse(p[2]))
            return;
        a.Run.Fix(p[3] == "puff" ? Mishap.MurkPuff : Mishap.FallenItem);
    }

    private void Update()
    {
        if (Context.IsWorldReady)
        {
            var shown = Views().FirstOrDefault();
            storm.Update(shown?.Location, shown?.Tile ?? Vector2.Zero);
            Watch();
        }
        if (active is not { } a || !Context.IsWorldReady)
            return;
        if (++shareTick % 10 == 0)
            Share(a);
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
        double due = a.Ritual.Essence * Math.Min(1, a.Run.Progress + 0.02);
        int whole = (int)(due - a.Drawn);
        if (whole > 0)
        {
            int got = H.Draw(a.Location, a.Tile, whole);
            a.Drawn += got;
            if (got < whole)
                a.Waiting = true;
            else if (a.SinceStream > 0.25)
                Streams(a.Location, a.Tile);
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
            // The ingredient rises off its pedestal, hangs there glowing, then arcs into the altar's item
            // trailing essence, shrinking into it; the item pulses as it takes it in.
            if (Held(a.Pedestals[a.Consumed]!) is { } ingredient)
                FlyIn(a.Location, a.Tile, a.Consumed, ingredient);
            a.Consumed++;
            Share(a);
        }

        if (a.Run.Collapsed)
            Collapse(a);
        else if (a.Run.Complete)
            Complete(a);
    }

    /// <summary>An ingredient lifts off its pedestal and arcs into the altar's item, trailing essence.</summary>
    private void FlyIn(GameLocation location, Vector2 tile, int index, Item ingredient)
    {
        var corner = tile + Corners[index];
        var from = corner * 64 + new Vector2(0, -76);
        var to = tile * 64 + new Vector2(0, -80);
        flights.Add(new Flight(location, ingredient, from, to, Game1.currentGameTime.TotalGameTime.TotalSeconds));
        for (int i = 0; i < 14; i++)
            effects.Add(location, "drain-stream", new Rectangle(0, 0, 16, 16), 6, from + new Vector2(32, 32), to + new Vector2(32, 32),
                Color.Lerp(Textures.EssenceColour, Color.White, 0.4f), 2.4f + (float)Game1.random.NextDouble(), 0.16, 0.5 + i / 14.0,
                swirl: 3 + Game1.random.Next(4), phase: Game1.random.NextDouble() * Math.PI * 2, arc: 90 + Game1.random.Next(30));
        effects.Add(location, "ritual-effects", new Rectangle(96, 0, 16, 16), 4, from + new Vector2(32, 32), null, null, 4f, 0.15);
        effects.Add(location, "scan-sparkle", new Rectangle(0, 0, 16, 16), 6, to + new Vector2(32, 32), null, Color.White, 6f, 0.07, FlightSeconds);
        DelayedAction.playSoundAfterDelay("crystal", (int)(FlightSeconds * 1000), location);
        if (location == Game1.currentLocation)
            Game1.playSound("wand");
    }

    /// <summary>
    /// The essence drawn out of every jar that holds some, the same swirling trail as drawing from a
    /// wellspring: thick streams of big motes arcing from each jar into the altar, with a flash where they land.
    /// </summary>
    private void Streams(GameLocation location, Vector2 tile)
    {
        var to = tile * 64 + new Vector2(32, -40);
        var jars = H.Nearby(location, tile, JarRules.Range, "EssenceJar").Where(p => H.JarAmount(p.Object) > 0).Select(p => p.Tile).Take(6).ToList();
        if (jars.Count == 0)
            jars.Add(tile + new Vector2(0, -3));
        foreach (var jar in jars)
            for (int i = 0; i < 3; i++)
                effects.Add(location, "drain-stream", new Rectangle(0, 0, 16, 16), 6, jar * 64 + new Vector2(32, -24), to,
                    Color.Lerp(Textures.EssenceColour, Color.White, 0.3f), 2.2f + 0.8f * (float)Game1.random.NextDouble(), 0.2, i / 12.0,
                    swirl: 3 + Game1.random.Next(5), phase: Game1.random.NextDouble() * Math.PI * 2, arc: 80 + Game1.random.Next(40));
        effects.Add(location, "scan-sparkle", new Rectangle(0, 0, 16, 16), 6, to, null, Color.White, 3f, 0.06, 0.5);
    }

    /// <summary>Ingredients flying in: half a second rising and glowing, then an arc in, shrinking.</summary>
    private void DrawFlights(SpriteBatch b)
    {
        double now = Game1.currentGameTime.TotalGameTime.TotalSeconds;
        for (int i = flights.Count - 1; i >= 0; i--)
        {
            var f = flights[i];
            double t = now - f.Start;
            if (t >= FlightSeconds || f.Location != Game1.currentLocation)
            {
                if (t >= FlightSeconds)
                    pulseAt = now;
                flights.RemoveAt(i);
                continue;
            }
            Vector2 pos;
            float scale;
            if (t < 0.5)
            {
                float rise = (float)(t / 0.5);
                pos = f.From - new Vector2(0, 28 * rise) + new Vector2((float)Math.Sin(t * 40) * 2 * rise, 0);
                scale = 0.75f + 0.15f * rise;
            }
            else
            {
                float k = (float)((t - 0.5) / (FlightSeconds - 0.5));
                float ease = k * k * (3 - 2 * k);
                var start = f.From - new Vector2(0, 28);
                pos = Vector2.Lerp(start, f.To, ease) - new Vector2(0, (float)Math.Sin(ease * Math.PI) * 70);
                scale = MathHelper.Lerp(0.9f, 0.15f, ease);
            }
            var screen = Game1.GlobalToLocal(Game1.viewport, pos);
            var mid = screen + new Vector2(32, 32);
            // A glow behind it, then the item itself, centred as it shrinks.
            b.Draw(Textures.Get(ArtCatalog.Wellspring), mid, new Rectangle((int)(now * 12) % 8 * 32, 64, 32, 32), Textures.EssenceColour * 0.75f,
                (float)(now * 3), new Vector2(16, 16), 2.5f * scale + 0.6f, SpriteEffects.None, 0.995f);
            f.Item.drawInMenu(b, mid - new Vector2(32, 32) * scale, scale, 1f, 0.996f, StackDrawType.Hide, Color.White, false);
        }
    }

    private Vector2 Jar(Active a)
        => H.Nearby(a.Location, a.Tile, JarRules.Range, "EssenceJar").Where(p => H.JarAmount(p.Object) > 0).Select(p => p.Tile).DefaultIfEmpty(a.Tile + new Vector2(0, -3)).First();

    private void Collapse(Active a)
    {
        // One ingredient is lost and a little Murk is left behind; the item on the altar is safe.
        int lost = Math.Min(3, a.Run.MishapPedestal);
        Hold(a.Pedestals[lost]!, null);
        MurkService.Add(Game1.player, 15);
        Say(T("altar.collapsed"));
        Game1.playSound("serpentDie");
        a.Altar.modData.Remove(RunKey);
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
        if (!result.StartsWith("("))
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
        a.Altar.modData.Remove(RunKey);
        active = null;
    }

    // ---- Drawing: items on the altar and pedestals, the gauge and mishaps

    private void OnRendered(object? sender, RenderedWorldEventArgs e)
    {
        if (!Context.IsWorldReady)
            return;
        var b = e.SpriteBatch;
        double ms = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;
        storm.Draw(b);
        var views = Views().ToList();
        foreach (var (tile, o) in Game1.currentLocation.objects.Pairs)
        {
            string? kind = H.Kind(o);
            if (kind is not ("ImbuingAltar" or "ImbuingPedestal") || Held(o) is not { } item)
                continue;
            float lift = kind == "ImbuingAltar" ? 72 : 76;
            bool skip = false;
            foreach (var a in views)
            {
                int corner = Array.FindIndex(Corners, c => a.Tile + c == tile);
                if (corner < 0 && a.Altar != o)
                    continue;
                if (corner >= 0 && corner < a.Consumed)
                    skip = true;
                else if (corner >= 0 && a.Mishap == Mishap.FallenItem && a.MishapPedestal == corner)
                    lift = 8;
                else
                    lift += 8 + (float)Math.Sin(ms / 200 + tile.X) * 8;
            }
            if (skip)
                continue;
            var at = Game1.GlobalToLocal(Game1.viewport, tile * 64 + new Vector2(0, -lift));
            float scale = 0.75f;
            if (views.Any(v => v.Altar == o))
            {
                // Swells and glows as each ingredient lands in it.
                double since = Game1.currentGameTime.TotalGameTime.TotalSeconds - pulseAt;
                if (since is >= 0 and < 0.5)
                {
                    float bump = (float)Math.Sin(since / 0.5 * Math.PI);
                    scale += 0.35f * bump;
                    at -= new Vector2(32, 32) * 0.35f * bump;
                    b.Draw(Textures.Get(ArtCatalog.Wellspring), at + new Vector2(32 + 11 * bump, 32 + 11 * bump), new Rectangle((int)(ms / 80) % 8 * 32, 64, 32, 32),
                        Textures.EssenceColour * (0.7f * bump), 0f, new Vector2(16, 16), 3f + 2f * bump, SpriteEffects.None, 0.89f);
                }
            }
            item.drawInMenu(b, at, scale, 1f, 0.9f, StackDrawType.Hide, Color.White, false);
        }
        DrawFlights(b);

        foreach (var run in views)
        {
            var top = Game1.GlobalToLocal(Game1.viewport, run.Tile * 64 + new Vector2(-64, -176));
            var gauge = Textures.Get("stability-gauge");
            b.Draw(gauge, top, new Rectangle(0, 0, 48, 8), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 1f);
            int width = Math.Clamp(48 * run.Steadiness / Stability.Full, 2, 48);
            b.Draw(gauge, top, new Rectangle(48, 0, width, 8), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 1f);
            b.Draw(Game1.staminaRect, new Rectangle((int)top.X, (int)top.Y + 34, (int)(192 * run.Progress), 8), Color.Gold);
            var marks = Textures.Get("ritual-mishaps");
            int frame = (int)(ms / 150) % 4;
            if (run.Mishap == Mishap.MurkPuff)
                b.Draw(marks, Game1.GlobalToLocal(Game1.viewport, run.Tile * 64 + new Vector2(0, -96)), new Rectangle(frame * 16, 0, 16, 16), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 1f);
            else if (run.Mishap == Mishap.FallenItem)
                b.Draw(marks, Game1.GlobalToLocal(Game1.viewport, (run.Tile + Corners[run.MishapPedestal]) * 64 + new Vector2(0, -112)), new Rectangle(80, 0, 16, 16), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 1f);
            if (run.Waiting)
                b.Draw(marks, Game1.GlobalToLocal(Game1.viewport, run.Tile * 64 + new Vector2(0, -240)), new Rectangle(64, 0, 16, 16), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 1f);
        }
    }
}
