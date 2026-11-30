using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Content;
using StardewValley;

namespace StardewThaumaturge;

/// <summary>Short one-off animations from the art strips, drawn in the world for the local player.</summary>
internal sealed class Effects
{
    private sealed class Effect
    {
        public string Location = "";
        public string Sheet = "";
        public Rectangle First;
        public int Frames;
        public double Age, FrameSeconds, Delay;
        public Vector2 From, To;
        public float Scale;
        public Color Colour;
        public float Swirl, Arc;
        /// <summary>When set, where the effect starts each frame (it follows something that moves).</summary>
        public Func<Vector2>? FromNow;
        public double Phase;
    }

    private readonly List<Effect> live = new();

    public Effects(IModHelper helper)
    {
        helper.Events.GameLoop.UpdateTicked += (_, _) =>
        {
            for (int i = live.Count - 1; i >= 0; i--)
            {
                live[i].Age += 1 / 60.0;
                if (live[i].Age - live[i].Delay >= live[i].Frames * live[i].FrameSeconds)
                    live.RemoveAt(i);
            }
        };
        helper.Events.Display.RenderedWorld += OnRendered;
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => live.Clear();
    }

    /// <summary>Effects added so far (the play-test checks things happen).</summary>
    public int Total { get; private set; }

    /// <summary>
    /// Plays frames left to right from <paramref name="first"/> at a world position, optionally
    /// travelling to <paramref name="to"/>.
    /// </summary>
    public void Add(GameLocation location, string sheet, Rectangle first, int frames, Vector2 from, Vector2? to = null,
        Color? colour = null, float scale = 4f, double frameSeconds = 0.09, double delay = 0, float swirl = 0, double phase = 0, float arc = 0, Func<Vector2>? fromNow = null)
    {
        Total++;
        live.Add(new Effect
        {
            Location = location.NameOrUniqueName, Sheet = sheet, First = first, Frames = frames, From = from, To = to ?? from,
            Colour = colour ?? Color.White, Scale = scale, FrameSeconds = frameSeconds, Delay = delay, Swirl = swirl, Phase = phase, Arc = arc, FromNow = fromNow,
        });
    }

    private void OnRendered(object? sender, RenderedWorldEventArgs e)
    {
        if (!Context.IsWorldReady)
            return;
        foreach (var fx in live)
        {
            if (fx.Location != Game1.currentLocation.NameOrUniqueName || fx.Age < fx.Delay)
                continue;
            double age = fx.Age - fx.Delay;
            int frame = Math.Min(fx.Frames - 1, (int)(age / fx.FrameSeconds));
            var source = fx.First;
            source.X += frame * source.Width;
            float t = (float)(age / (fx.Frames * fx.FrameSeconds));
            var from = fx.FromNow?.Invoke() ?? fx.From;
            var at = Vector2.Lerp(from, fx.To, t);
            // A lob bowing out to one side of the path (upwards when it runs sideways), so a short hop
            // still shows as a curve joining the two ends.
            if (fx.Arc > 0 && fx.To != from)
            {
                var dir = Vector2.Normalize(fx.To - from);
                var side = new Vector2(-dir.Y, dir.X);
                if (side.Y > 0 || (Math.Abs(side.Y) < 0.01f && side.X < 0))
                    side = -side;
                float bow = Math.Min(fx.Arc, Vector2.Distance(from, fx.To) * 0.6f + 28);
                at += side * (float)Math.Sin(t * Math.PI) * bow;
            }
            if (fx.Swirl > 0 && fx.To != from)
            {
                // Corkscrew round the straight path, widest in the middle and tight at both ends.
                var along = Vector2.Normalize(fx.To - from);
                var across = new Vector2(-along.Y, along.X);
                at += across * (float)(Math.Sin(t * Math.PI) * Math.Sin(fx.Phase + t * Math.PI * 4)) * fx.Swirl;
            }
            e.SpriteBatch.Draw(Textures.Get(fx.Sheet), Game1.GlobalToLocal(Game1.viewport, at), source, fx.Colour, 0f,
                new Vector2(source.Width / 2f, source.Height / 2f), fx.Scale, SpriteEffects.None, 1f);
        }
    }
}
