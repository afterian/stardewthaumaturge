using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewThaumaturge.Golems;
using StardewThaumaturge.Integrations;
using StardewThaumaturge.Magic;
using StardewThaumaturge.Scanning;
using StardewThaumaturge.Stations;
using StardewThaumaturge.Testing;
using StardewThaumaturge.UI;
using StardewThaumaturge.Wellsprings;
using StardewThaumaturge.World;
using StardewValley;
using SObject = StardewValley.Object;

namespace StardewThaumaturge;

/// <summary>The mod's services, shared with the play-test.</summary>
internal sealed class Services
{
    public IModHelper Helper { get; init; } = null!;
    public IMonitor Monitor { get; init; } = null!;
    public IManifest Manifest { get; init; } = null!;
    public Func<ModConfig> Config { get; init; } = null!;
    public ContentEditor Content { get; init; } = null!;
    public Effects Effects { get; init; } = null!;
    public WellspringService Wellsprings { get; init; } = null!;
    public WellspringRenderer Renderer { get; init; } = null!;
    public ScanTargets Targets { get; init; } = null!;
    public WandService Wand { get; init; } = null!;
    public FocusService Foci { get; init; } = null!;
    public StationService Stations { get; init; } = null!;
    public RitualService Rituals { get; init; } = null!;
    public GolemService Golems { get; init; } = null!;
    public GolemRenderer GolemRenderer { get; init; } = null!;
    public GolemControls GolemControls { get; init; } = null!;
    public GearService Gear { get; init; } = null!;
    public MurkService Murk { get; init; } = null!;
    public CompanionService Companions { get; init; } = null!;
    public GardenService Garden { get; init; } = null!;
    public Func<Vector2, bool> Use { get; set; } = _ => false;
    /// <summary>The mod itself, so the play-test can press buttons on it.</summary>
    public object Mod { get; set; } = null!;
}

/// <summary>Mod entry point: builds the services and routes the use button.</summary>
public sealed class ModEntry : Mod
{
    private ModConfig config = new();
    private Services s = null!;

    public override void Entry(IModHelper helper)
    {
        config = helper.ReadConfig<ModConfig>();
        Func<ModConfig> settings = () => config;

        var content = new ContentEditor(helper);
        var effects = new Effects(helper);
        var wellsprings = new WellspringService(helper, Monitor, settings);
        var renderer = new WellspringRenderer(helper, wellsprings, settings);
        var targets = new ScanTargets(helper.Translation, wellsprings);
        var rituals = new RitualService(helper, effects);
        var golems = new GolemService(helper, Monitor, settings);
        s = new Services
        {
            Helper = helper, Monitor = Monitor, Manifest = ModManifest, Config = settings,
            Content = content, Effects = effects, Wellsprings = wellsprings, Renderer = renderer, Targets = targets,
            Wand = new WandService(helper, wellsprings, effects, settings),
            Foci = new FocusService(helper, effects),
            Rituals = rituals,
            Stations = new StationService(helper, rituals, settings),
            Golems = golems,
            GolemRenderer = new GolemRenderer(helper, golems),
            GolemControls = new GolemControls(helper, golems),
            Gear = new GearService(helper, settings),
            Murk = new MurkService(helper, settings),
            Companions = new CompanionService(helper, settings),
            Garden = new GardenService(helper, wellsprings, settings),
        };
        s.Use = Use;
        s.Mod = this;

        var harmony = new Harmony(ModManifest.UniqueID);
        StationDraw.Apply(harmony, Monitor);
        StationKeep.Apply(harmony, Monitor);

        helper.Events.GameLoop.GameLaunched += OnGameLaunched;
        helper.Events.Input.ButtonPressed += OnButtonPressed;
        // Subscribed after the renderer, so the scanner sits on top of the wellsprings.
        helper.Events.Display.RenderedWorld += (_, e) => (Game1.activeClickableMenu as ScanMenu)?.DrawWorld(e.SpriteBatch);

        RegisterCommands(helper);
        _ = new SelfTest(s);
    }

