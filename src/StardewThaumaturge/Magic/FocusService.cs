using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewModdingAPI;
using StardewThaumaturge.Content;
using StardewThaumaturge.Core;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Monsters;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using SObject = StardewValley.Object;

namespace StardewThaumaturge.Magic;

/// <summary>
/// Foci change what the wand does. Learned foci and their upgrade charms are kept per player; the
/// selected one is cast with the use button when no wellspring is in reach.
/// </summary>
internal sealed class FocusService
{
    private const string LearnedKey = Ids.Prefix + "/Foci";
    private const string UpgradesKey = Ids.Prefix + "/FocusUpgrades";   // "Ember:Stronger,Delve:Wider"
    private const string SelectedKey = Ids.Prefix + "/Focus";

    private readonly IModHelper helper;
    private readonly Effects effects;
    private readonly Heartstring heartstring;
    private double cooldownUntil;

    public FocusService(IModHelper helper, Effects effects)
    {
        this.helper = helper;
        this.effects = effects;
        heartstring = new Heartstring(helper);
        helper.Events.Display.RenderedHud += (_, e) => DrawActive(e.SpriteBatch);
        helper.Events.GameLoop.UpdateTicked += (_, _) => MoveBolts();
        helper.Events.Display.RenderedWorld += (_, e) => DrawBolts(e.SpriteBatch);
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => bolts.Clear();
    }

    // ---- The bare wand's zap: a homing bolt, so the essence is never wasted on a miss.

    private sealed class Zapped
    {
        public GameLocation Location = null!;
        /// <summary>Null for a precision shot, which flies straight along <see cref="Velocity"/>.</summary>
        public Monster? Target;
        public Vector2 At, Velocity;
        public int Age, Damage;
    }

    private const float BoltSpeed = 14f;
    private readonly List<Zapped> bolts = new();

    /// <summary>Where the bolts in flight are (the play-test follows them).</summary>
    public string BoltsText => string.Join(" ", bolts.Select(b => $"{b.At.X:0},{b.At.Y:0}"));

    /// <summary>Monsters close enough to zap, nearest to the aimed tile first.</summary>
    private static IEnumerable<Monster> InRange(Farmer who, Vector2 aim)
        => who.currentLocation.characters.OfType<Monster>()
            .Where(m => m.Health > 0 && !m.IsInvisible && Vector2.Distance(m.Tile, who.Tile) <= Foci.ZapRange)
            .OrderBy(m => Vector2.Distance(m.Tile, aim));

    /// <summary>
    /// Whether this press should zap: always with no focus; with a combat focus never (it does better);
    /// with another focus when aiming at a monster, or at nothing in particular with one close by.
    /// Blink only zaps when aimed, so it can still be used to get away.
    /// </summary>
    public bool WantsZap(Farmer who, Vector2 aim)
    {
        var nearest = InRange(who, aim).FirstOrDefault();
        if (nearest == null)
            return false;
        var focus = Selected(who);
        if (focus == null)
            return true;
        if (Foci.IsCombat(focus))
            return false;
        return Vector2.Distance(nearest.Tile, aim) <= 1.5f || (focus != "Blink" && !who.currentLocation.objects.ContainsKey(aim));
    }

    /// <summary>Sends a bolt at the monster nearest the aimed tile. False if there is none or no essence.</summary>
    public bool Zap(Farmer who, Vector2 aim)
    {
        if (InRange(who, aim).FirstOrDefault() is not { } target)
            return false;
        var bag = PlayerData.Essence(who);
        if (!bag.Has(Foci.ZapCost))
            return false;
        double now = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;
        if (now < cooldownUntil)
            return true;
        cooldownUntil = now + 450;
        bag.TrySpend(Foci.ZapCost);
        PlayerData.SaveEssence(who, bag);
        PlayerData.Did(who, "zapped");
        bolts.Add(new Zapped { Location = who.currentLocation, Target = target, At = WandService.Tip(who, target.GetBoundingBox().Center.ToVector2()) });
        Game1.playSound("thunder_small");
        return true;
    }

