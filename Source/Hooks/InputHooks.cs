using Celeste.Mod.QuickTools.Playback;
using Celeste.Mod.QuickTools.Recording;

namespace Celeste.Mod.QuickTools.Hooks;

internal static class InputHooks {
    public static void Apply() {
        On.Monocle.MInput.Update += OnMInputUpdate;
        On.Celeste.Level.Update += OnLevelUpdate;
    }

    public static void Unapply() {
        On.Celeste.Level.Update -= OnLevelUpdate;
        On.Monocle.MInput.Update -= OnMInputUpdate;
    }

    private static void OnMInputUpdate(On.Monocle.MInput.orig_Update orig) {
        orig();
        BrowserHooks.OnAfterInputUpdate();
        if (BrowserHooks.IsBrowserOpen()) {
            return;
        }

        QuicksaveLoadFreeze.OnAfterInputUpdate();
        GameplayInputRecorder.OnAfterInputUpdate();
    }

    private static void OnLevelUpdate(On.Celeste.Level.orig_Update orig, Level level) {
        GameplayInputRecorder.OnBeforeLevelUpdate();
        orig(level);
    }
}
