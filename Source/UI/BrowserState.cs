using Celeste.Mod.QuickTools.Quicksave;

namespace Celeste.Mod.QuickTools.UI;

internal enum InlineEditMode {
    None,
    Saving,
    SavingTo,
    RenamingFile,
    RenamingFolder,
    CreatingFolder,
}

internal readonly record struct PendingInlineEditRequest(
    InlineEditMode Mode,
    string DefaultText,
    string? TargetPath
);

internal sealed class BrowserState {
    public string CurrentDirectory { get; private set; } = QuicksaveStore.RootPath;

    public List<BrowserEntry> Entries { get; } = [];

    public List<string> EntrySelectableIds { get; } = [];
    public List<string> EntryPopupIds { get; } = [];

    public List<BrowserBreadcrumb> Breadcrumbs { get; } = [];

    public List<string> BreadcrumbButtonIds { get; } = [];

    public int SelectedIndex { get; set; } = -1;

    public InlineEditMode EditMode { get; private set; }

    public string EditBuffer = "";

    public string? EditTargetPath { get; private set; }

    public string? PendingDeletePath { get; private set; }

    public string? PendingDeleteLabel { get; private set; }

    public bool ShowDeleteModal { get; private set; }

    public Action? PendingOverwrite { get; private set; }

    public string? OverwriteMessage { get; private set; }

    public bool ShowOverwriteModal { get; private set; }

    public string? ErrorMessage { get; private set; }

    public bool ShowErrorModal { get; private set; }

    public bool FocusWindow { get; set; }

    public bool FocusEditField { get; set; }

    private PendingInlineEditRequest? PendingInlineEdit { get; set; }

    public void RefreshEntries() {
        Entries.Clear();
        Entries.AddRange(BrowserNavigation.ListDirectory(CurrentDirectory));
        RebuildEntryIds();
        ClampSelection();
    }

    public void NavigateTo(string absolutePath) {
        CurrentDirectory = Path.GetFullPath(absolutePath);
        RebuildBreadcrumbs();
        RefreshEntries();
        SelectedIndex = Entries.Count > 0 ? 0 : -1;
        CancelInlineEdit();
    }

    public void RequestInlineEdit(InlineEditMode mode, string defaultText, string? targetPath = null) {
        PendingInlineEdit = new PendingInlineEditRequest(mode, defaultText, targetPath);
    }

    public void ApplyPendingInlineEdit() {
        if (PendingInlineEdit is not { } pending) {
            return;
        }

        PendingInlineEdit = null;
        BeginInlineEdit(pending.Mode, pending.DefaultText, pending.TargetPath);
    }

    private void BeginInlineEdit(InlineEditMode mode, string defaultText, string? targetPath = null) {
        EditMode = mode;
        EditBuffer = defaultText;
        EditTargetPath = targetPath;
        FocusEditField = true;
    }

    public void CancelInlineEdit() {
        EditMode = InlineEditMode.None;
        EditBuffer = "";
        EditTargetPath = null;
        FocusEditField = false;
        PendingInlineEdit = null;
    }

    public void BeginDelete(string path, string label) {
        PendingDeletePath = path;
        PendingDeleteLabel = label;
        ShowDeleteModal = true;
    }

    public void CancelDelete() {
        PendingDeletePath = null;
        PendingDeleteLabel = null;
        ShowDeleteModal = false;
    }

    public void BeginOverwrite(string message, Action overwrite) {
        PendingOverwrite = overwrite;
        OverwriteMessage = message;
        ShowOverwriteModal = true;
    }

    public void CancelOverwrite() {
        PendingOverwrite = null;
        OverwriteMessage = null;
        ShowOverwriteModal = false;
    }

    public void ShowError(string message) {
        ErrorMessage = message;
        ShowErrorModal = true;
    }

    public void ClearError() {
        ErrorMessage = null;
        ShowErrorModal = false;
    }

    public void ResetTransient() {
        CancelInlineEdit();
        CancelDelete();
        CancelOverwrite();
        ClearError();
        FocusWindow = false;
        FocusEditField = false;
    }

    private void RebuildBreadcrumbs() {
        Breadcrumbs.Clear();
        BreadcrumbButtonIds.Clear();
        Breadcrumbs.AddRange(BrowserNavigation.GetBreadcrumbs(CurrentDirectory));
        for (int i = 0; i < Breadcrumbs.Count; i++) {
            BreadcrumbButtonIds.Add($"{Breadcrumbs[i].Label}##crumb{i}");
        }
    }

    private void RebuildEntryIds() {
        EntrySelectableIds.Clear();
        EntryPopupIds.Clear();

        for (int i = 0; i < Entries.Count; i++) {
            BrowserEntry entry = Entries[i];
            string label = entry.Kind == BrowserEntryKind.Folder
                ? $"{entry.Name}/"
                : BrowserNavigation.GetDisplayName(entry);
            EntrySelectableIds.Add($"{label}##entry{i}");
            EntryPopupIds.Add(entry.Kind == BrowserEntryKind.Folder ? $"folder_ctx_{i}" : $"file_ctx_{i}");
        }
    }

    private void ClampSelection() {
        SelectedIndex = Entries.Count == 0 ? -1 : Math.Clamp(SelectedIndex, 0, Entries.Count - 1);
    }
}
