using Celeste.Mod.QuickTools.Quicksave;
using ImGuiNET;

namespace Celeste.Mod.QuickTools.UI;

internal sealed class BrowserView(
    BrowserState state,
    BrowserCommands commands
) {
    private const string DragPayloadType = "QS_FILE";

    private string? dragSourcePath;

    // Activating navigates or closes the browser, which would invalidate cached ids mid-render
    private BrowserEntry? pendingActivation;

    private static float InlineEditAreaHeight =>
        ImGui.GetFrameHeightWithSpacing() + ImGui.GetStyle().ItemSpacing.Y;

    public void ResetTransient() {
        dragSourcePath = null;
        pendingActivation = null;
    }

    public void RenderBreadcrumbs() {
        for (int i = 0; i < state.Breadcrumbs.Count; i++) {
            if (i > 0) {
                ImGui.SameLine();
                ImGui.TextUnformatted(" / ");
                ImGui.SameLine();
            }

            BrowserBreadcrumb crumb = state.Breadcrumbs[i];
            if (ImGui.SmallButton(state.BreadcrumbButtonIds[i])) {
                state.NavigateTo(crumb.AbsolutePath);
            }

            RenderDirectoryDropTarget(crumb.AbsolutePath);
        }
    }

    public void RenderEntryList() {
        float listHeight = -(InlineEditAreaHeight + ImGui.GetStyle().ItemSpacing.Y);

        if (!ImGui.BeginChild("QuicksaveEntryList", new System.Numerics.Vector2(0, listHeight))) {
            ImGui.EndChild();
            return;
        }

        if (state.Entries.Count == 0) {
            ImGui.TextUnformatted(Dialog.Clean("quicktools_browser_empty"));
        }

        for (int i = 0; i < state.Entries.Count; i++) {
            BrowserEntry entry = state.Entries[i];
            bool selected = i == state.SelectedIndex;

            if (ImGui.Selectable(state.EntrySelectableIds[i], selected, ImGuiSelectableFlags.AllowDoubleClick)) {
                state.SelectedIndex = i;

                if (ImGui.IsMouseDoubleClicked(ImGuiMouseButton.Left)) {
                    pendingActivation = entry;
                }
            }

            if (ImGui.IsItemClicked(ImGuiMouseButton.Right)) {
                state.SelectedIndex = i;
            }

            string popupId = state.EntryPopupIds[i];
            ImGui.OpenPopupOnItemClick(popupId, ImGuiPopupFlags.MouseButtonRight);
            RenderEntryContextMenu(entry, popupId);

            if (entry.Kind == BrowserEntryKind.File) {
                RenderFileDragSource(entry);
            }

            if (entry.Kind == BrowserEntryKind.Folder) {
                RenderDirectoryDropTarget(entry.FullPath);
            }

            if (selected
                && state.SelectedIndex == i
                && ImGui.IsWindowFocused()) {
                ImGui.SetScrollHereY(0.5f);
            }
        }

        RenderEmptySpaceContextMenu();
        ImGui.EndChild();
    }

    public void RenderInlineEditArea() {
        ImGui.BeginChild(
            "QuicksaveInlineEdit",
            new System.Numerics.Vector2(0, InlineEditAreaHeight),
            ImGuiChildFlags.None,
            ImGuiWindowFlags.NoScrollbar
        );

        if (state.EditMode != InlineEditMode.None) {
            RenderInlineEditFields();
        }

        ImGui.EndChild();
    }

    private void RenderInlineEditFields() {
        string prompt = state.EditMode switch {
            InlineEditMode.Saving => Dialog.Clean("quicktools_browser_prompt_save"),
            InlineEditMode.SavingTo => Dialog.Clean("quicktools_browser_prompt_saveto"),
            InlineEditMode.RenamingFile => Dialog.Clean("quicktools_browser_prompt_renamefile"),
            InlineEditMode.RenamingFolder => Dialog.Clean("quicktools_browser_prompt_renamefolder"),
            InlineEditMode.CreatingFolder => Dialog.Clean("quicktools_browser_prompt_newfolder"),
            _ => Dialog.Clean("quicktools_browser_prompt_name"),
        };

        ImGui.AlignTextToFramePadding();

        ImGui.TextUnformatted(prompt);
        ImGui.SameLine();

        if (state.FocusEditField) {
            ImGui.SetKeyboardFocusHere();
            state.FocusEditField = false;
        }

        ImGui.SetNextItemWidth(-1);
        if (ImGui.InputText("##inline_edit", ref state.EditBuffer, 256, ImGuiInputTextFlags.EnterReturnsTrue)) {
            commands.ConfirmInlineEdit();
        }
    }

    public void ClearCancelledDragSource() {
        if (dragSourcePath == null || ImGui.IsMouseDown(ImGuiMouseButton.Left)) {
            return;
        }

        dragSourcePath = null;
    }

    public void FlushPendingActivation() {
        if (pendingActivation is not { } entry) {
            return;
        }

        pendingActivation = null;
        commands.ActivateEntry(entry);
    }

    private void RenderEmptySpaceContextMenu() {
        if (!ImGui.BeginPopupContextWindow(
                "empty_ctx",
                ImGuiPopupFlags.NoOpenOverItems | ImGuiPopupFlags.MouseButtonRight
            )) {
            return;
        }

        if (QuicksaveService.CanSave && ImGui.MenuItem(Dialog.Clean("quicktools_browser_save"))) {
            state.RequestInlineEdit(InlineEditMode.Saving, BrowserNavigation.DefaultSaveName());
        }

        if (ImGui.MenuItem(Dialog.Clean("quicktools_browser_newfolder"))) {
            state.RequestInlineEdit(InlineEditMode.CreatingFolder, Dialog.Clean("quicktools_browser_newfolder"));
        }

        ImGui.EndPopup();
    }

    private void RenderEntryContextMenu(BrowserEntry entry, string popupId) {
        if (!ImGui.BeginPopup(popupId)) {
            return;
        }

        if (entry.Kind == BrowserEntryKind.File) {
            RenderFileMenuItems(entry);
        } else {
            RenderFolderMenuItems(entry);
        }

        ImGui.EndPopup();
    }

    private void RenderFileMenuItems(BrowserEntry entry) {
        if (ImGui.MenuItem(Dialog.Clean("quicktools_browser_load"))) {
            pendingActivation = entry;
        }

        if (ImGui.MenuItem(Dialog.Clean("quicktools_browser_rename"))) {
            state.RequestInlineEdit(
                InlineEditMode.RenamingFile,
                BrowserNavigation.GetDisplayName(entry),
                entry.FullPath
            );
        }

        if (ImGui.MenuItem(Dialog.Clean("quicktools_browser_delete"))) {
            state.BeginDelete(entry.FullPath, BrowserNavigation.GetDisplayName(entry));
        }
    }

    private void RenderFolderMenuItems(BrowserEntry entry) {
        if (QuicksaveService.CanSave && ImGui.MenuItem(Dialog.Clean("quicktools_browser_saveto"))) {
            state.RequestInlineEdit(
                InlineEditMode.SavingTo,
                BrowserNavigation.DefaultSaveName(),
                entry.FullPath
            );
        }

        if (ImGui.MenuItem(Dialog.Clean("quicktools_browser_rename"))) {
            state.RequestInlineEdit(
                InlineEditMode.RenamingFolder,
                BrowserNavigation.GetDisplayName(entry),
                entry.FullPath
            );
        }

        if (ImGui.MenuItem(Dialog.Clean("quicktools_browser_delete"))) {
            state.BeginDelete(entry.FullPath, BrowserNavigation.GetDisplayName(entry));
        }
    }

    private void RenderFileDragSource(BrowserEntry entry) {
        if (!ImGui.BeginDragDropSource()) {
            return;
        }

        dragSourcePath = entry.FullPath;
        ImGui.SetDragDropPayload(DragPayloadType, IntPtr.Zero, 0);
        ImGui.TextUnformatted(
            Dialog.Clean("quicktools_browser_move").Replace("((name))", BrowserNavigation.GetDisplayName(entry))
        );
        ImGui.EndDragDropSource();
    }

    private void RenderDirectoryDropTarget(string targetDirectory) {
        if (!ImGui.BeginDragDropTarget()) {
            return;
        }

        ImGui.AcceptDragDropPayload(DragPayloadType);

        if (dragSourcePath != null && ImGui.IsMouseReleased(ImGuiMouseButton.Left)) {
            commands.TryMoveFile(dragSourcePath, targetDirectory);
            dragSourcePath = null;
        }

        ImGui.EndDragDropTarget();
    }
}
