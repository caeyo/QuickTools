using System.Text.Json.Serialization;

namespace Celeste.Mod.QuickTools.Quicksave;

internal sealed class QuicksaveStartPoint {
    public string AreaSid { get; init; } = "";

    [JsonPropertyName("areaMode")]
    public string SideMode { get; init; } = "Normal";
    public string? Level { get; init; }
    public int? RespawnX { get; init; }
    public int? RespawnY { get; init; }

    [JsonConverter(typeof(JsonStringEnumConverter<Player.IntroTypes>))]
    public Player.IntroTypes? Intro { get; init; }
    public float TimeActive { get; init; }
    public float RawTimeActive { get; init; }

    public static QuicksaveStartPoint FromLevel(Level level, Player.IntroTypes intro) => new() {
        AreaSid = level.Session.Area.SID,
        SideMode = level.Session.Area.Mode switch {
            AreaMode.BSide => "BSide",
            AreaMode.CSide => "CSide",
            _ => "Normal",
        },
        Level = level.Session.Level,
        RespawnX = (int?) level.Session.RespawnPoint?.X,
        RespawnY = (int?) level.Session.RespawnPoint?.Y,
        Intro = intro,
        TimeActive = level.TimeActive,
        RawTimeActive = level.RawTimeActive,
    };
}
