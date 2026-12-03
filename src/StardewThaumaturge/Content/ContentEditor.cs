using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Core;
using StardewValley;
using StardewValley.GameData;
using StardewValley.GameData.BigCraftables;
using StardewValley.GameData.Crops;
using StardewValley.GameData.Objects;
using StardewValley.GameData.Shops;
using StardewValley.GameData.Weapons;
using StardewValley.GameData.WildTrees;

namespace StardewThaumaturge.Content;

/// <summary>Adds the mod's items, recipes, plants, trees, shop, letters and textures to the game.</summary>
internal sealed class ContentEditor
{
    private readonly IModHelper helper;
    private readonly Composer composer;
    public const string HoarderShop = Ids.Prefix + "_Hoarder";

    public ContentEditor(IModHelper helper)
    {
        this.helper = helper;
        composer = new Composer(helper);
        helper.Events.Content.AssetRequested += OnAssetRequested;
        helper.Events.GameLoop.DayStarted += (_, _) => { CheckLetter(Game1.player); CheckChapterGifts(Game1.player); LearnRecipes(Game1.player); };
        helper.Events.GameLoop.SaveLoaded += (_, _) => { LearnRecipes(Game1.player); SwapOldWands(Game1.player); };
        // Checked as the day ends too, so a letter earned today is in the mailbox tomorrow morning.
        helper.Events.GameLoop.DayEnding += (_, _) => { CheckLetter(Game1.player); CheckBrewLetter(Game1.player); CheckChapterGifts(Game1.player); };
    }

    private string T(string key) => helper.Translation.Get(key);

    public static string Mail(string name) => Ids.Prefix + "_" + name;

    /// <summary>The mail text for the first letter: two items, then the title.</summary>
    public string LetterText() =>
        $"{T("mail.wizard.text")}%item id {Ids.QLens} 1 %%%item id {Ids.QAlmanac} 1 %%[#]{T("mail.wizard.title")}";

    /// <summary>Sends the Wizard's letter (for tomorrow) once the player has been in his tower.</summary>
    public bool CheckLetter(Farmer who)
    {
        if (!who.locationsVisited.Contains("WizardHouse") || who.hasOrWillReceiveMail(Ids.WizardMail))
            return false;
        who.mailForTomorrow.Add(Ids.WizardMail);
        return true;
    }

    /// <summary>The morning after the wand first holds essence, the Wizard says what to do with it.</summary>
    public bool CheckBrewLetter(Farmer who)
    {
        if (!PlayerData.Set(who, Ids.Flags).Contains("drained") || who.hasOrWillReceiveMail(Mail("Brew")))
            return false;
        who.mailForTomorrow.Add(Mail("Brew"));
        return true;
    }

    /// <summary>A thank-you letter with a small gift for each chapter whose goals are all done.</summary>
    public void CheckChapterGifts(Farmer who)
    {
        var state = PlayerData.Guide(who);
        for (int chapter = 1; chapter <= Core.Almanac.BuiltChapters; chapter++)
        {
            string id = Mail("Gift" + chapter);
            if (Core.Almanac.ChapterComplete(chapter, state) && !who.hasOrWillReceiveMail(id))
                who.mailForTomorrow.Add(id);
        }
    }

    /// <summary>Teaches the crafting recipes of every Almanac entry the player knows.</summary>
    public void LearnRecipes(Farmer who)
    {
        var bought = PlayerData.Bought(who);
        foreach (var entry in Core.Almanac.Entries)
            if (Core.Almanac.Knows(entry, bought))
                foreach (string recipe in entry.Recipes)
                    who.craftingRecipes.TryAdd(Ids.Item(recipe), 0);
    }

