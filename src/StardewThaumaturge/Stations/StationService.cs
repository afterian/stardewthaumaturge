using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewThaumaturge.Magic;
using StardewThaumaturge.UI;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using SObject = StardewValley.Object;
using H = StardewThaumaturge.Stations.StationHelpers;

namespace StardewThaumaturge.Stations;

/// <summary>What clicking each placed station does, and what happens to them overnight and over time.</summary>
internal sealed class StationService
{
    private readonly IModHelper helper;
    private readonly RitualService rituals;
    private readonly Func<ModConfig> config;
    private readonly Effects effects;

    public StationService(IModHelper helper, RitualService rituals, Func<ModConfig> config, Effects effects)
    {
        this.effects = effects;
        this.helper = helper;
        this.rituals = rituals;
        this.config = config;
        helper.Events.GameLoop.DayStarted += (_, _) => Overnight();
        helper.Events.Display.RenderedWorld += (_, e) => DrawPour(e.SpriteBatch);
        helper.Events.GameLoop.TimeChanged += (_, _) => { Gather(); DistilDue(); };
    }

    private string T(string key) => helper.Translation.Get(key);
    private void Say(string message) => Game1.addHUDMessage(new HUDMessage(message, HUDMessage.newQuest_type));

    /// <summary>The player pressed use on a tile; true if a station (or the altar) took the press.</summary>
    public bool Interact(Farmer who, GameLocation location, Vector2 tile)
    {
        if (!location.objects.TryGetValue(tile, out var o) || H.Kind(o) is not { } kind)
            return false;
        var held = who.CurrentItem;
        switch (kind)
        {
            case "Cauldron":
                return UseMachine(who, location, tile, o, Station.Cauldron);
            case "ArcaneWorkbench":
                return UseMachine(who, location, tile, o, Station.Workbench);
            case "Distiller":
                UseDistiller(who, location, tile, o);
                return true;
            case "EssenceJar":
                Say(H.JarAmount(o) > 0
                    ? helper.Translation.Get("jar.holds", new { amount = H.JarAmount(o) })
                    : T("jar.empty"));
                return true;
            case "ChargingPedestal":
                Charge(who, location, tile);
                return true;
            case "HungryChest":
                OpenStorage(o, "HungryChest");
                return true;
            case "TwinMirror":
                OpenStorage(o, "Mirror");
                return true;
            case "SelfStirringCauldron":
                Game1.activeClickableMenu = new RecipeMenu(helper.Translation, Station.Cauldron, recipe =>
                {
                    H.Set(o, "Recipe", recipe.Id);
                    Say(helper.Translation.Get("stir.set", new { name = RecipeMenu.OutputName(recipe.Output) }));
                });
                return true;
            case "ImbuingAltar":
                rituals.UseAltar(who, location, tile, o);
                return true;
            case "ImbuingPedestal":
                rituals.UsePedestal(who, location, tile, o);
                return true;
            case "WellspringJar":
                return UseWellspringJar(who, location, o);
        }
        return false;
    }

    // ---- Distiller: like a keg; it works overnight.

    public void UseDistiller(Farmer who, GameLocation location, Vector2 tile, SObject distiller)
    {
        if (H.Text(distiller, "Pending") is { } pending)
        {
            Collect(location, tile, distiller);
            if (H.Text(distiller, "Pending") != null)
                Say(T("distiller.no-jar"));
            return;
        }
        if (H.Text(distiller, "Input") != null)
        {
            Say(T("distiller.working"));
            return;
        }
        if (who.CurrentItem is not SObject item || item.bigCraftable.Value)
        {
            Say(T("distiller.help"));
            return;
        }
        string id = Ids.NameOf(item) is { } name ? "M:" + name : item.ItemId;
        var yield = Distilling.Melt(id, item.Category);
        int batch = Distilling.BatchSize(id);
        if (yield == 0 || item.Stack < batch)
        {
            Say(yield == 0 ? T("distiller.nothing") : helper.Translation.Get("distiller.batch", new { count = batch }));
            return;
        }
        // The whole held stack goes in (up to 20, or 50 of the small things) and melts in two hours.
        int take = Distilling.Load(id, item.Stack);
        H.Set(distiller, "Input", yield * take);
        H.Set(distiller, "ReadyAt", Clock + Distilling.Minutes);
        if (id == "M:BrightCoal")
            Finish(location, tile, distiller);
        for (int i = 0; i < take; i++)
            who.reduceActiveItemByOne();
        Game1.playSound("furnace");
        PlayerData.Did(who, "distilled");
    }

