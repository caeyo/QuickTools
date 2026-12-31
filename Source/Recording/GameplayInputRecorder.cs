using Celeste.Mod.QuickTools.Interop;
using Celeste.Mod.QuickTools.Playback;
using Celeste.Mod.QuickTools.Quicksave;
using Monocle;

namespace Celeste.Mod.QuickTools.Recording;

internal static class GameplayInputRecorder {
    private static TasActionsMapper? mapper;

    public static void EnsureMapper() {
        mapper ??= new TasActionsMapper();
    }

    internal static TasActionsMapper? GetMapper() => mapper;

    public static void ClearMapper() {
        mapper = null;
    }

    public static void ResetMapper() {
        mapper?.Reset();
    }

    public static void OnAfterInputUpdate() {
        if (mapper == null || Engine.Scene is not Level level) {
            return;
        }

        if (!QuicksaveTracker.IsTracking || !ShouldRecordFrame(level)) {
            return;
        }

        Player? player = level.Tracker.GetEntity<Player>();
        if (player is { Dead: true }) {
            return;
        }

        mapper.Sample(level, player, QuicksaveTracker.InputBuffer);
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
