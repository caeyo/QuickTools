using Celeste.Mod.QuickTools.Interop;
using Celeste.Mod.QuickTools.Module;
using Celeste.Mod.QuickTools.Quicksave;
using System.Text;
using Monocle;
using TAS;

namespace Celeste.Mod.QuickTools.Playback;

internal static class QuicksavePlayback {
    private static readonly UTF8Encoding TasFileEncoding = new(encoderShouldEmitUTF8Identifier: false);

    private static bool loadInline;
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

    public static void Start(Session session, QuicksaveData loaded) {
        string tasFilePath = WriteTempTasFile(loaded.Inputs);
        LevelLoader loader = CreateLoader(session);
        loader.PlayerIntroTypeOverride = loaded.Start.Intro;
        loader.Level.TimeActive = loaded.Start.TimeActive;
        loader.Level.RawTimeActive = loaded.Start.RawTimeActive;
        Engine.Scene = loader;

        Reset();

        loadedQuicksave = loaded;
        watching = true;
        playbackStarted = false;

        QuicksaveLoadFreeze.Cancel();

        tempTasPath = tasFilePath;
        Manager.AddMainThreadAction(() => {
            if (tempTasPath != tasFilePath) {
                return;
            }

            Manager.DisableRun();

            if (!filePathOverridden) {
                previousFilePath = Manager.Controller.FilePath;
                filePathOverridden = true;
            }

            Manager.Controller.FilePath = tasFilePath;
            Manager.EnableRunLater();
        });
    }

    public static void OnRunThreadStart(
        On.Celeste.RunThread.orig_Start orig,
        Action method,
        string name,
        bool highPriority
    ) {
        if (loadInline && name == "LEVEL_LOADER") {
            RunThread.RunThreadWithLogging(method);
            return;
        }

        orig(method, name, highPriority);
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
            if (Manager.NextState == Manager.State.Disabled) {
                Logger.Warn(QuicksaveConstants.LogTag, "Quicksave playback did not start.");
                Reset();
            }

            return;
        }

        Finish();
    }

    private static LevelLoader CreateLoader(Session session) {
        loadInline = true;
        try {
            return new LevelLoader(session);
        } finally {
            loadInline = false;
        }
    }

    private static void Finish() {
        watching = false;
        playbackStarted = false;

        if (Manager.Running) {
            Manager.DisableRun();
        }

        CleanUpTasFile();
        SeedTracker();

        if (QuickToolsModule.Settings.SavestateOnQuicksaveLoad && SpeedrunToolBridge.TrySaveState()) {
            Logger.Info(QuicksaveConstants.LogTag, "Quicksave playback finished; created SpeedrunTool savestate.");
            return;
        }

        QuicksaveLoadFreeze.Begin();
        Logger.Info(QuicksaveConstants.LogTag, "Quicksave playback finished; CelesteTAS stopped.");
    }

    private static string GetPlaybackBreakpointLine() {
        PlaybackSpeed speed = QuickToolsModule.Settings.PlaybackSpeed;
        return speed == PlaybackSpeed.Max ? "***" : $"***{(int) speed}";
    }

    private static string WriteTempTasFile(IReadOnlyList<string> inputs) {
        Directory.CreateDirectory(QuicksaveStore.TempDirectory);
        string path = Path.Combine(
            QuicksaveStore.TempDirectory,
            $"{QuicksaveConstants.TempTasPrefix}{Guid.NewGuid():N}.tas"
        );

        using StreamWriter writer = new(path, false, TasFileEncoding);

        foreach (string line in inputs) {
            writer.WriteLine(line);
        }

        writer.WriteLine(GetPlaybackBreakpointLine());

        // Neutral frame after the breakpoint, where playback pauses and the load freeze takes over
        writer.WriteLine("1");
        return path;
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
        Logger.Info(
            QuicksaveConstants.LogTag,
            $"Seeded input tracker with {data.Inputs.Count} lines from loaded quicksave."
        );
    }
}
