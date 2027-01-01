using Celeste.Mod.QuickTools.Interop;
using Celeste.Mod.QuickTools.Playback;
using Celeste.Mod.QuickTools.Quicksave;
using Celeste.Mod.QuickTools.UI;
using Monocle;
using TAS;

namespace Celeste.Mod.QuickTools.Recording;

internal static class GameplayInputRecorder {
    private static bool skippedFrozenFrame;

    public static void OnAfterInputUpdate() {
        skippedFrozenFrame = SpeedrunToolBridge.IsGameFrozen;
        RecordFrame();
    }

    public static void OnBeforeLevelUpdate() {
        if (skippedFrozenFrame) {
            skippedFrozenFrame = false;
            RecordFrame();
        }
    }

    private static void RecordFrame() {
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
        BrowserHandler.Instance is not { Visible: true }
        && !QuicksaveLoadFreeze.IsWaiting
        && !SpeedrunToolBridge.IsGameFrozen
        && !Manager.Running
        && level is not { Paused: true, PauseMainMenuOpen: false };
}
