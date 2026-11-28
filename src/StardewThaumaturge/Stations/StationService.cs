using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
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

    public StationService(IModHelper helper, RitualService rituals, Func<ModConfig> config)
    {
        this.helper = helper;
        this.rituals = rituals;
        this.config = config;
        helper.Events.GameLoop.DayStarted += (_, _) => Overnight();
        helper.Events.GameLoop.TimeChanged += (_, _) => Gather();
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
                Game1.activeClickableMenu = new RecipeMenu(helper.Translation, Station.Cauldron);
                return true;
            case "ArcaneWorkbench":
                Game1.activeClickableMenu = new RecipeMenu(helper.Translation, Station.Workbench);
                return true;
            case "Distiller":
                UseDistiller(who, location, tile, o);
                return true;
            case "EssenceJar":
                Say(H.JarEssence(o) is { } e
                    ? helper.Translation.Get("jar.holds", new { amount = H.JarAmount(o), essence = T("essence." + e) })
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
        if (yield.Count == 0 || item.Stack < batch)
        {
            Say(yield.Count == 0 ? T("distiller.nothing") : helper.Translation.Get("distiller.batch", new { count = batch }));
            return;
        }
        H.Set(distiller, "Input", string.Join(';', yield.Select(y => $"{y.Essence}:{y.Amount * batch}")));
        if (id == "M:BrightCoal")
            Finish(location, tile, distiller);
        for (int i = 0; i < batch; i++)
            who.reduceActiveItemByOne();
        Game1.playSound("furnace");
        PlayerData.Did(who, "distilled");
    }

    private void Finish(GameLocation location, Vector2 tile, SObject distiller)
    {
        if (H.Text(distiller, "Input") is not { } input)
            return;
        H.Clear(distiller, "Input");
        H.Set(distiller, "Pending", input);
        Collect(location, tile, distiller);
    }

    /// <summary>Pours waiting essence into nearby jars; anything without a jar stays in the distiller.</summary>
    private void Collect(GameLocation location, Vector2 tile, SObject distiller)
    {
        if (H.Text(distiller, "Pending") is not { } pending)
            return;
        var left = new List<string>();
        foreach (var part in pending.Split(';'))
        {
            var bits = part.Split(':');
            var essence = Enum.Parse<Essence>(bits[0]);
            int rest = H.Pour(location, tile, essence, int.Parse(bits[1]));
            if (rest > 0)
                left.Add($"{essence}:{rest}");
        }
        if (left.Count == 0)
            H.Clear(distiller, "Pending");
        else
            H.Set(distiller, "Pending", string.Join(';', left));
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
        for (int i = 0; i < 6; i++)
        {
            var essence = (Essence)i;
            int want = capacity - bag[essence];
            if (want <= 0)
                continue;
            int got = H.Draw(location, tile, essence, want);
            bag.Add(essence, got, capacity);
            moved += got;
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
            int take = Math.Min(spring.MainAmount, capacity - bag[spring.Main]);
            bag.Add(spring.Main, take, capacity);
            spring.MainAmount -= take;
            int take2 = Math.Min(spring.SecondAmount, capacity - bag[spring.Second]);
            bag.Add(spring.Second, take2, capacity);
            spring.SecondAmount -= take2;
            PlayerData.SaveEssence(who, bag);
            Captured.Write(jar, spring);
            if (take + take2 > 0)
                Game1.playSound("wand");
        }
        Say(helper.Translation.Get("wellspring-jar.holds", new
        {
            name = T("wellspring." + spring.Type), main = spring.MainAmount, mainName = T("essence." + spring.Main),
            second = spring.SecondAmount, secondName = T("essence." + spring.Second),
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
        if (chests.Count == 0 || recipe.Essences.Any(e => H.Available(location, tile, e.Essence) < e.N))
            return;
        foreach (var chest in chests)
        {
            if (recipe.Inputs.Any(i => chest!.Items.CountId(Ids.Q(i.Item)) < i.N))
                continue;
            foreach (var input in recipe.Inputs)
                chest!.Items.ReduceId(Ids.Q(input.Item), input.N);
            foreach (var (essence, n) in recipe.Essences)
                H.Draw(location, tile, essence, n);
            var made = ItemRegistry.Create(Ids.Q(recipe.Output), recipe.Count);
            if (chest!.addItem(made) is { } over)
                Game1.createItemDebris(over, tile * 64, -1, location);
            return;
        }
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
