using Godot;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;

namespace PaintAnywhere;

public partial class F6HoldDrawingInput : Node
{
    public enum ToolMode { Brush, Eraser }

    private readonly NMapDrawings _drawings;
    private ToolMode _tool = ToolMode.Brush;

    private bool _wasDown;

    public F6HoldDrawingInput(NMapDrawings drawings)
    {
        _drawings = drawings;
        ProcessMode = ProcessModeEnum.Always;
    }

    public void SetTool(ToolMode tool)
    {
        _tool = tool;
        _drawings.SetDrawingModeLocal(tool == ToolMode.Brush ? DrawingMode.Drawing : DrawingMode.Erasing);
    }

    public override void _EnterTree()
    {
        _drawings.SetDrawingModeLocal(_tool == ToolMode.Brush ? DrawingMode.Drawing : DrawingMode.Erasing);
    }

    public override void _ExitTree()
    {
        SafeStopLine();
        _drawings.SetDrawingModeLocal(DrawingMode.None);
    }

    public override void _Process(double delta)
    {
        if (_drawings == null || !GodotObject.IsInstanceValid(_drawings))
            return;

        bool down = Input.IsMouseButtonPressed(MouseButton.Left);
        
        Vector2 globalMousePos = _drawings.GetViewport().GetMousePosition();
        Vector2 local = _drawings.GetGlobalTransform().Inverse() * globalMousePos;

        if (down && !_wasDown)
        {
            if (!_drawings.IsLocalDrawing())
            {
                DrawingMode currentMode = _tool == ToolMode.Brush ? DrawingMode.Drawing : DrawingMode.Erasing;
                _drawings.SetDrawingModeLocal(currentMode);
                
                try 
                {
                    _drawings.BeginLineLocal(local, currentMode);
                }
                catch (System.Exception ex)
                {
                    MainFile.Logger.Warn($"PaintAnywhere: Failed to begin line - {ex.Message}");
                }
            }
        }
        else if (!down && _wasDown)
        {
            if (_drawings.IsLocalDrawing())
            {
                SafeStopLine();
            }
        }
        else if (down && _drawings.IsLocalDrawing())
        {
            try
            {
                // 尝试更新线条坐标
                _drawings.UpdateCurrentLinePositionLocal(local);
            }
            catch (System.ObjectDisposedException)
            {
                // 核心修复：如果底层线条被清屏或网络同步意外销毁，捕获崩溃！
                MainFile.Logger.Info("PaintAnywhere: Line was disposed externally. Resetting brush state.");
                SafeStopLine();
                down = false; // 强制打断当前的按下状态，需要玩家重新点击鼠标起笔
            }
        }

        _wasDown = down;
    }

    // 封装一个安全的停止画线方法，防止停止时触发同样的销毁报错
    private void SafeStopLine()
    {
        try 
        {
            if (_drawings.IsLocalDrawing())
                _drawings.StopLineLocal(); 
        } 
        catch 
        { 
            // 如果节点已经被彻底销毁，忽略这里的报错
        }
    }
}