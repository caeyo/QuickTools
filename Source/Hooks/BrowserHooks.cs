using Celeste.Mod.QuickTools.UI;
using Monocle;
using MonoMod.Cil;

namespace Celeste.Mod.QuickTools.Hooks;

internal static class BrowserHooks {
    private static readonly BrowserHotkeyBlocker HotkeyBlocker = new();

    public static void Apply() {
        IL.Monocle.Engine.Update += SuspendUpdateWhileOpen;
    }

    public static void Unapply() {
        HotkeyBlocker.Detach();
        IL.Monocle.Engine.Update -= SuspendUpdateWhileOpen;
    }

    internal static void OnBrowserOpened() => HotkeyBlocker.Attach();

    internal static void OnBrowserClosed() => HotkeyBlocker.Detach();

    internal static void OnAfterInputUpdate() {
        if (BrowserHandler.Instance is not { Visible: true } browser
            || !Input.ESC.Pressed
            || browser.TryCancelOnEscape()) {
            return;
        }

        browser.Close();
        Input.ESC.ConsumePress();
        Input.Pause.ConsumePress();
    }

    private static void SuspendUpdateWhileOpen(ILContext il) {
        ILCursor cursor = new(il);
        cursor.GotoNext(MoveType.After, instr => instr.MatchCall(typeof(MInput), nameof(MInput.Update)));

        ILLabel resume = cursor.DefineLabel();
        cursor.EmitDelegate(IsBrowserOpen);
        cursor.EmitBrfalse(resume);
        cursor.EmitRet();
        cursor.MarkLabel(resume);
    }

    internal static bool IsBrowserOpen() => BrowserHandler.Instance is { Visible: true };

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
