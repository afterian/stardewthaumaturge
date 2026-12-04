using StardewModdingAPI;
using StardewModdingAPI.Utilities;

namespace StardewThaumaturge.Integrations;

/// <summary>The part of Generic Mod Config Menu's public API this mod uses (optional dependency).</summary>
public interface IGenericModConfigMenuApi
{
    void Register(IManifest mod, Action reset, Action save, bool titleScreenOnly = false);

    void AddBoolOption(IManifest mod, Func<bool> getValue, Action<bool> setValue, Func<string> name, Func<string>? tooltip = null, string? fieldId = null);

    void AddNumberOption(IManifest mod, Func<int> getValue, Action<int> setValue, Func<string> name, Func<string>? tooltip = null, int? min = null, int? max = null, int? interval = null, Func<int, string>? formatValue = null, string? fieldId = null);

    void AddNumberOption(IManifest mod, Func<float> getValue, Action<float> setValue, Func<string> name, Func<string>? tooltip = null, float? min = null, float? max = null, float? interval = null, Func<float, string>? formatValue = null, string? fieldId = null);

    void AddKeybindList(IManifest mod, Func<KeybindList> getValue, Action<KeybindList> setValue, Func<string> name, Func<string>? tooltip = null, string? fieldId = null);
}

/// <summary>Registers every setting with Generic Mod Config Menu, if it is installed.</summary>
internal static class ConfigMenu
{
    public static void Register(IModHelper helper, IManifest manifest, Func<ModConfig> get, Action<ModConfig> set)
    {
        var menu = helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
        if (menu == null)
            return;
        Func<string> T(string key) => () => helper.Translation.Get(key);
        menu.Register(manifest, () => set(new ModConfig()), () => helper.WriteConfig(get()));
        menu.AddBoolOption(manifest, () => get().Enabled, v => get().Enabled = v, T("config.enabled"));
        menu.AddKeybindList(manifest, () => get().AlmanacKey, v => get().AlmanacKey = v, T("config.almanac-key"));
        menu.AddBoolOption(manifest, () => get().SkipScanGame, v => get().SkipScanGame = v, T("config.skip-scan"));
        menu.AddNumberOption(manifest, () => get().WellspringsInWorld, v => get().WellspringsInWorld = v, T("config.wellsprings"), min: 10, max: 120, interval: 5);
        menu.AddKeybindList(manifest, () => get().FocusKey, v => get().FocusKey = v, T("config.focus-key"));
        menu.AddBoolOption(manifest, () => get().MurkEnabled, v => get().MurkEnabled = v, T("config.murk"));
        menu.AddNumberOption(manifest, () => get().TrunkDistanceTiles, v => get().TrunkDistanceTiles = v, T("config.trunk-distance"), min: 1f, max: 6f, interval: 0.5f);
        menu.AddBoolOption(manifest, () => get().ChapterGates, v => get().ChapterGates = v, T("config.gates"));
        menu.AddBoolOption(manifest, () => get().TestMode, v => get().TestMode = v, T("config.test-mode"));
        menu.AddBoolOption(manifest, () => get().VerboseLogging, v => get().VerboseLogging = v, T("config.verbose"));
    }
}
