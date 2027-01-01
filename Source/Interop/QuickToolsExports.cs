using Celeste.Mod.QuickTools.Quicksave;
using Celeste.Mod.QuickTools.UI;
using MonoMod.ModInterop;
using TAS;

namespace Celeste.Mod.QuickTools.Interop;

[ModExportName("QuickTools")]
public static class QuickToolsExports {
    public static void LoadQuicksaveFromPath(string path) => QueueLoad(QuicksaveSerializer.Read(path), path);

    public static void LoadQuicksaveFromText(string text, string source) =>
        QueueLoad(QuicksaveSerializer.Parse(text, source), source);

    private static void QueueLoad(QuicksaveData data, string source) => Manager.AddMainThreadAction(() => {
        BrowserHandler.Instance?.Close();
        QuicksaveService.Load(data, source);
    });
}