    private void RegisterCommands(IModHelper helper)
    {
        helper.ConsoleCommands.Add("thaumaturge", "Shows the Stardew Thaumaturge version and status.", (_, _) => LogStatus());
        helper.ConsoleCommands.Add("thaum_give", "Test mode: thaum_give [item name] [count]. Without a name: the lens and Almanac.", (_, args) => Test(() =>
        {
            if (args.Length == 0)
            {
                foreach (string id in new[] { Ids.QLens, Ids.QAlmanac })
                    if (!Game1.player.Items.Any(i => i?.QualifiedItemId == id))
                        Game1.player.addItemByMenuIfNecessary(ItemRegistry.Create(id));
                return;
            }
            string qualified = args[0] switch
            {
                "SeersSpectacles" => "(H)" + Ids.Item(args[0]),
                "WayfarerBoots" => "(B)" + Ids.Item(args[0]),
                "EssenceLocket" or "WardRing" => Ids.QItem(args[0]),
                _ => Ids.Q(args[0]),
            };
            int count = args.Length > 1 && int.TryParse(args[1], out int n) ? n : 1;
            Game1.player.addItemByMenuIfNecessary(ItemRegistry.Create(qualified, count));
        }));
        helper.ConsoleCommands.Add("thaum_insight", "Test mode: adds Insight. Usage: thaum_insight 20", (_, args) => Test(() =>
        {
            PlayerData.AddInsight(Game1.player, args.Length > 0 && int.TryParse(args[0], out int n) ? n : 20);
            Monitor.Log($"Insight: {PlayerData.Log(Game1.player).Insight}", LogLevel.Info);
        }));
        helper.ConsoleCommands.Add("thaum_learn", "Test mode: learns every Almanac entry and recipe.", (_, _) => Test(() =>
        {
            PlayerData.SaveBought(Game1.player, Core.Almanac.Entries.Select(e => e.Id));
            s.Content.LearnRecipes(Game1.player);
            Monitor.Log("Learned everything.", LogLevel.Info);
        }));
        helper.ConsoleCommands.Add("thaum_essence", "Test mode: fills your wand.", (_, _) => Test(() =>
        {
            var bag = PlayerData.Essence(Game1.player);
            bag.Add(999, Math.Max(50, WandService.Capacity(Game1.player)));
            PlayerData.SaveEssence(Game1.player, bag);
        }));
        helper.ConsoleCommands.Add("thaum_where", "Test mode: lists the wellsprings.", (_, _) => Test(() =>
        {
            foreach (var w in s.Wellsprings.All)
                Monitor.Log($"{w.Type} {w.Size} ({w.Amount} essence) at {w.Location} {w.X},{w.Y}", LogLevel.Info);
        }));
    }

    private void Test(Action action)
    {
        if (!Context.IsWorldReady)
            Monitor.Log("Load a save first.", LogLevel.Info);
        else if (!config.TestMode)
            Monitor.Log("Turn on Test mode in the mod settings (or config.json) first.", LogLevel.Info);
        else
            action();
    }

    private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
    {
        ConfigMenu.Register(Helper, ModManifest, () => config, c => config = c);
        Monitor.Log(Helper.Translation.Get("loaded", new { version = ModManifest.Version.ToString() }), LogLevel.Info);
    }

    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if (!Context.IsWorldReady || !config.Enabled)
            return;

        if (Context.IsPlayerFree && config.AlmanacKey.JustPressed())
        {
            Game1.activeClickableMenu = new AlmanacMenu(Helper.Translation, s.Content, () => config);
            return;
        }
        if (Context.IsPlayerFree && config.FocusKey.JustPressed() && WandService.TierOf(Game1.player.CurrentItem) != null)
        {
            Helper.Input.Suppress(e.Button);
            s.Foci.OpenWheel();
            return;
        }

        if (!Context.CanPlayerMove || !(e.Button.IsUseToolButton() || e.Button.IsActionButton()))
            return;
        // A click on the toolbar selects an item; it isn't using the held one.
        if (e.Button == SButton.MouseLeft && Game1.onScreenMenus.Any(m => m.isWithinBounds(Game1.getMouseX(true), Game1.getMouseY(true))))
            return;

