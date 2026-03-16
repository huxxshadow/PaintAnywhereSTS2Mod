using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;
using MegaCrit.Sts2.Core.Runs;

namespace PaintAnywhere;

public partial class CombatPaintManager : Node
{
    private NMapDrawings? _drawings;
    private F6HoldDrawingInput? _inputLayer;

    private enum Mode
    {
        Off,
        Brush,
        Eraser
    }

    private Mode _mode = Mode.Off;

    private Control? _anchor;
    private bool _f5WasDown;
    private bool _f6WasDown;
    private bool _f7WasDown;

    public override void _Process(double delta)
    {
        if (!CombatManager.Instance.IsInProgress)
        {
            SetMode(Mode.Off);
            return;
        }

        // 核心修复 1：只要进入战斗，必须立刻初始化画板结构并注册网络！
        // 这样即使其他玩家没按 F5，他们也能接收到你画画的同步消息。
        EnsureDrawingsExistsAndInitialized();

        // 核心修复 2：实时监控所有玩家的独立画布。
        // 只要官方底层为远程玩家动态生成了新画布，立刻暴力矫正它的尺寸比例。
        FixAllDynamicViewports();

        bool f5Down = Input.IsKeyPressed(Key.F5);
        bool f6Down = Input.IsKeyPressed(Key.F6);
        bool f7Down = Input.IsKeyPressed(Key.F7);

        if (f5Down && !_f5WasDown)
        {
            SetMode(_mode == Mode.Brush ? Mode.Off : Mode.Brush);
        }

        if (f6Down && !_f6WasDown)
        {
            SetMode(_mode == Mode.Eraser ? Mode.Off : Mode.Eraser);
        }

        if (f7Down && !_f7WasDown)
        {
            EnsureDrawingsExistsAndInitialized();
            _drawings?.ClearDrawnLinesLocal();
        }

        _f5WasDown = f5Down;
        _f6WasDown = f6Down;
        _f7WasDown = f7Down;
    }

    private void FixAllDynamicViewports()
    {
        if (_drawings == null || !GodotObject.IsInstanceValid(_drawings)) return;

        // 计算正确的底层渲染分辨率（Godot 强制需要 * 0.5f）
        Vector2I expectedVpSize = new Vector2I((int)(_drawings.Size.X * 0.5f), (int)(_drawings.Size.Y * 0.5f));

        // 遍历 NMapDrawings 内生成的所有玩家图层
        foreach (Node child in _drawings.GetChildren())
        {
            if (child is Control c && c.HasNode("DrawViewport"))
            {
                var vp = c.GetNode<SubViewport>("DrawViewport");
                var tr = c.GetNodeOrNull<TextureRect>("DrawViewportTextureRect");

                // 如果尺寸还是官方旧尺寸，则修复并匹配当前战斗屏幕
                if (vp.Size != expectedVpSize)
                {
                    vp.Size = expectedVpSize;
                    if (tr != null) tr.Size = _drawings.Size;
                    c.Size = _drawings.Size;
                    MainFile.Logger.Info($"PaintAnywhere: Corrected remote player Viewport scale.");
                }
            }
        }
    }

    private void SetMode(Mode newMode)
    {
        if (_mode == newMode)
            return;

        _mode = newMode;

        if (_mode == Mode.Off)
        {
            if (_inputLayer != null && GodotObject.IsInstanceValid(_inputLayer))
            {
                _inputLayer.QueueFree();
                _inputLayer = null;
            }

            if (_drawings != null && GodotObject.IsInstanceValid(_drawings))
            {
                if (_drawings.IsLocalDrawing())
                    _drawings.StopLineLocal();

                _drawings.SetDrawingModeLocal(DrawingMode.None);
            }

            return;
        }

        EnsureInputLayer();

        if (_inputLayer != null && GodotObject.IsInstanceValid(_inputLayer))
        {
            _inputLayer.SetTool(_mode == Mode.Brush
                ? F6HoldDrawingInput.ToolMode.Brush
                : F6HoldDrawingInput.ToolMode.Eraser);
        }
    }

    private void EnsureDrawingsExistsAndInitialized()
    {
        if (_drawings != null && GodotObject.IsInstanceValid(_drawings))
            return;

        var combatState = CombatManager.Instance.DebugOnlyGetState();
        if (combatState?.RunState is not RunState runState)
        {
            return;
        }

        var parent = (Node?)NRun.Instance ?? (Node?)NGame.Instance;
        if (parent == null)
        {
            return;
        }

        _anchor = new Control
        {
            Name = "PaintAnywhereAnchor",
            MouseFilter = Control.MouseFilterEnum.Ignore,
            ZIndex = 200,
            ZAsRelative = false
        };
        parent.AddChild(_anchor);
        _anchor.AnchorLeft = 0; _anchor.AnchorTop = 0; _anchor.AnchorRight = 1; _anchor.AnchorBottom = 1;
        _anchor.OffsetLeft = 0; _anchor.OffsetTop = 0; _anchor.OffsetRight = 0; _anchor.OffsetBottom = 0;

        _drawings = new NMapDrawings
        {
            Name = "PaintAnywhereDrawings",
            MouseFilter = Control.MouseFilterEnum.Ignore,
            Visible = true, // 必须始终保持 Visible 为 true，才能接收同步
            ZIndex = 0
        };
        _anchor.AddChild(_drawings);

        Vector2 screen = _anchor.Size;
        const float logicalWidth = 1920f;
        float logicalHeight = logicalWidth * (screen.Y / screen.X);

        _drawings.Size = new Vector2(logicalWidth, logicalHeight);
        _drawings.Position = (screen - _drawings.Size) * 0.5f;

        // 关键调用：注册到网络
        _drawings.Initialize(RunManager.Instance.NetService, runState, RunManager.Instance.InputSynchronizer);
        MainFile.Logger.Info($"PaintAnywhere: Drawings initialized implicitly for network listening.");
    }

    private void EnsureInputLayer()
    {
        if (_drawings == null || !GodotObject.IsInstanceValid(_drawings))
            return;

        if (_anchor == null || !GodotObject.IsInstanceValid(_anchor))
            return;

        if (_inputLayer != null && GodotObject.IsInstanceValid(_inputLayer))
            return;

        _inputLayer = new F6HoldDrawingInput(_drawings);
        _anchor.AddChild(_inputLayer);
    }
}