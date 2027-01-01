using Celeste.Mod.QuickTools.Quicksave;

namespace Celeste.Mod.QuickTools.UI;

internal sealed class BrowserCommands(
    BrowserState state,
    Action closeBrowser
) {
    public void TryMoveFile(string sourcePath, string targetDirectory) {
        try {
            string sourceDirectory = Path.GetDirectoryName(Path.GetFullPath(sourcePath))!;
            string target = Path.GetFullPath(targetDirectory);

            if (sourceDirectory.Equals(target, StringComparison.OrdinalIgnoreCase)) {
                return;
            }

            QuicksaveStore.Move(sourcePath, target);
            state.RefreshEntries();
        } catch (IOException ex) {
            state.ShowConflict(ex.Message);
        } catch (Exception ex) {
            Logger.Warn(QuicksaveConstants.LogTag, $"Failed to move quicksave: {ex.Message}");
        }
    }

    public void ActivateEntry(BrowserEntry entry) {
        if (entry.Kind == BrowserEntryKind.Folder) {
            state.NavigateTo(entry.FullPath);
            return;
        }

        closeBrowser();
        QuicksaveService.LoadQuicksave(entry.FullPath);
    }

    public void ConfirmInlineEdit() {
        string name = state.EditBuffer.Trim();
        if (name.Length == 0) {
            return;
        }

        try {
            switch (state.EditMode) {
                case InlineEditMode.Saving:
                    QuicksaveService.SaveQuicksave(name, state.CurrentDirectory);
                    break;

                case InlineEditMode.SavingTo when state.EditTargetPath is { } savePath:
                    QuicksaveService.SaveQuicksave(name, savePath);
                    break;

                case InlineEditMode.RenamingFile or InlineEditMode.RenamingFolder
                    when state.EditTargetPath is { } renamePath:
                    QuicksaveStore.Rename(renamePath, name);
                    break;

                case InlineEditMode.CreatingFolder:
                    QuicksaveStore.CreateFolder(state.CurrentDirectory, name);
                    break;

                default:
                    return;
            }

            state.CancelInlineEdit();
            state.RefreshEntries();
        } catch (IOException ex) {
            state.ShowConflict(ex.Message);
        } catch (Exception ex) {
            Logger.Warn(QuicksaveConstants.LogTag, $"Inline edit failed: {ex.Message}");
        }
    }

    public void ConfirmDelete() {
        if (state.PendingDeletePath == null) {
            state.CancelDelete();
            return;
        }

        try {
            QuicksaveStore.Delete(state.PendingDeletePath);
            state.CancelDelete();
            state.RefreshEntries();
        } catch (Exception ex) {
            state.CancelDelete();
            Logger.Warn(QuicksaveConstants.LogTag, $"Failed to delete quicksave: {ex.Message}");
        }
    }
}
