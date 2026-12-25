<div align="center">

<h1>Protocol: IronWall</h1>

<p><strong>Deploy towers from above. Pilot the hero mech from the cockpit.</strong></p>

<p>ECE4300 Human–Computer Interaction · Team Defected Robot · Windows</p>

<p><strong>The original release requires Leap Motion. The local Windows prototype adds a pre-game choice of keyboard and mouse, webcam or Leap Motion.</strong></p>

<p>
  <a href="media/gameplay-demo.mp4"><strong>Gameplay video (MP4)</strong></a>
  &nbsp;·&nbsp;
  <a href="https://github.com/Penguinblast/protocol-ironwall/releases"><strong>Download the Windows build</strong></a>
  &nbsp;·&nbsp;
  <a href="README.zh-CN.md"><strong>中文</strong></a>
</p>

<a href="media/poster.jpg"><img src="media/poster.jpg" alt="Protocol: IronWall poster showing the hero mech, tactical Command Mode, and first-person Action Mode" width="500"></a>

</div>

## Two ways to defend the core

| Command Mode | Action Mode |
| --- | --- |
| Survey the battlefield from above, place towers, and let the hero navigate and engage enemies autonomously. | Switch into the cockpit to steer the hero, fire missiles, and use energy pulse and flame jet abilities. |

A two-handed fist gesture switches views mid-wave. The same hands that place defenses can take over the mech when a lane needs direct support.

## Local three-mode build

Open **IronWall.exe** in the complete local package. For webcam play, start the preview first, then launch the game. Press F8 to switch temporarily to the mouse. See [controls and build instructions](desktop/README.md). The Releases link still points to the original game.

## Play the original Windows release

1. Download the Windows x64 ZIP from [Releases](https://github.com/Penguinblast/protocol-ironwall/releases) and extract the whole archive.
2. Connect a compatible Leap Motion Controller and start the [Ultraleap hand-tracking software](https://docs.ultraleap.com/hand-tracking/desktop-setup.html).
3. Open **Final Project.exe** inside the extracted folder. Keep the data folder and DLLs beside the executable.

| Where | Gesture | Action |
| --- | --- | --- |
| Menus | Move the left hand / make a left fist | Move the cursor / confirm |
| Command | Pinch with the right hand | Select or place a tower |
| Either mode | Make both hands into fists | Switch views |
| Action | Tilt one hand / tilt both hands forward | Steer / move forward |
| Action | Pinch with the right hand | Fire a tactical missile |
| Action | Push both hands forward | Trigger the energy pulse |
| Action | Pinch with both hands | Activate the flame jet |

## Read the interaction code

This repository contains the interaction layer, poster and demo recording. The downloadable game is the original course build. Testing these revised scripts in play requires the original project and a new build. See [integration and dependencies](docs/SOURCE.md).

| Start here | Design question |
| --- | --- |
| [Gesture state](source/GestureState.cs) | What happens when one hand releases the mouse while the other still pinches? |
| [Cursor calibration](source/HandGestureTracker.cs) | How does palm position map to the screen if calibration fails? |
| [Fists and pinches](source/RightHandGKey.cs) · [View state](source/ViewStateManager.cs) | How does a held gesture switch views only once? |
| [Cockpit](source/SkillController.cs) · [Windows input](source/GestureInput.cs) | What releases controls on focus loss, tracking loss or a change of view? |

Run `./tests/run.ps1` in Windows PowerShell. It checks cursor limits, shared mouse ownership and two-hand timing without a sensor. For physical testing use the [hardware checklist](docs/SOURCE.md#hardware-checklist).

## Team Defected Robot

| Team member | Contribution |
| --- | --- |
| **Zuhang Li** | Hand-driven cursor tracking and gesture recognition for both tower defense and action gameplay |
| Zheyuan Zhu | Tower and robot models, Leap Motion recognition |
| Linjun Jiang | Robot movement, attacks and skills, control system |
| Dongchu Xie | Autonomous movement, attacks and skills, poster and project overview |
