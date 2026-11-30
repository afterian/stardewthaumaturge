using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewValley;
using StardewValley.Menus;
using Book = StardewThaumaturge.Core.Almanac;

namespace StardewThaumaturge.UI;

/// <summary>
/// The Almanac: guidebook and research in one. Chapter icons along the top; left page: what can be
/// learned, bought with Insight; right page: the chosen entry and the chapter's goals.
/// </summary>
internal sealed class AlmanacMenu : IClickableMenu
{
    private const int CloseId = 300, UpId = 301, DownId = 302, ChapterId = 200, Rows = 8;

    private readonly ITranslationHelper text;
    private readonly ContentEditor content;
    private readonly Func<ModConfig> config;
    private readonly List<ClickableComponent> chapters = new(), rows = new();
    private ClickableComponent up = null!, down = null!;
    private string? selected;
    private int scroll;

    public AlmanacMenu(ITranslationHelper text, ContentEditor content, Func<ModConfig> config)
        : base(0, 0, Math.Min(1200, Game1.uiViewport.Width - 64), Math.Min(720, Game1.uiViewport.Height - 64))
    {
        this.text = text;
        this.content = content;
        this.config = config;
        var state = PlayerData.Guide(Game1.player);
        Chapter = Enumerable.Range(1, Book.BuiltChapters).LastOrDefault(c => Open(c, state), 1);
        Layout();
        Game1.playSound("shwip");
        if (Game1.options.SnappyMenus)
            snapToDefaultClickableComponent();
    }

    public int Chapter { get; private set; }

    private string T(string key) => text.Get(key);
    private bool Open(int chapter, GuideState state) => chapter <= Book.BuiltChapters && (!config().ChapterGates || Book.ChapterOpen(chapter, state));
    private List<AlmanacEntry> Entries => Book.Entries.Where(e => e.Chapter == Chapter).ToList();

    private int LeftX => xPositionOnScreen + width / 16;
    private int RightX => xPositionOnScreen + width / 2 + width / 24;
    private int PageWidth => width * 3 / 8;

    private void Layout()
    {
        xPositionOnScreen = (Game1.uiViewport.Width - width) / 2;
        yPositionOnScreen = (Game1.uiViewport.Height - height) / 2;
        chapters.Clear();
        for (int c = 1; c <= Book.Chapters; c++)
            chapters.Add(new ClickableComponent(new Rectangle(LeftX + (c - 1) * 52, yPositionOnScreen + 32, 48, 48), c.ToString())
            { myID = ChapterId + c, leftNeighborID = c > 1 ? ChapterId + c - 1 : -1, rightNeighborID = c < Book.Chapters ? ChapterId + c + 1 : CloseId, downNeighborID = 0 });
        rows.Clear();
        for (int i = 0; i < Rows; i++)
            rows.Add(new ClickableComponent(new Rectangle(LeftX, yPositionOnScreen + 140 + i * 52, PageWidth - 48, 48), i.ToString())
            { myID = i, upNeighborID = i == 0 ? ChapterId + 1 : i - 1, downNeighborID = i + 1 < Rows ? i + 1 : DownId, rightNeighborID = CloseId });
        up = new ClickableComponent(new Rectangle(LeftX + PageWidth - 40, yPositionOnScreen + 140, 44, 48), "up") { myID = UpId, leftNeighborID = 0, downNeighborID = DownId };
        down = new ClickableComponent(new Rectangle(LeftX + PageWidth - 40, yPositionOnScreen + 140 + (Rows - 1) * 52, 44, 48), "down") { myID = DownId, leftNeighborID = Rows - 1, upNeighborID = UpId };
        upperRightCloseButton = new ClickableTextureComponent(new Rectangle(xPositionOnScreen + width - 48, yPositionOnScreen - 16, 48, 48), Game1.mouseCursors, new Rectangle(337, 494, 12, 12), 4f)
        { myID = CloseId, downNeighborID = 0, leftNeighborID = ChapterId + Book.Chapters };
        allClickableComponents = chapters.Concat(rows).Append(up).Append(down).Append(upperRightCloseButton).ToList();
    }

