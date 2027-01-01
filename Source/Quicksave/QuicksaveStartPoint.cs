using System.Text.Json.Serialization;

namespace Celeste.Mod.QuickTools.Quicksave;

internal sealed class QuicksaveStartPoint {
    public string AreaSid { get; init; } = "";

    [JsonPropertyName("areaMode")]
    public string SideMode { get; init; } = "Normal";
    public string? Level { get; init; }
    public int? RespawnX { get; set; }
    public int? RespawnY { get; set; }

    public QuicksaveStartPoint Clone() => new() {
        AreaSid = AreaSid,
        SideMode = SideMode,
        Level = Level,
        RespawnX = RespawnX,
        RespawnY = RespawnY,
    };

    public static QuicksaveStartPoint FromSession(Session session) {
        QuicksaveStartPoint point = new() {
            AreaSid = session.Area.SID,
            SideMode = session.Area.Mode switch {
                AreaMode.Normal => "Normal",
                AreaMode.BSide => "BSide",
                AreaMode.CSide => "CSide",
                _ => "Normal",
            },
            Level = session.Level,
        };

        if (session.RespawnPoint is { } respawn) {
            point.RespawnX = (int) respawn.X;
            point.RespawnY = (int) respawn.Y;
        }

        return point;
    }
}
