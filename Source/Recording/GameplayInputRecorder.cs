using Celeste.Mod.QuickTools.Interop;
using Celeste.Mod.QuickTools.Playback;
using Celeste.Mod.QuickTools.Quicksave;
using Monocle;

namespace Celeste.Mod.QuickTools.Recording;

internal static class GameplayInputRecorder {
    public static void OnAfterInputUpdate() {
        if (!QuicksaveTracker.IsTracking || Engine.Scene is not Level level || !ShouldRecordFrame(level)) {
            return;
        }

        Player? player = level.Tracker.GetEntity<Player>();
        if (player is { Dead: true }) {
            return;
        }

        QuicksaveTracker.RecordFrame(level, player);
    }

    private static bool ShouldRecordFrame(Level level) =>
        !IsSuspended
        && !QuicksaveLoadFreeze.IsWaiting
        && !SpeedrunToolBridge.IsGameFrozen
        && CelesteTasImports.IsTasActive?.Invoke() != true
        && level is not { Paused: true, PauseMainMenuOpen: false };

    public static bool IsSuspended { get; private set; }

    public static void Suspend() => IsSuspended = true;

    public static void Resume() => IsSuspended = false;
}