    private void Finish(GameLocation location, Vector2 tile, SObject distiller)
    {
        if (H.Text(distiller, "Input") is not { } input)
            return;
        H.Clear(distiller, "Input");
        H.Clear(distiller, "ReadyAt");
        H.Set(distiller, "Pending", input);
        Collect(location, tile, distiller);
    }

    /// <summary>Pours waiting essence into nearby jars; anything without a jar stays in the distiller.</summary>
    private void Collect(GameLocation location, Vector2 tile, SObject distiller)
    {
        if (H.Text(distiller, "Pending") is not { } pending)
            return;
        int rest = H.Pour(location, tile, int.TryParse(pending, out int n) ? n : 0);
        if (rest <= 0)
            H.Clear(distiller, "Pending");
        else
            H.Set(distiller, "Pending", rest);
    }

    // ---- Cauldron: loaded and emptied like the game's machines

    private (GameLocation Location, Vector2 Pot, double Until)? pouring;

    /// <summary>While the essence pours, the wand is held out to the cauldron, glowing.</summary>
    private void DrawPour(Microsoft.Xna.Framework.Graphics.SpriteBatch b)
    {
        if (pouring is not { } p || !Context.IsWorldReady)
            return;
        var who = Game1.player;
        if (Game1.currentGameTime.TotalGameTime.TotalSeconds > p.Until || who.currentLocation != p.Location || WandService.Best(who) is not { } tier)
        {
            if (Game1.currentGameTime.TotalGameTime.TotalSeconds > p.Until)
                pouring = null;
            return;
        }
        WandService.DrawHeld(b, who, tier, p.Pot, Textures.EssenceColour, 3f, 0);
    }

    /// <summary>How fast the essence visibly pours from the wand into a cauldron.</summary>
    public const double PourPerSecond = 2;

    /// <summary>The time in game minutes since the farm began, for brewing.</summary>
    /// <remarks>
    /// The world's date, the same for everyone. (Each player's own days-played count differs, so a brew
    /// started by the host never finished for a farmhand.)
    /// </remarks>
    public static int Clock => Game1.Date.TotalDays * 1440 + Game1.timeOfDay / 100 * 60 + Game1.timeOfDay % 100;

    /// <summary>Whether a cauldron or workbench has finished. A time further off than a brew takes is from an older clock.</summary>
    public static bool IsReady(SObject machine)
    {
        int left = H.Int(machine, "ReadyAt") - Clock;
        return left <= 0 || left > Catalog.BrewMinutes;
    }

    /// <summary>The learned recipe this held item brews: the one chosen in the cauldron's list if several use it.</summary>
    public static MagicRecipe? CauldronRecipe(Farmer who, SObject cauldron, Item? held)
    {
        if (held == null)
            return null;
        var matches = RecipeMenu.Available(who, Station.Cauldron).Where(r => Ids.Q(r.Inputs[0].Item) == held.QualifiedItemId).ToList();
        return matches.FirstOrDefault(r => r.Id == H.Text(cauldron, "Recipe")) ?? matches.FirstOrDefault();
    }

    /// <summary>The machine kind each station is placed as.</summary>
    public static string KindOf(Station station) => station == Station.Cauldron ? "Cauldron" : "ArcaneWorkbench";

    /// <summary>Whether this item goes into any recipe (learned or not) at that station.</summary>
    public static bool IsIngredient(Item item, Station station)
        => Catalog.Magic.Any(r => r.Station == station && (station == Station.Cauldron
            ? Ids.Q(r.Inputs[0].Item) == item.QualifiedItemId
            : r.Inputs.Any(i => Ids.Q(i.Item) == item.QualifiedItemId)));

    /// <summary>A cauldron or workbench touching the player whose work is ready to collect.</summary>
    public static Vector2? ReadyMachineBeside(Farmer who)
        => MachineBeside(who, o => H.Kind(o) is "Cauldron" or "ArcaneWorkbench" && H.Text(o, "Brewing") != null && IsReady(o)
            || H.Kind(o) == "Distiller" && H.Text(o, "Pending") != null);

