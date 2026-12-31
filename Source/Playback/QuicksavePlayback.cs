using Celeste.Mod.QuickTools.Interop;
using Celeste.Mod.QuickTools.Module;
using Celeste.Mod.QuickTools.Quicksave;
using Celeste.Mod.QuickTools.Quicksave.Storage;
using Celeste.Mod.QuickTools.Recording;
using TAS;

namespace Celeste.Mod.QuickTools.Playback;

internal static class QuicksavePlayback {
    private static bool watching;
    private static bool playbackStarted;
    private static readonly TasPlaybackFileState FileState = new();
    private static QuicksaveData? loadedQuicksave;

    public static bool IsWatching => watching;

    public static void Reset() {
        TasFilePlayback.Cleanup(FileState, QuicksavePath.IsTempPlaybackPath, QuicksaveConstants.LogTag);
        watching = false;
        playbackStarted = false;
        loadedQuicksave = null;
    }

    public static void Start(string tasFilePath, QuicksaveData loaded) {
        Reset();

        loadedQuicksave = loaded.Clone();
        watching = true;
        playbackStarted = false;

        QuicksaveLoadFreeze.Cancel();

        TasFilePlayback.ScheduleStart(FileState, tasFilePath);
    }

    public static void OnEngineUpdate() {
        if (!watching) {
            return;
        }

        if (Manager.Running) {
            playbackStarted = true;

            if (Manager.CurrState == Manager.State.Paused && Manager.Controller.Break) {
                Finish();
            }

            return;
        }

        if (!playbackStarted) {
            return;
        }

        Finish();
    }

    private static void Finish() {
        watching = false;
        playbackStarted = false;

        if (Manager.Running) {
            Manager.DisableRun();
        }

        TasFilePlayback.Cleanup(FileState, QuicksavePath.IsTempPlaybackPath, QuicksaveConstants.LogTag);
        SeedTracker();

        if (ShouldSavestateOnLoad() && SpeedrunToolBridge.TrySaveState()) {
            Logger.Info(QuicksaveConstants.LogTag, "Quicksave playback finished; created SpeedrunTool savestate.");
            return;
        }

        QuicksaveLoadFreeze.Begin();
        Logger.Info(QuicksaveConstants.LogTag, "Quicksave playback finished; CelesteTAS stopped.");
    }

    private static void SeedTracker() {
        QuicksaveData? data = loadedQuicksave;
        loadedQuicksave = null;
        if (data == null) {
            return;
        }

        QuicksaveTracker.SeedFrom(data);
        GameplayInputRecorder.ResetMapper();
        Logger.Info(
            QuicksaveConstants.LogTag,
            $"Seeded input tracker with {data.Inputs.Count} lines from loaded quicksave."
        );
    }

    private static bool ShouldSavestateOnLoad() {
        return QuickToolsModule.Settings.SavestateOnQuicksaveLoad
            && SpeedrunToolBridge.IsLoaded
            && SpeedrunToolBridge.IsEnabled;
    }
}
