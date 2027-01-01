using Celeste.Mod.QuickTools.Quicksave;

namespace Celeste.Mod.QuickTools.UI;

internal enum BrowserEntryKind {
    Folder,
    File,
}

internal readonly record struct BrowserEntry(
    string Name,
    string FullPath,
    BrowserEntryKind Kind
);

internal readonly record struct BrowserBreadcrumb(
    string Label,
    string AbsolutePath
);

internal static class BrowserNavigation {
    public static List<BrowserEntry> ListDirectory(string absolutePath) {
        absolutePath = Path.GetFullPath(absolutePath);

        List<BrowserEntry> entries = [];

        foreach (string directory in Directory.GetDirectories(absolutePath)) {
            string name = Path.GetFileName(directory);
            if (ShouldHideName(name)) {
                continue;
            }

            entries.Add(new BrowserEntry(name, directory, BrowserEntryKind.Folder));
        }

        foreach (string file in Directory.GetFiles(absolutePath, $"*{QuicksaveConstants.Extension}")) {
            string name = Path.GetFileName(file);
            entries.Add(new BrowserEntry(name, file, BrowserEntryKind.File));
        }

        entries.Sort(static (left, right) => {
            int kindCompare = left.Kind.CompareTo(right.Kind);
            return kindCompare != 0
                ? kindCompare
                : string.Compare(left.Name, right.Name, StringComparison.OrdinalIgnoreCase);
        });

        return entries;
    }

    public static List<BrowserBreadcrumb> GetBreadcrumbs(string currentPath) {
        currentPath = Path.GetFullPath(currentPath);
        string root = QuicksaveStore.RootPath;

        List<BrowserBreadcrumb> breadcrumbs = [new(QuicksaveConstants.RootFolderName, root)];

        if (QuicksaveStore.IsRoot(currentPath)) {
            return breadcrumbs;
        }

        string relative = Path.GetRelativePath(root, currentPath);
        string accumulated = root;

        foreach (string segment in relative.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)) {
            if (string.IsNullOrEmpty(segment)) {
                continue;
            }

            accumulated = Path.Combine(accumulated, segment);
            breadcrumbs.Add(new BrowserBreadcrumb(segment, accumulated));
        }

        return breadcrumbs;
    }

    public static string DefaultSaveName() => DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");

    private static bool ShouldHideName(string name) => name.StartsWith('.');

    public static string GetDisplayName(BrowserEntry entry) {
        if (entry.Kind == BrowserEntryKind.Folder) {
            return entry.Name;
        }

        return Path.GetFileNameWithoutExtension(entry.Name);
    }
}