    /// <summary>A station of this kind touching the player that the held item goes into.</summary>
    public static Vector2? MachineFor(Farmer who, Item item)
        => MachineBeside(who, o => H.Kind(o) switch
        {
            "Cauldron" => IsIngredient(item, Station.Cauldron),
            "ArcaneWorkbench" => IsIngredient(item, Station.Workbench),
            "Distiller" => Meltable(item),
            _ => false,
        });

    /// <summary>Whether the Distiller can melt this item down.</summary>
    public static bool Meltable(Item item)
        => item is SObject o && !o.bigCraftable.Value && Distilling.Melt(Ids.NameOf(o) is { } name ? "M:" + name : o.ItemId, o.Category) > 0;

    /// <summary>A placed thing on a tile touching the player (the one in front first).</summary>
    public static Vector2? MachineBeside(Farmer who, Func<SObject, bool> which)
    {
        var at = who.Tile;
        var ahead = at + Utility.DirectionsTileVectors[who.FacingDirection];
        var tiles = new[] { ahead, at }.Concat(Enumerable.Range(0, 9).Select(i => at + new Vector2(i % 3 - 1, i / 3 - 1)));
        foreach (var tile in tiles)
            if (who.currentLocation.objects.TryGetValue(tile, out var o) && which(o))
                return tile;
        return null;
    }

    private static int Have(Farmer who, string reference) => who.Items.CountId(Ids.Q(reference));

    /// <summary>Whether the bag holds every item the recipe needs (0 means "needed, not used up").</summary>
    public static bool HasItems(Farmer who, MagicRecipe recipe) => recipe.Inputs.All(i => Have(who, i.Item) >= Math.Max(1, i.N));

    /// <summary>
    /// The learned Workbench recipe the held item starts: the one chosen in the list if it uses that item,
    /// else one the bag has everything for (the held item as its main part first), else the first that uses it.
    /// </summary>
    public static MagicRecipe? WorkbenchRecipe(Farmer who, SObject bench, Item? held)
    {
        if (held == null)
            return null;
        var uses = RecipeMenu.Available(who, Station.Workbench).Where(r => r.Inputs.Any(i => Ids.Q(i.Item) == held.QualifiedItemId)).ToList();
        if (uses.Count == 0)
            return null;
        return uses.FirstOrDefault(r => r.Id == H.Text(bench, "Recipe"))
            ?? uses.Where(r => HasItems(who, r)).OrderBy(r => Ids.Q(r.Inputs[0].Item) == held.QualifiedItemId ? 0 : 1).FirstOrDefault()
            ?? uses[0];
    }

