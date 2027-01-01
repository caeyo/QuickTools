using Celeste.Mod.QuickTools.Playback;
using Celeste.Mod.QuickTools.Quicksave;
using Monocle;
using TAS;

namespace Celeste.Mod.QuickTools.Recording;

internal static class GameplayInputRecorder {
    public static void OnAfterInputUpdate() {
        if (Engine.FreezeTimer > 0f && Engine.Scene is Level level) {
            RecordFrame(level);
        }
    }

    public static void OnBeforeLevelUpdate(Level level) => RecordFrame(level);

    private static void RecordFrame(Level level) {
        if (!QuicksaveTracker.IsTracking || !ShouldRecordFrame(level)) {
            return;
        }

        Player? player = level.Tracker.GetEntity<Player>();
        if (player is { Dead: true }) {
            return;
        }

        QuicksaveTracker.RecordFrame(level, player);
    }

    private static bool ShouldRecordFrame(Level level) =>
        !QuicksaveLoadFreeze.IsWaiting
        && !Manager.Running
        && level is not { Paused: true, PauseMainMenuOpen: false };
}