    private static readonly (string Item, int Price)[] HoarderStock =
    {
        ("M:EssenceCrystal", 500),
        ("M:LostPage", 1500), ("M:ArcaneAlloy", 600),
        ("M:MoonwoodSeed", 5000), ("M:TopHat", 1000), ("72", 2000), ("74", 50000),
    };

    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        var name = e.NameWithoutLocale;
        if (name.StartsWith($"Mods/{Ids.Prefix}/"))
        {
            string sheet = name.Name[(name.Name.LastIndexOf('/') + 1)..];
            if (File.Exists(Path.Combine(helper.DirectoryPath, "assets", "sprites", sheet + ".png")))
                e.LoadFromModFile<Texture2D>($"assets/sprites/{sheet}.png", AssetLoadPriority.Exclusive);
            else
                e.LoadFrom(() => composer.Compose(sheet) ?? throw new InvalidOperationException("No texture " + sheet), AssetLoadPriority.Exclusive);
        }
        else if (name.IsEquivalentTo("Data/Objects"))
            e.Edit(asset => AddObjects(asset.AsDictionary<string, ObjectData>().Data));
        else if (name.IsEquivalentTo("Data/Weapons"))
            e.Edit(asset => AddWands(asset.AsDictionary<string, WeaponData>().Data));
        else if (name.IsEquivalentTo("Data/BigCraftables"))
            e.Edit(asset => AddBigCraftables(asset.AsDictionary<string, BigCraftableData>().Data));
        else if (name.IsEquivalentTo("Data/CraftingRecipes"))
            e.Edit(asset => AddCraftingRecipes(asset.AsDictionary<string, string>().Data));
        else if (name.IsEquivalentTo("Data/hats"))
            e.Edit(asset => asset.AsDictionary<string, string>().Data[Ids.Item("SeersSpectacles")] =
                $"Seers Spectacles/{T("item.SeersSpectacles.text")}/true/true//{T("item.SeersSpectacles.name")}/0/{Slashed("seers-spectacles")}");
        else if (name.IsEquivalentTo("Data/Boots"))
            e.Edit(asset => asset.AsDictionary<string, string>().Data[Ids.Item("WayfarerBoots")] =
                $"Wayfarer Boots/{T("item.WayfarerBoots.text")}/250/0/1/0/{T("item.WayfarerBoots.name")}//0/{Slashed("wayfarer-boots")}");
        else if (name.IsEquivalentTo("Data/Crops"))
            e.Edit(asset => AddCrops(asset.AsDictionary<string, CropData>().Data));
        else if (name.IsEquivalentTo("Data/WildTrees"))
            e.Edit(asset => AddTrees(asset.AsDictionary<string, WildTreeData>().Data));
        else if (name.IsEquivalentTo("Data/Shops"))
            e.Edit(asset => AddShop(asset.AsDictionary<string, ShopData>().Data));
        else if (name.IsEquivalentTo("Data/mail"))
            e.Edit(asset => AddMail(asset.AsDictionary<string, string>().Data));
    }

    /// <summary>Wands were plain objects before 0.10.0: swap any in the bag for the swung kind.</summary>
    public static void SwapOldWands(Farmer who)
    {
        for (int i = 0; i < who.Items.Count; i++)
            if (who.Items[i] is { } item && item.QualifiedItemId.StartsWith("(O)") && Ids.NameOf(item) is { } n && Ids.IsWand(n))
                who.Items[i] = ItemRegistry.Create(Ids.QItem(n));
    }

    /// <summary>Hat and boot data is split on "/", so their texture names use backslashes.</summary>
    private static string Slashed(string sheet) => Ids.Texture(sheet).Replace("/", "\\");

    private void AddObjects(IDictionary<string, ObjectData> data)
    {
        foreach (var thing in Catalog.Things.Where(t => !Ids.IsWand(t.Name)))
        {
            var o = Object(thing.Name, Ids.Texture(thing.Sheet), thing.Frame, thing.Price);
            if (thing.Name is "SeersLens" or "Almanac")
            {
                o.CanBeTrashed = false;
                o.CanBeGivenAsGift = false;
            }
            if (thing.Name.EndsWith("Seed") || thing.Name == Catalog.BeanSeeds)
            {
                o.Category = StardewValley.Object.SeedsCategory;
                o.Type = thing.Name == Catalog.BeanSeeds ? "Seeds" : "Basic";
            }
            data[Ids.Item(thing.Name)] = o;
        }
        foreach (var (ring, sheet, frame) in new[] { ("EssenceLocket", "essence-locket", 0), ("WardRing", "ward-ring", 0) })
        {
            var o = Object(ring, Ids.Texture(sheet), frame, 500);
            o.Category = StardewValley.Object.ringCategory;
            o.Type = "Ring";
            data[Ids.Item(ring)] = o;
        }
    }

    /// <summary>Wands are light swung weapons: the swing casts, the hit itself is a tap.</summary>
    private void AddWands(IDictionary<string, WeaponData> data)
    {
        foreach (var thing in Catalog.Things.Where(t => Ids.IsWand(t.Name)))
        {
            int tier = thing.Frame;
            data[Ids.Item(thing.Name)] = new WeaponData
            {
                Name = "Thaumaturge " + thing.Name,
                DisplayName = T($"item.{thing.Name}.name"),
                Description = T($"item.{thing.Name}.text"),
                MinDamage = 1 + tier * 2,
                MaxDamage = 3 + tier * 3,
                Knockback = 0.6f,
                Speed = 2,
                Precision = 0,
                Defense = 0,
                Type = 3,
                MineBaseLevel = -1,
                MineMinLevel = -1,
                AreaOfEffect = 0,
                CritChance = 0.02f,
                CritMultiplier = 3f,
                CanBeLostOnDeath = false,
                Texture = Ids.Texture(thing.Sheet),
                SpriteIndex = thing.Frame,
            };
        }
    }

    private ObjectData Object(string name, string texture, int frame, int price) => new()
    {
        Name = "Thaumaturge " + name,
        DisplayName = T($"item.{name}.name"),
        Description = T($"item.{name}.text"),
        Type = "Basic",
        Category = 0,
        Price = price,
        Edibility = -300,
        Texture = texture,
        SpriteIndex = frame,
        ExcludeFromShippingCollection = true,
    };

    private void AddBigCraftables(IDictionary<string, BigCraftableData> data)
    {
        foreach (var big in Catalog.Bigs)
        {
            data[Ids.Item(big.Name)] = new BigCraftableData
            {
                Name = "Thaumaturge " + big.Name,
                DisplayName = T($"item.{big.Name}.name"),
                Description = T($"item.{big.Name}.text"),
                Price = 100,
                CanBePlacedIndoors = true,
                CanBePlacedOutdoors = true,
                IsLamp = big.Lamp,
                Texture = Ids.Texture(big.Sheet),
                SpriteIndex = big.Frame,
                // The Garden Ward keeps crows off its 17x17, as the game's own scarecrows do (radius 12 covers the corners).
                ContextTags = big.Name == "GardenWard" ? new List<string> { "crow_scare", "crow_scare_radius_12" } : null,
            };
        }
    }

    private void AddCraftingRecipes(IDictionary<string, string> data)
    {
        foreach (var craft in Catalog.Crafts)
        {
            string inputs = string.Join(' ', craft.Inputs.Select(i => $"{Ids.Q(i.Item)} {i.N}"));
            bool big = Catalog.Bigs.Any(b => b.Name == craft.Output);
            string output = (Ids.IsWand(craft.Output) ? Ids.QItem(craft.Output) : Ids.Item(craft.Output)) + (craft.Count > 1 ? " " + craft.Count : "");
            data[Ids.Item(craft.Output)] = $"{inputs}/Home/{output}/{(big ? "true" : "false")}/none/{T($"item.{craft.Output}.name")}";
        }
    }

    private void AddCrops(IDictionary<string, CropData> data)
    {
        data[Ids.Item(Catalog.BeanSeeds)] = new CropData
        {
            Seasons = new List<Season> { Season.Spring, Season.Summer, Season.Fall },
            DaysInPhase = new List<int> { 1, 2, 2, 3 },
            RegrowDays = 4,
            HarvestItemId = Ids.QItem(Catalog.Crystal),
            HarvestMinStack = 2,
            HarvestMaxStack = 2,
            Texture = Ids.Texture("bean-crops"),
            SpriteIndex = 0,
        };
    }

    private void AddTrees(IDictionary<string, WildTreeData> data)
    {
        foreach (var (kind, wood, chance) in new[] { ("Elderwood", "ElderwoodWood", 0.3f), ("Moonwood", "MoonwoodWood", 0.18f) })
        {
            var textures = new List<WildTreeTextureData>();
            foreach (var season in new[] { Season.Summer, Season.Fall, Season.Winter })
                textures.Add(new WildTreeTextureData { Season = season, Texture = Ids.Texture($"{kind.ToLowerInvariant()}-{season.ToString().ToLowerInvariant()}") });
            textures.Add(new WildTreeTextureData { Texture = Ids.Texture($"{kind.ToLowerInvariant()}-spring") });

            data[Ids.Item(kind)] = new WildTreeData
            {
                Textures = textures,
                SeedItemId = Ids.QItem(kind + "Seed"),
                SeedPlantable = true,
                GrowthChance = chance,
                FertilizedGrowthChance = 1f,
                SeedSpreadChance = 0.03f,
                SeedOnShakeChance = 0.05f,
                SeedOnChopChance = 0.75f,
                DropWoodOnChop = false,
                IsLeafy = true,
                IsLeafyInFall = true,
                GrowsMoss = false,
                ChopItems = new List<WildTreeChopItemData>
                {
                    new() { Id = "Wood", ItemId = Ids.QItem(wood), MinStack = 4, MaxStack = 8, Chance = 1f },
                },
                ShakeItems = kind == "Elderwood"
                    ? new List<WildTreeItemData> { new() { Id = "Bean", ItemId = Ids.QItem("EssenceBean"), Chance = 0.35f } }
                    : new List<WildTreeItemData>(),
                TapItems = new List<WildTreeTapItemData> { new() { Id = "Sap", ItemId = "(O)92", DaysUntilReady = 3, MinStack = 3, MaxStack = 8, Chance = 1f } },
            };
        }
    }

    private void AddShop(IDictionary<string, ShopData> data)
    {
        data[HoarderShop] = new ShopData
        {
            Owners = new List<ShopOwnerData>
            {
                new() { Id = "Hoarder", Name = "AnyOrNone", Portrait = Ids.Texture("hoarder-portrait"), Dialogues = new List<ShopDialogueData> { new() { Id = "Hello", Dialogue = T("hoarder.hello") } } },
            },
            Items = HoarderStock.Select(s => new ShopItemData { Id = Ids.Q(s.Item), ItemId = Ids.Q(s.Item), Price = s.Price }).ToList(),
        };
    }

    private void AddMail(IDictionary<string, string> data)
    {
        data[Ids.WizardMail] = LetterText();
        data[Mail("Brew")] = $"{T("mail.brew.text")}%item id (O)334 3 %%[#]{T("mail.brew.title")}";
        var gifts = new[] { "(O)338 5", "(O)335 5", "(O)334 10", "(O)336 5", "(O)337 1", "(O)72 3", "(O)74 1" };
        for (int chapter = 1; chapter <= Core.Almanac.BuiltChapters; chapter++)
            data[Mail("Gift" + chapter)] = $"{T("mail.gift." + chapter)}%item id {gifts[chapter - 1]} %%[#]{T("mail.gift.title")}";
    }
}
