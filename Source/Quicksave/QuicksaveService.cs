using Celeste.Mod.QuickTools.Playback;
using Monocle;

namespace Celeste.Mod.QuickTools.Quicksave;

internal static class QuicksaveService {
    public static bool CanSave => QuicksaveTracker.IsTracking && Engine.Scene is Level;

    public static bool SaveQuicksave(string fileName, string directory, bool overwrite) {
        QuicksaveData data = QuicksaveTracker.Current
            ?? throw new InvalidOperationException("No quicksave tracking session is active.");

        if (Engine.Scene is not Level) {
            throw new InvalidOperationException("Quicksaves can only be saved while in a level.");
        }

        if (SaveData.Instance == null) {
            throw new InvalidOperationException("No SaveData is loaded.");
        }

        string path = QuicksaveStore.ResolveNewFile(directory, fileName);
        if (!overwrite && File.Exists(path)) {
            return false;
        }

        data.SaveUid = SaveSlotResolver.EnsureCurrentSaveUid();
        data.CreatedUtc = DateTime.UtcNow;
        QuicksaveSerializer.Write(path, data);
        Logger.Info(QuicksaveConstants.LogTag, $"Saved quicksave to {path}");
        return true;
    }

    public static void LoadQuicksave(string filePath) {
        string fullPath = QuicksaveStore.ResolveExistingFile(filePath);
        Load(QuicksaveSerializer.Read(fullPath), fullPath);
    }

    public static void Load(QuicksaveData data, string source) {
        int saveSlot = SaveSlotResolver.ResolveSlot(data.SaveUid);
        QuicksavePlayback.Start(PrepareSession(data, saveSlot), data);
        Logger.Info(
            QuicksaveConstants.LogTag,
            $"Loading quicksave playback from {source} in save slot {saveSlot}"
        );
    }

    private static Session PrepareSession(QuicksaveData data, int saveSlot) {
        SaveSlotResolver.ActivateSaveSlot(saveSlot);

        Session session = SessionSnapshot.RestoreSession(data.SessionXml);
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