    private bool UseMachine(Farmer who, GameLocation location, Vector2 tile, SObject cauldron, Station station)
    {
        if (H.Text(cauldron, "Brewing") is { } brewing)
        {
            var recipe = Catalog.Magic.FirstOrDefault(r => r.Id == brewing);
            if (recipe != null && !IsReady(cauldron))
            {
                Say(helper.Translation.Get("cauldron.brewing", new { name = RecipeMenu.OutputName(recipe.Output) }));
                return true;
            }
            H.Clear(cauldron, "Brewing");
            H.Clear(cauldron, "ReadyAt");
            if (recipe != null)
            {
                who.addItemByMenuIfNecessary(ItemRegistry.Create(Ids.Q(recipe.Output), recipe.Count));
                Game1.playSound("coin");
            }
            return true;
        }

        var make = station == Station.Cauldron ? CauldronRecipe(who, cauldron, who.CurrentItem) : WorkbenchRecipe(who, cauldron, who.CurrentItem);
        // A wand in hand at the Workbench is the upgrade only when everything else is there; otherwise the list.
        if (make != null && station == Station.Workbench && WandService.TierOf(who.CurrentItem) != null && !HasItems(who, make))
            make = null;
        if (make != null)
        {
            int count = Math.Max(1, make.Inputs[0].N);
            var bag = PlayerData.Essence(who);
            var missing = station == Station.Workbench
                ? make.Inputs.Where(i => Have(who, i.Item) < Math.Max(1, i.N)).Select(i => $"{Math.Max(1, i.N)} {ItemRegistry.GetDataOrErrorItem(Ids.Q(i.Item)).DisplayName}").ToList()
                : new List<string>();
            if (who.CurrentItem!.Stack < count)
                Say(helper.Translation.Get("cauldron.needs", new { count, name = who.CurrentItem.DisplayName }));
            else if (missing.Count > 0)
                Say(helper.Translation.Get("workbench.missing", new { name = RecipeMenu.OutputName(make.Output), items = string.Join(", ", missing) }));
            else if (WandService.Best(who) == null && make.Essence > 0)
                Say(T("recipe.need-wand"));
            else if (!bag.Has(make.Essence))
                Say(helper.Translation.Get("cauldron.no-essence", new { amount = make.Essence, have = bag.Total }));
            else
            {
                if (station == Station.Cauldron)
                    who.Items.ReduceId(who.CurrentItem!.QualifiedItemId, count);
                else
                    foreach (var input in make.Inputs.Where(i => i.N > 0))
                        who.Items.ReduceId(Ids.Q(input.Item), input.N);
                bag.TrySpend(make.Essence);
                PlayerData.SaveEssence(who, bag);
                H.Set(cauldron, "Brewing", make.Id);
                H.Set(cauldron, "ReadyAt", Clock + Catalog.BrewMinutes);
                PlayerData.Did(who, station == Station.Cauldron ? "cauldron" : "workbench");
                // The essence pours out of the wand into the pot.
                var to = tile * 64 + new Vector2(32, -16);
                // Essence pours out of the wand at two a second: a thick stream of big swirling motes, and a
                // flash and chime in the pot for each one.
                // The motes leave the wand tip (following you if you step about) and arc over into the pot,
                // close together so they read as one trail joining you to the cauldron.
                var from = WandService.Tip(who, to);
                Vector2 Wand() => Game1.player.currentLocation == location ? WandService.Tip(Game1.player, to) : from;
                double seconds = make.Essence / PourPerSecond;
                for (int i = 0; i < seconds * 12; i++)
                    effects.Add(location, "drain-stream", new Rectangle(0, 0, 16, 16), 6, from, to,
                        Color.Lerp(Textures.EssenceColour, Color.White, 0.3f), 2.2f + 0.8f * (float)Game1.random.NextDouble(), 0.18, i / 12.0,
                        swirl: 3 + Game1.random.Next(5), phase: Game1.random.NextDouble() * Math.PI * 2, arc: 96 + Game1.random.Next(20), fromNow: Wand);
                pouring = (location, to, Game1.currentGameTime.TotalGameTime.TotalSeconds + seconds);
                for (int i = 1; i <= make.Essence; i++)
                {
                    double at = i / PourPerSecond;
                    effects.Add(location, "scan-sparkle", new Rectangle(0, 0, 16, 16), 6, to, null, Color.White, 4f, 0.06, at);
                    DelayedAction.playSoundAfterDelay("crystal", (int)(at * 1000), location);
                }
                Game1.playSound("bubbles");
                Say(helper.Translation.Get("cauldron.started", new { name = RecipeMenu.OutputName(make.Output), amount = make.Essence }));
            }
            return true;
        }

        // An ingredient whose recipe isn't learned yet: say where to learn it, rather than open the list.
        if (who.CurrentItem is { } item && WandService.TierOf(item) == null && IsIngredient(item, station)
            && Catalog.Magic.FirstOrDefault(r => r.Station == station && r.Inputs.Any(i => Ids.Q(i.Item) == item.QualifiedItemId)) is { } unknown)
        {
            Say(helper.Translation.Get("cauldron.learn-first", new { item = item.DisplayName, name = RecipeMenu.OutputName(unknown.Output),
                entry = helper.Translation.Get($"almanac.entry.{unknown.Entry}.name").ToString() }));
            return true;
        }

        // Anything else: the recipe list. Choosing one decides what an item used by several recipes makes.
        Game1.activeClickableMenu = new RecipeMenu(helper.Translation, station, recipe =>
        {
            H.Set(cauldron, "Recipe", recipe.Id);
            var input = ItemRegistry.Create(Ids.Q(recipe.Inputs[0].Item));
            Say(helper.Translation.Get("cauldron.chosen", new { count = Math.Max(1, recipe.Inputs[0].N), item = input.DisplayName, name = RecipeMenu.OutputName(recipe.Output) }));
        });
        return true;
    }

