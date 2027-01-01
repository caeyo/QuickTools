using ImGuiNET;

namespace Celeste.Mod.QuickTools.UI;

internal sealed class BrowserModals(
    BrowserState state,
    BrowserCommands commands
) {
    private const float ButtonWidth = 120f;

    private bool deletePopupOpened;
    private bool overwritePopupOpened;
    private bool errorPopupOpened;

    public void Render() {
        RenderConfirmModal(
            Dialog.Clean("quicktools_browser_confirmdelete_title"),
            Dialog.Clean("quicktools_browser_confirmdelete").Replace("((name))", state.PendingDeleteLabel),
            state.ShowDeleteModal,
            ref deletePopupOpened,
            commands.ConfirmDelete,
            state.CancelDelete
        );
        RenderConfirmModal(
            Dialog.Clean("quicktools_browser_confirmoverwrite_title"),
            Dialog.Clean("quicktools_browser_confirmoverwrite"),
            state.ShowOverwriteModal,
            ref overwritePopupOpened,
            commands.ConfirmOverwrite,
            state.CancelOverwrite
        );
        RenderErrorModal();
    }

    public void ResetTransient() {
        deletePopupOpened = false;
        overwritePopupOpened = false;
        errorPopupOpened = false;
    }

    public bool TryCancelOnEscape() {
        if (state.ShowDeleteModal) {
            state.CancelDelete();
            deletePopupOpened = false;
            return true;
        }

        if (state.ShowOverwriteModal) {
            state.CancelOverwrite();
            overwritePopupOpened = false;
            return true;
        }

        if (state.ShowErrorModal) {
            state.ClearError();
            errorPopupOpened = false;
            return true;
        }

        return false;
    }

    private static void RenderConfirmModal(
        string popupId,
        string message,
        bool shouldShow,
        ref bool popupOpened,
        Action onConfirm,
        Action onCancel
    ) {
        if (!TryBeginModal(popupId, shouldShow, ref popupOpened, onCancel)) {
            return;
        }

        ImGui.TextUnformatted(message);
        ImGui.Separator();

        if (ImGui.Button(Dialog.Clean("quicktools_browser_yes"), new System.Numerics.Vector2(ButtonWidth, 0))) {
            onConfirm();
            ImGui.CloseCurrentPopup();
        }

        ImGui.SameLine();

        if (ImGui.Button(Dialog.Clean("quicktools_browser_no"), new System.Numerics.Vector2(ButtonWidth, 0))) {
            onCancel();
            ImGui.CloseCurrentPopup();
        }

        ImGui.EndPopup();
    }

    private void RenderErrorModal() {
        if (!TryBeginModal(
                Dialog.Clean("quicktools_browser_error_title"),
                state.ShowErrorModal,
                ref errorPopupOpened,
                state.ClearError
            )) {
            return;
        }

        ImGui.TextUnformatted(state.ErrorMessage ?? "");
        ImGui.Separator();

        if (ImGui.Button(Dialog.Clean("quicktools_browser_ok"), new System.Numerics.Vector2(ButtonWidth, 0))) {
            state.ClearError();
            ImGui.CloseCurrentPopup();
        }

        ImGui.EndPopup();
    }

    private static bool TryBeginModal(
        string popupId,
        bool shouldShow,
        ref bool popupOpened,
        Action onDismiss
    ) {
        if (!shouldShow) {
            popupOpened = false;
            return false;
        }

        if (!popupOpened) {
            ImGui.OpenPopup(popupId);
            popupOpened = true;
        }

        ImGui.SetNextWindowPos(
            ImGui.GetMainViewport().GetCenter(),
            ImGuiCond.Always,
            new System.Numerics.Vector2(0.5f, 0.5f)
        );

        bool open = true;
        if (!ImGui.BeginPopupModal(popupId, ref open, ImGuiWindowFlags.AlwaysAutoResize)) {
            if (!open) {
                popupOpened = false;
                onDismiss();
            }

            return false;
        }

        return true;
    }
}
