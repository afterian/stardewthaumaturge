using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewThaumaturge.Integrations;
using StardewThaumaturge.Scanning;
using StardewThaumaturge.Testing;
using StardewThaumaturge.UI;
using StardewThaumaturge.Wellsprings;
using StardewValley;

namespace StardewThaumaturge;

/// <summary>Mod entry point. Built so far: milestone 1, Sight (lens, wellsprings, scanning, Almanac).</summary>
public sealed class ModEntry : Mod
{
    private ModConfig config = new();
    private WellspringService wellsprings = null!;
    private ScanTargets targets = null!;

    public override void Entry(IModHelper helper)
    {
        config = helper.ReadConfig<ModConfig>();
        var content = new ContentEditor(helper);
        wellsprings = new WellspringService(helper, Monitor, () => config);
        var renderer = new WellspringRenderer(helper, wellsprings, () => config);
        targets = new ScanTargets(helper.Translation, wellsprings);

        helper.Events.GameLoop.GameLaunched += OnGameLaunched;
        helper.Events.Input.ButtonPressed += OnButtonPressed;
        // Subscribed after the renderer, so the scanner sits on top of the wellsprings.
        helper.Events.Display.RenderedWorld += (_, e) => (Game1.activeClickableMenu as ScanMenu)?.DrawWorld(e.SpriteBatch);

        helper.ConsoleCommands.Add("thaumaturge", "Shows the Stardew Thaumaturge version and status.", (_, _) => LogStatus());
        helper.ConsoleCommands.Add("thaum_give", "Test mode: gives the Seer's Lens and the Almanac.", (_, _) => Test(GiveKit));
        helper.ConsoleCommands.Add("thaum_insight", "Test mode: adds Insight. Usage: thaum_insight 20", (_, args) => Test(() =>
        {
            var log = PlayerData.Log(Game1.player);
            log.Add(args.Length > 0 && int.TryParse(args[0], out int n) ? n : 20);
            PlayerData.Save(Game1.player, log);
            Monitor.Log($"Insight: {log.Insight}", LogLevel.Info);
        }));
        helper.ConsoleCommands.Add("thaum_where", "Test mode: lists the wellsprings.", (_, _) => Test(() =>
        {
            foreach (var w in wellsprings.All)
                Monitor.Log($"{w.Type} {w.Size} ({w.Main}/{w.Second}) at {w.Location} {w.X},{w.Y}", LogLevel.Info);
        }));

        _ = new SelfTest(helper, Monitor, ModManifest, () => config, content, wellsprings, renderer, targets);
    }

    /// <summary>Puts the lens and Almanac in the inventory if they are not there yet.</summary>
    private static void GiveKit()
    {
        foreach (string id in new[] { Ids.QLens, Ids.QAlmanac })
            if (!Game1.player.Items.Any(i => i?.QualifiedItemId == id))
                Game1.player.addItemByMenuIfNecessary(ItemRegistry.Create(id));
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
            Game1.activeClickableMenu = new AlmanacMenu(Helper.Translation);
            return;
        }

        if (!Context.CanPlayerMove || !(e.Button.IsUseToolButton() || e.Button.IsActionButton()))
            return;
        // A click on the toolbar selects an item; it isn't using the held one.
        if (e.Button == SButton.MouseLeft && Game1.onScreenMenus.Any(m => m.isWithinBounds(Game1.getMouseX(true), Game1.getMouseY(true))))
            return;

        switch (Game1.player.CurrentItem?.QualifiedItemId)
        {
            case Ids.QLens:
                Helper.Input.Suppress(e.Button);
                Game1.activeClickableMenu = new ScanMenu(Helper.Translation, targets, () => config);
                break;
            case Ids.QAlmanac:
                Helper.Input.Suppress(e.Button);
                Game1.activeClickableMenu = new AlmanacMenu(Helper.Translation);
                break;
        }
    }

    private void LogStatus()
    {
        Monitor.Log($"{BuildInfo.ModName} {ModManifest.Version}: {(config.Enabled ? "enabled" : "disabled")}"
            + (Context.IsWorldReady ? $", {wellsprings.All.Count} wellsprings, {PlayerData.Log(Game1.player).Insight} Insight." : "."), LogLevel.Info);
    }
}
