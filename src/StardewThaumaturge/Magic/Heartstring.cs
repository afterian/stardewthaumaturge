using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewThaumaturge.Core;
using StardewValley;

namespace StardewThaumaturge.Magic;

/// <summary>
/// The Heartstring focus: a love potion and a tracking device for the obsessed. Cast at a villager (50
/// essence): a little friendship at once (once a day each), the same again the first time you chat with them
/// each day, and a heart over their head, a pointer to them and the name of wherever they are. It lasts
/// across days, until you choose another focus or cast it at someone else.
/// Drawn with the game's own heart from the social menu.
/// </summary>
internal sealed class Heartstring
{
    public const string Focus = "Heartstring";
    public const int Bonus = 30;
    private const string TargetKey = Ids.Prefix + "/Heartstring";   // "Abigail|day cast|day last talked"
    private static readonly Rectangle HeartIcon = new(211, 428, 7, 6);

    private readonly IModHelper helper;

    public Heartstring(IModHelper helper)
    {
        this.helper = helper;
        helper.Events.GameLoop.UpdateTicked += (_, e) => { if (e.IsMultipleOf(30)) { CheckFocus(); CheckTalk(); } };
        helper.Events.Display.RenderedWorld += (_, e) => DrawWorld(e.SpriteBatch);
        helper.Events.Display.RenderedHud += (_, e) => DrawHud(e.SpriteBatch);
    }

    private static int Today => Game1.Date.TotalDays;   // the world's date, not this player's days played

    private static (string Name, int Cast, int Talked)? Read(Farmer who)
    {
        if (!who.modData.TryGetValue(TargetKey, out var text))
            return null;
        var p = text.Split('|');
        if (p.Length < 2 || p[0].Length == 0 || !int.TryParse(p[1], out int cast))
            return null;
        return (p[0], cast, p.Length >= 3 && int.TryParse(p[2], out int talked) ? talked : -1);
    }

    private static void Write(Farmer who, string name, int cast, int talked) => who.modData[TargetKey] = $"{name}|{cast}|{talked}";

    /// <summary>The sweetheart, while the Heartstring is the chosen focus; or null.</summary>
    public static string? Target(Farmer who)
        => FocusService.Selected(who) == Focus && Read(who) is { } t ? t.Name : null;

    /// <summary>Choosing another focus lets the heartstring go.</summary>
    private void CheckFocus()
    {
        if (!Context.IsWorldReady || Read(Game1.player) is not { } t || FocusService.Selected(Game1.player) == Focus)
            return;
        Game1.player.modData.Remove(TargetKey);
        Say(helper.Translation.Get("heartstring.released", new { name = Name(t.Name) }));
    }

    /// <summary>The villager nearest the aimed tile (or the player), within reach.</summary>
    public static NPC? Find(Farmer who, Vector2 aim, int reach)
        => who.currentLocation.characters
            .Where(n => n.IsVillager && n.CanSocialize && !n.IsInvisible && who.friendshipData.ContainsKey(n.Name)
                        && Vector2.Distance(n.Tile, who.Tile) <= reach + 0.5f)
            .OrderBy(n => Math.Min(Vector2.Distance(n.Tile, aim), Vector2.Distance(n.Tile, who.Tile) + 2))
            .FirstOrDefault();

    /// <summary>
    /// Casts at a villager, who becomes the sweetheart (replacing any other). False (and nothing spent) when
    /// there is nobody, or it is the same sweetheart and they were already charmed today.
    /// </summary>
    public bool Cast(Farmer who, Vector2 aim, int reach)
    {
        if (Find(who, aim, reach) is not { } npc)
        {
            Say(helper.Translation.Get("heartstring.nobody"));
            return false;
        }
        var now = Read(who);
        if (now is { } same && same.Name == npc.Name && same.Cast == Today)
        {
            Say(helper.Translation.Get("heartstring.already", new { name = npc.displayName }));
            return false;
        }
        Write(who, npc.Name, Today, now is { } keep && keep.Name == npc.Name ? keep.Talked : -1);
        who.changeFriendship(Bonus, npc);
        npc.doEmote(20);   // the heart emote
        for (int i = 0; i < 8; i++)
        {
            var start = who.Position + new Vector2(32, -48);
            var end = npc.Position + new Vector2(32, -96);
            who.currentLocation.temporarySprites.Add(new TemporaryAnimatedSprite("LooseSprites\\Cursors", HeartIcon, 2000f, 1, 0, Vector2.Lerp(start, end, i / 8f), false, false)
            {
                scale = 4f, motion = new Vector2(0, -0.6f), alphaFade = 0.012f, delayBeforeAnimationStart = i * 60, layerDepth = 1f,
            });
        }
        Game1.playSound("dwop");
        Say(helper.Translation.Get("heartstring.cast", new { name = npc.displayName }));
        return true;
    }

