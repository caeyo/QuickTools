using Celeste.Mod.QuickTools.Recording;

namespace Celeste.Mod.QuickTools.Quicksave;

internal static class QuicksaveTracker {
    private static readonly InputLineBuffer InputBuffer = new();
    private static readonly TasActionsMapper Mapper = new();
    private static QuicksaveStartPoint? startPoint;
    private static string? startSessionXml;
    private static Dictionary<string, string>? startModSessions;

    public static bool IsTracking => startPoint != null && startSessionXml != null;

    public static QuicksaveData? Current {
        get {
            if (startPoint == null || startSessionXml == null) {
                return null;
            }

            return new QuicksaveData {
                Start = startPoint,
                Inputs = InputBuffer.Snapshot(),
                // Session at input-buffer start — must match what playback begins from.
                SessionXml = startSessionXml,
                ModSessions = startModSessions,
            };
        }
    }

    public static void Reset(Level level, Player.IntroTypes intro) {
        startPoint = QuicksaveStartPoint.FromLevel(level, intro);
        startSessionXml = SessionSnapshot.CaptureSessionXml(level.Session);
        startModSessions = SessionSnapshot.CaptureModSessions();
        InputBuffer.Clear();
        Mapper.Reset();
    }

    // After load, keep the quicksave's start + inputs as the base of the next tracking session.
    public static void SeedFrom(QuicksaveData data) {
        startPoint = data.Start;
        startSessionXml = data.SessionXml;
        startModSessions = data.ModSessions;
        InputBuffer.Seed(data.Inputs);
        Mapper.Reset(data.Inputs.LastOrDefault(""));
    }

    public static void RecordFrame(Level level, Player? player) {
        InputBuffer.PushFrame(Mapper.Sample(level, player));
    }
}