        toolPress = e.Button.IsUseToolButton();
        letSwing = false;
        if (Use(e.Cursor.GrabTile) && !letSwing)
            Helper.Input.Suppress(e.Button);
    }

    /// <summary>Whether the press being handled is the use-tool button (not the action button, which also talks and opens doors).</summary>
    private bool toolPress;
    /// <summary>Set when the press cast something: the wand's own swing then plays with it.</summary>
    private bool letSwing;
    private double hintAfter;

    /// <summary>Everything the use button can do with this mod, at a target tile. True if it did.</summary>
    private bool Use(Vector2 tile)
    {
        var who = Game1.player;
        var location = who.currentLocation;
        var item = who.CurrentItem;
        string? name = Ids.NameOf(item);

        if (s.GolemControls.Press(who, location, tile))
            return true;
        if (location.objects.TryGetValue(tile, out var obj) && StationHelpers.Kind(obj) != null && (item is not StardewValley.Tools.Pickaxe and not StardewValley.Tools.Axe))
        {
            if (s.Stations.Interact(who, location, tile))
                return true;
        }
        if (s.Murk.Wipe(location, tile) || s.Companions.Trade(who, tile) || s.Companions.OpenTrunk(who, tile))
            return true;
        if (s.Gear.Pave(who, location, tile))
            return true;

        if (item == null)
            return false;
        if (item.QualifiedItemId == Ids.QLens)
        {
            Game1.activeClickableMenu = new ScanMenu(Helper.Translation, s.Targets, () => config);
            return true;
        }
        if (item.QualifiedItemId == Ids.QAlmanac)
        {
            Game1.activeClickableMenu = new AlmanacMenu(Helper.Translation, s.Content, () => config);
            return true;
        }
        if (WandService.TierOf(item) is { } tier)
        {
            // The right stick tilted: a precision shot (or the chosen focus) along it, no cursor needed.
            if (toolPress && WandService.Aim() is { } aim)
            {
                var chosen = FocusService.Selected(who);
                if (chosen == null)
                {
                    if (!s.Foci.PreciseZap(who, aim))
                        s.Foci.NoEssence();
                    return letSwing = true;
                }
                s.Foci.Cast(who, who.Tile + aim * Core.Foci.Reach(chosen, false));
                return letSwing = true;
            }
            // A monster close by: the bare wand zaps it (a combat focus takes over once chosen).
            bool wantsZap = s.Foci.WantsZap(who, tile);
            if (wantsZap && s.Foci.Zap(who, tile))
                return letSwing = toolPress;
            if (wantsZap && FocusService.Selected(who) == null && s.Wand.Target(who, tier) == null)
            {
                s.Foci.NoEssence();
                return true;
            }
            // Near a wellspring the held button drains it; otherwise the chosen focus is cast. The drain
            // range is wide, so aiming at a rock or weed, or having a monster close, still casts.
            bool busy = location.objects.ContainsKey(tile)
                || location.characters.Any(c => c is StardewValley.Monsters.Monster && Vector2.Distance(c.Tile, who.Tile) <= 5);
            if (s.Wand.Target(who, tier) != null && (!busy || FocusService.Selected(who) == null))
                return true;
            if (FocusService.Selected(who) == null && toolPress)
            {
                // Nothing in reach: a plain swing, and now and then a word on why nothing happened.
                double now = Game1.currentGameTime.TotalGameTime.TotalSeconds;
                if (now >= hintAfter)
                {
                    hintAfter = now + 20;
                    Game1.addHUDMessage(new HUDMessage(Helper.Translation.Get("wand.none-near", new { reach = Core.Wands.Spec(tier).Reach }), HUDMessage.error_type));
                }
                return letSwing = true;
            }
            if (s.Foci.Cast(who, tile))
                return letSwing = toolPress;
            return false;
        }
        if (name == "TrottingTrunk")
        {
            s.Companions.ToggleTrunk(who);
            return true;
        }
        if (name == "WellspringJar" && item is SObject jar && CaptureWith(jar, tile))
            return true;
        if (item is SObject o && !o.bigCraftable.Value && s.Wand.UseCrystal(who, o))
            return true;
        return s.Foci.UseItem(who, item);
    }

    /// <summary>Catches the wellspring at the tile in the held empty jar.</summary>
    private bool CaptureWith(SObject jar, Vector2 tile)
    {
        var who = Game1.player;
        if (StationDataExists(jar))
            return false;
        var spring = s.Wellsprings.In(who.currentLocation)
            .Where(w => Vector2.Distance(new Vector2(w.X, w.Y), tile) <= 1.5f || Vector2.Distance(new Vector2(w.X, w.Y), who.Tile) <= 1.5f)
            .FirstOrDefault();
        if (spring == null)
            return false;

        var full = (SObject)jar.getOne();
        Captured.Write(full, spring);
        spring.Amount = 0;
        s.Wellsprings.Changed(spring);
        who.reduceActiveItemByOne();
        who.addItemByMenuIfNecessary(full);
        PlayerData.Did(who, "captured");
        s.Effects.Add(who.currentLocation, "wellspring-jar", new Rectangle(48, 0, 16, 32), 4, new Vector2(spring.X * 64 + 32, spring.Y * 64), scale: 4f, frameSeconds: 0.15);
        Game1.playSound("wand");
        Game1.addHUDMessage(new HUDMessage(Helper.Translation.Get("wellspring-jar.captured", new { name = Helper.Translation.Get("wellspring." + spring.Type).ToString() }), HUDMessage.newQuest_type));
        return true;
    }

    private static bool StationDataExists(SObject jar) => Captured.Read(jar) != null;

    private void LogStatus()
    {
        Monitor.Log($"{BuildInfo.ModName} {ModManifest.Version}: {(config.Enabled ? "enabled" : "disabled")}"
            + (Context.IsWorldReady ? $", {s.Wellsprings.All.Count} wellsprings, {s.Golems.All.Count} golems, {PlayerData.Log(Game1.player).Insight} Insight." : "."), LogLevel.Info);
    }
}
