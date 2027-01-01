using Monocle;

namespace Celeste.Mod.QuickTools.Recording;

internal class TasActionsMapper {
    private readonly AlternatingAction jump = new(",J", ",K");
    private readonly AlternatingAction dash = new(",X", ",C");
    private readonly AlternatingAction crouchDash = new(",Z", ",V");

    public void Reset(string lastLine = "") {
        jump.Reset(lastLine);
        dash.Reset(lastLine);
        crouchDash.Reset(lastLine);
    }

    public string Sample(Level level, Player? player) {
        bool menu = IsMenuContext(level);
        bool analog = MovementInputSampler.UsesAnalogMovement(player);
        string actions = analog ? "" : MovementInputSampler.CardinalDirections(level);

        if (!menu) {
            actions += jump.Update(RawPressed(Input.Jump), Input.Jump.Check);
            actions += DashActions();
            actions += Input.Talk.Check && !actions.Contains(",X") ? ",N" : "";
            actions += Input.GrabCheck ? ",G" : "";
        }

        if (Input.Pause.Pressed || Input.Pause.Check || Input.ESC.Pressed
            || (level.Paused && Input.MenuCancel.Pressed)) {
            actions += ",S";
        }

        if (Input.QuickRestart.Pressed) {
            actions += ",Q";
        }

        bool confirm = Input.MenuConfirm.Pressed || (!level.Paused && Input.MenuCancel.Pressed);
        if (menu && confirm && ShouldRecordConfirm(level)) {
            actions += ",O";
        }

        return analog ? actions + MovementInputSampler.AnalogMovement() : actions;
    }

    private string DashActions() {
        bool pressed = RawPressed(Input.Dash);
        bool check = Input.Dash.Check;

        if (Settings.Instance.CrouchDashMode == CrouchDashModes.Hold) {
            bool crouch = pressed ? Input.CrouchDash.Check : crouchDash.Active;
            return dash.Update(pressed && !crouch, check && !crouch, !Input.Talk.Check)
                + crouchDash.Update(pressed && crouch, check && crouch);
        }

        return dash.Update(pressed, check, !Input.Talk.Check)
            + crouchDash.Update(RawPressed(Input.CrouchDash), Input.CrouchDash.Check);
    }

    private static bool ShouldRecordConfirm(Level level) {
        // Dialogue / other non-pause menus: always record confirm.
        if (!level.Paused) {
            return true;
        }

        // Main pause only: Resume / Skip Cutscene
        return level.PauseMainMenuOpen
            && level.Entities.FindFirst<TextMenu>()?.Current is TextMenu.Button button
            && (button.Label == Dialog.Clean("menu_pause_resume")
                || button.Label == Dialog.Clean("menu_pause_skip_cutscene"));
    }

    private static bool IsMenuContext(Level level) =>
        level.Paused || level.Tracker.GetEntity<Textbox>() != null;

    private static bool RawPressed(VirtualButton button) =>
        button.Binding.Pressed(button.GamepadIndex, button.Threshold);
}
