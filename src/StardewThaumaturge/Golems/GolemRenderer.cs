using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewValley;
using StardewValley.Mods;

namespace StardewThaumaturge.Golems;

/// <summary>Draws golems walking to where they last worked, with their hat and upgrade gems.</summary>
internal sealed class GolemRenderer
{
    private sealed class Walker
    {
        public Vector2 Position;
        public int Facing;          // rows: down, right, up, left
        public int Worked = -1;
        public double WorkUntil;
    }

    private static readonly Point[] HatAnchor = { new(7, 4), new(9, 4), new(7, 4), new(6, 4) };
    private static readonly Point[] Socket = { new(7, 18), new(8, 18), new(7, 18), new(5, 18) };

    private readonly GolemService golems;
    private readonly Dictionary<string, Walker> walkers = new();

    public GolemRenderer(IModHelper helper, GolemService golems)
    {
        this.golems = golems;
        helper.Events.Display.RenderedStep += OnRenderedStep;
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => walkers.Clear();
    }

    public int DrawnLastFrame { get; private set; }

    private void OnRenderedStep(object? sender, RenderedStepEventArgs e)
    {
        if (e.Step != RenderSteps.World_Sorted || !Context.IsWorldReady)
            return;
        DrawnLastFrame = 0;
        double ms = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;
        foreach (var golem in golems.All.Where(g => g.Location == Game1.currentLocation.NameOrUniqueName))
        {
            if (!walkers.TryGetValue(golem.Id, out var w))
                walkers[golem.Id] = w = new Walker { Position = new Vector2(golem.X, golem.Y) * 64, Worked = golem.Worked };
            if (w.Worked != golem.Worked)
            {
                w.Worked = golem.Worked;
                w.WorkUntil = -1;
            }
            var goal = new Vector2(golem.X, golem.Y) * 64;
            var delta = goal - w.Position;
            bool moving = delta.Length() > 3;
            if (moving)
            {
                float speed = golem.Body == GolemBody.Straw ? 3f : golem.Body == GolemBody.Elderwood ? 2.4f : 1.8f;
                if (delta.Length() > 640) w.Position = goal;
                else w.Position += Vector2.Normalize(delta) * Math.Min(speed, delta.Length());
                w.Facing = Math.Abs(delta.X) > Math.Abs(delta.Y) ? (delta.X > 0 ? 1 : 3) : (delta.Y > 0 ? 0 : 2);
                w.WorkUntil = -1;
            }
            else if (w.WorkUntil < 0)
                w.WorkUntil = ms + 2500;

            bool working = !moving && ms < w.WorkUntil && golem.Worked > 0;
            Draw(e.SpriteBatch, golem, w, moving, working, ms);
            DrawnLastFrame++;
        }
    }

    private static void Draw(SpriteBatch b, Golem golem, Walker w, bool moving, bool working, double ms)
    {
        string body = golem.Body.ToString().ToLowerInvariant();
        var sheet = Textures.Get(working ? "golem-work-" + body : "golem-" + body);
        int frame = moving ? (int)(ms / 140) % 4 : working ? (int)(ms / 180) % 4 : 0;
        // 16 x 24 art at 4x, feet on the tile's lower half.
        var world = w.Position + new Vector2(0, -32);
        var at = Game1.GlobalToLocal(Game1.viewport, world);
        float depth = (w.Position.Y + 48) / 10000f;
        b.Draw(sheet, at, new Rectangle(frame * 16, w.Facing * 24, 16, 24), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, depth);

        // Upgrade gems glow in sockets on the suit.
        for (int i = 0; i < Math.Min(2, golem.Upgrades.Count); i++)
        {
            var hue = golem.Upgrades[i] switch
            {
                GolemUpgrade.Swift => Hue.Air, GolemUpgrade.Farsighted => Hue.Water, GolemUpgrade.Fierce => Hue.Fire,
                GolemUpgrade.Backpack => Hue.Earth, GolemUpgrade.Clever => Hue.Light, _ => Hue.Shadow,
            };
            var p = new Vector2(Socket[w.Facing].X + i * 4, Socket[w.Facing].Y) * 4;
            b.Draw(Textures.Get("golem-socket"), at + p, null, Textures.Tint(hue), 0f, Vector2.Zero, 4f, SpriteEffects.None, depth + 0.000001f);
        }

        var head = HatAnchor[w.Facing];
        int cosmetic = golem.Hat == null ? -1 : Catalog.CosmeticHats.ToList().IndexOf(golem.Hat);
        bool replaces = cosmetic is 0 or 1;   // top hat and cap sit where the job hat would
        if (golem.Job is { } job && !replaces)
        {
            int hat = (int)job;
            var (hats, index) = job switch
            {
                GolemJob.Miner => ("icon-hat-miner", 0),
                GolemJob.GrassCutter => ("icon-hat-grass", 0),
                _ => hat < 7 ? ("job-hats", hat) : ("job-hats-late", hat - 7),
            };
            b.Draw(Textures.Get(hats), at + new Vector2((head.X - 6) * 4, (head.Y - 9) * 4), new Rectangle(index * 16, 0, 16, 16), Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, depth + 0.000002f);
        }
        if (cosmetic >= 0 && (replaces || w.Facing != 2))
        {
            var offset = replaces ? new Vector2((head.X - 6) * 4, (head.Y - 9) * 4) : new Vector2((head.X - 6) * 4, (head.Y + (cosmetic == 2 ? 3 : -3)) * 4);
            b.Draw(Textures.Get("golem-cosmetic-hats"), at + offset, new Rectangle(cosmetic * 16, 0, 16, 16), Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, depth + 0.000003f);
        }
    }
}