    public override void snapToDefaultClickableComponent()
    {
        currentlySnappedComponent = getComponentWithID(0);
        snapCursorToCurrentSnappedComponent();
    }

    public override void gameWindowSizeChanged(Rectangle oldBounds, Rectangle newBounds)
    {
        width = Math.Min(1200, Game1.uiViewport.Width - 64);
        height = Math.Min(720, Game1.uiViewport.Height - 64);
        Layout();
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        base.receiveLeftClick(x, y, playSound);
        foreach (var tab in chapters)
            if (tab.containsPoint(x, y))
            {
                ShowChapter(int.Parse(tab.name));
                return;
            }
        var entries = Entries;
        for (int i = 0; i < rows.Count; i++)
            if (rows[i].containsPoint(x, y) && scroll + i < entries.Count)
            {
                Choose(entries[scroll + i].Id);
                return;
            }
        if (up.containsPoint(x, y)) Scroll(-1);
        else if (down.containsPoint(x, y)) Scroll(1);
    }

    public override void receiveScrollWheelAction(int direction) => Scroll(direction > 0 ? -1 : 1);

    private void Scroll(int by) => scroll = Math.Clamp(scroll + by, 0, Math.Max(0, Entries.Count - Rows));

    public void ShowChapter(int chapter)
    {
        Chapter = chapter;
        scroll = 0;
        selected = null;
        Game1.playSound("shwip");
    }

    /// <summary>Shows an entry; a second press on a locked one buys it.</summary>
    public void Choose(string entryId)
    {
        var entry = Book.Entries.First(e => e.Id == entryId);
        var bought = PlayerData.Bought(Game1.player);
        var state = PlayerData.Guide(Game1.player);
        if (selected != entryId || Book.Knows(entry, bought) || !Open(entry.Chapter, state))
        {
            selected = entryId;
            Game1.playSound("smallSelect");
            return;
        }

        var log = PlayerData.Log(Game1.player);
        if (Book.TryBuy(entry, bought, log))
        {
            PlayerData.Save(Game1.player, log);
            PlayerData.SaveBought(Game1.player, bought);
            content.LearnRecipes(Game1.player);
            Game1.playSound("newArtifact");
        }
        else
        {
            Game1.playSound("cancel");
        }
    }

