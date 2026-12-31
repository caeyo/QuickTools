using Celeste.Mod.QuickTools.Playback;
using Monocle;

namespace Celeste.Mod.QuickTools.Quicksave;

internal static class QuicksaveService {
    public static QuicksaveData? Current => QuicksaveTracker.Current;
    public static bool IsTracking => QuicksaveTracker.IsTracking;

    public static void SaveQuicksave(string fileName, string directory) {
        QuicksaveData data = QuicksaveTracker.Current
            ?? throw new InvalidOperationException("No quicksave tracking session is active.");

        if (Engine.Scene is not Level) {
            throw new InvalidOperationException("Quicksaves can only be saved while in a level.");
        }

        if (SaveData.Instance == null) {
            throw new InvalidOperationException("No SaveData is loaded.");
        }

        directory = QuicksaveStore.ResolveDirectory(directory);
        Directory.CreateDirectory(directory);

        data.SaveUid = SaveSlotResolver.EnsureCurrentSaveUid();
        data.CreatedUtc = DateTime.UtcNow;
        string path = Path.Combine(directory, QuicksaveStore.EnsureExtension(fileName));
        QuicksaveSerializer.Write(path, data);
        Logger.Info(QuicksaveConstants.LogTag, $"Saved quicksave to {path}");
    }

    public static void LoadQuicksave(string filePath) {
        string fullPath = QuicksaveStore.ResolveExistingFile(filePath);
        QuicksaveData data = QuicksaveSerializer.Read(fullPath);

        Session session = SessionLoadHelper.PrepareSession(data);
        string tempTasPath = SessionLoadHelper.WriteTempTasFile(data.Inputs);

        Engine.Scene = new LevelLoader(session);
        QuicksavePlayback.Start(tempTasPath, data);
        Logger.Info(
            QuicksaveConstants.LogTag,
            $"Loading quicksave playback from {fullPath} in save slot {SaveSlotResolver.ResolveSlot(data.SaveUid)}"
        );
    }
}
