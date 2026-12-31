using Celeste.Mod.ImGuiHelper;
using Celeste.Mod.QuickTools.Module;
using Microsoft.Xna.Framework;

namespace Celeste.Mod.QuickTools.UI;

internal sealed class QuicksaveBrowserHandler : ImGuiHandler {
    internal static QuicksaveBrowserHandler? Instance { get; private set; }

    internal static void ClearInstance() => Instance = null;

    private readonly BrowserProfile profile = BrowserProfile.Quicksave;
    private readonly BrowserWindowChrome chrome;

    public QuicksaveBrowserHandler() {
        Instance = this;
        Visible = false;

        BrowserState state = new(profile);
        BrowserView view = null!;
        QuicksaveBrowserCommands commands = new(
            profile,
            state,
            Close,
            entry => view.QueueActivate(entry)
        );
        view = new BrowserView(profile, state, commands);
        BrowserModals modals = new(profile, state, commands);
        chrome = new BrowserWindowChrome(profile, state, view, modals);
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
