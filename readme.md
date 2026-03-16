
# PaintAnywhere

在《Slay the Spire 2》的战斗/塔楼场景中随手涂鸦（而不是只能在地图上画）。  
Hotkeys: draw in combat/tower (not only on map).

## 功能 / Features

- 在战斗中启用涂鸦层（复用游戏的 `NMapDrawings`）。
- 支持画笔/橡皮/清屏。
- 进入战斗后会自动初始化画板并注册网络同步（多人时可接收/同步涂鸦）。

## 热键 / Hotkeys

- **F5**：画笔模式（Brush）开/关
- **F6**：橡皮模式（Eraser）开/关
- **F7**：清屏（Clear）

说明：F5/F6 是切换开关，再按一次会关闭当前模式。

## 安装 / Installation
1. 找到游戏的 `mods` 目录  
   - Windows（示例）：`...\Steam\steamapps\common\Slay the Spire 2\mods\`
2. 创建文件夹：`mods/PaintAnywhere/`
3. 将以下文件放入该目录：
   - `PaintAnywhere.json`
   - `PaintAnywhere.dll`
   - `PaintAnywhere.pck`（如果你发布/导出了 pck）

最终结构应类似：


Slay the Spire 2/
mods/
PaintAnywhere/
PaintAnywhere.json
PaintAnywhere.dll
PaintAnywhere.pck


## 版本兼容性 / Compatibility

- **当前仅在游戏 Beta 分支可用**（稳定版可能不会加载 DLL Mod）。
- 需要游戏内含的 `MegaCrit.Sts2.Core.*` Modding/Logging/Nodes 等依赖（由游戏提供）。
- 需要 `0Harmony`（由游戏数据目录提供）。

## 开发者说明 / Dev Notes

- Mod Manifest：`PaintAnywhere.json`
  - `id`: `PaintAnywhere`
  - `has_pck`: `true`
  - `has_dll`: `true`
- 入口点：
  - `MainFile.Initialize()` 使用 `[ModInitializer]` 注册
  - Harmony `PatchAll()` 自动打补丁
  - `BootstrapPatches` 会在 `NGame._Ready` 后挂载 `CombatPaintManager`
- 画线输入层：
  - `CombatPaintManager` 管理模式切换、创建 `NMapDrawings`、以及网络初始化
  - `F6HoldDrawingInput` 处理按住鼠标左键绘制/擦除，并做了 `ObjectDisposedException` 防崩

## 手动发布（导出 PCK）/ Manual Publish (Export PCK)

在项目根目录执行（需要已配置 Godot 导出预设 `BasicExport`）：

```powershell
dotnet publish -c Release
```

成功后会把 `PaintAnywhere.pck` 导出/复制到游戏的 `mods/PaintAnywhere/`。


## 作者 / Authors

- huxx
- 骷髅人

