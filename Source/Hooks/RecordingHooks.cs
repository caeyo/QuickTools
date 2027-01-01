using Celeste.Mod.QuickTools.Recording;

namespace Celeste.Mod.QuickTools.Hooks;

internal static class RecordingHooks {
    public static void Apply() {
        On.Monocle.MInput.Update += OnMInputUpdate;
    }

    public static void Unapply() {
        On.Monocle.MInput.Update -= OnMInputUpdate;
    }

    private static void OnMInputUpdate(On.Monocle.MInput.orig_Update orig) {
        orig();
        GameplayInputRecorder.OnAfterInputUpdate();
    }
}
