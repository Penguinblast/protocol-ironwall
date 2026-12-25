# IronWall desktop input

In the local Windows package start **IronWall.exe**. The original online release has its own controls. This folder contains integration source only. It requires the team's original project and matching Windows player.

| Input | Command | Cockpit |
| --- | --- | --- |
| Keyboard and mouse | Left click to select or place, right click to cancel, numbers for towers | G toggles view, WASD moves, Q/E turns, mouse buttons fire, J launches the electric ball, K holds flame |
| Webcam | Point, pinch and release. Close both fists for 280 ms to switch, then open both hands | Point toward edges to turn or move. Pinch to shoot. Pinch both hands to use flame. Hold a V with either hand for 200 ms to fire an electric ball. The HUD shows the cooldown |
| Leap Motion | Use the Ultraleap service, left palm cursor and right pinch | Original fist, pinch, palm and push controls |

The launcher hosts the offline page in WebView2. Camera permission is requested only after the user clicks Start. The page freezes a camera frame before inference and draws the skeleton over the same frame. The orange fingertip marker shows unsmoothed geometry. The right hand has priority by default. The selector also supports left-handed play. In command view, a pinch locks the aim just before the fingers converge. If the direct hit is invalid, the tower preview probes nearby legal positions within 5.4% of screen height. Confirmation checks the same area and charges once. The cockpit uses live steering even while firing. With both hands visible, the neutral point shifts toward the preferred hand. F8 gives control back to the mouse. It does not turn off the camera.

The player and launcher exchange only coordinates, action counters and view state through a session-specific loopback UDP channel. After 350 ms without a packet the player clears continuous actions. Keyboard and Leap sessions do not open the channel.

## Rebuilding with the original course project

Use the matching Tuanjie 1.8.5 (2022.3.62t7) Mono player and the corresponding Library/Bee/artifacts/1900b0aP.dag/Assembly-CSharp.rsp from the same project. The integration targets that specific source revision. Use a separate output folder and keep the original installation intact.

1. Follow the [webcam build steps](../webcam/README.md) and save the offline HTML as Camera/index.html inside a copy of the Windows player. Copy media/poster.jpg to the player root.
2. Run `python -X utf8 prepare.py PROJECT_ROOT SCRATCH_DIRECTORY`. This emits a response file and copies of the affected scripts under the scratch directory. Compile game.rsp with the editor's Data/NetCoreRuntime/dotnet.exe and Data/DotNetSdkRoslyn/csc.dll, with /out pointing to the copied player's Final Project_Data/Managed/Assembly-CSharp.dll. Use a new scratch directory on each build.
3. Run `python -X utf8 prepare_tracking.py PROJECT_ROOT SCRATCH_DIRECTORY` and compile the generated tracking.rsp the same way, targeting Final Project_Data/Managed/Ultraleap.Tracking.Core.dll in the copy. This skips the startup hints that open a Leap service connection in non-Leap sessions. Include the Apache 2.0 license from com.ultraleap.tracking@7.3.0 and the change notice with the modified player.
4. Compile Launcher.cs as an x64 .NET Framework WinForms executable named IronWall.exe, using UTF-8 and referencing System.Drawing, System.Windows.Forms and the net462 Core and WinForms DLLs from Microsoft.Web.WebView2 1.0.2903.40. Put those two DLLs, win-x64 WebView2Loader.dll, LICENSE and NOTICE next to the launcher. Install the WebView2 Runtime on the target machine.
5. Test menu input, tower placement, switching both ways and tracking loss in the player. Verify Leap with a physical controller before publishing.

# IronWall 本地三模式版

打开 IronWall.exe，选择键鼠、电脑摄像头或 Leap Motion。请保留整个文件夹。直接打开 Final Project.exe 会以键鼠模式启动，退出游戏后可以在启动器里重新选择。

## 普通摄像头

1. 选「电脑摄像头」，点击「开启摄像头」，允许相机权限。画面只在本机处理，无需麦克风。确认指尖与橙色圆圈贴合，再点「进入游戏」。
2. 保持识别窗口运行，切回游戏窗口。橙色十字是游戏光标。校准页的「鼠标移动灵敏度」默认 2.0×，画面中央宽高各 40% 的虚线框对应整个屏幕。可在 1.0× 到 3.0× 之间调整，1.0× 恢复原来的移动范围。捏合灵敏度单独设置，两项自动保存。驾驶舱转向不受影响。双手入镜时默认右手优先，校准页可切换左手。只伸一只手也能操作。
3. 伸出食指移动光标，拇指食指捏合约 0.1 秒后松开，依次选择关卡、防御塔和地块。另一只手也能捏合确认。布防会参考捏合前的指向，落点稍偏时吸附到附近可建造的空位，以塔的预览位置为准。
4. 双拳握住约 0.3 秒切换视角。切换后同时张开双手，保持约 0.2 秒，才可再次切换。
5. 驾驶舱中，主手左右移动转向，上方前进，下方后退。单手时回到画面中央停下。双手时回正位置偏向主手一侧，左下角 CENTER 表示停止转向。单手捏合发射导弹，双手持续捏合喷火。任一手伸出食指和中指比 V，收起无名指和小指，保持约 0.2 秒发射电球。另一只手可以留在画面内。左下角 V READY 表示可用，百分比表示识别进度，秒数表示冷却。松开 V 后再比一次才能再次触发。
6. F8 在手势和键鼠之间临时切换，切换时不会关闭摄像头。要停用相机，点「关闭摄像头」或退出本次游戏。丢失追踪后停止手势移动与持续技能。游戏失焦时不接受手势。

游戏左下角显示 TRACKING 表示已追踪，SHOW HAND 表示手部不在画面中，OFFLINE 表示没有新数据。请检查相机权限、是否被其他程序占用及识别窗口是否仍开启。尽量在正面光线下保持双手分开。捏合误触时调低灵敏度，难以触发时调高。普通相机模式需要 Microsoft Edge WebView2 Runtime。只在本机回环地址传递动作、位置和视角状态。

## 键鼠

菜单和布防使用鼠标，左键确认、右键取消，数字键选塔，滚轮缩放。G 切换视角。驾驶舱中 WASD 移动、Q/E 转向、鼠标左右键射击、J 电球、按住 K 喷火。Esc 暂停或返回。

## Leap Motion

连接控制器并启动 Ultraleap 手部追踪，然后选择 Leap Motion。左手移动光标，左手握拳确认，右手捏合布防或开火，双手握拳切换视角。驾驶舱中双手前推释放电球，双手捏合喷火。若有其他手势转鼠标工具在运行，请避免重复触发。

本地测试版使用原课程项目的场景与资源。请勿将完整工程、个人截图或第三方素材直接放进公开源码仓库。