    // ---- Charging pedestal

    public void Charge(Farmer who, GameLocation location, Vector2 tile)
    {
        int capacity = WandService.Capacity(who);
        if (capacity == 0)
        {
            Say(T("pedestal.no-wand"));
            return;
        }
        var bag = PlayerData.Essence(who);
        int moved = 0;
        if (capacity > bag.Total)
        {
            moved = H.Draw(location, tile, capacity - bag.Total);
            bag.Add(moved, capacity);
        }
        PlayerData.SaveEssence(who, bag);
        Say(moved > 0 ? helper.Translation.Get("pedestal.charged", new { amount = moved }) : T("pedestal.nothing"));
        if (moved > 0)
            Game1.playSound("powerup");
    }

    // ---- Shared storage: hungry chests, twin mirrors

    public static string StorageId(SObject o, string kind)
    {
        if (H.Text(o, "Storage") is not { } id)
            H.Set(o, "Storage", id = $"{Ids.Prefix}_{kind}_{Guid.NewGuid():N}");
        return id;
    }

    public static void OpenStorage(SObject o, string kind)
    {
        var inventory = Game1.player.team.GetOrCreateGlobalInventory(StorageId(o, kind));
        OpenInventory(inventory);
    }

    public static void OpenInventory(StardewValley.Inventories.Inventory inventory)
    {
        while (inventory.Count < 36)
            inventory.Add(null);
        Game1.activeClickableMenu = new ItemGrabMenu(inventory, false, true, InventoryMenu.highlightAllItems,
            (item, who) =>
            {
                int slot = -1;
                for (int i = 0; i < inventory.Count; i++)
                {
                    if (inventory[i] != null && inventory[i].canStackWith(item))
                        item.Stack = inventory[i].addToStack(item);
                    if (item.Stack <= 0) break;
                    if (slot < 0 && inventory[i] == null) slot = i;
                }
                if (item.Stack > 0 && slot >= 0) { inventory[slot] = item; who.removeItemFromInventory(item); }
                else if (item.Stack <= 0) who.removeItemFromInventory(item);
                else return;
                OpenInventory(inventory);
            }, null,
            (item, who) =>
            {
                if (who.couldInventoryAcceptThisItem(item))
                {
                    inventory[inventory.IndexOf(item)] = null;
                    who.addItemToInventory(item);
                    OpenInventory(inventory);
                }
            }, false, true, true, true, true, 0, null, -1);
    }

    // ---- Wellspring jar

    private bool UseWellspringJar(Farmer who, GameLocation location, SObject jar)
    {
        var spring = Captured.Read(jar);
        if (spring == null)
        {
            Say(T("wellspring-jar.empty"));
            return true;
        }
        if (spring.Type == WellspringType.Hungry && who.CurrentItem is SObject food && !food.bigCraftable.Value && Ids.NameOf(food) == null)
        {
            if (HungryRules.Feed(spring))
            {
                who.reduceActiveItemByOne();
                Captured.Write(jar, spring);
                Game1.playSound("eat");
            }
            else
                Say(T("wellspring-jar.full"));
            return true;
        }
        if (WandService.TierOf(who.CurrentItem) != null)
        {
            var bag = PlayerData.Essence(who);
            int capacity = WandService.Capacity(who);
            int take = Math.Max(0, Math.Min(spring.Amount, capacity - bag.Total));
            bag.Add(take, capacity);
            spring.Amount -= take;
            PlayerData.SaveEssence(who, bag);
            Captured.Write(jar, spring);
            if (take > 0)
                Game1.playSound("wand");
        }
        Say(helper.Translation.Get("wellspring-jar.holds", new
        {
            name = T("wellspring." + spring.Type), amount = spring.Amount,
        }));
        return true;
    }

    // ---- Overnight and every ten minutes

