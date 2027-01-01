using Celeste.Mod.QuickTools.Playback;

namespace Celeste.Mod.QuickTools.Hooks;

internal static class LoadFreezeHooks {
    public static void Apply() {
        On.Celeste.Level.Update += QuicksaveLoadFreeze.OnLevelUpdate;
    }

    public static void Unapply() {
        On.Celeste.Level.Update -= QuicksaveLoadFreeze.OnLevelUpdate;
        QuicksaveLoadFreeze.Cancel();
    }
}
