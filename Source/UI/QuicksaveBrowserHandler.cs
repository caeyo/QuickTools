using Celeste.Mod.ImGuiHelper;
using Celeste.Mod.QuickTools.Module;
using Microsoft.Xna.Framework;

namespace Celeste.Mod.QuickTools.UI;

internal sealed class QuicksaveBrowserHandler : ImGuiHandler {
    internal static QuicksaveBrowserHandler? Instance { get; private set; }

    internal static void ClearInstance() => Instance = null;

    private readonly BrowserWindowChrome chrome;

    public QuicksaveBrowserHandler() {
        Instance = this;
        Visible = false;

        BrowserState state = new();
        QuicksaveBrowserCommands commands = new(state, Close);
        BrowserView view = new(state, commands);
        BrowserModals modals = new(state, commands);
        chrome = new BrowserWindowChrome(state, view, modals);
    }

    public override void Update(GameTime gameTime) {
        ButtonBinding openBrowser = QuickToolsModule.Settings.OpenBrowser;
        if (Visible || !openBrowser.Pressed) {
            return;
        }

        openBrowser.ConsumePress();
        openBrowser.ConsumeBuffer();
        Open();
    }

    public override void Render() {
        if (!Visible) {
            return;
        }

        chrome.Render();
    }

    private void Open() {
        chrome.Open();
        Visible = true;
    }

    public void Close() {
        if (!Visible) {
            return;
        }

        Visible = false;
        chrome.Close();
    }

    internal bool TryCancelOnEscape() => chrome.TryCancelOnEscape();
}
