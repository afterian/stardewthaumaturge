namespace StardewThaumaturge.Core;

/// <summary>One golem animation: a band of rows on a rig's animation sheet.</summary>
public sealed record GolemAnim(string Name, int Frames, int FrameMs, bool Loop)
{
    /// <summary>First row of this animation (facing down); then right, then up. Left mirrors right.</summary>
    public int Row => GolemAnims.All.ToList().IndexOf(this) * GolemAnims.Facings;
}

/// <summary>
/// The animation sheet the art team is drawing for each rig: <c>golem-&lt;rig&gt;-anims.png</c>, one cell per
/// frame, <see cref="Columns"/> across, three facings per animation down (down, right, up), in the order of
/// <see cref="All"/>. Until a rig's sheet exists the game uses today's walk and work strips.
/// </summary>
public static class GolemAnims
{
    public const int Columns = 6;
    public const int Facings = 3;

    public static readonly IReadOnlyList<GolemAnim> All = new GolemAnim[]
    {
        new("idle", 4, 220, true),      // breathing, the Junimo bobbing in its seat
        new("walk", 4, 140, true),
        new("carry", 4, 150, true),     // walking with the claws full
        new("deposit", 4, 120, false),  // tipping a load into a chest
        new("hop", 6, 90, false),       // cute idles
        new("wave", 6, 110, false),
        new("look", 4, 260, false),     // looks about, curious
        new("nap", 6, 320, true),       // slumped, the Junimo dozing; at night
        new("chop", 6, 90, true),       // Lumber
        new("hoe", 6, 90, true),        // Harvest hoeing
        new("pick", 4, 120, true),      // Harvest and Gather picking up
        new("water", 6, 110, true),     // Water
        new("mine", 6, 90, true),       // Miner
        new("scythe", 6, 80, true),     // Grass Cutter
        new("fish", 6, 200, true),      // Fisher: cast, then wait
        new("fight", 4, 80, true),      // Guard
        new("pet", 4, 160, true),       // Rancher
        new("tend", 4, 140, true),      // Tender and Porter at a machine or chest
    };

    public static GolemAnim Get(string name) => All.First(a => a.Name == name);

    /// <summary>What a golem plays while it works at a stop, by its job.</summary>
    public static string ForJob(GolemJob? job) => job switch
    {
        GolemJob.Lumber => "chop",
        GolemJob.Harvest or GolemJob.Gather => "pick",
        GolemJob.Water => "water",
        GolemJob.Miner => "mine",
        GolemJob.GrassCutter => "scythe",
        GolemJob.Fisher => "fish",
        GolemJob.Guard => "fight",
        GolemJob.Rancher => "pet",
        _ => "tend",
    };

    /// <summary>Rows on a full sheet.</summary>
    public static int Rows => All.Count * Facings;
}