    public override void draw(SpriteBatch b)
    {
        b.Draw(Game1.fadeToBlackRect, new Rectangle(0, 0, Game1.uiViewport.Width, Game1.uiViewport.Height), Color.Black * 0.5f);
        DrawBook(b);

        var log = PlayerData.Log(Game1.player);
        var bought = PlayerData.Bought(Game1.player);
        var guide = PlayerData.Guide(Game1.player);
        bool open = Open(Chapter, guide);

        var icons = Textures.Get(ArtCatalog.AlmanacChapters);
        for (int c = 1; c <= Book.Chapters; c++)
        {
            var bounds = chapters[c - 1].bounds;
            if (c == Chapter)
                b.Draw(Game1.staminaRect, bounds, Color.SaddleBrown * 0.25f);
            b.Draw(icons, new Vector2(bounds.X, bounds.Y), new Rectangle((c - 1) * 16, 0, 16, 16), Open(c, guide) ? Color.White : Color.Black * 0.3f, 0f, Vector2.Zero, 3f, SpriteEffects.None, 1f);
        }

        Write(b, T("almanac.chapter." + Chapter), LeftX, yPositionOnScreen + 92, Game1.dialogueFont);
        var entries = Entries;
        for (int i = 0; i < Rows && scroll + i < entries.Count; i++)
        {
            var entry = entries[scroll + i];
            var row = rows[i].bounds;
            bool known = open && Book.Knows(entry, bought);
            if (entry.Id == selected)
                b.Draw(Game1.staminaRect, row, Color.SaddleBrown * 0.2f);
            string label = T($"almanac.entry.{entry.Id}.name");
            if (!Book.Knows(entry, bought))
                label += $"  ({entry.Cost})";
            Write(b, label, row.X + 8, row.Y + 10, Game1.smallFont, known ? Game1.textColor : Game1.textColor * 0.55f);
        }
        if (entries.Count > Rows)
        {
            b.Draw(Game1.mouseCursors, up.bounds, new Rectangle(421, 459, 11, 12), scroll > 0 ? Color.White : Color.White * 0.3f);
            b.Draw(Game1.mouseCursors, down.bounds, new Rectangle(421, 472, 11, 12), scroll + Rows < entries.Count ? Color.White : Color.White * 0.3f);
        }

        int y = yPositionOnScreen + 40;
        Write(b, text.Get("scan.insight", new { insight = log.Insight }), RightX, y, Game1.dialogueFont);
        Write(b, text.Get("almanac.collection", new { count = log.Count }), RightX, y + 52, Game1.smallFont);
        y += 92;
        string next = text.Get(Book.NextStep(guide), new { count = log.Count, needed = Book.ScansForChapterTwo });
        y = Paragraph(b, text.Get("almanac.next-step", new { step = next }), y) + 20;

        if (!open)
        {
            string how = Chapter > Book.BuiltChapters ? T("almanac.later") : text.Get("almanac.locked", new { how = T("almanac.gate." + Chapter) });
            y = Paragraph(b, how, y) + 16;
        }
        else if (selected != null && entries.Any(e => e.Id == selected))
        {
            var chosen = entries.First(e => e.Id == selected);
            string body = Book.Knows(chosen, bought)
                ? T($"almanac.entry.{chosen.Id}.text")
                : text.Get(log.Insight >= chosen.Cost ? "almanac.buy" : "almanac.need", new { cost = chosen.Cost });
            y = Paragraph(b, body, y) + 16;
            // A known entry shows what it takes as a picture: the altar layout, or ingredients to result.
            if (Book.Knows(chosen, bought))
            {
                int before = y;
                y = Diagram(b, chosen, y);
                if (y > before)
                    y = yPositionOnScreen + height;   // the picture takes the rest of the page; goals are on the chapter's own page
            }
        }

        var goals = Book.Goals.Where(g => g.Chapter == Chapter).ToList();
        if (goals.Count > 0 && y < yPositionOnScreen + height - 60)
        {
            Write(b, T("almanac.goals"), RightX, y, Game1.smallFont);
            y += 36;
            foreach (var goal in goals)
            {
                if (y > yPositionOnScreen + height - 60)
                    break;
                bool done = goal.Done(guide);
                b.Draw(Game1.mouseCursors, new Vector2(RightX, y), new Rectangle(done ? 236 : 227, 425, 9, 9), Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 1f);
                string label = Game1.parseText(T($"almanac.goal.{goal.Id}"), Game1.smallFont, PageWidth - 48);
                Write(b, label, RightX + 40, y - 2, Game1.smallFont);
                y += (int)Math.Max(36, Game1.smallFont.MeasureString(label).Y + 6);
            }
        }

        upperRightCloseButton.draw(b);
        drawMouse(b);
    }

    // ---- Pictures: what an entry takes, drawn with the items' own icons

    private static readonly Dictionary<string, Item> icons = new();

    private static Item Icon(string reference)
    {
        string id = reference switch
        {
            "tool:Axe" => "(T)IridiumAxe", "tool:Pickaxe" => "(T)IridiumPickaxe", "tool:Hoe" => "(T)IridiumHoe",
            "tool:WateringCan" => "(T)IridiumWateringCan", "tool:Weapon" => "(W)4",
            _ => Ids.Q(reference),
        };
        if (!icons.TryGetValue(id, out var item))
            icons[id] = item = ItemRegistry.Create(id);
        return item;
    }

    /// <summary>An item's icon (64 px at scale 1) with its count, drawn with its top-left at a point.</summary>
    private static void DrawIcon(SpriteBatch b, string reference, int x, int y, int count = 0, float scale = 1f)
    {
        float pad = 32 * (1 - scale);
        Icon(reference).drawInMenu(b, new Vector2(x - pad, y - pad), scale, 1f, 0.9f, StackDrawType.Hide);
        if (count > 1)
        {
            int size = (int)(64 * scale);
            float w = Utility.getWidthOfTinyDigitString(count, 3f);
            Utility.drawTinyDigits(count, b, new Vector2(x + size - w + 4, y + size - 18), 3f, 1f, Color.White);
        }
    }

