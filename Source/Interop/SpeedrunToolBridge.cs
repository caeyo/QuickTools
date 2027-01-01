using Celeste.Mod.QuickTools.Quicksave;
using System.Reflection;

namespace Celeste.Mod.QuickTools.Interop;

public static class SpeedrunToolBridge {
    private static readonly EverestModuleMetadata Meta = new() {
        Name = "SpeedrunTool",
        Version = new Version(3, 27, 16),
    };

    private static bool? loaded;

    public static bool IsLoaded => loaded ??= Everest.Loader.DependencyLoaded(Meta);

    // On success, SpeedrunTool applies its own post-save freeze
    public static bool TrySaveState() {
        if (!IsLoaded) {
            return false;
        }

        try {
            EverestModule module = Everest.Modules.First(module => module.Metadata.Name == Meta.Name);
            if (module.SettingsType.GetProperty("Enabled")!.GetValue(module._Settings) is not true) {
                return false;
            }

            MethodInfo saveState = module.GetType().Assembly
                .GetType("Celeste.Mod.SpeedrunTool.SaveLoad.SaveSlotsManager", throwOnError: true)!
                .GetMethod("SaveState")!;
            return (bool) saveState.Invoke(null, [null])!;
        } catch (Exception e) {
            Logger.Warn(
                QuicksaveConstants.LogTag,
                $"SpeedrunTool SaveState failed: {e.InnerException?.Message ?? e.Message}"
            );
            return false;
        }
    }
}
