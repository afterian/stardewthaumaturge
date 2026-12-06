using StardewThaumaturge.Core;

namespace StardewThaumaturge.Tests;

public class CatalogTests
{
    private static readonly HashSet<string> Names = Catalog.Things.Select(t => t.Name).Concat(Catalog.Bigs.Select(b => b.Name))
        .Concat(new[] { "SeersSpectacles", "WayfarerBoots", "EssenceLocket", "WardRing" }).ToHashSet();

    private static bool Known(string reference)
    {
        if (reference.StartsWith("M:")) return Names.Contains(reference[2..]);
        if (reference.StartsWith("(")) return Names.Contains(reference[(reference.IndexOf(')') + 1)..]);
        return char.IsDigit(reference[0]) || Names.Contains(reference);
    }

    [Fact]
    public void ItemNamesAreUnique()
    {
        var all = Catalog.Things.Select(t => t.Name).Concat(Catalog.Bigs.Select(b => b.Name)).ToList();
        Assert.Equal(all.Count, all.Distinct().Count());
    }

    [Fact]
    public void EveryRecipeAndRitualUsesKnownThingsAndAnAlmanacEntry()
    {
        var entries = Almanac.Entries.Select(e => e.Id).ToHashSet();
        foreach (var c in Catalog.Crafts)
        {
            Assert.True(Known(c.Output), c.Output);
            Assert.All(c.Inputs, i => Assert.True(Known(i.Item), c.Output + ": " + i.Item));
            Assert.True(Almanac.Entries.Any(e => e.Recipes.Contains(c.Output)), "no Almanac entry teaches " + c.Output);
        }
        foreach (var r in Catalog.Magic)
        {
            Assert.True(entries.Contains(r.Entry), r.Id + " entry " + r.Entry);
            Assert.True(Known(r.Output), r.Output);
            Assert.All(r.Inputs, i => Assert.True(Known(i.Item), r.Id + ": " + i.Item));
        }
        foreach (var r in Catalog.Rituals)
        {
            Assert.True(entries.Contains(r.Entry), r.Id);
            Assert.Equal(4, r.Pedestals.Length);
            Assert.All(r.Pedestals, p => Assert.True(Known(p), r.Id + ": " + p));
        }
        foreach (var e in Almanac.Entries)
            Assert.All(e.Recipes, name => Assert.Contains(Catalog.Crafts, c => c.Output == name));
    }

    [Fact]
    public void CauldronAndWorkbenchRecipesAreOneItemPlusEssence()
    {
        Assert.All(Catalog.Magic, r => Assert.True(r.Inputs.Length == 1 && r.Essence > 0, r.Id));
        // One item can only start one thing at each station, so nothing has to be chosen first.
        foreach (var station in new[] { Station.Workbench })
        {
            var parts = Catalog.Magic.Where(r => r.Station == station).Select(r => r.Inputs[0].Item).ToList();
            Assert.Equal(parts.Count, parts.Distinct().Count());
        }
    }

    [Fact]
    public void GolemAnimationSheetHasARowBandForEveryAnimation()
    {
        Assert.Equal(GolemAnims.All.Count, GolemAnims.All.Select(a => a.Name).Distinct().Count());
        Assert.All(GolemAnims.All, a => Assert.InRange(a.Frames, 1, GolemAnims.Columns));
        Assert.Equal(GolemAnims.All.Count * GolemAnims.Facings, GolemAnims.Rows);
        Assert.All(Enum.GetValues<GolemJob>(), j => Assert.Contains(GolemAnims.All, a => a.Name == GolemAnims.ForJob(j)));
        Assert.Equal(GolemAnims.Facings, GolemAnims.Get("walk").Row);
    }

    [Fact]
    public void JarsFillUpInSteps()
    {
        Assert.Equal(0, JarRules.FillFrame(0, 0));
        Assert.Equal(14, JarRules.FillFrame(100, 0));
    }

    [Fact]
    public void MeltingGivesEssence()
    {
        Assert.Equal(10, Distilling.Melt("82", -2));
        Assert.Equal(10, Distilling.Melt("M:EssenceCrystal", 0));
        Assert.Equal(5, Distilling.Melt("24", -75));
        Assert.Equal(0, Distilling.Melt("709", 0));
        Assert.Equal(25, Distilling.Yield);
    }

    [Fact]
    public void EveryRecipeFitsTheWandThatMakesIt()
    {
        // Cauldron work starts with a Twig Wand; the Workbench's dearest piece is made with an Elderwood one.
        Assert.All(Catalog.Magic.Where(r => r.Station == Station.Cauldron), r => Assert.True(r.Essence <= Wands.Spec(WandTier.Twig).Capacity, r.Id));
        Assert.All(Catalog.Magic, r => Assert.True(r.Essence <= Wands.Spec(WandTier.Elderwood).Capacity, r.Id));
        Assert.True(Catalog.Magic.Single(r => r.Id == "elderwood-wand").Essence <= Wands.Spec(WandTier.Twig).Capacity);
    }

