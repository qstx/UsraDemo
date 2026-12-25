# Ursa 功能测试套件

默认进入 `Assets/Tests/Menu.ursascene`。菜单从 `TestCatalog.ursaasset` 读取目录，单击“OnGUI 事件与控件”进入独立测试场景。页顶可返回菜单或重载当前场景。也可用 `--scene Tests/OnGUI/OnGUI.ursascene` 直接启动，再返回菜单。

引擎构建后先导入项目，再启动 Player：

```powershell
Engine/Build/VS2026/Editor/Debug/UrsaAssetImport.exe --project Demo --configuration Debug
Engine/Build/VS2026/Debug/UrsaScriptPlayer.exe --project Demo
Engine/Build/VS2026/Editor/Debug/UrsaEditor.exe --project Demo
```

## 第三人称靶场

在菜单选择“第三人称靶场”，也可以给 Player 传入 `--scene Tests/Range/Range.ursascene`。角色落地后按 WASD 移动，按住鼠标右键拖动调整朝向和镜头俯仰，左右方向键也可以转向。镜头靠近墙壁时会收近。点击左上角返回菜单或重置本测试。

- 在起点按空格、单击左键或点右下角“发射”。每发命中扣 25 点，命中 4 次完成训练。按 P 或点右上角暂停，再次按下恢复。冷却为 0.75 秒，投射物最多飞行 2 秒，两者都使用游戏时间。
- 在弹体飞行时暂停，等待超过冷却时长，再次尝试发射。恢复后应只有原来的一发命中。分别在训练完成后和暂停期间点击“重置本测试”。新场景应恢复 100 点生命、0 次命中和 0 次发射，按住空格重开不会自动发射。
- 投射物按角色朝向水平飞行。发射位置为角色半径、弹体半径、一步最大移动量与 3 厘米余量之和。贴墙朝墙开火时，发射空间不足会取消本次射击，不增加发射次数也不进入冷却。
- 从起点向左走到青色坡道，向前走到高 2 米的平台，再后退回地面。底部显示接地状态和高度。
- 重置后同时按 W、D 沿右侧墙面移动。角色应贴墙前进，镜头跟随角色。
- 按住移动键切走窗口再切回，角色应保持静止，松开重新按下才继续移动。

在引擎构建目录执行 `ctest -C Debug -R "^UrsaDemoSuiteRangeTests$" --output-on-failure`。测试在隔离项目中运行，在松散内容和独立 Pak 中各执行 245 帧战斗与重开回放。另通过 Player 回放比较 30 和 120 FPS 的轨迹终点，允许误差小于 0.0001 米，并验证菜单往返、鼠标转向和焦点恢复。注入输入无法覆盖操作系统真实窗口切换。

## OnGUI 操作与预期

- 基础控件：Button 在区域内按下并释放只加一次；区域外释放不加。Toggle、Slider 和文本只在输入时改变，Layout/Repaint 不重复编辑。纹理四个区域的颜色和透明度应可辨。
- 捕获与身份：自定义区域先取得 HotControl 并 Use；下游重叠按钮计数保持零。拖到区域外仍可释放捕获。此页 W 被消费，模拟 W 计数不增加；基础页为未消费对照。添加/移除动态 ID 项后 ExitGUI，后续仍可操作。
- 文本与裁剪：两个文本字段可分别编辑，Tab/Shift+Tab 切换焦点。测试中文、辅助平面字符、Shift 选区及 Ctrl+A/C/X/V。一次字符提交只插入一次，ValidateCommand 不执行编辑。嵌套组只显示且只命中裁剪内部分。
- Pause/Step：Pause 中 GUI 继续响应，模拟帧与 Update 计数冻结；Step 推进一帧模拟。恢复、重置、返回再进入后不应重放旧点击或保留焦点。

屏幕显示真实动作计数和最近 8 条输入事件，不默认显示“通过”。交互观察和截图不能代替 Engine 自动测试的断言。GUI 一帧会调用多次，不应直接在每次 OnGUI 中增加游戏逻辑；首版使用 Rect 手动布局，没有 GUILayout。

内置字体支持本页中文，但不覆盖所有 Unicode 字形；emoji 等未覆盖字符可能显示缺字字形，文本值仍须完整保留。Windows 输入法、系统剪贴板和不同 DPI 的实际覆盖情况见 `Engine/Docs/RuntimeGuiValidation.md`。

## 扩展测试目录

在编辑器中新建并保存独立 Scene，设置有效相机和测试行为，再将稳定 Scene 引用、唯一 ID、中文标题和说明追加到 TestCatalog 的对应列。在 BuildSettings 中按相同顺序启用该 Scene，菜单固定为索引 0。无需修改菜单代码；多项会按窗口高度分页。目录与发布集合不一致会使 DemoSuite 准备验证失败。

正常 LoadScene 保留运行静态字段；实例值、GUI 捕获和焦点随场景重建。重置按钮显式清理本测试自有的共享访问计数后重载，不能把重载场景误解为重启脚本环境。

## 自动回归边界

旧 Snake、Rendering 资源及相关 C# 回归已迁到 `Engine/Tests/Fixtures/SampleAssets`，不会混回 Demo。DemoSuite 从本项目独立准备 Assets、Library、用户缓存与 Pak；引擎自动回归仍由 CTest 管理。

原 `ManagedImportRules.json` 的未提交内容与差量保存在 `Engine/Tests/Fixtures/LegacyDemoSettings`。项目源代码属于 Assets/Scripts，生成文件与导入产物只放 Library 或 Engine 构建目录。
