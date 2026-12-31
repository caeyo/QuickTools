namespace Celeste.Mod.QuickTools.Quicksave;

// The Quicksaves folder on disk. Every path coming in is checked to be inside it.
internal static class QuicksaveStore {
    public static string RootPath { get; } = TrimSeparators(
        Path.GetFullPath(Path.Combine(Everest.PathGame, QuicksaveConstants.RootFolderName))
    );

    public static string TempDirectory => Path.Combine(RootPath, QuicksaveConstants.TempFolderName);

    public static bool IsRoot(string path) =>
        TrimSeparators(Path.GetFullPath(path)).Equals(RootPath, StringComparison.OrdinalIgnoreCase);

    public static string ResolveDirectory(string directory) => ResolveInsideRoot(directory, nameof(directory));

    public static string ResolveExistingFile(string path) {
        string fullPath = ResolveInsideRoot(path, nameof(path));
        RequireQuicksaveExtension(fullPath, nameof(path));

        if (!File.Exists(fullPath)) {
            throw new FileNotFoundException($"Quicksave file not found: {path}");
        }

        return fullPath;
    }

    public static void Move(string sourcePath, string targetDirectory) {
        string source = ResolveExistingFile(sourcePath);
        string target = ResolveDirectory(targetDirectory);
        Directory.CreateDirectory(target);

        string destination = Path.Combine(target, Path.GetFileName(source));
        ThrowIfFileExists(destination);
        File.Move(source, destination);
    }

    public static void Rename(string path, string newName) {
        if (string.IsNullOrWhiteSpace(newName)) {
            throw new ArgumentException("New name must not be empty.", nameof(newName));
        }

        ValidateName(newName, nameof(newName));

        string fullPath = ResolveInsideRoot(path, nameof(path));
        string parent = Path.GetDirectoryName(fullPath)!;

        if (File.Exists(fullPath)) {
            string destination = Path.Combine(parent, EnsureExtension(newName));
            ThrowIfFileExists(destination);
            File.Move(fullPath, destination);
        } else if (Directory.Exists(fullPath)) {
            string destination = Path.Combine(parent, newName);
            ThrowIfFolderExists(destination);
            Directory.Move(fullPath, destination);
        } else {
            throw new FileNotFoundException($"Quicksave path not found: {path}");
        }
    }

    public static void Delete(string path) {
        string fullPath = ResolveInsideRoot(path, nameof(path));

        if (File.Exists(fullPath)) {
            RequireQuicksaveExtension(fullPath, nameof(path));
            File.Delete(fullPath);
        } else if (Directory.Exists(fullPath)) {
            RequireDeletableFolder(fullPath);
            Directory.Delete(fullPath, recursive: true);
        } else {
            throw new FileNotFoundException($"Quicksave path not found: {path}");
        }
    }

    public static void CreateFolder(string parentDirectory, string folderName) {
        if (string.IsNullOrWhiteSpace(folderName)) {
            throw new ArgumentException("Folder name must not be empty.", nameof(folderName));
        }

        ValidateName(folderName, nameof(folderName));
        if (folderName.StartsWith('.')) {
            throw new ArgumentException("Folder name must not start with '.'.", nameof(folderName));
        }

        string fullPath = Path.Combine(ResolveDirectory(parentDirectory), folderName);
        ThrowIfFolderExists(fullPath);
        Directory.CreateDirectory(fullPath);
    }

    public static string EnsureExtension(string fileName) =>
        HasQuicksaveExtension(fileName) ? fileName : fileName + QuicksaveConstants.Extension;

    private static bool HasQuicksaveExtension(string path) =>
        path.EndsWith(QuicksaveConstants.Extension, StringComparison.OrdinalIgnoreCase);

    private static string TrimSeparators(string path) =>
        path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

    private static string ResolveInsideRoot(string path, string paramName) {
        string fullPath = TrimSeparators(Path.GetFullPath(path));
        if (!IsRoot(fullPath)
            && !fullPath.StartsWith(RootPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) {
            throw new ArgumentException("Path must stay within the Quicksaves folder.", paramName);
        }

        return fullPath;
    }

    private static void RequireQuicksaveExtension(string path, string paramName) {
        if (!HasQuicksaveExtension(path)) {
            throw new ArgumentException("Quicksave path must point to a .qs file.", paramName);
        }
    }

    private static void RequireDeletableFolder(string fullPath) {
        if (IsRoot(fullPath)) {
            throw new InvalidOperationException("The Quicksaves root folder cannot be deleted.");
        }

        string folderName = Path.GetFileName(fullPath);
        if (folderName.StartsWith('.')) {
            throw new InvalidOperationException($"The folder '{folderName}' cannot be deleted.");
        }
    }

    private static void ValidateName(string name, string paramName) {
        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) {
            throw new ArgumentException("Name contains invalid characters.", paramName);
        }

        if (name.Contains(Path.DirectorySeparatorChar) || name.Contains(Path.AltDirectorySeparatorChar)) {
            throw new ArgumentException("Name must not contain path separators.", paramName);
        }

        if (name is "." or "..") {
            throw new ArgumentException("Name must not be '.' or '..'.", paramName);
        }
    }

    private static void ThrowIfFileExists(string path) {
        if (File.Exists(path)) {
            throw new IOException($"A quicksave already exists at '{path}'.");
        }
    }

    private static void ThrowIfFolderExists(string path) {
        if (Directory.Exists(path)) {
            throw new IOException($"A quicksave folder already exists at '{path}'.");
        }
    }
}