    /// <summary>A precision shot along <paramref name="direction"/>: no homing, more damage. False without essence.</summary>
    public bool PreciseZap(Farmer who, Vector2 direction, int damage = Foci.PreciseDamage, bool ignoreCooldown = false)
    {
        var bag = PlayerData.Essence(who);
        if (!bag.Has(Foci.ZapCost))
            return false;
        double now = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;
        if (now < cooldownUntil && !ignoreCooldown)
            return true;
        cooldownUntil = now + 450;
        bag.TrySpend(Foci.ZapCost);
        PlayerData.SaveEssence(who, bag);
        PlayerData.Did(who, "zapped");
        var start = WandService.Tip(who, who.getStandingPosition() + direction * 256);
        bolts.Add(new Zapped { Location = who.currentLocation, At = start, Velocity = direction * BoltSpeed * 1.4f, Damage = damage });
        Game1.playSound("thunder_small");
        return true;
    }

    public void NoEssence() => Say("focus.no-essence");

    private void MoveBolts()
    {
        if (bolts.Count == 0 || !Context.IsWorldReady || !Game1.shouldTimePass())
            return;
        var who = Game1.player;
        for (int i = bolts.Count - 1; i >= 0; i--)
        {
            var bolt = bolts[i];
            if (bolt.Target == null)
            {
                // Precision: straight on until it meets a monster or runs out of range.
                bolt.At += bolt.Velocity;
                // The bolt flies at hand height; monsters are judged by where they stand.
                var hit = bolt.Location.characters.OfType<Monster>().FirstOrDefault(m => m.Health > 0 && !m.IsInvisible && Vector2.Distance(m.GetBoundingBox().Center.ToVector2(), bolt.At + new Vector2(0, 40)) <= 44);
                if (hit != null)
                    bolt.Location.damageMonster(hit.GetBoundingBox(), bolt.Damage, bolt.Damage + 5, false, 0.5f, 100, 0.1f, 2f, false, who);
                if (hit != null || bolt.Location != who.currentLocation || ++bolt.Age * bolt.Velocity.Length() > Foci.ZapRange * 64)
                    bolts.RemoveAt(i);
                continue;
            }
            // The target may die first (another bolt, a sword): seek the next one.
            if (bolt.Target.Health <= 0 || !bolt.Location.characters.Contains(bolt.Target))
            {
                var next = bolt.Location.characters.OfType<Monster>().Where(m => m.Health > 0 && !m.IsInvisible)
                    .OrderBy(m => Vector2.Distance(m.Position, bolt.At)).FirstOrDefault();
                if (next == null || Vector2.Distance(next.Position, bolt.At) > Foci.ZapRange * 64)
                {
                    bolts.RemoveAt(i);
                    continue;
                }
                bolt.Target = next;
            }
            if (bolt.Location != who.currentLocation || ++bolt.Age > 180)
            {
                bolts.RemoveAt(i);
                continue;
            }
            var target = bolt.Target;
            var to = target.GetBoundingBox().Center.ToVector2() - bolt.At;
            if (to.Length() <= BoltSpeed + 8)
            {
                bolt.Location.damageMonster(target.GetBoundingBox(), Foci.ZapDamage, Foci.ZapDamage + 4, false, 0f, 100, 0f, 1f, false, who);
                bolts.RemoveAt(i);
                continue;
            }
            to.Normalize();
            bolt.At += to * BoltSpeed;
        }
    }

    private void DrawBolts(SpriteBatch b)
    {
        if (!Context.IsWorldReady)
            return;
        int row = Catalog.FocusNames.ToList().IndexOf("Spark");
        foreach (var bolt in bolts.Where(z => z.Location == Game1.currentLocation))
            b.Draw(Textures.Get("focus-effects"), Game1.GlobalToLocal(Game1.viewport, bolt.At), new Rectangle(bolt.Age / 4 % 4 * 16, row * 16, 16, 16),
                Color.White, 0f, new Vector2(8, 8), 4f, SpriteEffects.None, 1f);
    }

    public static HashSet<string> Learned(Farmer who) => PlayerData.Set(who, LearnedKey);

    /// <summary>Chosen on the wheel to use the bare wand (zap and charged shots) with no focus.</summary>
    public const string NoFocus = "None";

