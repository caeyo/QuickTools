using Celeste.Mod.ImGuiHelper;
using Celeste.Mod.QuickTools.Hooks;
using Celeste.Mod.QuickTools.Interop;
using Celeste.Mod.QuickTools.Quicksave;
using Celeste.Mod.QuickTools.UI;
using MonoMod.ModInterop;

namespace Celeste.Mod.QuickTools.Module;

public class QuickToolsModule : EverestModule {
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    public static QuickToolsModule Instance { get; private set; }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public override Type SettingsType => typeof(QuickToolsSettings);
    public static QuickToolsSettings Settings => (QuickToolsSettings) Instance._Settings;

    public override Type SaveDataType => typeof(QuickToolsSaveData);
    public static QuickToolsSaveData SaveData => (QuickToolsSaveData) Instance._SaveData;

    private QuicksaveBrowserHandler? browserHandler;

    public QuickToolsModule() {
        Instance = this;
#if DEBUG
        Logger.SetLogLevel(QuicksaveConstants.LogTag, LogLevel.Verbose);
#else
        Logger.SetLogLevel(QuicksaveConstants.LogTag, LogLevel.Info);
#endif
    }

    public override void Initialize() {
        typeof(CelesteTasImports).ModInterop();
        typeof(QuickToolsInterop).ModInterop();
        QuickToolsInterop.InitExports();
    }

    public override void Load() {
        typeof(SpeedrunToolSaveLoadImports).ModInterop();

        LevelLoadHooks.Apply();
        BrowserInputHooks.Apply();
        RecordingHooks.Apply();
        PlaybackHooks.Apply();
        LoadFreezeHooks.Apply();
        SpeedrunToolSaveLoadImports.Apply();

        browserHandler = new QuicksaveBrowserHandler();
        if (!ImGuiManager.Handlers.OfType<QuicksaveBrowserHandler>().Any()) {
            ImGuiManager.Handlers.Add(browserHandler);
        }
    }

    public override void Unload() {
        if (browserHandler != null) {
            browserHandler.Close();
            ImGuiManager.Handlers.Remove(browserHandler);
            QuicksaveBrowserHandler.ClearInstance();
            browserHandler = null;
        }

        LoadFreezeHooks.Unapply();
        PlaybackHooks.Unapply();
        RecordingHooks.Unapply();
        BrowserInputHooks.Unapply();
        SpeedrunToolSaveLoadImports.Unapply();
        LevelLoadHooks.Unapply();
    }
}
