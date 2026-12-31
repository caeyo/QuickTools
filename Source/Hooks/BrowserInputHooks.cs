using Celeste.Mod.QuickTools.UI;
using Monocle;

namespace Celeste.Mod.QuickTools.Hooks;

internal static class BrowserInputHooks {
    private static readonly BrowserHotkeyBlocker HotkeyBlocker = new();

    public static void Apply() {
        On.Monocle.MInput.Update += OnMInputUpdate;
        On.Celeste.ScreenWipe.Update += OnScreenWipeUpdate;
    }

    public static void Unapply() {
        HotkeyBlocker.Detach();
        On.Celeste.ScreenWipe.Update -= OnScreenWipeUpdate;
        On.Monocle.MInput.Update -= OnMInputUpdate;
    }

    internal static void OnBrowserOpened() => HotkeyBlocker.Attach();

    internal static void OnBrowserClosed() => HotkeyBlocker.Detach();

    private static void OnMInputUpdate(On.Monocle.MInput.orig_Update orig) {
        orig();

        if (QuicksaveBrowserHandler.Instance is not { Visible: true } browser) {
            return;
        }

        if (Input.ESC.Pressed && !browser.TryCancelOnEscape()) {
            browser.Close();
        }

        ConsumeUnderlyingInput();
    }

    private static void ConsumeUnderlyingInput() {
        foreach (VirtualInput input in MInput.VirtualInputs) {
            if (input is VirtualButton button) {
                button.ConsumePress();
                button.ConsumeBuffer();
            }
        }

        MInput.Disabled = true;
        MInput.Active = false;
    }

    private static void OnScreenWipeUpdate(On.Celeste.ScreenWipe.orig_Update orig, ScreenWipe self, Scene scene) {
        if (QuicksaveBrowserHandler.Instance is { Visible: true }) {
            return;
        }

        orig(self, scene);
    }

    // Speedrun Tool disables hotkey invocation when TextInput.OnInput has subscribers
    // outside its allowlist (ImGuiHelper / BingoChat). Subscribing while the browser is
    // open blocks Save/Load etc. without depending on MInput.
    private sealed class BrowserHotkeyBlocker {
        private bool attached;

        public void Attach() {
            if (attached) {
                return;
            }

            TextInput.OnInput += OnTextInput;
            attached = true;
        }

        public void Detach() {
            if (!attached) {
                return;
            }

            TextInput.OnInput -= OnTextInput;
            attached = false;
        }

        private static void OnTextInput(char _) { }
    }
}
