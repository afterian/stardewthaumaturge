using StardewThaumaturge.Core;

namespace StardewThaumaturge.Tests;

public class SightTests
{
    [Fact]
    public void SpawnsSpreadEvenlyOverAreas()
    {
        var random = new Random(7);
        var open = SpawnDirector.Areas.Take(5).ToList();
        var existing = new List<Wellspring>();
        for (int i = 0; i < 12; i++)
        {
            var area = SpawnDirector.NextArea(open, existing, null, random)!;
            existing.Add(SpawnDirector.Create(area, new SpawnSpot(area.Locations[0], i * 40, 0), 1, false, false, random));
        }
        var counts = open.Select(a => existing.Count(w => w.Area == a.Id)).ToList();
        Assert.True(counts.Max() - counts.Min() <= 1, string.Join(",", counts));
    }

    [Fact]
    public void AReplacementGoesSomewhereElse()
    {
        var open = SpawnDirector.Areas.Take(3).ToList();
        for (int seed = 0; seed < 50; seed++)
            Assert.NotEqual("town", SpawnDirector.NextArea(open, new List<Wellspring>(), "town", new Random(seed))!.Id);
        Assert.Equal("town", SpawnDirector.NextArea(new[] { SpawnDirector.Areas[1] }, new List<Wellspring>(), "town", new Random(1))!.Id);
    }

    [Fact]
    public void SpotsKeepTheirDistance()
    {
        var there = new[] { new Wellspring { Location = "Town", X = 10, Y = 10 } };
        Assert.False(SpawnDirector.FarEnough(new SpawnSpot("Town", 15, 15), there));
        Assert.True(SpawnDirector.FarEnough(new SpawnSpot("Town", 40, 10), there));
        Assert.True(SpawnDirector.FarEnough(new SpawnSpot("Beach", 10, 10), there));
    }

    [Fact]
    public void NewWellspringsAreFullAndValid()
    {
        var random = new Random(3);
        for (int i = 0; i < 500; i++)
        {
            var w = SpawnDirector.Create(SpawnDirector.Areas[i % 7], new SpawnSpot("x", 0, 0), 4, i % 2 == 0, i % 5 == 0, random);
            Assert.Equal(SpawnDirector.Total(w.Size) * (w.Type == WellspringType.Radiant ? 3 : 2) / 2, w.Amount);
            Assert.NotEqual(w.Main, w.Second);
            Assert.InRange((int)w.Second, 0, 5);
            Assert.Equal(w.Type == WellspringType.Flickering, SpawnDirector.HasFaded(w, 5));
        }
    }

    [Fact]
    public void FirstScanGivesInsightOnce()
    {
        var log = new ScanLog();
        Assert.Equal(3, log.Record("O:24", ScanGroup.Valley, clean: true));
        Assert.Equal(0, log.Record("O:24", ScanGroup.Valley, clean: true));
        Assert.Equal(1, log.Record("O:390", ScanGroup.Everyday, clean: false));
        var back = new ScanLog(log.Serialize(), log.Insight);
        Assert.Equal(2, back.Count);
        Assert.Equal(4, back.Insight);
        Assert.False(back.TrySpend(5));
        Assert.True(back.TrySpend(4));
    }

    [Fact]
    public void MinigameNeedsTimingAndAim()
    {
        var game = new ScanMinigame();
        Assert.False(game.Press(0));                       // ring still wide
        game.Update(ScanMinigame.RoundSeconds);
        game.Update(ScanMinigame.RoundSeconds * 0.85);
        Assert.False(game.Press(ScanMinigame.AimRadius + 1)); // aimed away
        game.Update(ScanMinigame.RoundSeconds * 0.2);
        game.Update(ScanMinigame.RoundSeconds * 0.85);
        Assert.True(game.Press(0.2));
        game.Update(ScanMinigame.RoundSeconds);
        Assert.True(game.Finished);
        Assert.False(game.Passed);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    public void MinigamePassesOnTwoAndIsCleanOnThree(int hits)
    {
        var game = new ScanMinigame();
        for (int round = 0; round < ScanMinigame.Rounds; round++)
        {
            game.Update(ScanMinigame.RoundSeconds * 0.85);
            if (round < hits) Assert.True(game.Press(0));
            game.Update(ScanMinigame.RoundSeconds * 0.2);
        }
        Assert.True(game.Passed);
        Assert.Equal(hits == 3, game.Clean);
    }

    [Fact]
    public void AlmanacEntriesAreBoughtOnce()
    {
        var log = new ScanLog(null, 7);
        var bought = new HashSet<string>();
        var types = Almanac.Entries.Single(e => e.Id == "types");
        Assert.True(Almanac.Knows(Almanac.Entries[0], bought));
        Assert.False(Almanac.Knows(types, bought));
        Assert.True(Almanac.TryBuy(types, bought, log));
        Assert.False(Almanac.TryBuy(types, bought, log));
        Assert.Equal(2, log.Insight);
    }

    [Fact]
    public void GoalsFollowWhatThePlayerDid()
    {
        var log = new ScanLog();
        var state = new GuideState { Log = log, Items = new[] { "SeersLens" } };
        Assert.Equal(new[] { "get-lens" }, Almanac.Goals.Where(g => g.Done(state)).Select(g => g.Id));
        log.Record("Wellspring:Calm", ScanGroup.Wonder, false);
        log.Record("NPC:Linus", ScanGroup.Creature, false);
        for (int i = 0; i < 13; i++) log.Record("O:" + i, ScanGroup.Everyday, false);
        Assert.Equal(5, Almanac.Goals.Count(g => g.Done(state)));
        Assert.True(Almanac.ChapterOpen(2, state));
        Assert.False(Almanac.ChapterOpen(3, state));
        Assert.True(Almanac.ChapterOpen(3, state with { Done = new[] { "drained" } }));
    }

    [Fact]
    public void ThereIsAlwaysANextStepAfterTheWand()
    {
        var log = new ScanLog();
        for (int i = 0; i < Almanac.ScansForChapterTwo; i++) log.Record("O:" + i, ScanGroup.Everyday, false);
        var s = new GuideState { Log = log, Items = new[] { "SeersLens" } };
        Assert.Equal("next.learn-wand", Almanac.NextStep(s));
        s = s with { Done = new[] { "held-wand" } };
        Assert.Equal("next.drain", Almanac.NextStep(s));
        s = s with { Done = new[] { "held-wand", "drained" } };
        Assert.Equal("next.learn-cauldron", Almanac.NextStep(s));
        Assert.True(Almanac.ChapterOpen(3, s));
        Assert.Equal("next.use-cauldron", Almanac.NextStep(s with { Bought = new[] { "cauldron" } }));
    }
}