    public static string? Selected(Farmer who)
    {
        if (!who.modData.TryGetValue(SelectedKey, out var name))
            return Learned(who).FirstOrDefault();
        if (name == NoFocus)
            return null;
        return Learned(who).Contains(name) ? name : Learned(who).FirstOrDefault();
    }

    public static void Select(Farmer who, string name) => who.modData[SelectedKey] = name;

    public static bool HasUpgrade(Farmer who, string focus, string upgrade) => PlayerData.Set(who, UpgradesKey).Contains($"{focus}:{upgrade}");

    /// <summary>Using a focus item learns it; using a charm improves the selected focus.</summary>
    public bool UseItem(Farmer who, Item item)
    {
        string? name = Ids.NameOf(item);
        if (name == null)
            return false;
        if (name.EndsWith("Focus"))
        {
            string focus = name[..^"Focus".Length];
            var learned = Learned(who);
            if (!learned.Add(focus))
            {
                Say("focus.known");
                return true;
            }
            PlayerData.SaveSet(who, LearnedKey, learned);
            Select(who, focus);
            who.reduceActiveItemByOne();
            Game1.playSound("newArtifact");
            Say("focus.learned", new { name = helper.Translation.Get($"item.{name}.name").ToString() });
            return true;
        }
        if (name.EndsWith("Charm"))
        {
            string upgrade = name[..^"Charm".Length];
            int slots = WandService.Best(who) is { } tier ? Wands.Spec(tier).UpgradeSlots : 0;
            if (Selected(who) is not { } focus)
                Say("focus.none");
            else if (slots == 0)
                Say("focus.wand-too-small");
            else
            {
                var all = PlayerData.Set(who, UpgradesKey);
                if (all.Count(u => u.StartsWith(focus + ":")) >= slots || !all.Add($"{focus}:{upgrade}"))
                    Say("focus.full");
                else
                {
                    PlayerData.SaveSet(who, UpgradesKey, all);
                    who.reduceActiveItemByOne();
                    Game1.playSound("discoverMineral");
                    Say("focus.upgraded", new { name = helper.Translation.Get($"item.{focus}Focus.name").ToString() });
                }
            }
            return true;
        }
        return false;
    }

    private void Say(string key, object? tokens = null) => Game1.addHUDMessage(new HUDMessage(helper.Translation.Get(key, tokens), HUDMessage.newQuest_type));

    public void OpenWheel()
    {
        if (Learned(Game1.player).Count > 0)
            Game1.activeClickableMenu = new FocusWheel(helper.Translation);
        else
            Say("focus.none");
    }

    /// <summary>Casts the selected focus toward a tile. Returns false if nothing is learned.</summary>
    public bool Cast(Farmer who, Vector2 target)
    {
        if (Selected(who) is not { } focus)
            return false;
        double now = Game1.currentGameTime.TotalGameTime.TotalMilliseconds;
        if (now < cooldownUntil)
            return true;
        cooldownUntil = now + 450;

        var location = who.currentLocation;
        bool wider = HasUpgrade(who, focus, "Wider");
        int cost = Foci.Cost(focus, HasUpgrade(who, focus, "Thrifty"));
        var bag = PlayerData.Essence(who);
        if (!bag.Has(cost))
        {
            Game1.playSound("cancel");
            Say("focus.no-essence");
            return true;
        }

        if (focus == Heartstring.Focus)
        {
            if (heartstring.Cast(who, target, Foci.Reach(focus, wider)))
            {
                bag.TrySpend(cost);
                PlayerData.SaveEssence(who, bag);
                PlayerData.Did(who, "cast");
            }
            return true;
        }

        var from = who.Tile;
        var direction = target - from;
        if (direction == Vector2.Zero)
            direction = Utility.DirectionsTileVectors[who.FacingDirection];
        direction.Normalize();
        int reach = Foci.Reach(focus, wider);
        var line = Enumerable.Range(1, reach).Select(i => from + direction * i)
            .Select(v => new Vector2((int)Math.Round(v.X), (int)Math.Round(v.Y))).Distinct().ToList();

        bool used = focus switch
        {
            "Ember" or "Rime" or "Spark" => Bolt(who, focus, line),
            "Delve" => Delve(who, line, target),
            "Bloom" => Bloom(who, target, wider ? 2 : 1),
            "Lantern" => Lantern(location, target),
            "Blink" => Blink(who, line),
            "Mason" => Mason(location, target, wider ? 2 : 1),
            _ => false,
        };
        if (!used)
        {
            Game1.playSound("cancel");
            return true;
        }

        if (!(HasUpgrade(who, focus, "Lucky") && Game1.random.NextDouble() < 0.25))
            bag.TrySpend(cost);
        PlayerData.SaveEssence(who, bag);
        PlayerData.Did(who, "cast");

        int row = Catalog.FocusNames.ToList().IndexOf(focus);
        var end = (focus is "Delve" or "Ember" or "Rime" or "Spark" ? line.Last() : target) * 64 + new Vector2(32, 32);
        effects.Add(location, "focus-effects", new Rectangle(0, row * 16, 16, 16), 4, WandService.Tip(who, end), end, scale: 4f);
        return true;
    }

