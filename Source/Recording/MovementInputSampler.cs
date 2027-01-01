using System.Globalization;
using Microsoft.Xna.Framework;
using Monocle;

namespace Celeste.Mod.QuickTools.Recording;

internal static class MovementInputSampler {
    // Cardinal snap tolerances from Celeste.Input.GetAimVector
    private const float AimSnapWide = MathF.PI / 8f; // 22.5°
    private const float AimSnapSkew = MathF.PI / 36f; // 5° — subtracted when angle < 0

    internal static bool UsesAnalogMovement(Player? player) =>
        player is { Dead: false, StateMachine.State: Player.StSwim or Player.StStarFly }
        && !IsDigital(Input.Feather.Value);

    private static bool IsDigital(Vector2 value) =>
        value.X is -1f or 0f or 1f && value.Y is -1f or 0f or 1f;

    internal static string CardinalDirections(Level level) {
        if (level.Paused) {
            return (Input.MenuLeft.Check ? ",L" : "")
                + (Input.MenuRight.Check ? ",R" : "")
                + (Input.MenuUp.Check ? ",U" : "")
                + (Input.MenuDown.Check ? ",D" : "");
        }

        Vector2 aim = SnapHeldAim(Input.Aim.Value);
        int moveX = Input.MoveX.Value;
        int moveY = Input.MoveY.Value;

        return Direction(moveX < 0, aim.X < 0f, "L")
            + Direction(moveX > 0, aim.X > 0f, "R")
            + Direction(moveY < 0, aim.Y < 0f, "U")
            + Direction(moveY > 0, aim.Y > 0f, "D");
    }

    // Lifted from Celeste.Input.GetAimVector
    private static Vector2 SnapHeldAim(Vector2 value) {
        if (value == Vector2.Zero) {
            return Vector2.Zero;
        }

        float angle = value.Angle();
        float snap = angle < 0f ? AimSnapWide - AimSnapSkew : AimSnapWide;

        if (Calc.AbsAngleDiff(angle, 0f) < snap) {
            return new Vector2(1f, 0f);
        }

        if (Calc.AbsAngleDiff(angle, MathF.PI) < snap) {
            return new Vector2(-1f, 0f);
        }

        if (Calc.AbsAngleDiff(angle, -MathF.PI / 2f) < snap) {
            return new Vector2(0f, -1f);
        }

        if (Calc.AbsAngleDiff(angle, MathF.PI / 2f) < snap) {
            return new Vector2(0f, 1f);
        }

        return new Vector2(Math.Sign(value.X), Math.Sign(value.Y)).SafeNormalize();
    }

    private static string Direction(bool move, bool aim, string direction) => (move, aim) switch {
        (true, true) => $",{direction}",
        (true, false) => $",M{direction}",
        (false, true) => $",A{direction}",
        _ => "",
    };

    internal static string AnalogMovement() {
        Vector2 feather = Input.Feather.Value;
        float angle = MathHelper.ToDegrees(MathF.Atan2(feather.X, -feather.Y));
        if (angle < 0f) {
            angle += 360f;
        }

        float magnitude = MathHelper.Clamp(feather.Length(), 0f, 1f);
        return string.Create(CultureInfo.InvariantCulture, $",F,{(int) MathF.Round(angle)},{magnitude:0.###}");
    }
}
