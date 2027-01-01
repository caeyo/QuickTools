using System.Text.Json.Serialization;

namespace Celeste.Mod.QuickTools.Quicksave;

internal sealed class QuicksaveStartPoint {
    public string AreaSid { get; init; } = "";

    [JsonPropertyName("areaMode")]
    public string SideMode { get; init; } = "Normal";
    public string? Level { get; init; }
    public int? RespawnX { get; init; }
    public int? RespawnY { get; init; }

    public static QuicksaveStartPoint FromSession(Session session) => new() {
        AreaSid = session.Area.SID,
        SideMode = session.Area.Mode switch {
            AreaMode.BSide => "BSide",
            AreaMode.CSide => "CSide",
            _ => "Normal",
        },
        Level = session.Level,
        RespawnX = (int?) session.RespawnPoint?.X,
        RespawnY = (int?) session.RespawnPoint?.Y,
    };
}