    private bool Bolt(Farmer who, string focus, List<Vector2> line)
    {
        var location = who.currentLocation;
        int damage = Foci.Damage(focus, HasUpgrade(who, focus, "Stronger"));
        var monsters = location.characters.OfType<Monster>()
            .Where(m => line.Any(t => Vector2.Distance(m.Tile, t) <= 1.2f))
            .OrderBy(m => Vector2.Distance(m.Tile, who.Tile)).ToList();
        var hit = focus == "Spark" ? monsters.Take(1).SelectMany(first => location.characters.OfType<Monster>().Where(m => Vector2.Distance(m.Tile, first.Tile) <= 3)).Take(4).ToList() : monsters.Take(focus == "Ember" ? 3 : 1).ToList();
        foreach (var monster in hit)
        {
            var box = monster.GetBoundingBox();
            location.damageMonster(box, damage, damage + 4, false, 0f, 100, 0f, 1f, false, who);
            if (focus == "Rime")
                monster.addedSpeed = -2;
        }

        if (focus == "Ember")
        {
            foreach (var tile in line)
            {
                if (location.objects.TryGetValue(tile, out var o) && o.IsWeeds())
                {
                    location.objects.Remove(tile);
                    if (Game1.random.NextDouble() < 0.5)
                        Game1.createItemDebris(ItemRegistry.Create("(O)771"), tile * 64, -1, location);
                }
            }
        }
        else if (focus == "Spark")
        {
            // Fills an idle Lightning Rod with a Battery Pack for tomorrow.
            foreach (var tile in line)
            {
                if (location.objects.TryGetValue(tile, out var rod) && rod.QualifiedItemId == "(BC)9" && rod.heldObject.Value == null)
                {
                    rod.heldObject.Value = ItemRegistry.Create<SObject>("(O)787");
                    rod.MinutesUntilReady = Utility.CalculateMinutesUntilMorning(Game1.timeOfDay);
                    Game1.playSound("thunder_small");
                    break;
                }
            }
        }
        Game1.playSound(focus == "Ember" ? "fireball" : focus == "Rime" ? "crystal" : "thunder_small");
        return true;
    }

    private bool Delve(Farmer who, List<Vector2> line, Vector2 target)
    {
        // The beam stops where it is aimed, if that is within reach.
        if (line.Count > 1)
        {
            int stop = line.FindIndex(t => Vector2.Distance(t, target) < 0.75f);
            if (stop >= 0)
                line = line.Take(stop + 1).ToList();
        }
        var location = who.currentLocation;
        var pick = new StardewValley.Tools.Pickaxe { UpgradeLevel = HasUpgrade(who, "Delve", "Stronger") ? 4 : 2 };
        bool any = false;
        // A three-tile-wide beam along the line, then a 5x5 burst where it ends (7x7 with the Wider charm).
        int burst = HasUpgrade(who, "Delve", "Wider") ? 3 : 2;
        var hit = new HashSet<Vector2>();
        foreach (var t in line)
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                    hit.Add(t + new Vector2(dx, dy));
        if (line.Count > 0)
            for (int dx = -burst; dx <= burst; dx++)
                for (int dy = -burst; dy <= burst; dy++)
                    hit.Add(line[^1] + new Vector2(dx, dy));
        hit.Remove(who.Tile);
        foreach (var tile in hit)
        {
            if (location.objects.TryGetValue(tile, out var o) && o.IsBreakableStone())
            {
                // Strike the rock exactly as a pickaxe would, without the swing or its energy cost.
                float stamina = who.Stamina;
                pick.DoFunction(location, (int)tile.X * 64 + 32, (int)tile.Y * 64 + 32, 1, who);
                who.Stamina = stamina;
                any = true;
            }
        }
        return any;
    }

