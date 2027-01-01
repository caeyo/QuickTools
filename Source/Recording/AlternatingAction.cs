namespace Celeste.Mod.QuickTools.Recording;

internal class AlternatingAction(string first, string second) {
    private string current = "";

    public bool Active => current != "";

    public void Reset(string lastLine) =>
        current = lastLine.Contains(second) ? second : lastLine.Contains(first) ? first : "";

    public string Update(bool pressed, bool check) {
        if (pressed) {
            current = current == first ? second : first;
        } else if (!check) {
            current = "";
        } else if (current == "") {
            current = first;
        }

        return current;
    }
}
