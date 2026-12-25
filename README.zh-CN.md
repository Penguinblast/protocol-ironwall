<div align="center">

<h1>Protocol: IronWall</h1>

<p><strong>俯视部署防御塔，切入驾驶舱操控英雄机甲。</strong></p>

<p>ECE4300 人机交互 · Defected Robot 团队 · Windows</p>

<p><strong>原版下载包需要 Leap Motion。本地三模式测试版可在启动前选择键鼠、普通摄像头或 Leap Motion。</strong></p>

<p><a href="media/gameplay-demo.mp4">演示视频（MP4）</a> · <a href="https://github.com/Penguinblast/protocol-ironwall/releases">下载试玩版</a> · <a href="README.md">English</a></p>

<a href="media/poster.jpg"><img src="media/poster.jpg" alt="Protocol: IronWall 项目海报，展示机甲、指挥模式和行动模式" width="500"></a>

</div>

## 两种玩法

- **指挥模式**采用俯视视角。玩家部署防御塔，英雄机甲自主移动并攻击敌人。
- **行动模式**切入第一人称驾驶舱。玩家直接控制机甲移动和转向，并释放导弹、能量脉冲或火焰喷射。

玩家在同一波次中双手握拳即可切换视角，在全局布防与直接支援之间切换。

## 三模式测试版

在本地完整目录中打开 **IronWall.exe** 选择输入方式。摄像头模式下先点击开启相机，确认预览后进入游戏，F8 可临时切回鼠标。详见[操作说明与构建方法](desktop/README.md)。下方 Releases 链接仍为课程原版。

## Windows 原版试玩

1. 从 [Releases](https://github.com/Penguinblast/protocol-ironwall/releases) 下载并完整解压 Windows x64 试玩包。
2. 连接兼容的 Leap Motion Controller 并启动 [Ultraleap 手部追踪软件](https://docs.ultraleap.com/hand-tracking/desktop-setup.html)。
3. 双击解压目录中的 **Final Project.exe**，保留同目录的数据文件夹及 DLL。

| 场景 | 手势 | 操作 |
| --- | --- | --- |
| 菜单 | 移动左手／左手握拳 | 移动光标／确认 |
| 指挥 | 右手捏合 | 选择或放置防御塔 |
| 两种模式 | 双手同时握拳 | 切换视角 |
| 行动 | 单手倾斜／双手向前倾斜 | 转向／前进 |
| 行动 | 右手捏合 | 发射战术导弹 |
| 行动 | 双手前推 | 释放能量脉冲 |
| 行动 | 双手捏合 | 启动火焰喷射 |

## 交互代码导览

本仓库公开手势交互模块、课程海报和演示录像。试玩版对应原课程提交，新的交互代码需要在原工程中重新集成和打包。场景与第三方模型的依赖见[集成说明](docs/SOURCE.md)。

| 从哪里开始 | 设计问题 |
| --- | --- |
| [手势状态](source/GestureState.cs) | 如何避免右手还在捏合时，左手松开导致提前松键？ |
| [光标校准](source/HandGestureTracker.cs) | 如何把相对手掌位置映射到屏幕，并处理校准范围无效的情况？ |
| [双拳与捏合](source/RightHandGKey.cs) · [视角](source/ViewStateManager.cs) | 双拳持续握住时，如何只切换一次视角？ |
| [驾驶舱](source/SkillController.cs) · [按键输出](source/GestureInput.cs) | 如何在切换视角、失焦或丢失追踪时结束输入？ |

在 Windows PowerShell 中运行 `./tests/run.ps1` 可检查光标边界、输入重叠和双手动作时间窗。测试无需设备。完整交互仍需连接控制器，按[验收清单](docs/SOURCE.md#hardware-checklist)试用。

## 团队分工

| 成员 | 分工 |
| --- | --- |
| **Zuhang Li（李祖航）** | 手势光标追踪、行动与塔防两种玩法的手势识别 |
| Zheyuan Zhu | 塔防与机甲模型、Leap Motion 手势识别 |
| Linjun Jiang | 机甲运动、攻击与技能、控制系统 |
| Dongchu Xie | 自主移动、攻击与技能、海报与项目介绍 |
