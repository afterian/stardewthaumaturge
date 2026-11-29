using System.Text.Json;
using System.Text.RegularExpressions;
using StardewThaumaturge.Core;

namespace StardewThaumaturge.Tests;

public class ArtAndTextTests
{
    private static string Mod => Path.Combine(RepoPaths.Root, "src", "StardewThaumaturge");

    [Fact]
    public void EveryUsedSheetIsExportedAtItsSize()
    {
        foreach (var sheet in ArtCatalog.All)
        {
            string path = Path.Combine(RepoPaths.Root, "artwork", "exports", sheet.Name + ".png");
            Assert.True(File.Exists(path), "missing " + path);
            byte[] head = File.ReadAllBytes(path).Take(24).ToArray();
            int Read(int at) => (head[at] << 24) | (head[at + 1] << 16) | (head[at + 2] << 8) | head[at + 3];
            Assert.True(Read(16) == sheet.Width && Read(20) == sheet.Height, $"{sheet.Name}: {Read(16)}x{Read(20)}");
        }
    }

    [Fact]
    public void EveryPlayTestNamedInCoverageExists()
    {
        string scenarios = File.ReadAllText(Path.Combine(Mod, "Testing", "SelfTest.cs"));
        foreach (var (feature, scenario) in PlayTestCoverage.Features)
            Assert.True(scenarios.Contains($"\"{scenario}\""), $"{feature}: no scenario {scenario}");
    }

    [Fact]
    public void EveryTextTheModAsksForExists()
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(Mod, "i18n", "default.json")));
        var keys = doc.RootElement.EnumerateObject().Select(p => p.Name).ToHashSet();
        foreach (var e in Almanac.Entries)
        {
            Assert.Contains($"almanac.entry.{e.Id}.name", keys);
            Assert.Contains($"almanac.entry.{e.Id}.text", keys);
        }
        foreach (var g in Almanac.Goals)
            Assert.Contains($"almanac.goal.{g.Id}", keys);
        for (int chapter = 1; chapter <= Almanac.Chapters; chapter++)
            Assert.Contains($"almanac.chapter.{chapter}", keys);
        foreach (var t in Enum.GetValues<WellspringType>())
            Assert.Contains($"wellspring.{t}", keys);
        foreach (var e in Enum.GetValues<Essence>())
            Assert.Contains($"essence.{e}", keys);
        // Every "next step" the Almanac can show.
        foreach (Match m in Regex.Matches(File.ReadAllText(Path.Combine(RepoPaths.Root, "src", "StardewThaumaturge.Core", "Almanac.cs")), "\"(next\\.[a-z\\-]+)\""))
            Assert.Contains(m.Groups[1].Value, keys);
        // Every translation key the code asks for by literal name: T("some.key").
        foreach (var file in Directory.EnumerateFiles(Mod, "*.cs", SearchOption.AllDirectories))
            foreach (Match m in Regex.Matches(File.ReadAllText(file), "\\bT\\(\"([A-Za-z0-9_.\\-]+)\""))
                if (!m.Groups[1].Value.EndsWith('.') && !m.Groups[1].Value.EndsWith('-'))
                    Assert.Contains(m.Groups[1].Value, keys);
    }
}
