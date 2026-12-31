using Celeste.Mod.QuickTools.Interop;
using Celeste.Mod.QuickTools.Module;
using Celeste.Mod.QuickTools.Quicksave;
using Celeste.Mod.QuickTools.Recording;
using TAS;

namespace Celeste.Mod.QuickTools.Playback;

internal static class QuicksavePlayback {
    private static bool watching;
    private static bool playbackStarted;
    private static string? tempTasPath;
    private static string? previousFilePath;
    private static bool filePathOverridden;
    private static QuicksaveData? loadedQuicksave;

    public static void Reset() {
        CleanUpTasFile();
        watching = false;
        playbackStarted = false;
        loadedQuicksave = null;
    }

    // Takes ownership of the temp TAS file and deletes it once playback ends
    public static void Start(string tempTasFilePath, QuicksaveData loaded) {
        Reset();

        loadedQuicksave = loaded.Clone();
        watching = true;
        playbackStarted = false;

        QuicksaveLoadFreeze.Cancel();

        tempTasPath = tempTasFilePath;
        Manager.AddMainThreadAction(() => {
            if (Manager.Running) {
                Manager.DisableRun();
            }

            if (!filePathOverridden) {
                previousFilePath = Manager.Controller.FilePath;
                filePathOverridden = true;
            }

            Manager.NextState = Manager.State.Running;
            Manager.Controller.FilePath = tempTasFilePath;
        });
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

        CleanUpTasFile();
        SeedTracker();

        if (ShouldSavestateOnLoad() && SpeedrunToolBridge.TrySaveState()) {
            Logger.Info(QuicksaveConstants.LogTag, "Quicksave playback finished; created SpeedrunTool savestate.");
            return;
        }

        QuicksaveLoadFreeze.Begin();
        Logger.Info(QuicksaveConstants.LogTag, "Quicksave playback finished; CelesteTAS stopped.");
    }

    private static void CleanUpTasFile() {
        RestoreTasFilePath();
        DeleteTempTasFile();
    }

    private static void RestoreTasFilePath() {
        if (!filePathOverridden) {
            return;
        }

        string? previous = previousFilePath;
        previousFilePath = null;
        filePathOverridden = false;

        if (previous == null) {
            return;
        }

        if (Manager.Running) {
            Manager.DisableRun();
        }

        Manager.Controller.FilePath = previous;
    }

    private static void DeleteTempTasFile() {
        string? path = tempTasPath;
        tempTasPath = null;
        if (path == null) {
            return;
        }

        try {
            File.Delete(path);
        } catch (Exception e) {
            Logger.Warn(QuicksaveConstants.LogTag, $"Failed to delete temp TAS file '{path}': {e.Message}");
        }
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
