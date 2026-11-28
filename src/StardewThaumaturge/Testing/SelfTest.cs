using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewThaumaturge.Scanning;
using StardewThaumaturge.UI;
using StardewThaumaturge.Wellsprings;
using StardewValley;
using StardewValley.Menus;

namespace StardewThaumaturge.Testing;

/// <summary>
/// The in-game play-test. deploy\selftest.bat starts the game with THAUM_SELFTEST=1: this loads the
/// most recent save, runs every scenario through the real game, writes a report and screenshots,
/// and quits WITHOUT saving. It never runs in a normal game.
/// </summary>
internal sealed class SelfTest
{
    private readonly IModHelper helper;
    private readonly IMonitor monitor;
    private readonly IManifest manifest;
    private readonly Func<ModConfig> config;
    private readonly ContentEditor content;
    private readonly WellspringService wellsprings;
    private readonly WellspringRenderer renderer;
    private readonly ScanTargets targets;

    private readonly StringBuilder report = new();
    private readonly Queue<(string Id, Func<IEnumerable<int>> Run)> queue = new();
    private IEnumerator<int>? running;
    private string runningId = "";
    private int wait, titleTicks, readyTicks, passed, failed;
    private bool loadRequested, started;
    private string? pendingShot;
    private readonly string folder = Environment.GetEnvironmentVariable("THAUM_SELFTEST_DIR") ?? "";

    public SelfTest(IModHelper helper, IMonitor monitor, IManifest manifest, Func<ModConfig> config, ContentEditor content,
        WellspringService wellsprings, WellspringRenderer renderer, ScanTargets targets)
    {
        this.helper = helper;
        this.monitor = monitor;
        this.manifest = manifest;
        this.config = config;
        this.content = content;
        this.wellsprings = wellsprings;
        this.renderer = renderer;
        this.targets = targets;
        if (Environment.GetEnvironmentVariable("THAUM_SELFTEST") != "1" || folder.Length == 0)
            return;
        helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        helper.Events.Display.Rendered += OnRendered;
    }

    private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
    {
        try
        {
            Step();
        }
        catch (Exception ex)
        {
            Fail(runningId, "crashed", ex.ToString());
            running = null;
            if (!started)
                Finish();
        }
    }

    private void Step()
    {
        if (!started)
        {
            StartWhenReady();
            return;
        }
        if (pendingShot != null || wait-- > 0)
            return;
        if (running == null)
        {
            if (!queue.TryDequeue(out var next))
            {
                Finish();
                return;
            }
            runningId = next.Id;
            monitor.Log($"[self-test] {runningId}", LogLevel.Info);
            Game1.exitActiveMenu();
            running = next.Run().GetEnumerator();
        }
        if (running.MoveNext())
            wait = running.Current;
        else
            running = null;
    }

    private void StartWhenReady()
    {
        if (!Context.IsWorldReady)
        {
            if (loadRequested || Game1.activeClickableMenu is not TitleMenu || TitleMenu.subMenu != null || ++titleTicks < 60)
                return;
            string? save = Directory.Exists(Constants.SavesPath)
                ? Directory.GetDirectories(Constants.SavesPath)
                    .Where(d => File.Exists(Path.Combine(d, Path.GetFileName(d))))
                    .OrderByDescending(d => File.GetLastWriteTimeUtc(Path.Combine(d, Path.GetFileName(d))))
                    .Select(d => Path.GetFileName(d))
                    .FirstOrDefault()
                : null;
            if (save == null)
            {
                Fail("boot", "a save to load", "no save found; start a farm once");
                Finish();
                return;
            }
            monitor.Log($"[self-test] loading save {save} (it will not be saved)", LogLevel.Info);
            loadRequested = true;
            Game1.multiplayerMode = 0;
            SaveGame.Load(save);
            Game1.exitActiveMenu();
            return;
        }

        if (Game1.eventUp && Game1.CurrentEvent != null)
        {
            Game1.CurrentEvent.skipEvent();
            return;
        }
        if (Game1.activeClickableMenu != null && readyTicks > 120)
        {
            Game1.exitActiveMenu();
            return;
        }
        if (++readyTicks < 200 || !Context.IsPlayerFree)
            return;
        started = true;
        queue.Enqueue(("art", Art));
        queue.Enqueue(("first-letter", FirstLetter));
        queue.Enqueue(("see-wellsprings", SeeWellsprings));
        queue.Enqueue(("scan-minigame", ScanGame));
        queue.Enqueue(("almanac", AlmanacBook));
    }

    private bool Check(string name, bool ok, string detail = "")
    {
        if (ok)
        {
            passed++;
            report.AppendLine($"[PASS] {runningId}: {name}");
        }
        else
        {
            Fail(runningId, name, detail);
        }
        return ok;
    }

    private void Fail(string scenario, string name, string detail)
    {
        failed++;
        report.AppendLine($"[FAIL] {scenario}: {name} {detail}");
        monitor.Log($"[self-test] FAIL {scenario}: {name} {detail}", LogLevel.Error);
    }

