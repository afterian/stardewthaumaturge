using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Tools;
using SObject = StardewValley.Object;
using H = StardewThaumaturge.Stations.StationHelpers;

namespace StardewThaumaturge.Stations;

/// <summary>
/// Keeps what is inside a station. The game normally replaces a broken big craftable with a brand new
/// item, which would empty jars, unlink mirrors and destroy anything sitting on a pedestal. Here the
/// very object is handed back instead, anything held on top drops beside it, filled ones never stack,
/// and explosions leave them alone.
/// </summary>
internal static class StationKeep
{
    private static IMonitor? monitor;

    public static void Apply(Harmony harmony, IMonitor log)
    {
        monitor = log;
        harmony.Patch(AccessTools.Method(typeof(SObject), nameof(SObject.performToolAction)),
            prefix: new HarmonyMethod(typeof(StationKeep), nameof(BeforeToolAction)));
        harmony.Patch(AccessTools.Method(typeof(SObject), nameof(SObject.maximumStackSize)),
            postfix: new HarmonyMethod(typeof(StationKeep), nameof(AfterStackSize)));
        harmony.Patch(AccessTools.Method(typeof(SObject), nameof(SObject.onExplosion)),
            prefix: new HarmonyMethod(typeof(StationKeep), nameof(BeforeExplosion)));
    }

    /// <summary>One of our big craftables that is carrying something in its modData.</summary>
    private static bool Holds(SObject o)
        => H.Kind(o) != null && o.modData.Keys.Any(k => k.StartsWith(H.Prefix, StringComparison.Ordinal));

    private static bool BeforeToolAction(SObject __instance, Tool t, ref bool __result)
    {
        try
        {
            if (t == null || t is MeleeWeapon || !t.isHeavyHitter() || !Holds(__instance))
                return true;
            var location = __instance.Location;
            var tile = __instance.TileLocation;
            if (location == null || !location.objects.TryGetValue(tile, out var placed) || placed != __instance)
                return true;

            // Whatever sits on a pedestal or the altar comes off first.
            if (RitualService.Held(__instance) is { } item)
            {
                Game1.createItemDebris(item, tile * 64 + new Vector2(32, 32), -1, location);
                RitualService.Hold(__instance, null);
                H.Clear(__instance, "Kept");
            }

            __instance.performRemoveAction();
            location.objects.Remove(tile);
            location.playSound("hammer");
            Game1.createItemDebris(__instance, tile * 64 + new Vector2(32, 32), -1, location);
            __result = false;
            return false;
        }
        catch (Exception ex)
        {
            monitor?.Log($"Couldn't take up a station: {ex}", LogLevel.Error);
            __result = false;
            return false;   // leave it standing rather than lose what is inside
        }
    }

    private static void AfterStackSize(SObject __instance, ref int __result)
    {
        if (Holds(__instance))
            __result = 1;
    }

    private static bool BeforeExplosion(SObject __instance, ref bool __result)
    {
        if (!Holds(__instance))
            return true;
        __result = false;
        return false;
    }
}
