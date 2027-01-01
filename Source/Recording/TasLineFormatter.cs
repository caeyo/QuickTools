using System.Globalization;
using System.Text;

namespace Celeste.Mod.QuickTools.Recording;

internal static class TasLineFormatter {
    // Shared across calls; safe because Celeste's update loop is single-threaded
    private static readonly StringBuilder SharedBuilder = new(64);

    // Everything after the frame count (e.g. ",L,J" or ",F,90,1"), or empty for a neutral frame
    internal static string FormatSuffix(
        IReadOnlyList<string> actions,
        float? featherAngle = null,
        float? featherMagnitude = null
    ) {
        SharedBuilder.Clear();
        AppendSuffix(SharedBuilder, actions, featherAngle, featherMagnitude);
        return SharedBuilder.ToString();
    }

    internal static string FormatLine(int frames, string suffix) {
        SharedBuilder.Clear();
        SharedBuilder.Append(frames);
        SharedBuilder.Append(suffix);
        return SharedBuilder.ToString();
    }

    private static void AppendSuffix(
        StringBuilder builder,
        IReadOnlyList<string> actions,
        float? featherAngle,
        float? featherMagnitude
    ) {
        foreach (string action in actions) {
            builder.Append(',').Append(action);
        }

        if (featherAngle is { } angle) {
            builder.Append(",F,").Append((int) angle);
            if (featherMagnitude is { } magnitude) {
                builder.Append(',').Append(magnitude.ToString("0.###", CultureInfo.InvariantCulture));
            }
        }
    }
}
