using System.Text.Json;
using System.Text.Json.Serialization;

namespace Celeste.Mod.QuickTools.Quicksave;

internal static class QuicksaveSerializer {
    private static readonly JsonSerializerOptions Options = new() {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public static void Write(string path, QuicksaveData data) {
        data.Version = QuicksaveData.CurrentVersion;
        string json = JsonSerializer.Serialize(data, Options);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, json);
    }

    public static QuicksaveData Read(string path) {
        if (!File.Exists(path)) {
            throw new FileNotFoundException($"Quicksave file not found: {path}");
        }

        return Parse(File.ReadAllText(path), path);
    }

    public static QuicksaveData Parse(string text, string source) {
        QuicksaveData data = JsonSerializer.Deserialize<QuicksaveData>(text, Options)
            ?? throw new InvalidDataException($"Failed to deserialize quicksave: {source}");

        if (data.Version != QuicksaveData.CurrentVersion) {
            throw new InvalidDataException($"Unsupported quicksave version {data.Version} in {source}");
        }

        if (string.IsNullOrWhiteSpace(data.SaveUid)) {
            data.SaveUid = null;
        } else if (!QuicksaveData.IsValidSaveUid(data.SaveUid)) {
            throw new InvalidDataException($"Quicksave has an invalid save UID: {source}");
        }

        if (string.IsNullOrWhiteSpace(data.Start.AreaSid)) {
            throw new InvalidDataException($"Quicksave missing start area SID: {source}");
        }

        if (string.IsNullOrWhiteSpace(data.SessionXml)) {
            throw new InvalidDataException($"Quicksave missing session snapshot: {source}");
        }

        return data;
    }
}
