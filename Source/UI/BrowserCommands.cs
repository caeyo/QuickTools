using Celeste.Mod.QuickTools.Quicksave;

namespace Celeste.Mod.QuickTools.UI;

internal sealed class BrowserCommands(
    BrowserState state,
    Action closeBrowser
) {
    public void TryMoveFile(string sourcePath, string targetDirectory, bool overwrite = false) {
        try {
            string sourceDirectory = Path.GetDirectoryName(Path.GetFullPath(sourcePath))!;
            string target = Path.GetFullPath(targetDirectory);

            if (sourceDirectory.Equals(target, StringComparison.OrdinalIgnoreCase)) {
                return;
            }

            if (!QuicksaveStore.Move(sourcePath, target, overwrite)) {
                state.BeginOverwrite(() => TryMoveFile(sourcePath, targetDirectory, overwrite: true));
                return;
            }

            state.RefreshEntries();
        } catch (IOException ex) {
            state.ShowError(ex.Message);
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

    public void ConfirmInlineEdit(bool overwrite = false) {
        string name = state.EditBuffer.Trim();
        if (name.Length == 0) {
            return;
        }

        try {
            bool completed = true;
            switch (state.EditMode) {
                case InlineEditMode.Saving:
                    completed = QuicksaveService.SaveQuicksave(name, state.CurrentDirectory, overwrite);
                    break;

                case InlineEditMode.SavingTo when state.EditTargetPath is { } savePath:
                    completed = QuicksaveService.SaveQuicksave(name, savePath, overwrite);
                    break;

                case InlineEditMode.RenamingFile or InlineEditMode.RenamingFolder
                    when state.EditTargetPath is { } renamePath:
                    completed = QuicksaveStore.Rename(renamePath, name, overwrite);
                    break;

                case InlineEditMode.CreatingFolder:
                    QuicksaveStore.CreateFolder(state.CurrentDirectory, name);
                    break;

                default:
                    return;
            }

            if (!completed) {
                state.BeginOverwrite(() => ConfirmInlineEdit(overwrite: true));
                return;
            }

            state.CancelInlineEdit();
            state.RefreshEntries();
        } catch (Exception ex) when (ex is IOException or ArgumentException) {
            state.ShowError(ex.Message);
        } catch (Exception ex) {
            Logger.Warn(QuicksaveConstants.LogTag, $"Inline edit failed: {ex.Message}");
        }
    }

    public void ConfirmOverwrite() {
        Action? overwrite = state.PendingOverwrite;
        state.CancelOverwrite();
        overwrite?.Invoke();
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