    private void DrawEssence(SpriteBatch b, int amount, int x, int y)
    {
        b.Draw(Textures.Get(ArtCatalog.EssenceIcon), new Vector2(x, y), null, Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 1f);
        Write(b, amount.ToString(), x + 52, y + 8, Game1.smallFont);
    }

    /// <summary>Draws what the entry takes; returns the y below it (unchanged if there is nothing to draw).</summary>
    private int Diagram(SpriteBatch b, AlmanacEntry entry, int y)
    {
        var rituals = Catalog.Rituals.Where(r => r.Entry == entry.Id).ToList();
        if (rituals.Count > 0 || entry.Id == "altar")
        {
            // Several rituals under one entry take turns, three seconds each.
            int turn = rituals.Count > 1 ? (int)(Game1.currentGameTime.TotalGameTime.TotalSeconds / 3) % rituals.Count : 0;
            int end = Altar(b, rituals.Count > 0 ? rituals[turn] : null, y);
            if (rituals.Count > 1)
                Write(b, $"{turn + 1}/{rituals.Count}", RightX + 262, end - 40, Game1.smallFont, Game1.textColor * 0.6f);
            return end;
        }
        var recipes = Catalog.Magic.Where(r => r.Entry == entry.Id).Take(4).ToList();
        var crafts = entry.Recipes.Select(name => Catalog.Crafts.FirstOrDefault(c => c.Output == name)).Where(c => c != null).Take(4 - recipes.Count).ToList();
        if (recipes.Count == 0 && crafts.Count == 0)
            return y;
        foreach (var r in recipes)
        {
            // Station, ingredient and essence, then the arrow and what it makes.
            var station = r.Station == Station.Cauldron ? "Cauldron" : "ArcaneWorkbench";
            DrawIcon(b, station, RightX, y);
            Write(b, ":", RightX + 68, y + 14, Game1.dialogueFont);
            int x = RightX + 92;
            foreach (var (item, n) in r.Inputs)
            {
                DrawIcon(b, item, x, y, Math.Max(1, n));
                x += 76;
            }
            Write(b, "+", x, y + 14, Game1.dialogueFont);
            DrawEssence(b, r.Essence, x + 36, y + 8);
            x += 136;
            Write(b, ">", x, y + 14, Game1.dialogueFont);
            DrawIcon(b, r.Output, x + 40, y, r.Count);
            y += 80;
        }
        foreach (var c in crafts)
        {
            // Crafted in the game's own crafting menu: the parts, then what it makes.
            int x = RightX;
            foreach (var (item, n) in c!.Inputs.Take(4))
            {
                DrawIcon(b, item, x, y, n);
                x += 76;
            }
            Write(b, ">", x + 4, y + 14, Game1.dialogueFont);
            DrawIcon(b, c.Output, x + 44, y, c.Count);
            y += 80;
        }
        return y + 8;
    }

