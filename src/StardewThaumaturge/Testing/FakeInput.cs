using System.Reflection;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace StardewThaumaturge.Testing;

/// <summary>A cursor the play-test points wherever it likes.</summary>
internal sealed class FakeCursor : ICursorPosition
{
    public FakeCursor(Vector2 tile)
    {
        Tile = tile;
        AbsolutePixels = tile * Game1.tileSize + new Vector2(Game1.tileSize / 2f);
        ScreenPixels = AbsolutePixels - new Vector2(Game1.viewport.X, Game1.viewport.Y);
    }

    public Vector2 AbsolutePixels { get; }
    public Vector2 ScreenPixels { get; }
    public Vector2 Tile { get; }
    public Vector2 GrabTile => Tile;
    public Vector2 GetScaledAbsolutePixels() => AbsolutePixels;
    public Vector2 GetScaledScreenPixels() => ScreenPixels;
    public bool Equals(ICursorPosition? other) => other != null && other.Tile == Tile;
}

/// <summary>
/// Sends a button press through the mod's real input handler, as SMAPI would (after Stardew Mod
/// Master's play-tester). The game's own handling of the press isn't simulated.
/// </summary>
internal static class FakeInput
{
    /// <summary>Presses <paramref name="button"/> aimed at a tile; true if the mod took the press.</summary>
    public static bool Press(IModHelper helper, object mod, SButton button, Vector2 tile)
    {
        const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        Release(helper, button);
        var handler = mod.GetType().GetMethod("OnButtonPressed", Any) ?? throw new InvalidOperationException("no OnButtonPressed");
        var args = typeof(ButtonPressedEventArgs).GetConstructors(Any)[0].Invoke(new object?[] { button, new FakeCursor(tile), null });
        Game1.lastCursorMotionWasMouse = true;
        handler.Invoke(mod, new[] { null, args });
        bool taken = helper.Input.IsSuppressed(button);
        Release(helper, button);
        return taken;
    }

    /// <summary>Forgets a suppression left on a button that was never really held.</summary>
    private static void Release(IModHelper helper, SButton button)
    {
        try
        {
            var getState = helper.Input.GetType().GetField("CurrentInputState", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(helper.Input) as Delegate;
            object? state = getState?.DynamicInvoke();
            if (state?.GetType().GetField("CustomReleasedKeys", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(state) is HashSet<SButton> released)
                released.Remove(button);
        }
        catch
        {
            // Best effort; a stale suppression shows up as a failed check.
        }
    }
}
