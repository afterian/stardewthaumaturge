using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewValley;
using StardewValley.Menus;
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
        /// <summary>Stops still to walk to this turn, and how many of the route it has queued.</summary>
        public readonly Queue<(Vector2 At, char Kind, string? Item)> Stops = new();
        public int Turn = -1, Queued;
        public double PauseUntil;
        public string? Holding;     // what it carries between a work stop and the chest
        public char StopKind = 'w'; // what it is doing at the stop it reached
        // Idle: wandering about its home and small Junimo things.
        public string? Idle;        // hop, wave, look, nap
        public double IdleUntil, NextIdle, NextGreet;
        public Vector2? Wander;
        public string Anim = "";
        public double AnimStart;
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

    /// <summary>Times an animation sheet could not be drawn (it then falls back), and why, for the play-test.</summary>
    public int Errors { get; private set; }
    public string LastError { get; private set; } = "";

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
            // Take up this turn's stops: walk to each, work there, then carry the load to the chest.
            if (w.Turn != golem.RouteTurn)
            {
                w.Turn = golem.RouteTurn;
                w.Queued = 0;
                w.Stops.Clear();
            }
            if (w.Queued < golem.RouteDropped)
                w.Queued = golem.RouteDropped;
            for (; w.Queued - golem.RouteDropped < golem.Route.Count; w.Queued++)
            {
                var p = golem.Route[w.Queued - golem.RouteDropped].Split(',');
                if (p.Length >= 3 && int.TryParse(p[0], out int sx) && int.TryParse(p[1], out int sy))
                    w.Stops.Enqueue((new Vector2(sx, sy) * 64, p[2][0], p.Length > 3 ? p[3] : null));
            }
            while (w.Stops.Count > 8)
                w.Stops.Dequeue();   // too far behind: skip ahead

            bool paused = ms < w.PauseUntil;
            var goal = w.Stops.Count > 0 ? w.Stops.Peek().At : w.Wander ?? new Vector2(golem.X, golem.Y) * 64;
            var delta = goal - w.Position;
            bool moving = !paused && delta.Length() > 3;
            if (moving)
            {
                float speed = golem.Body == GolemBody.Straw ? 3f : golem.Body == GolemBody.Elderwood ? 2.4f : 1.8f;
                if (delta.Length() > 640) w.Position = goal;
                else w.Position += Vector2.Normalize(delta) * Math.Min(speed, delta.Length());
                w.Facing = Math.Abs(delta.X) > Math.Abs(delta.Y) ? (delta.X > 0 ? 1 : 3) : (delta.Y > 0 ? 0 : 2);
            }
            else if (!paused && w.Stops.Count > 0)
            {
                // Arrived at a stop: work, hoe or drop the load into the chest.
                var stop = w.Stops.Dequeue();
                w.StopKind = stop.Kind;
                w.Idle = null;
                w.Wander = null;
                w.PauseUntil = ms + (stop.Kind == 'd' ? 600 : stop.Kind == 'r' ? 0 : 1100);
                w.WorkUntil = w.PauseUntil;
                if (stop.Kind == 'd')
                {
                    w.Facing = 2;
                    w.Holding = null;
                    Game1.playSound("Ship");
                }
                else
                {
                    if (stop.Item != null)
                        w.Holding = stop.Item;
                    if (stop.Kind == 'h')
                    {
                        Game1.currentLocation.temporarySprites.Add(new TemporaryAnimatedSprite(12, stop.At, Color.White, 8, false, 50f));
                        Game1.playSound("hoeHit");
                    }
                }
            }
            else if (!paused && w.WorkUntil < 0)
                w.WorkUntil = ms + 1500;
            if (!moving && golem.Face >= 0)
                w.Facing = golem.Face;

            bool chopping = golems.IsChopping(golem.Id);
            bool working = !moving && (chopping || ms < w.WorkUntil && golem.Worked > 0);
            if (!moving && !working && w.Stops.Count == 0)
                Idle(golem, w, ms);
            else if (working)
                w.Idle = null;
            if (!moving && w.StopKind == 'r')
                working = false;
            if (moving && w.Wander is { } there && Vector2.Distance(w.Position, there) < 4)
                w.Wander = null;

            if (golem.Job == GolemJob.Fisher && !moving && w.Stops.Count == 0 && !paused)
            {
                for (int dir = 0; dir < 4; dir++)
                    if (Cast(golem, dir) != null)
                    {
                        w.Facing = dir;
                        working = true;
                        w.StopKind = 'w';
                        w.Idle = null;
                        w.Wander = null;
                        break;
                    }
            }

            string anim = moving ? (w.Holding != null ? "carry" : "walk")
                : chopping ? "chop"
                : working ? w.StopKind switch { 'h' => "hoe", 'd' => "deposit", _ => GolemAnims.ForJob(golem.Job) }
                : w.Idle ?? "idle";
            if (anim != w.Anim)
            {
                w.Anim = anim;
                w.AnimStart = ms;
            }
            bool drawn = false;
            if (Textures.Has($"golem-{golem.Body.ToString().ToLowerInvariant()}-anims"))
            {
                try
                {
                    DrawAnimated(e.SpriteBatch, golem, w, ms);
                    drawn = true;
                }
                catch (Exception ex)
                {
                    // A sheet that doesn't match the layout falls back to today's art.
                    Errors++;
                    LastError = ex.Message;
                }
            }
            if (!drawn)
                Draw(e.SpriteBatch, golem, w, moving, working, ms);
            // It holds up what is in its hands until it reaches the chest.
            if (golem.Carried.Count > 0 && w.StopKind != 'd')
                w.Holding = golem.Carried[^1].Split('|')[0];
            else if (golem.Carried.Count == 0)
                w.Holding = null;
            if (w.Holding != null)
                Holding(e.SpriteBatch, w);
            DrawnLastFrame++;
        }
    }

    /// <summary>
    /// Nothing to do: now and then it ambles about its home, hops, waves or looks around, naps at night, and
    /// greets a farmer who comes close.
    /// </summary>
    private static void Idle(Golem golem, Walker w, double ms)
    {
        if (w.Idle != null && ms > w.IdleUntil)
            w.Idle = null;
        var me = Game1.player;
        if (Vector2.Distance(me.Position, w.Position) < 128 && ms > w.NextGreet)
        {
            w.NextGreet = ms + 30000;
            w.Facing = Math.Abs(me.Position.X - w.Position.X) > Math.Abs(me.Position.Y - w.Position.Y) ? (me.Position.X > w.Position.X ? 1 : 3) : (me.Position.Y > w.Position.Y ? 0 : 2);
            Game1.currentLocation.temporarySprites.Add(new TemporaryAnimatedSprite("LooseSprites\\Cursors", new Rectangle(211, 428, 7, 6), 2000f, 1, 0, w.Position + new Vector2(18, -112), false, false)
            { scale = 4f, motion = new Vector2(0, -0.5f), alphaFade = 0.012f, layerDepth = 1f });
            Game1.playSound("junimoMeep1");
            w.Idle = "wave";
            w.IdleUntil = ms + 900;
            return;
        }
        if (ms < w.NextIdle || w.Idle != null)
            return;
        var r = Game1.random;
        w.NextIdle = ms + 3000 + r.Next(4000);
        if (Game1.timeOfDay >= 2200)
        {
            w.Idle = "nap";
            w.IdleUntil = ms + 6000;
            return;
        }
        double roll = r.NextDouble();
        if (roll < 0.45)
        {
            var home = new Vector2(golem.HomeX, golem.HomeY);
            var spot = home + new Vector2(r.Next(-2, 3), r.Next(-2, 3));
            if (Game1.currentLocation.isTilePassable(new xTile.Dimensions.Location((int)spot.X, (int)spot.Y), Game1.viewport)
                && !Game1.currentLocation.objects.ContainsKey(spot))
                w.Wander = spot * 64;
        }
        else
        {
            (w.Idle, double length) = roll < 0.65 ? ("hop", 600.0) : roll < 0.8 ? ("wave", 700.0) : ("look", 1100.0);
            w.IdleUntil = ms + length;
        }
    }

    // ---- The art team's animation sheets (golem-<rig>-anims.png), used as soon as they are delivered

    private static readonly Dictionary<string, Point[]> seats = new();

    /// <summary>
    /// The driver's seat in each cell, read from <c>golem-&lt;rig&gt;-anims-seat.png</c> (one opaque pixel per
    /// cell). Without that sheet the Junimo is part of the drawing.
    /// </summary>
    private static Point[]? Seats(string rig, int cellW, int cellH) => Marks($"golem-{rig}-anims-seat", cellW, cellH);

    /// <summary>One opaque pixel per cell marks a point (a seat, a rod tip); read once per sheet.</summary>
    private static Point[]? Marks(string sheet, int cellW, int cellH)
    {
        if (seats.TryGetValue(sheet, out var known))
            return known.Length == 0 ? null : known;
        if (!Textures.Has(sheet))
        {
            seats[sheet] = Array.Empty<Point>();
            return null;
        }
        var texture = Textures.Get(sheet);
        var pixels = new Color[texture.Width * texture.Height];
        texture.GetData(pixels);
        var found = new Point[GolemAnims.Columns * (texture.Height / cellH)];
        for (int y = 0; y < texture.Height; y++)
            for (int x = 0; x < texture.Width; x++)
                if (pixels[y * texture.Width + x].A > 0)
                {
                    int cell = y / cellH * GolemAnims.Columns + x / cellW;
                    if (cell < found.Length)
                        found[cell] = new Point(x % cellW, y % cellH);
                }
        return seats[sheet] = found;
    }

    private static readonly Dictionary<string, int[]> drawnFrames = new();

    /// <summary>How many frames of a row are drawn, counting from the left until the first blank cell.</summary>
    private static int DrawnFrames(string name, Texture2D sheet, int cellW, int cellH, int row)
    {
        if (!drawnFrames.TryGetValue(name, out var counts))
        {
            var pixels = new Color[sheet.Width * sheet.Height];
            sheet.GetData(pixels);
            int rows = sheet.Height / cellH;
            counts = new int[rows];
            for (int r = 0; r < rows; r++)
            {
                int n = 0;
                while (n < GolemAnims.Columns && CellHasPixels(pixels, sheet.Width, n * cellW, r * cellH, cellW, cellH))
                    n++;
                counts[r] = n;
            }
            drawnFrames[name] = counts;
        }
        return row < counts.Length ? counts[row] : GolemAnims.Columns;
    }

    private static bool CellHasPixels(Color[] pixels, int width, int x0, int y0, int w, int h)
    {
        for (int y = y0; y < y0 + h; y++)
            for (int x = x0; x < x0 + w; x++)
                if (pixels[y * width + x].A > 0)
                    return true;
        return false;
    }

    private static void DrawAnimated(SpriteBatch b, Golem golem, Walker w, double ms)
    {
        string rig = golem.Body.ToString().ToLowerInvariant();
        // Facings on the sheets: down, right, up; left is right mirrored.
        int facing = w.Facing switch { 0 => 0, 1 => 1, 2 => 2, _ => 1 };
        var flip = w.Facing == 3 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        bool fishing = w.Anim == "fish" && Textures.Has($"golem-{rig}-fishing");
        string sheetName = fishing ? $"golem-{rig}-fishing" : $"golem-{rig}-anims";
        var sheet = Textures.Get(sheetName);
        int cellW = sheet.Width / GolemAnims.Columns, cellH = fishing ? cellW : sheet.Height / GolemAnims.Rows;
        int row, frame;
        string phase = "";
        double phaseT = 0;
        if (fishing)
        {
            (phase, int startRow, frame, phaseT) = FishingPhase(ms - w.AnimStart);
            row = startRow + facing;
        }
        else
        {
            var anim = GolemAnims.Get(w.Anim);
            row = anim.Row + facing;
            // Only the frames the art actually drew: a clip may have fewer than its slot holds (blank cells
            // would make the golem blink out of sight).
            int frames = Math.Max(1, Math.Min(anim.Frames, DrawnFrames(sheetName, sheet, cellW, cellH, row)));
            int step = (int)((ms - w.AnimStart) / anim.FrameMs);
            frame = anim.Loop ? step % frames : Math.Min(frames - 1, step);
        }
        // Bottom centre of the cell stands on the bottom centre of the tile.
        var world = w.Position + new Vector2(32 - cellW * 2, 64 - cellH * 4);
        var at = Game1.GlobalToLocal(Game1.viewport, world);
        float depth = (w.Position.Y + 48) / 10000f;
        b.Draw(sheet, at, new Rectangle(frame * cellW, row * cellH, cellW, cellH), Color.White, 0f, Vector2.Zero, 4f, flip, depth);
        // The seat's front lip (a -fore sheet in the same layout), over the driver and under anything worn.
        if (Textures.Has(sheetName + "-fore"))
            b.Draw(Textures.Get(sheetName + "-fore"), at, new Rectangle(frame * cellW, row * cellH, cellW, cellH), Color.White, 0f, Vector2.Zero, 4f, flip, depth + 0.0000015f);

        if (fishing)
            DrawLine(b, golem, w, rig, cellW, cellH, row, frame, flip, at, phase, phaseT, depth);

        // The Junimo driver, from the game's own sprite, in the seat the art marks.
        if ((fishing ? Marks($"golem-{rig}-fishing-seat", cellW, cellH) : Seats(rig, cellW, cellH)) is { } seat)
        {
            var p = seat[row * GolemAnims.Columns + frame];
            int seatX = flip == SpriteEffects.FlipHorizontally ? cellW - 1 - p.X : p.X;
            var junimo = Game1.content.Load<Texture2D>("Characters\\Junimo");
            int jrow = facing switch { 0 => 0, 1 => 2, _ => 4 };
            // On the compact Mini B rigs (sheets with a -fore seat lip) the driver sits down into the chassis:
            // its lower body drops 7 px below the mark and the lip covers it.
            int sink = Textures.Has(sheetName + "-fore") ? 7 : 0;
            var driver = at + new Vector2(seatX * 4 - 32, (p.Y + sink) * 4 - 64);
            b.Draw(junimo, driver, new Rectangle(0, jrow * 16, 16, 16), new Color(140, 220, 110), 0f, Vector2.Zero, 4f, flip, depth + 0.000001f);

            // Everything worn hangs off the seat, so it rides along with every frame of every rig: the top hat
            // and cap sit where the job hat would, the bow tie at the driver's neck, the spectacles on its face
            // (not seen from behind), and the upgrade gems glow on the chassis front just under the seat.
            int cosmetic = golem.Hat == null ? -1 : Catalog.CosmeticHats.ToList().IndexOf(golem.Hat);
            bool replaces = cosmetic is 0 or 1;
            var hatsSheet = Textures.Get("golem-cosmetic-hats");
            if (replaces)
                b.Draw(hatsSheet, driver + new Vector2(8, -20), new Rectangle(cosmetic * 16, 0, 16, 16), Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, depth + 0.000003f);
            else if (golem.Job is { } job)
                DrawHat(b, job, driver + new Vector2(8, -20), depth + 0.000002f);
            if (cosmetic is 2 or 3 && facing != 2)
            {
                var spot = cosmetic == 2 ? new Vector2(8, 38) : new Vector2(8, 6);
                if (facing == 1)
                    spot.X += flip == SpriteEffects.FlipHorizontally ? -6 : 6;
                b.Draw(hatsSheet, driver + spot, new Rectangle(cosmetic * 16, 0, 16, 16), Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, depth + 0.000003f);
            }
            var chest = new Vector2(seatX * 4, p.Y * 4) + at;
            for (int i = 0; i < Math.Min(2, golem.Upgrades.Count); i++)
            {
                var hue = golem.Upgrades[i] switch
                {
                    GolemUpgrade.Swift => Hue.Air, GolemUpgrade.Farsighted => Hue.Water, GolemUpgrade.Fierce => Hue.Fire,
                    GolemUpgrade.Backpack => Hue.Earth, GolemUpgrade.Clever => Hue.Light, _ => Hue.Shadow,
                };
                float side = Math.Min(2, golem.Upgrades.Count) == 1 ? -6 : i == 0 ? -20 : 8;
                b.Draw(Textures.Get("golem-socket"), chest + new Vector2(side, 12), null, Textures.Tint(hue), 0f, Vector2.Zero, 4f, SpriteEffects.None,
                    facing == 2 ? depth - 0.000001f : depth + 0.000004f);
            }
        }
    }

    // ---- Fishing: cast, wait, bite, reel, catch, round again

    private static readonly (string Name, int Row, int Frames, int FrameMs, bool Loop, double Length)[] Phases =
    {
        ("cast", 0, 6, 100, false, 600), ("wait", 3, 4, 250, true, 3500), ("bite", 6, 4, 120, false, 480),
        ("reel", 9, 6, 90, true, 1260), ("catch", 12, 6, 130, false, 1100),
    };

    /// <summary>Where in the fishing cycle it is: the phase, its first row, the frame and the time into the phase.</summary>
    private static (string Phase, int Row, int Frame, double T) FishingPhase(double t)
    {
        double cycle = Phases.Sum(p => p.Length);
        t %= cycle;
        foreach (var p in Phases)
        {
            if (t < p.Length)
            {
                int step = (int)(t / p.FrameMs);
                return (p.Name, p.Row, p.Loop ? step % p.Frames : Math.Min(p.Frames - 1, step), t);
            }
            t -= p.Length;
        }
        return ("wait", 3, 0, 0);
    }

    /// <summary>The water tile the line goes to: the first water within three tiles ahead.</summary>
    private static Vector2? Cast(Golem golem, int facing)
    {
        var step = Utility.DirectionsTileVectors[facing];
        for (int i = 1; i <= 3; i++)
        {
            var t = new Vector2(golem.X, golem.Y) + step * i;
            if (Game1.currentLocation.isWaterTile((int)t.X, (int)t.Y))
                return t;
        }
        return null;
    }

    /// <summary>The line from the rod tip to the bobber, the bobber itself, and the fish held up at the catch.</summary>
    private static void DrawLine(SpriteBatch b, Golem golem, Walker w, string rig, int cellW, int cellH, int row, int frame,
        SpriteEffects flip, Vector2 at, string phase, double t, float depth)
    {
        var tips = Marks($"golem-{rig}-fishing-tip", cellW, cellH);
        var p = tips?[row * GolemAnims.Columns + frame] ?? new Point(cellW - 6, cellH / 3);
        int tipX = flip == SpriteEffects.FlipHorizontally ? cellW - 1 - p.X : p.X;
        var tip = at + new Vector2(tipX * 4 + 2, p.Y * 4 + 2);
        if (phase == "catch")
        {
            // Frames 5 and 6: the catch held up in the free claw, on the other side from the rod.
            if (frame >= 4)
            {
                string fish = golem.Carried.LastOrDefault()?.Split('|')[0] is { } id && id.StartsWith("(O)1") ? id : "(O)145";
                if (!held.TryGetValue(fish, out var item))
                    held[fish] = item = ItemRegistry.Create(fish);
                var claw = at + new Vector2(cellW * 2 + (tipX < cellW / 2 ? 28 : -60), cellH * 4 - 150);
                item.drawInMenu(b, claw, 0.8f, 1f, depth + 0.00001f, StackDrawType.Hide);
            }
            return;
        }
        if (Cast(golem, w.Facing) is not { } water)
            return;
        var target = Game1.GlobalToLocal(Game1.viewport, water * 64 + new Vector2(32, 36));
        var bobber = phase switch
        {
            "cast" => Vector2.Lerp(tip, target, (float)(t / 600)) - new Vector2(0, (float)Math.Sin(t / 600 * Math.PI) * 60),
            "reel" => Vector2.Lerp(target, tip, (float)Math.Min(1, t / 1260)),
            _ => target,
        };
        // The line: a thin pale stroke from the tip to the bobber.
        var span = bobber - tip;
        b.Draw(Game1.staminaRect, tip, null, Color.WhiteSmoke * 0.85f, (float)Math.Atan2(span.Y, span.X), Vector2.Zero,
            new Vector2(span.Length(), 2), SpriteEffects.None, depth + 0.000005f);
        var sheet = Textures.Get("fishing-bobber");
        int cel = phase switch
        {
            "bite" => 4 + (int)(t / 120) % 2,
            _ => (int)(Game1.currentGameTime.TotalGameTime.TotalMilliseconds / 200) % 4,
        };
        b.Draw(sheet, bobber, new Rectangle(cel * 16, 0, 16, 16), Color.White, 0f, new Vector2(8, 8), 4f, SpriteEffects.None, depth + 0.000006f);
        if (phase == "bite")
            b.Draw(sheet, target, new Rectangle((6 + Math.Min(3, (int)(t / 120))) * 16, 0, 16, 16), Color.White, 0f, new Vector2(8, 8), 4f, SpriteEffects.None, depth + 0.000006f);
    }

    private static void DrawHat(SpriteBatch b, GolemJob job, Vector2 at, float depth)
    {
        int hat = (int)job;
        var (hats, index) = job switch
        {
            GolemJob.Miner => ("job-hats-more", 0),
            GolemJob.GrassCutter => ("job-hats-more", 1),
            _ => hat < 7 ? ("job-hats", hat) : ("job-hats-late", hat - 7),
        };
        b.Draw(Textures.Get(hats), at, new Rectangle(index * 16, 0, 16, 16), Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, depth);
    }

    private static readonly Dictionary<string, Item> held = new();

    /// <summary>What it carries to the chest, held up over its head.</summary>
    private static void Holding(SpriteBatch b, Walker w)
    {
        if (!held.TryGetValue(w.Holding!, out var item))
            held[w.Holding!] = item = ItemRegistry.Create(w.Holding!);
        var at = Game1.GlobalToLocal(Game1.viewport, w.Position + new Vector2(0, -96));
        item.drawInMenu(b, at, 0.7f, 1f, (w.Position.Y + 64) / 10000f, StackDrawType.Hide);
    }

    private static void Draw(SpriteBatch b, Golem golem, Walker w, bool moving, bool working, double ms)
    {
        string body = golem.Body.ToString().ToLowerInvariant();
        var sheet = Textures.Get(working ? "golem-work-" + body : "golem-" + body);
        int frame = moving ? (int)(ms / 140) % 4 : working ? (int)(ms / 180) % 4 : 0;
        // Today's art has no idle frames: a hop is a bounce, a look about turns it, a nap is a little "z".
        float hop = 0;
        if (!moving && !working)
        {
            double t = ms - w.AnimStart;
            if (w.Idle == "hop")
                hop = -(float)Math.Abs(Math.Sin(t / 600 * Math.PI * 2)) * 14;
            else if (w.Idle == "look")
                w.Facing = new[] { 0, 1, 0, 3 }.ElementAt((int)(t / 270) % 4);
            else if (w.Idle == "wave")
                frame = (int)(t / 120) % 2 + 1;
            else if (w.Idle == "nap")
                Utility.drawTextWithShadow(b, (int)(t / 700) % 2 == 0 ? "z" : "Z", Game1.smallFont,
                    Game1.GlobalToLocal(Game1.viewport, w.Position + new Vector2(44, -64 - (float)(t % 1400) / 40)), Color.White * 0.8f);
        }
        // 16 x 24 art at 4x, feet on the tile's lower half.
        var world = w.Position + new Vector2(0, -32 + hop);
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
                GolemJob.Miner => ("job-hats-more", 0),
                GolemJob.GrassCutter => ("job-hats-more", 1),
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