    private bool Bloom(Farmer who, Vector2 target, int radius)
    {
        var location = who.currentLocation;
        bool any = false;
        for (int dx = -radius; dx <= radius; dx++)
            for (int dy = -radius; dy <= radius; dy++)
            {
                if (location.terrainFeatures.TryGetValue(target + new Vector2(dx, dy), out var feature) && feature is HoeDirt dirt)
                {
                    dirt.state.Value = HoeDirt.watered;
                    if (dirt.crop != null && Game1.random.NextDouble() < (HasUpgrade(who, "Bloom", "Stronger") ? 0.25 : 0.1))
                        dirt.crop.newDay(HoeDirt.watered);
                    any = true;
                }
            }
        if (any)
            Game1.playSound("wateringCan");
        return any;
    }

    private bool Lantern(GameLocation location, Vector2 target)
    {
        if (!location.CanItemBePlacedHere(target))
            return false;
        var light = ItemRegistry.Create<SObject>(Ids.QBig("Witchlight"));
        light.TileLocation = target;
        location.objects.Add(target, light);
        light.initializeLightSource(target);
        Game1.playSound("thudStep");
        return true;
    }

    private bool Blink(Farmer who, List<Vector2> line)
    {
        var location = who.currentLocation;
        foreach (var tile in Enumerable.Reverse(line))
        {
            if (location.CanItemBePlacedHere(tile) && location.isTilePassable(new xTile.Dimensions.Location((int)tile.X, (int)tile.Y), Game1.viewport) && !location.isWaterTile((int)tile.X, (int)tile.Y))
            {
                who.Position = tile * 64;
                Game1.playSound("wand");
                return true;
            }
        }
        return false;
    }

    private bool Mason(GameLocation location, Vector2 target, int radius)
    {
        // Turns paths under the area into the next kind of path.
        var styles = new[] { "0", "1", "2", "3", "4", "5", "6" };
        bool any = false;
        for (int dx = -radius; dx <= radius; dx++)
            for (int dy = -radius; dy <= radius; dy++)
            {
                if (location.terrainFeatures.TryGetValue(target + new Vector2(dx, dy), out var feature) && feature is Flooring floor)
                {
                    int next = (Array.IndexOf(styles, floor.whichFloor.Value) + 1 + styles.Length) % styles.Length;
                    floor.whichFloor.Value = styles[next];
                    any = true;
                }
            }
        if (any)
            Game1.playSound("hammer");
        return any;
    }

    /// <summary>The focus selector: the learned foci round the focus wheel.</summary>
    private sealed class FocusWheel : IClickableMenu
    {
        private readonly ITranslationHelper text;
        private readonly List<(string Name, Rectangle Spot)> spots = new();
        private readonly Rectangle centreSpot;
        /// <summary>The highlighted choice: an index into the ring, or -1 for the bare wand in the middle.</summary>
        private int highlight;

        public FocusWheel(ITranslationHelper text)
            : base(0, 0, Game1.uiViewport.Width, Game1.uiViewport.Height)
        {
            this.text = text;
            var centre = Centre;
            var learned = Catalog.FocusNames.Append(Heartstring.Focus).Where(Learned(Game1.player).Contains).ToList();
            for (int i = 0; i < learned.Count; i++)
            {
                double angle = -Math.PI / 2 + i * Math.PI * 2 / learned.Count;
                var at = centre + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * 108;
                spots.Add((learned[i], new Rectangle((int)at.X - 32, (int)at.Y - 32, 64, 64)));
            }
            centreSpot = new Rectangle((int)centre.X - 32, (int)centre.Y - 32, 64, 64);
            highlight = Selected(Game1.player) is { } chosen ? spots.FindIndex(p => p.Name == chosen) : -1;
        }

