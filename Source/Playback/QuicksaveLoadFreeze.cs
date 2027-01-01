using Celeste.Mod.QuickTools.Quicksave;
using Monocle;

namespace Celeste.Mod.QuickTools.Playback;

internal static class QuicksaveLoadFreeze {
    private static VirtualInput[] UnfreezeInputs => [
        Input.Dash,
        Input.Jump,
        Input.Grab,
        Input.MoveX,
        Input.MoveY,
        Input.Aim,
        Input.Pause,
        Input.CrouchDash,
        Input.MenuLeft,
        Input.MenuRight,
        Input.MenuUp,
        Input.MenuDown,
        Input.MenuConfirm,
        Input.MenuCancel,
    ];

    private static float timeActive;
    private static float rawTimeActive;

    public static bool IsWaiting { get; private set; }

    public static void Begin() {
        IsWaiting = true;
        timeActive = Engine.Scene.TimeActive;
        rawTimeActive = Engine.Scene.RawTimeActive;
        Logger.Info(QuicksaveConstants.LogTag, "Waiting for input after quicksave playback.");
    }

    public static void Cancel() {
        IsWaiting = false;
    }

    public static void OnLevelUpdate(On.Celeste.Level.orig_Update orig, Level level) {
        if (!IsWaiting) {
            orig(level);
            return;
        }

        level.Wipe?.Update(level);
        level.HiresSnow?.Update(level);
        level.Foreground.Update(level);
        level.Background.Update(level);
    }

    public static void OnAfterInputUpdate() {
        if (!IsWaiting || Engine.Scene is not Level) {
            return;
        }

        foreach (VirtualInput t in UnfreezeInputs) {
            if (IsActive(t)) {
                Cancel();
                Engine.Scene.TimeActive = timeActive;
                Engine.Scene.RawTimeActive = rawTimeActive;
                Logger.Info(QuicksaveConstants.LogTag, "Resumed after input.");
                return;
            }
        }
    }

    private static bool IsActive(VirtualInput input) {
        return input switch {
            VirtualButton button => button.Pressed || button.Check,
            VirtualIntegerAxis axis => axis.turned || axis.Value != 0,
            VirtualJoystick stick => stick.hTurned || stick.vTurned
                || stick.Value != Microsoft.Xna.Framework.Vector2.Zero,
            VirtualAxis axis => axis.Value != 0,
            _ => false,
        };
    }
}