    private void Finish()
    {
        helper.Events.GameLoop.UpdateTicked -= OnUpdateTicked;
        string result = failed == 0 && passed > 0 ? "PASS" : "FAIL";
        report.Insert(0, $"THAUM-SELFTEST RESULT: {result} ({passed} passed, {failed} failed, version {manifest.Version})\n");
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "report.txt"), report.ToString());
        monitor.Log(report.ToString(), LogLevel.Info);
        Environment.Exit(failed == 0 ? 0 : 1);   // quit without saving
    }

    // ---- Scenarios. Each yields the number of ticks to wait.

    private IEnumerable<int> Art()
    {
        foreach (var sheet in ArtCatalog.All)
        {
            var texture = Textures.Get(sheet);
            Check($"{sheet.Name} loads", texture.Width == sheet.Width && texture.Height == sheet.Height, $"{texture.Width}x{texture.Height}");
        }
        yield return 1;
    }

    private IEnumerable<int> FirstLetter()
    {
        var who = Game1.player;
        var lens = ItemRegistry.Create(Ids.QLens);
        var book = ItemRegistry.Create(Ids.QAlmanac);
        Check("the lens is a named item", lens.DisplayName == helper.Translation.Get("item.lens.name").ToString(), lens.DisplayName);
        Check("the Almanac is a named item", book.DisplayName == helper.Translation.Get("item.almanac.name").ToString(), book.DisplayName);

        who.mailReceived.Remove(Ids.WizardMail);
        who.mailbox.Remove(Ids.WizardMail);
        who.mailForTomorrow.Remove(Ids.WizardMail);
        who.locationsVisited.Add("WizardHouse");
        Check("visiting the tower sends the letter", content.CheckLetter(who) && who.mailForTomorrow.Contains(Ids.WizardMail));
        Check("it is only sent once", !content.CheckLetter(who));

        var mail = Game1.content.Load<Dictionary<string, string>>("Data\\mail");
        if (Check("the letter is in the mail data", mail.ContainsKey(Ids.WizardMail)))
        {
            var letter = new LetterViewerMenu(mail[Ids.WizardMail], Ids.WizardMail);
            Game1.activeClickableMenu = letter;
            yield return 90;
            var attached = letter.itemsToGrab.Select(c => c.item?.QualifiedItemId).ToList();
            Check("the letter carries the lens and the Almanac", attached.Contains(Ids.QLens) && attached.Contains(Ids.QAlmanac), string.Join(", ", attached));
            pendingShot = "letter";
            yield return 10;
            Game1.activeClickableMenu = null;
        }
    }

    private IEnumerable<int> SeeWellsprings()
    {
        wellsprings.Write(new List<Wellspring>());
        wellsprings.TopUp();
        var all = wellsprings.All.ToList();
        Check($"{config().WellspringCount} wellsprings spawn", all.Count == config().WellspringCount, all.Count.ToString());
        var open = WellspringService.OpenAreas();
        var counts = open.Select(a => all.Count(w => w.Area == a.Id)).ToList();
        Check("they are spread evenly over the open areas", counts.Max() - counts.Min() <= 1,
            string.Join(", ", open.Select((a, i) => $"{a.Id}={counts[i]}")));
        Check("none crowd each other", all.All(w => SpawnDirector.FarEnough(new SpawnSpot(w.Location, w.X, w.Y), all.Where(o => o != w))));
        Check("each is on open ground in a real place", all.All(w => Game1.getLocationFromName(w.Location) is { } l && SpotFinder.IsGood(l, new Point(w.X, w.Y))));
        report.AppendLine("       " + string.Join("; ", all.Select(w => $"{w.Type} {w.Size} {w.Location} {w.X},{w.Y}")));

        // Stand next to one with the lens in hand.
        var target = all.FirstOrDefault(w => w.Location == "Forest") ?? all[0];
        var lens = Game1.player.Items.FirstOrDefault(i => i?.QualifiedItemId == Ids.QLens);
        if (lens == null)
        {
            lens = ItemRegistry.Create(Ids.QLens);
            Game1.player.Items[0] = lens;
        }
        Game1.player.CurrentToolIndex = Game1.player.Items.IndexOf(lens);
        Game1.warpFarmer(target.Location, target.X, target.Y + 2, 0);
        yield return 180;
        Check("the player reaches it", Game1.currentLocation.Name == target.Location, Game1.currentLocation.Name);
        Check("the lens shows it", renderer.DrawnLastFrame > 0, renderer.DrawnLastFrame.ToString());
        pendingShot = "wellspring-with-lens";
        yield return 10;
    }

    private IEnumerable<int> ScanGame()
    {
        var spring = wellsprings.In(Game1.currentLocation).FirstOrDefault();
        if (!Check("a wellspring is here to scan", spring != null))
            yield break;
        Game1.player.modData.Remove(Ids.Scanned);
        Game1.player.modData.Remove(Ids.Insight);

        var menu = new ScanMenu(helper.Translation, targets, config) { AimOverride = WellspringRenderer.WorldCentre(spring!) };
        Game1.activeClickableMenu = menu;
        yield return 10;
        menu.Act();
        if (!Check("picking a wellspring starts the mini game", menu.Minigame != null))
            yield break;
        yield return 30;
        pendingShot = "scan-minigame";
        yield return 2;

        // Play it: follow the drifting point and press as each ring closes.
        int pressedRound = -1;
        for (int tick = 0; tick < 600 && menu.Minigame != null; tick++)
        {
            menu.AimOverride = menu.DriftPoint;
            if (menu.Minigame.RingRadius <= ScanMinigame.RingWindow * 0.8 && menu.Minigame.Round != pressedRound)
            {
                pressedRound = menu.Minigame.Round;
                menu.Act();
            }
            yield return 0;
        }
        var log = PlayerData.Log(Game1.player);
        Check("a clean run records the scan with its bonus", log.Has($"Wellspring:{spring!.Type}") && log.Insight == (int)ScanGroup.Wonder + 1, $"insight {log.Insight}");

        menu.AimOverride = WellspringRenderer.WorldCentre(spring!);
        menu.Act();
        Check("a known thing does not start the game again", menu.Minigame == null);

        // Something ordinary too, so the targets work beyond wellsprings.
        var tile = Game1.player.Tile;
        Game1.currentLocation.objects[tile + new Vector2(1, 0)] = ItemRegistry.Create<StardewValley.Object>("(O)390");
        var stone = targets.At(Game1.currentLocation, (tile + new Vector2(1, 0)) * 64 + new Vector2(32, 32));
        Check("an object under the scanner is recognised", stone?.Key == "(O)390", stone?.Key ?? "nothing");
        yield return 5;
        pendingShot = "scan-mode";
        yield return 10;
        Game1.currentLocation.objects.Remove(tile + new Vector2(1, 0));
        Game1.activeClickableMenu = null;
    }

    private IEnumerable<int> AlmanacBook()
    {
        var log = PlayerData.Log(Game1.player);
        log.Add(20);
        PlayerData.Save(Game1.player, log);
        Game1.player.modData.Remove(Ids.Bought);
        var menu = new AlmanacMenu(helper.Translation);
        Game1.activeClickableMenu = menu;
        yield return 30;
        int before = PlayerData.Log(Game1.player).Insight;
        menu.Choose("types");
        Check("choosing a locked entry does not spend yet", PlayerData.Log(Game1.player).Insight == before);
        menu.Choose("types");
        Check("choosing it again buys it", PlayerData.Bought(Game1.player).Contains("types") && PlayerData.Log(Game1.player).Insight == before - 5);
        var state = PlayerData.Guide(Game1.player);
        var done = Core.Almanac.Goals.Where(g => g.Done(state)).Select(g => g.Id).ToList();
        Check("the goals tick off", done.Contains("get-lens") && done.Contains("see-wellspring") && done.Contains("scan-wellspring"), string.Join(", ", done));
        yield return 10;
        pendingShot = "almanac";
        yield return 10;
    }

    // ---- Screenshots: the world and the UI are separate targets until after Rendered.

    private void OnRendered(object? sender, RenderedEventArgs e)
    {
        if (pendingShot == null)
            return;
        string name = pendingShot;
        pendingShot = null;
        try
        {
            var device = Game1.graphics.GraphicsDevice;
            int w = device.PresentationParameters.BackBufferWidth, h = device.PresentationParameters.BackBufferHeight;
            Color[] result;
            var screen = Game1.game1.screen;
            if (screen != null && !screen.IsDisposed && Game1.game1.ShouldDrawOnBuffer())
            {
                result = Scale(screen, w, h);
            }
            else
            {
                result = new Color[w * h];
                device.GetBackBufferData(result);
            }
            var ui = Game1.game1.uiScreen;
            if (ui != null && !ui.IsDisposed)
            {
                var layer = Scale(ui, w, h);
                for (int i = 0; i < result.Length; i++)
                {
                    var u = layer[i];
                    if (u.A == 0)
                        continue;
                    int keep = 255 - u.A;
                    var c = result[i];
                    result[i] = new Color(Math.Min(255, u.R + c.R * keep / 255), Math.Min(255, u.G + c.G * keep / 255), Math.Min(255, u.B + c.B * keep / 255), 255);
                }
            }
            for (int i = 0; i < result.Length; i++)
                result[i].A = 255;
            using var texture = new Texture2D(device, w, h);
            texture.SetData(result);
            Directory.CreateDirectory(folder);
            using var stream = File.Create(Path.Combine(folder, name + ".png"));
            texture.SaveAsPng(stream, w, h);
        }
        catch (Exception ex)
        {
            monitor.Log($"[self-test] screenshot {name} failed: {ex.Message}", LogLevel.Warn);
        }
    }

    private static Color[] Scale(RenderTarget2D target, int w, int h)
    {
        var src = new Color[target.Width * target.Height];
        target.GetData(src);
        if (target.Width == w && target.Height == h)
            return src;
        var dst = new Color[w * h];
        for (int y = 0; y < h; y++)
        {
            int sy = Math.Min(target.Height - 1, y * target.Height / h);
            for (int x = 0; x < w; x++)
                dst[y * w + x] = src[sy * target.Width + Math.Min(target.Width - 1, x * target.Width / w)];
        }
        return dst;
    }
}
