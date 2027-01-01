using Celeste.Mod.QuickTools.Playback;
using Celeste.Mod.QuickTools.Quicksave;

namespace Celeste.Mod.QuickTools.Hooks;

internal static class LevelLoadHooks {
    public static void Apply() {
        Everest.Events.Level.OnLoadLevel += OnLoadLevel;
    }

    public static void Unapply() {
        Everest.Events.Level.OnLoadLevel -= OnLoadLevel;
    }

    private static void OnLoadLevel(Level level, Player.IntroTypes playerIntro, bool isFromLoader) {
        if (playerIntro == Player.IntroTypes.Transition) {
            return;
        }

        QuicksaveLoadFreeze.Cancel();
        QuicksaveTracker.Reset(level, playerIntro);
    }
}
