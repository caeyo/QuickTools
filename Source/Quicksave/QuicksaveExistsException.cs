namespace Celeste.Mod.QuickTools.Quicksave;

internal sealed class QuicksaveExistsException(string path)
    : IOException($"A quicksave named \"{Path.GetFileNameWithoutExtension(path)}\" already exists.");
