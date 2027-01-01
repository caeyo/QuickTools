using Celeste.Mod.QuickTools.Playback;
using Monocle;

namespace Celeste.Mod.QuickTools.Hooks;

internal static class PlaybackHooks {
    public static void Apply() {
        On.Monocle.Engine.Update += OnEngineUpdate;
        On.Celeste.RunThread.Start += QuicksavePlayback.OnRunThreadStart;
    }

    public static void Unapply() {
        On.Celeste.RunThread.Start -= QuicksavePlayback.OnRunThreadStart;
        On.Monocle.Engine.Update -= OnEngineUpdate;
        QuicksavePlayback.Reset();
    }

    private static void OnEngineUpdate(
        On.Monocle.Engine.orig_Update orig,
        Engine engine,
        Microsoft.Xna.Framework.GameTime gameTime
    ) {
        orig(engine, gameTime);
        QuicksavePlayback.OnEngineUpdate();
    }
}