    private void CheckTalk()
    {
        if (!Context.IsWorldReady || Target(Game1.player) is not { } name || Read(Game1.player) is not { } t || t.Talked == Today)
            return;
        if (Game1.player.friendshipData.TryGetValue(name, out var friendship) && friendship.TalkedToToday && Game1.getCharacterFromName(name) is { } npc)
        {
            Game1.player.changeFriendship(Bonus, npc);
            Write(Game1.player, t.Name, t.Cast, Today);
            Say(helper.Translation.Get("heartstring.talked", new { name = npc.displayName }));
        }
    }

    private static string Name(string name) => Game1.getCharacterFromName(name)?.displayName ?? name;

    /// <summary>A heart over their head, and a heart at the screen's edge pointing to them when off screen.</summary>
    private void DrawWorld(SpriteBatch b)
    {
        if (!Context.IsWorldReady || Target(Game1.player) is not { } name || Game1.eventUp)
            return;
        var npc = Game1.currentLocation.characters.FirstOrDefault(n => n.Name == name);
        if (npc == null)
            return;
        double ms = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;
        float beat = 1f + (float)Math.Max(0, Math.Sin(ms / 180)) * 0.25f;
        var above = Game1.GlobalToLocal(Game1.viewport, npc.Position + new Vector2(32, -150 + (float)Math.Sin(ms / 300) * 6));
        b.Draw(Game1.mouseCursors, above, HeartIcon, Color.White, 0f, new Vector2(3.5f, 3f), 4f * beat, SpriteEffects.None, 1f);

        var view = new Rectangle(0, 0, Game1.viewport.Width, Game1.viewport.Height);
        var at = Game1.GlobalToLocal(Game1.viewport, npc.Position + new Vector2(32, -64));
        if (!view.Contains((int)at.X, (int)at.Y))
        {
            var centre = new Vector2(view.Width / 2f, view.Height / 2f);
            var d = at - centre;
            float k = Math.Min((view.Width / 2f - 48) / Math.Max(1, Math.Abs(d.X)), (view.Height / 2f - 48) / Math.Max(1, Math.Abs(d.Y)));
            b.Draw(Game1.mouseCursors, centre + d * k, HeartIcon, Color.White, 0f, new Vector2(3.5f, 3f), 5f * beat, SpriteEffects.None, 1f);
        }
    }

    /// <summary>Where they are now, under the essence meter.</summary>
    private void DrawHud(SpriteBatch b)
    {
        if (!Context.IsWorldReady || Target(Game1.player) is not { } name || Game1.eventUp || Game1.getCharacterFromName(name) is not { } npc)
            return;
        string where = npc.currentLocation?.DisplayName ?? "?";
        string line = helper.Translation.Get("heartstring.where", new { name = npc.displayName, place = where });
        var at = new Vector2(16, Game1.uiViewport.Height - 180);
        var size = Game1.smallFont.MeasureString(line);
        IClickableMenuHelper.Box(b, new Rectangle((int)at.X, (int)at.Y, (int)size.X + 72, (int)size.Y + 24));
        b.Draw(Game1.mouseCursors, at + new Vector2(16, 18), HeartIcon, Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 1f);
        Utility.drawTextWithShadow(b, line, Game1.smallFont, at + new Vector2(56, 12), Game1.textColor);
    }

    private static void Say(string message) => Game1.addHUDMessage(new HUDMessage(message, HUDMessage.newQuest_type));

    /// <summary>The menu box drawn without a menu.</summary>
    private static class IClickableMenuHelper
    {
        public static void Box(SpriteBatch b, Rectangle r)
            => StardewValley.Menus.IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), r.X, r.Y, r.Width, r.Height, Color.White, 1f, false);
    }

    /// <summary>The wheel's icon for this focus.</summary>
    public static void DrawIcon(SpriteBatch b, Vector2 at, float scale)
        => b.Draw(Game1.mouseCursors, at + new Vector2(8, 10) * scale / 4f, HeartIcon, Color.White, 0f, Vector2.Zero, scale * 1.6f, SpriteEffects.None, 1f);
}
