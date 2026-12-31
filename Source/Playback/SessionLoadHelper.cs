using System.Text;
using Celeste.Mod.QuickTools.Module;
using Celeste.Mod.QuickTools.Quicksave;
using Celeste.Mod.QuickTools.Recording;

namespace Celeste.Mod.QuickTools.Playback;

internal static class SessionLoadHelper {
    private static readonly UTF8Encoding TasFileEncoding = new(encoderShouldEmitUTF8Identifier: false);

    public static Session PrepareSession(QuicksaveData data) {
        int targetSlot = SaveSlotResolver.ResolveSlot(data.SaveUid);
        SaveSlotResolver.ActivateSaveSlot(targetSlot);

        Session session = BuildSession(data);
        SessionSnapshot.RestoreModSessions(data.ModSessions);
        if (SaveData.Instance != null) {
            // Treat this load as the overworld stats baseline so return-to-map does not
            // count up deaths/berries that were already on the file before the load.
            session.OldStats = SaveData.Instance.Areas[session.Area.ID].Clone();
            SaveData.Instance.CurrentSession = session;
        }

        return session;
    }

    private static Session BuildSession(QuicksaveData data) {
        if (!string.IsNullOrWhiteSpace(data.SessionXml)) {
            return SessionSnapshot.RestoreSession(data.SessionXml, data.Start);
        }

        return data.Start.BuildSession();
    }

    private static string GetPlaybackBreakpointLine() {
        PlaybackSpeed speed = QuickToolsModule.Settings.PlaybackSpeed;
        return speed == PlaybackSpeed.Max ? "***" : $"***{(int) speed}";
    }

    public static string WriteTempTasFile(IReadOnlyList<string> inputs) {
        Directory.CreateDirectory(QuicksaveStore.TempDirectory);
        string path = Path.Combine(
            QuicksaveStore.TempDirectory,
            $"{QuicksaveConstants.TempTasPrefix}{Guid.NewGuid():N}.tas"
        );

        using StreamWriter writer = new(path, false, TasFileEncoding);

        foreach (string line in inputs) {
            TasLineFormatter.WriteFileLine(writer, line);
        }

        writer.WriteLine(GetPlaybackBreakpointLine());

        // Neutral frame after the breakpoint, where playback pauses and the load freeze takes over
        TasLineFormatter.WriteFileLine(writer, "1");
        return path;
    }
}
