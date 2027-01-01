using Celeste.Mod.QuickTools.Playback;
using Celeste.Mod.QuickTools.Recording;

namespace Celeste.Mod.QuickTools.Hooks;

internal static class InputHooks {
    public static void Apply() {
        On.Monocle.MInput.Update += OnMInputUpdate;
    }

    public static void Unapply() {
        On.Monocle.MInput.Update -= OnMInputUpdate;
    }

    private static void OnMInputUpdate(On.Monocle.MInput.orig_Update orig) {
        orig();
        BrowserInputHooks.OnAfterInputUpdate();
        QuicksaveLoadFreeze.OnAfterInputUpdate();
        GameplayInputRecorder.OnAfterInputUpdate();
    }
}