    [Fact]
    public void RitualPavingSteadiesUpToItsCap()
    {
        Assert.Equal(10, Stability.Score(Enumerable.Repeat(Stability.Paving, 5)));
        Assert.Equal(Stability.PavingMost, Stability.Score(Enumerable.Repeat(Stability.Paving, 60)));
        Assert.True(Stability.Score(Enumerable.Repeat(Stability.Paving, 20).Append("candle")) > Stability.Score(new[] { "candle" }));
    }

    [Fact]
    public void DecorSteadiesAndVarietyCountsMost()
    {
        int piles = Stability.Score(Enumerable.Repeat("candle", 20));
        int variety = Stability.Score(new[] { "candle", "flower", "crystal", "statue", "plant" });
        Assert.True(variety > piles);
        Assert.True(Stability.MishapChance(Stability.Full) < Stability.MishapChance(0));
    }

    [Fact]
    public void ARitualFinishesWhenMishapsAreFixedAndCollapsesWhenNot()
    {
        var random = new Random(1);
        var careful = new RitualRun(0);
        for (int i = 0; i < 2000 && !careful.Complete; i++)
        {
            careful.Update(0.25, false, random);
            careful.Fix(careful.Mishap);
        }
        Assert.True(careful.Complete);

        var careless = new RitualRun(0);
        for (int i = 0; i < 2000 && !careless.Collapsed && !careless.Complete; i++)
            careless.Update(0.25, false, new Random(1));
        Assert.True(careless.Collapsed);

        var waiting = new RitualRun(100);
        for (int i = 0; i < 400; i++)
            waiting.Update(0.25, true, random);
        Assert.Equal(0, waiting.Progress);
    }

    [Fact]
    public void BetterGolemsCarryMoreAndUpgradesHelp()
    {
        Assert.True(GolemRules.Carry(GolemBody.Iron, Array.Empty<GolemUpgrade>()) > GolemRules.Carry(GolemBody.Straw, Array.Empty<GolemUpgrade>()));
        Assert.True(GolemRules.Actions(GolemBody.Stone, new[] { GolemUpgrade.Swift }) > GolemRules.Actions(GolemBody.Stone, Array.Empty<GolemUpgrade>()));
        Assert.Equal((3, 0), GolemRules.Nearest((0, 0), new[] { (9, 9), (3, 0) }));
        Assert.True(GolemRules.InArea((6, 6), (0, 0), 6));
        Assert.Equal(8, GolemRules.Radius(GolemJob.Water, Array.Empty<GolemUpgrade>()));      // 17x17, like the Garden Ward
        Assert.Equal(8, GolemRules.Radius(GolemJob.Harvest, Array.Empty<GolemUpgrade>()));
        Assert.Equal(4, GolemRules.Radius(GolemJob.Lumber, Array.Empty<GolemUpgrade>()));     // 9x9
        Assert.Equal(6, GolemRules.Radius(GolemJob.Miner, Array.Empty<GolemUpgrade>()));      // 13x13
        Assert.Equal(GolemRules.PorterRadius, GolemRules.Radius(GolemJob.Porter, new[] { GolemUpgrade.Farsighted }));
        Assert.Equal(4, GolemRules.Radius(GolemJob.Lumber, new[] { GolemUpgrade.Farsighted }));  // lumber stays 9x9, up to five areas
        Assert.Equal(5, GolemRules.Radius(GolemJob.Fisher, new[] { GolemUpgrade.Farsighted }));
        Assert.Equal(5, GolemRules.MaxLumberAreas);
        Assert.True(GolemRules.InAnyArea((24, 4), new[] { (0, 0), (20, 0) }, 4));
        Assert.False(GolemRules.InAnyArea((10, 0), new[] { (0, 0), (20, 0) }, 4));
        var rolls = Enumerable.Range(0, 500).Select(i => GolemRules.FishPerDay(new Random(i))).ToList();
        Assert.True(rolls.Min() == 1 && rolls.Max() == 5);
        Assert.False(GolemRules.InArea((7, 0), (0, 0), 6));
    }

    [Fact]
    public void EveryChapterUpToSevenHasEntriesAndGoals()
    {
        for (int c = 1; c <= Almanac.BuiltChapters; c++)
        {
            Assert.Contains(Almanac.Entries, e => e.Chapter == c);
            Assert.Contains(Almanac.Goals, g => g.Chapter == c);
        }
        Assert.Equal(Almanac.Entries.Count, Almanac.Entries.Select(e => e.Id).Distinct().Count());
    }
}
