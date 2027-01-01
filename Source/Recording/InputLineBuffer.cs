namespace Celeste.Mod.QuickTools.Recording;

internal class InputLineBuffer {
    private readonly List<string> lines = [];
    private string actions = "";
    private int frames;

    public void PushFrame(string nextActions) {
        if (nextActions != actions) {
            Flush();
            actions = nextActions;
        }

        frames++;
    }

    public void Clear() {
        lines.Clear();
        frames = 0;
    }

    public void Seed(IReadOnlyList<string> seededLines) {
        Clear();
        lines.AddRange(seededLines);
    }

    public List<string> Snapshot() => frames > 0 ? [.. lines, $"{frames}{actions}"] : [.. lines];

    private void Flush() {
        if (frames > 0) {
            lines.Add($"{frames}{actions}");
        }

        frames = 0;
    }
}
