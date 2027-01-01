using Celeste.Mod.QuickTools.Playback;
using Monocle;

namespace Celeste.Mod.QuickTools.Quicksave;

internal static class QuicksaveService {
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

        int saveSlot = SaveSlotResolver.ResolveSlot(data.SaveUid);
        QuicksavePlayback.Start(PrepareSession(data, saveSlot), data);
        Logger.Info(
            QuicksaveConstants.LogTag,
            $"Loading quicksave playback from {fullPath} in save slot {saveSlot}"
        );
    }

    private static Session PrepareSession(QuicksaveData data, int saveSlot) {
        SaveSlotResolver.ActivateSaveSlot(saveSlot);

        Session session = SessionSnapshot.RestoreSession(data.SessionXml, data.Start);
        SessionSnapshot.RestoreModSessions(data.ModSessions);
        if (SaveData.Instance != null) {
            // Treat this load as the overworld stats baseline so return-to-map does not
            // count up deaths/berries that were already on the file before the load.
            session.OldStats = SaveData.Instance.Areas[session.Area.ID].Clone();
            SaveData.Instance.CurrentSession = session;
        }

        return session;
    }
}