        private static Vector2 Centre => new(Game1.uiViewport.Width / 2f, Game1.uiViewport.Height / 2f);

        private void Choose()
        {
            Select(Game1.player, highlight < 0 ? NoFocus : spots[highlight].Name);
            Game1.playSound("smallSelect");
            exitThisMenuNoSound();
        }

        /// <summary>Either stick points at a choice; at rest, the last one stays lit.</summary>
        public override void update(GameTime time)
        {
            base.update(time);
            var pad = Microsoft.Xna.Framework.Input.GamePad.GetState(PlayerIndex.One);
            if (!pad.IsConnected || spots.Count == 0)
                return;
            var stick = pad.ThumbSticks.Left.Length() > pad.ThumbSticks.Right.Length() ? pad.ThumbSticks.Left : pad.ThumbSticks.Right;
            if (stick.Length() < 0.5f)
                return;
            double angle = Math.Atan2(-stick.Y, stick.X);
            int best = 0;
            double bestGap = double.MaxValue;
            for (int i = 0; i < spots.Count; i++)
            {
                double at = -Math.PI / 2 + i * Math.PI * 2 / spots.Count;
                double gap = Math.Abs(Math.IEEERemainder(angle - at, Math.PI * 2));
                if (gap < bestGap)
                {
                    bestGap = gap;
                    best = i;
                }
            }
            if (best != highlight)
            {
                highlight = best;
                Game1.playSound("shiny4");
            }
        }

        public override void receiveGamePadButton(Microsoft.Xna.Framework.Input.Buttons button)
        {
            switch (button)
            {
                case Microsoft.Xna.Framework.Input.Buttons.A:
                case Microsoft.Xna.Framework.Input.Buttons.X:
                case Microsoft.Xna.Framework.Input.Buttons.RightStick:
                    Choose();
                    break;
                case Microsoft.Xna.Framework.Input.Buttons.B:
                case Microsoft.Xna.Framework.Input.Buttons.Start:
                    exitThisMenu();
                    break;
                case Microsoft.Xna.Framework.Input.Buttons.Y:
                    // Back to the bare wand (zap) in the middle.
                    highlight = -1;
                    Game1.playSound("shiny4");
                    break;
                case Microsoft.Xna.Framework.Input.Buttons.DPadRight:
                case Microsoft.Xna.Framework.Input.Buttons.DPadDown:
                case Microsoft.Xna.Framework.Input.Buttons.RightShoulder:
                    highlight = spots.Count == 0 ? -1 : (highlight + 1) % spots.Count;
                    break;
                case Microsoft.Xna.Framework.Input.Buttons.DPadLeft:
                case Microsoft.Xna.Framework.Input.Buttons.DPadUp:
                case Microsoft.Xna.Framework.Input.Buttons.LeftShoulder:
                    highlight = spots.Count == 0 ? -1 : (highlight - 1 + spots.Count) % spots.Count;
                    break;
            }
        }

        public override void performHoverAction(int x, int y)
        {
            if (!Game1.lastCursorMotionWasMouse)
                return;
            if (centreSpot.Contains(x, y))
                highlight = -1;
            for (int i = 0; i < spots.Count; i++)
                if (spots[i].Spot.Contains(x, y))
                    highlight = i;
        }

        public override void receiveLeftClick(int x, int y, bool playSound = true)
        {
            // A mouse click picks what it is on; a pad's A arrives here too, and picks the highlight.
            if (Game1.lastCursorMotionWasMouse)
            {
                if (centreSpot.Contains(x, y))
                    highlight = -1;
                else if (spots.FindIndex(p => p.Spot.Contains(x, y)) is var i and >= 0)
                    highlight = i;
                else
                    return;
            }
            Choose();
        }

        public override void receiveRightClick(int x, int y, bool playSound = true) => exitThisMenu();

        public override void receiveKeyPress(Keys key)
        {
            if (key == Keys.Escape || Game1.options.menuButton.Any(k => k.key == key))
                exitThisMenu();
        }