    /// <summary>Host only: distillers finish, self-stirring cauldrons make, lamps work, empowered cans keep soil wet.</summary>
    public void Overnight()
    {
        if (!Context.IsMainPlayer || !config().Enabled)
            return;
        Utility.ForEachLocation(location =>
        {
            foreach (var (tile, o) in location.objects.Pairs.ToList())
            {
                switch (H.Kind(o))
                {
                    case "Distiller":
                        Finish(location, tile, o);
                        Collect(location, tile, o);
                        break;
                    case "SelfStirringCauldron":
                        Stir(location, tile, o);
                        break;
                    case "GrowthLamp":
                        foreach (var dirt in Dirts(location, tile, 2))
                            if (dirt.crop != null && dirt.state.Value == HoeDirt.watered && Game1.random.NextDouble() < 0.35)
                                dirt.crop.newDay(HoeDirt.watered);
                        break;
                    case "FertilityLamp":
                        foreach (var animal in location.animals.Values.Where(a => Vector2.Distance(a.Tile, tile) <= 8))
                        {
                            animal.friendshipTowardFarmer.Value = Math.Min(1000, animal.friendshipTowardFarmer.Value + 8);
                            animal.happiness.Value = 255;
                        }
                        break;
                }
            }
            return true;
        });
    }

    private static IEnumerable<HoeDirt> Dirts(GameLocation location, Vector2 centre, int range)
    {
        for (int dx = -range; dx <= range; dx++)
            for (int dy = -range; dy <= range; dy++)
                if (location.terrainFeatures.TryGetValue(centre + new Vector2(dx, dy), out var f) && f is HoeDirt dirt)
                    yield return dirt;
    }

    /// <summary>Makes its recipe once if a chest touching it holds the items and nearby jars the essence.</summary>
    public void Stir(GameLocation location, Vector2 tile, SObject cauldron)
    {
        var recipe = Catalog.Magic.FirstOrDefault(r => r.Id == H.Text(cauldron, "Recipe"));
        if (recipe == null)
            return;
        var chests = new[] { new Vector2(1, 0), new Vector2(-1, 0), new Vector2(0, 1), new Vector2(0, -1) }
            .Select(d => location.objects.TryGetValue(tile + d, out var o) ? o as Chest : null).Where(c => c != null).ToList();
        if (chests.Count == 0 || H.Available(location, tile) < recipe.Essence)
            return;
        foreach (var chest in chests)
        {
            if (recipe.Inputs.Any(i => chest!.Items.CountId(Ids.Q(i.Item)) < i.N))
                continue;
            foreach (var input in recipe.Inputs)
                chest!.Items.ReduceId(Ids.Q(input.Item), input.N);
            H.Draw(location, tile, recipe.Essence);
            var made = ItemRegistry.Create(Ids.Q(recipe.Output), recipe.Count);
            if (chest!.addItem(made) is { } over)
                Game1.createItemDebris(over, tile * 64, -1, location);
            return;
        }
    }

    /// <summary>Distillers whose two hours are up pour into their jars (host only; overnight finishes the rest).</summary>
    public void DistilDue()
    {
        if (!Context.IsMainPlayer || !config().Enabled)
            return;
        int now = Clock;
        Utility.ForEachLocation(location =>
        {
            foreach (var (tile, o) in location.objects.Pairs.Where(p => H.Kind(p.Value) == "Distiller").ToList())
                if (H.Text(o, "Input") != null && H.Text(o, "ReadyAt") != null && H.Int(o, "ReadyAt") <= now)
                    Finish(location, tile, o);
            return true;
        });
    }

    /// <summary>Hungry chests pull in loose items within two tiles.</summary>
    public void Gather()
    {
        if (!Context.IsMainPlayer || !config().Enabled)
            return;
        Utility.ForEachLocation(location =>
        {
            if (location.debris.Count == 0)
                return true;
            foreach (var (tile, o) in location.objects.Pairs.Where(p => H.Kind(p.Value) == "HungryChest").ToList())
            {
                var inventory = Game1.player.team.GetOrCreateGlobalInventory(StorageId(o, "HungryChest"));
                for (int i = location.debris.Count - 1; i >= 0; i--)
                {
                    var d = location.debris[i];
                    if (d.item == null || d.Chunks.Count == 0 || Vector2.Distance(d.Chunks[0].position.Value / 64f, tile) > 2.5f)
                        continue;
                    if (inventory.Count(x => x != null) >= 36)
                        break;
                    inventory.Add(d.item);
                    location.debris.RemoveAt(i);
                }
            }
            return true;
        });
    }
}
