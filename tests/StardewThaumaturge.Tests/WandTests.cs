using StardewThaumaturge.Core;

namespace StardewThaumaturge.Tests;

public class WandTests
{
    private static Wellspring Spring(int main, int second) => new()
    {
        Main = Essence.Water, Second = Essence.Air, MainAmount = main, SecondAmount = second, Size = WellspringSize.Small,
    };

    [Fact]
    public void DrainingEmptiesBothEssences()
    {
        var w = Spring(15, 5);
        var bag = new EssenceBag();
        DrainResult last = default;
        for (int i = 0; i < 40 && !last.Emptied; i++)
            last = DrainRules.Drain(w, bag, 25, 3);
        Assert.True(last.Emptied);
        Assert.Equal(15, bag[Essence.Water]);
        Assert.Equal(5, bag[Essence.Air]);
    }

    [Fact]
    public void AFullWandCanStillFinishAWellspring()
    {
        var w = Spring(15, 5);
        var bag = new EssenceBag("25,25,0,0,0,0");
        int overflow = 0;
        DrainResult r;
        do { r = DrainRules.Drain(w, bag, 25, 4); overflow += r.Overflow; } while (!r.Emptied);
        Assert.Equal(20, overflow);
        Assert.Equal("25,25,0,0,0,0", bag.Serialize());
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
        var bag = new EssenceBag("5,0,3,0,0,0");
        Assert.False(bag.TrySpend(new Dictionary<Essence, int> { [Essence.Air] = 5, [Essence.Fire] = 4 }));
        Assert.Equal(8, bag.Total);
        Assert.True(bag.TrySpend(Essence.Fire, 3));
        Assert.Equal(5, bag.Total);
    }

    [Fact]
    public void HungryWellspringsGrowOnlyToTheirLimit()
    {
        var w = Spring(15, 5);
        int bites = 0;
        while (HungryRules.Feed(w)) bites++;
        Assert.True(bites > 0);
        Assert.True(w.Size > WellspringSize.Small);
        Assert.True(HungryRules.Limit(w) >= w.MainAmount + w.SecondAmount);
    }
}
