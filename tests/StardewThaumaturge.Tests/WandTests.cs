using StardewThaumaturge.Core;

namespace StardewThaumaturge.Tests;

public class WandTests
{
    private static Wellspring Spring(int amount) => new() { Amount = amount, Size = WellspringSize.Small };

    [Fact]
    public void DrainingEmptiesAWellspring()
    {
        var w = Spring(20);
        var bag = new EssenceBag();
        DrainResult last = default;
        for (int i = 0; i < 40 && !last.Emptied; i++)
            last = DrainRules.Drain(w, bag, 50, 3);
        Assert.True(last.Emptied);
        Assert.Equal(20, bag.Total);
    }

    [Fact]
    public void AFullWandCanStillFinishAWellspring()
    {
        var w = Spring(20);
        var bag = new EssenceBag("50");
        int overflow = 0;
        DrainResult r;
        do { r = DrainRules.Drain(w, bag, 50, 4); overflow += r.Overflow; } while (!r.Emptied);
        Assert.Equal(20, overflow);
        Assert.Equal("50", bag.Serialize());
    }

    [Fact]
    public void BetterWandsHoldMoreAndDrawFaster()
    {
        Assert.True(Wands.Specs.Zip(Wands.Specs.Skip(1)).All(p => p.Second.Capacity > p.First.Capacity && p.Second.Speed > p.First.Speed));
        Assert.True(Wands.DrainPerSecond(WandTier.Twig, true) > Wands.DrainPerSecond(WandTier.Twig, false));
    }

    [Fact]
    public void SpendingNeedsEverything()
    {
        var bag = new EssenceBag("8");
        Assert.False(bag.TrySpend(9));
        Assert.Equal(8, bag.Total);
        Assert.True(bag.TrySpend(3));
        Assert.Equal(5, bag.Total);
    }

    [Fact]
    public void HungryWellspringsGrowOnlyToTheirLimit()
    {
        var w = Spring(20);
        int bites = 0;
        while (HungryRules.Feed(w)) bites++;
        Assert.True(bites > 0);
        Assert.True(w.Size > WellspringSize.Small);
        Assert.True(HungryRules.Limit(w) >= w.Amount);
    }
}
