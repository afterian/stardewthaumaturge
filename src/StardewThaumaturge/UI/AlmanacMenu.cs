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
/// The Almanac: guidebook and research in one. Left page: what can be learned, bought with Insight.
/// Right page: goals that tick off, and how much has been scanned.
/// </summary>
internal sealed class AlmanacMenu : IClickableMenu
{
    private const int CloseId = 100;

    private readonly ITranslationHelper text;
    private readonly List<ClickableComponent> entryRows = new();
    private string selected = Book.Entries[0].Id;

    public AlmanacMenu(ITranslationHelper text)
        : base(0, 0, Math.Min(1200, Game1.uiViewport.Width - 64), Math.Min(720, Game1.uiViewport.Height - 64))
    {
        this.text = text;
        Layout();
        Game1.playSound("shwip");
        if (Game1.options.SnappyMenus)
            snapToDefaultClickableComponent();
    }

    private string T(string key) => text.Get(key);

    private int LeftX => xPositionOnScreen + width / 16;
    private int RightX => xPositionOnScreen + width / 2 + width / 24;
    private int PageWidth => width * 3 / 8;

    private void Layout()
    {
        xPositionOnScreen = (Game1.uiViewport.Width - width) / 2;
        yPositionOnScreen = (Game1.uiViewport.Height - height) / 2;
        entryRows.Clear();
        for (int i = 0; i < Book.Entries.Count; i++)
        {
            entryRows.Add(new ClickableComponent(new Rectangle(LeftX, yPositionOnScreen + 150 + i * 52, PageWidth, 48), Book.Entries[i].Id)
            {
                myID = i,
                upNeighborID = i == 0 ? CloseId : i - 1,
                downNeighborID = i == Book.Entries.Count - 1 ? -1 : i + 1,
                rightNeighborID = CloseId,
            });
        }
        upperRightCloseButton = new ClickableTextureComponent(
            new Rectangle(xPositionOnScreen + width - 48, yPositionOnScreen - 16, 48, 48), Game1.mouseCursors, new Rectangle(337, 494, 12, 12), 4f)
        {
            myID = CloseId,
            downNeighborID = 0,
            leftNeighborID = 0,
        };
        allClickableComponents = entryRows.Append(upperRightCloseButton).ToList();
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
        foreach (var row in entryRows)
        {
            if (row.containsPoint(x, y))
            {
                Choose(row.name);
                return;
            }
        }
    }

    /// <summary>Shows an entry; a second press on a locked one buys it.</summary>
    public void Choose(string entryId)
    {
        var entry = Book.Entries.First(e => e.Id == entryId);
        var bought = PlayerData.Bought(Game1.player);
        if (selected != entryId || Book.Knows(entry, bought))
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

        // Chapter icons; only chapter 1 is written so far.
        var icons = Textures.Get(ArtCatalog.AlmanacChapters);
        for (int c = 0; c < Book.Chapters; c++)
            b.Draw(icons, new Vector2(LeftX + c * 52, yPositionOnScreen + 36), new Rectangle(c * 16, 0, 16, 16), c == 0 ? Color.White : Color.Black * 0.25f, 0f, Vector2.Zero, 3f, SpriteEffects.None, 1f);

        Write(b, T("almanac.chapter.1"), LeftX, yPositionOnScreen + 100, Game1.dialogueFont);
        foreach (var row in entryRows)
        {
            var entry = Book.Entries.First(e => e.Id == row.name);
            bool known = Book.Knows(entry, bought);
            if (row.name == selected)
                b.Draw(Game1.staminaRect, row.bounds, Color.SaddleBrown * 0.2f);
            string label = T($"almanac.entry.{entry.Id}.name");
            if (!known)
                label += $"  ({entry.Cost})";
            Write(b, label, row.bounds.X + 8, row.bounds.Y + 10, Game1.smallFont, known ? Game1.textColor : Game1.textColor * 0.6f);
        }

        var chosen = Book.Entries.First(e => e.Id == selected);
        int textTop = yPositionOnScreen + 160 + entryRows.Count * 52;
        string body = Book.Knows(chosen, bought)
            ? T($"almanac.entry.{chosen.Id}.text")
            : text.Get(log.Insight >= chosen.Cost ? "almanac.buy" : "almanac.need", new { cost = chosen.Cost });
        Write(b, Game1.parseText(body, Game1.smallFont, PageWidth), LeftX, textTop, Game1.smallFont);

        // Right page: Insight, goals, collection.
        int y = yPositionOnScreen + 60;
        Write(b, text.Get("scan.insight", new { insight = log.Insight }), RightX, y, Game1.dialogueFont);
        y += 64;
        Write(b, T("almanac.goals"), RightX, y, Game1.smallFont);
        y += 40;
        foreach (var goal in Book.Goals)
        {
            bool done = goal.Done(guide);
            b.Draw(Game1.mouseCursors, new Vector2(RightX, y), new Rectangle(done ? 236 : 227, 425, 9, 9), Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 1f);
            string label = Game1.parseText(T($"almanac.goal.{goal.Id}"), Game1.smallFont, PageWidth - 48);
            Write(b, label, RightX + 40, y - 2, Game1.smallFont);
            y += (int)Math.Max(40, Game1.smallFont.MeasureString(label).Y + 8);
        }
        y += 16;
        Write(b, text.Get("almanac.collection", new { count = log.Count }), RightX, y, Game1.smallFont);
        if (log.Count >= Book.ScansForChapterTwo)
            Write(b, Game1.parseText(T("almanac.next"), Game1.smallFont, PageWidth), RightX, y + 40, Game1.smallFont);

        base.draw(b);
        drawMouse(b);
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
            var columns = new[] { (Src: 0, SrcW: corner, X: left, W: scaled), (Src: corner, SrcW: corner, X: left + scaled, W: pageWidth - 2 * scaled), (Src: 2 * corner, SrcW: corner, X: left + pageWidth - scaled, W: scaled) };
            var rows = new[] { (Src: 0, SrcH: corner, Y: yPositionOnScreen, H: scaled), (Src: corner, SrcH: 48 - 2 * corner, Y: yPositionOnScreen + scaled, H: height - 2 * scaled), (Src: 48 - corner, SrcH: corner, Y: yPositionOnScreen + height - scaled, H: scaled) };
            foreach (var c in columns)
                foreach (var r in rows)
                    b.Draw(sheet, new Rectangle(c.X, r.Y, c.W, r.H), new Rectangle(page * 24 + c.Src, r.Src, c.SrcW, r.SrcH), Color.White);
        }
    }

    private static void Write(SpriteBatch b, string value, int x, int y, SpriteFont font, Color? colour = null)
        => Utility.drawTextWithShadow(b, value, font, new Vector2(x, y), colour ?? Game1.textColor);
}