    /// <summary>
    /// The altar from above: the item to change on the altar, an ingredient on each corner pedestal, the
    /// essence the jars nearby must hold, and what comes out. With no ritual, the layout itself, labelled.
    /// </summary>
    private int Altar(SpriteBatch b, RitualDef? ritual, int y)
    {
        int cx = RightX + 130, cy = y + 160;
        var pedestal = Textures.Get(ArtCatalog.ImbuingPedestal);
        var altar = Textures.Get(ArtCatalog.ImbuingAltar);
        var spots = new[] { new Point(-100, -76), new Point(100, -76), new Point(100, 76), new Point(-100, 76) };
        // Faint lines from each pedestal to the altar, as the essence flows in a ritual.
        foreach (var p in spots)
        {
            var from = new Vector2(cx + p.X, cy + p.Y);
            var to = new Vector2(cx, cy);
            var span = to - from;
            b.Draw(Game1.staminaRect, from, null, Color.SaddleBrown * 0.35f, (float)Math.Atan2(span.Y, span.X), Vector2.Zero, new Vector2(span.Length(), 3), SpriteEffects.None, 0.89f);
        }
        for (int i = 0; i < 4; i++)
        {
            var p = spots[i];
            b.Draw(pedestal, new Vector2(cx + p.X - 24, cy + p.Y - 40), new Rectangle(0, 0, 16, 32), Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 0.9f);
            if (ritual != null)
                DrawIcon(b, ritual.Pedestals[i], cx + p.X - 24, cy + p.Y - 80, 0, 0.75f);
            else
                Write(b, (i + 1).ToString(), cx + p.X - 6, cy + p.Y - 64, Game1.dialogueFont);
        }
        b.Draw(altar, new Vector2(cx - 48, cy - 56), new Rectangle(0, 0, 32, 32), Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 0.9f);
        if (ritual != null)
            DrawIcon(b, ritual.Center, cx - 24, cy - 96, 0, 0.75f);
        else
            Write(b, "?", cx - 8, cy - 86, Game1.dialogueFont);

        // Beside it: the essence the jars must hold, and the result.
        int sx = RightX + 262;
        if (ritual != null)
        {
            DrawEssence(b, ritual.Essence, sx, cy - 70);
            Write(b, T("almanac.diagram.jars"), sx, cy - 20, Game1.smallFont, Game1.textColor * 0.7f);
            Write(b, ">", sx, cy + 26, Game1.dialogueFont);
            if (ritual.Result.StartsWith("("))
                DrawIcon(b, ritual.Result, sx + 36, cy + 8);
            else
            {
                DrawIcon(b, ritual.Center, sx + 36, cy + 8);
                Write(b, "+", sx + 104, cy + 20, Game1.dialogueFont);
            }
        }
        else
        {
            // A short key beside the picture.
            int ly = cy - 110;
            foreach (string key in new[] { "almanac.diagram.key-altar", "almanac.diagram.key-pedestals", "almanac.diagram.key-jars", "almanac.diagram.key-wand" })
            {
                string line = Game1.parseText(T(key), Game1.smallFont, Math.Max(120, xPositionOnScreen + width - 48 - sx));
                Write(b, line, sx, ly, Game1.smallFont);
                ly += (int)Game1.smallFont.MeasureString(line).Y + 4;
            }
        }
        return cy + 110;
    }

    private int Paragraph(SpriteBatch b, string body, int y)
    {
        string wrapped = Game1.parseText(body, Game1.smallFont, PageWidth);
        Write(b, wrapped, RightX, y, Game1.smallFont);
        return y + (int)Game1.smallFont.MeasureString(wrapped).Y;
    }

    /// <summary>
    /// The frame art is two 24 x 48 pages. Each is drawn with its 8 px corners at the game's 4x scale
    /// and only the plain middle stretched, so the book stays crisp at any size.
    /// </summary>
    private void DrawBook(SpriteBatch b)
    {
        var sheet = Textures.Get(ArtCatalog.AlmanacFrame);
        const int corner = 8, scaled = corner * 4;
        int half = width / 2;
        for (int page = 0; page < 2; page++)
        {
            int left = xPositionOnScreen + page * half;
            int pageWidth = page == 0 ? half : width - half;
            var columns = new[] { (Src: 0, X: left, W: scaled), (Src: corner, X: left + scaled, W: pageWidth - 2 * scaled), (Src: 2 * corner, X: left + pageWidth - scaled, W: scaled) };
            var lines = new[] { (Src: 0, SrcH: corner, Y: yPositionOnScreen, H: scaled), (Src: corner, SrcH: 48 - 2 * corner, Y: yPositionOnScreen + scaled, H: height - 2 * scaled), (Src: 48 - corner, SrcH: corner, Y: yPositionOnScreen + height - scaled, H: scaled) };
            foreach (var c in columns)
                foreach (var r in lines)
                    b.Draw(sheet, new Rectangle(c.X, r.Y, c.W, r.H), new Rectangle(page * 24 + c.Src, r.Src, corner, r.SrcH), Color.White);
        }
    }

    private static void Write(SpriteBatch b, string value, int x, int y, SpriteFont font, Color? colour = null)
        => Utility.drawTextWithShadow(b, value, font, new Vector2(x, y), colour ?? Game1.textColor);
}
