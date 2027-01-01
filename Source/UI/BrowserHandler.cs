using Celeste.Mod.ImGuiHelper;
using Celeste.Mod.QuickTools.Hooks;
using Celeste.Mod.QuickTools.Module;
using Celeste.Mod.QuickTools.Quicksave;
using Celeste.Mod.QuickTools.Recording;
using ImGuiNET;
using Microsoft.Xna.Framework;
using Monocle;

namespace Celeste.Mod.QuickTools.UI;

internal sealed class BrowserHandler : ImGuiHandler {
    private const float BaseWindowWidth = 520f;
    private const float BaseWindowHeight = 420f;
    private const float DesignDisplayHeight = 1080f;

    private bool savedMouseVisible;
    private bool appliedFreeze;
    private float savedFontGlobalScale = 1f;
    private float appliedUiScale = 1f;
    private bool forceWindowSize;

    private readonly BrowserState state = new();
    private readonly BrowserView view;
    private readonly BrowserModals modals;

    internal static BrowserHandler? Instance { get; private set; }

    internal static void ClearInstance() => Instance = null;

    public BrowserHandler() {
        Instance = this;
        Visible = false;

        BrowserCommands commands = new(state, Close);
        view = new BrowserView(state, commands);
        modals = new BrowserModals(state, commands);
    }

    public override void Update(GameTime gameTime) {
        ButtonBinding openBrowser = QuickToolsModule.Settings.OpenBrowser;
        if (Visible || !openBrowser.Pressed) {
            return;
        }

        openBrowser.ConsumePress();
        openBrowser.ConsumeBuffer();
        Open();
    }

    public override void Render() {
        if (!Visible) {
            return;
        }

        float uiScale = ComputeUiScale();
        ApplyUiScale(uiScale);

        if (state.FocusWindow) {
            ImGui.SetNextWindowFocus();
            state.FocusWindow = false;
        }

        ImGuiCond sizeCond = forceWindowSize ? ImGuiCond.Always : ImGuiCond.FirstUseEver;
        ImGui.SetNextWindowSize(
            new System.Numerics.Vector2(BaseWindowWidth * uiScale, BaseWindowHeight * uiScale),
            sizeCond
        );
        forceWindowSize = false;

        if (!ImGui.Begin("Quicksave Browser", ImGuiWindowFlags.NoDocking)) {
            ImGui.End();
            modals.Render();
            view.FlushPendingActivation();
            return;
        }

        state.ApplyPendingInlineEdit();

        view.RenderBreadcrumbs();
        ImGui.Separator();
        view.RenderEntryList();
        view.RenderInlineEditArea();
        view.ClearCancelledDragSource();

        ImGui.End();
        modals.Render();
        view.FlushPendingActivation();
    }

    private void Open() {
        Directory.CreateDirectory(QuicksaveStore.RootPath);

        state.NavigateTo(Directory.Exists(state.CurrentDirectory) ? state.CurrentDirectory : QuicksaveStore.RootPath);
        state.ResetTransient();
        view.ResetTransient();
        modals.ResetTransient();
        state.FocusWindow = true;

        savedMouseVisible = Engine.Instance.IsMouseVisible;
        Engine.Instance.IsMouseVisible = true;

        appliedFreeze = false;
        if (Engine.Scene is Level { Paused: false, Frozen: false } level) {
            level.Frozen = true;
            appliedFreeze = true;
        }

        savedFontGlobalScale = ImGui.GetIO().FontGlobalScale;
        appliedUiScale = 0f;
        forceWindowSize = true;

        GameplayInputRecorder.Suspend();
        BrowserInputHooks.OnBrowserOpened();
        Visible = true;
    }

    public void Close() {
        if (!Visible) {
            return;
        }

        Visible = false;

        state.ResetTransient();
        view.ResetTransient();
        modals.ResetTransient();

        ImGui.GetIO().FontGlobalScale = savedFontGlobalScale;
        appliedUiScale = 1f;

        if (appliedFreeze && Engine.Scene is Level level) {
            level.Frozen = false;
        }

        appliedFreeze = false;
        GameplayInputRecorder.Resume();
        Engine.Instance.IsMouseVisible = savedMouseVisible;

        MInput.Disabled = false;
        MInput.Active = true;
        BrowserInputHooks.OnBrowserClosed();
    }

    public bool TryCancelOnEscape() {
        if (modals.TryCancelOnEscape()) {
            return true;
        }

        if (state.EditMode != InlineEditMode.None) {
            state.CancelInlineEdit();
            return true;
        }

        return false;
    }

    private void ApplyUiScale(float uiScale) {
        if (Math.Abs(uiScale - appliedUiScale) < 0.001f) {
            return;
        }

        ImGui.GetIO().FontGlobalScale = savedFontGlobalScale * uiScale;
        if (appliedUiScale > 0f) {
            forceWindowSize = true;
        }

        appliedUiScale = uiScale;
    }

    private static float ComputeUiScale() {
        float displayHeight = ImGui.GetIO().DisplaySize.Y;
        if (displayHeight <= 1f) {
            displayHeight = DesignDisplayHeight;
        }

        float auto = Math.Clamp(displayHeight / DesignDisplayHeight, 1f, 2f);
        float user = Math.Clamp(QuickToolsModule.Settings.BrowserUiScalePercent / 100f, 1f, 2f);
        return Math.Clamp(auto * user, 1f, 2.5f);
    }
}
