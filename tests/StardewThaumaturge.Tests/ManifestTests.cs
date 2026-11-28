using System.Text.Json;
using StardewThaumaturge.Core;

namespace StardewThaumaturge.Tests;

/// <summary>The SMAPI manifest must match the names the code uses.</summary>
public class ManifestTests
{
    private static JsonElement Manifest() => JsonDocument.Parse(File.ReadAllText(RepoPaths.Manifest)).RootElement;

    [Fact]
    public void UniqueIdMatchesBuildInfo() => Assert.Equal(BuildInfo.UniqueId, Manifest().GetProperty("UniqueID").GetString());

    [Fact]
    public void EntryDllMatchesAssembly() => Assert.Equal("StardewThaumaturge.dll", Manifest().GetProperty("EntryDll").GetString());
}