        public override void draw(SpriteBatch b)
        {
            var centre = Centre;
            b.Draw(Game1.fadeToBlackRect, Game1.graphics.GraphicsDevice.Viewport.Bounds, Color.Black * 0.35f);
            b.Draw(Textures.Get("focus-wheel"), centre, new Rectangle(0, 0, 64, 64), Color.White, 0f, new Vector2(32, 32), 5f, SpriteEffects.None, 1f);
            var selected = Selected(Game1.player);
            for (int i = 0; i < spots.Count; i++)
            {
                var (name, spot) = spots[i];
                bool lit = i == highlight;
                if (name == selected)
                    b.Draw(Game1.staminaRect, spot, Color.Gold * 0.35f);
                DrawFocusIcon(b, name, new Vector2(spot.X, spot.Y), lit ? 4.6f : 4f);
                if (lit)
                    drawTextureBox(b, Game1.mouseCursors, new Rectangle(375, 357, 3, 3), spot.X - 8, spot.Y - 8, spot.Width + 16, spot.Height + 16, Color.White, 4f, false);
            }
            // The middle is the bare wand: zap and charged shots, no focus.
            if (WandService.Best(Game1.player) is { } tier)
                b.Draw(Textures.Get(ArtCatalog.Wands), new Vector2(centreSpot.X, centreSpot.Y), new Rectangle((int)tier * 16, 0, 16, 16), Color.White, 0f, Vector2.Zero, highlight < 0 ? 4.6f : 4f, SpriteEffects.None, 1f);
            if (highlight < 0)
                drawTextureBox(b, Game1.mouseCursors, new Rectangle(375, 357, 3, 3), centreSpot.X - 8, centreSpot.Y - 8, centreSpot.Width + 16, centreSpot.Height + 16, Color.White, 4f, false);

            string label = highlight < 0 ? text.Get("focus.bare") : text.Get($"item.{spots[highlight].Name}Focus.name");
            string help = text.Get(Game1.options.gamepadControls ? "focus.wheel-pad" : "focus.wheel-mouse");
            var size = Game1.dialogueFont.MeasureString(label);
            Utility.drawTextWithShadow(b, label, Game1.dialogueFont, new Vector2(centre.X - size.X / 2, centre.Y + 170), Game1.textColor);
            var helpSize = Game1.smallFont.MeasureString(help);
            Utility.drawTextWithShadow(b, help, Game1.smallFont, new Vector2(centre.X - helpSize.X / 2, centre.Y + 170 + size.Y + 4), Game1.textColor);
            if (Game1.lastCursorMotionWasMouse)
                drawMouse(b);
        }
    }

    /// <summary>A focus's icon at item size.</summary>
    public static void DrawFocusIcon(SpriteBatch b, string name, Vector2 at, float scale)
    {
        if (name == Heartstring.Focus)
            Heartstring.DrawIcon(b, at, scale);
        else
            b.Draw(Textures.Get("foci"), at, new Rectangle(Catalog.FocusNames.ToList().IndexOf(name) * 16, 0, 16, 16), Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 1f);
    }

    /// <summary>While a wand is held: which focus a cast will use, beside the essence meter.</summary>
    private void DrawActive(SpriteBatch b)
    {
        if (!Context.IsWorldReady || Game1.eventUp || Game1.activeClickableMenu != null || WandService.TierOf(Game1.player.CurrentItem) is not { } tier)
            return;
        var focus = Selected(Game1.player);
        string name = focus == null ? helper.Translation.Get("focus.bare") : helper.Translation.Get($"item.{focus}Focus.name");
        var size = Game1.smallFont.MeasureString(name);
        var box = new Rectangle(64, 16, (int)size.X + 100, 72);
        IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), box.X, box.Y, box.Width, box.Height, Color.White, 1f, false);
        var icon = new Vector2(box.X + 16, box.Y + 12);
        if (focus == null)
            b.Draw(Textures.Get(ArtCatalog.Wands), icon, new Rectangle((int)tier * 16, 0, 16, 16), Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 1f);
        else
            DrawFocusIcon(b, focus, icon, 3f);
        Utility.drawTextWithShadow(b, name, Game1.smallFont, new Vector2(box.X + 76, box.Y + (box.Height - size.Y) / 2), Game1.textColor);
    }
}
