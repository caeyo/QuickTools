using Celeste.Mod.QuickTools.Playback;
using Celeste.Mod.QuickTools.Recording;

namespace Celeste.Mod.QuickTools.Hooks;

internal static class InputHooks {
    public static void Apply() {
        On.Monocle.MInput.Update += OnMInputUpdate;
        Everest.Events.Level.OnBeforeUpdate += GameplayInputRecorder.OnBeforeLevelUpdate;
    }

    public static void Unapply() {
        Everest.Events.Level.OnBeforeUpdate -= GameplayInputRecorder.OnBeforeLevelUpdate;
        On.Monocle.MInput.Update -= OnMInputUpdate;
    }

    private static void OnMInputUpdate(On.Monocle.MInput.orig_Update orig) {
        orig();
        if (BrowserHooks.IsBrowserOpen()) {
            return;
        }

        QuicksaveLoadFreeze.OnAfterInputUpdate();
        GameplayInputRecorder.OnAfterInputUpdate();
    }
}
