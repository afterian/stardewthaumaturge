using Microsoft.Xna.Framework;
using StardewThaumaturge.Core;
using StardewValley;
using StardewValley.Objects;
using SObject = StardewValley.Object;

namespace StardewThaumaturge.Stations;

/// <summary>Placed stations keep their state in their own modData, so it goes with them when picked up.</summary>
internal static class StationHelpers
{
    public const string Prefix = Ids.Prefix + "/";

    public static string? Kind(SObject o) => o.bigCraftable.Value ? Ids.NameOf(o) : null;

    public static int Int(SObject o, string key) => o.modData.TryGetValue(Prefix + key, out var v) && int.TryParse(v, out int n) ? n : 0;
    public static string? Text(SObject o, string key) => o.modData.TryGetValue(Prefix + key, out var v) && v.Length > 0 ? v : null;
    public static void Set(SObject o, string key, object value) => o.modData[Prefix + key] = value.ToString() ?? "";
    public static void Clear(SObject o, string key) => o.modData.Remove(Prefix + key);

    /// <summary>Placed big craftables of a kind within a square range of a tile.</summary>
    public static IEnumerable<(Vector2 Tile, SObject Object)> Nearby(GameLocation location, Vector2 centre, int range, string? kind = null)
    {
        for (int dx = -range; dx <= range; dx++)
            for (int dy = -range; dy <= range; dy++)
            {
                var tile = centre + new Vector2(dx, dy);
                if (location.objects.TryGetValue(tile, out var o) && (kind == null || Kind(o) == kind))
                    yield return (tile, o);
            }
    }

    // ---- Essence jars

    public static Essence? JarEssence(SObject jar) => Enum.TryParse(Text(jar, "Essence"), out Essence e) ? e : null;
    public static int JarAmount(SObject jar) => Int(jar, "Amount");

    public static void SetJar(SObject jar, Essence? essence, int amount)
    {
        amount = Math.Clamp(amount, 0, JarRules.Capacity);
        Set(jar, "Amount", amount);
        if (amount == 0 || essence == null)
            Clear(jar, "Essence");
        else
            Set(jar, "Essence", essence.Value);
    }

    /// <summary>Pours essence into jars near a tile (matching jars first, then empty ones); returns what didn't fit.</summary>
    public static int Pour(GameLocation location, Vector2 centre, Essence essence, int amount)
    {
        var jars = Nearby(location, centre, JarRules.Range, "EssenceJar").Select(p => p.Object)
            .OrderBy(j => JarEssence(j) == essence ? 0 : 1).ToList();
        foreach (var jar in jars)
        {
            if (amount <= 0)
                break;
            int room = JarRules.Room(JarEssence(jar), JarAmount(jar), essence);
            int pour = Math.Min(room, amount);
            if (pour <= 0)
                continue;
            SetJar(jar, essence, JarAmount(jar) + pour);
            amount -= pour;
        }
        return amount;
    }

    /// <summary>Essence available in jars and wellspring jars near a tile.</summary>
    public static int Available(GameLocation location, Vector2 centre, Essence essence)
    {
        int total = 0;
        foreach (var (_, o) in Nearby(location, centre, JarRules.Range))
        {
            if (Kind(o) == "EssenceJar" && JarEssence(o) == essence)
                total += JarAmount(o);
            else if (Kind(o) == "WellspringJar" && Captured.Read(o) is { } spring)
                total += (spring.Main == essence ? spring.MainAmount : 0) + (spring.Second == essence ? spring.SecondAmount : 0);
        }
        return total;
    }

    /// <summary>Takes essence from nearby jars; returns how much was taken.</summary>
    public static int Draw(GameLocation location, Vector2 centre, Essence essence, int amount)
    {
        int left = amount;
        foreach (var (_, o) in Nearby(location, centre, JarRules.Range).ToList())
        {
            if (left <= 0)
                break;
            if (Kind(o) == "EssenceJar" && JarEssence(o) == essence)
            {
                int take = Math.Min(left, JarAmount(o));
                SetJar(o, essence, JarAmount(o) - take);
                left -= take;
            }
            else if (Kind(o) == "WellspringJar" && Captured.Read(o) is { } spring)
            {
                if (spring.Main == essence) { int t = Math.Min(left, spring.MainAmount); spring.MainAmount -= t; left -= t; }
                if (spring.Second == essence) { int t = Math.Min(left, spring.SecondAmount); spring.SecondAmount -= t; left -= t; }
                Captured.Write(o, spring);
            }
        }
        return amount - left;
    }
}

/// <summary>A wellspring caught in a Wellspring Jar.</summary>
internal static class Captured
{
    public static Wellspring? Read(SObject jar)
    {
        if (StationHelpers.Text(jar, "Spring") is not { } text)
            return null;
        var p = text.Split(',');
        if (p.Length < 6 || !Enum.TryParse(p[0], out WellspringType type) || !Enum.TryParse(p[1], out WellspringSize size)
            || !Enum.TryParse(p[2], out Essence main) || !Enum.TryParse(p[3], out Essence second))
            return null;
        return new Wellspring { Type = type, Size = size, Main = main, Second = second, MainAmount = int.Parse(p[4]), SecondAmount = int.Parse(p[5]) };
    }

    /// <summary>Stores the wellspring; a dry one leaves the jar empty (unless it is Hungry and can be fed).</summary>
    public static void Write(SObject jar, Wellspring w)
    {
        if (w.MainAmount + w.SecondAmount <= 0 && w.Type != WellspringType.Hungry)
            StationHelpers.Clear(jar, "Spring");
        else
            StationHelpers.Set(jar, "Spring", $"{w.Type},{w.Size},{w.Main},{w.Second},{w.MainAmount},{w.SecondAmount}");
    }
}
