# Source and dependencies

Protocol: IronWall is a team project for ECE4300 Human–Computer Interaction. The files in [source/](../source/) are selected interaction scripts from the submitted project.

| Component | Original project |
| --- | --- |
| Editor | Tuanjie 1.8.5 (2022.3.62t7) |
| Hand tracking | Ultraleap Tracking and Tracking Preview 7.3.0 |
| Input | Unity Input System 1.14.3 and Windows input interop |
| Rendering | Universal Render Pipeline 14.1.0 |
| Navigation and cameras | AI Navigation 1.1.7 and Cinemachine 2.10.3 |

The scripts refer to scene objects and components in the original project. The full editable project also uses Unity's Tower Defense Template, Particle Pack and Starter Assets, and Dungeon Mason's Robot Hero asset. Obtain third-party materials through their original providers under their respective licenses. The playable build is available under [Releases](https://github.com/Penguinblast/protocol-ironwall/releases).

## Integration

Copy all seven files in [source](../source/) into the original project. Replace previous scripts in place, preserving their Unity .meta GUIDs. The public filenames now match their MonoBehaviour types.

| Previous file | Replacement | Scene assignment |
| --- | --- | --- |
| LeftController.cs | [HandGestureTracker.cs](../source/HandGestureTracker.cs) | Provider and hero reference for local palm calibration |
| RighthandDetector.cs | [RightHandGKey.cs](../source/RightHandGKey.cs) | One active provider for both hands |
| Viewmanager.cs | [ViewStateManager.cs](../source/ViewStateManager.cs) | Toggle from one input path only |
| SkillController.cs | [SkillController.cs](../source/SkillController.cs) | Keep enabled in both views. Assign provider and character |
| HandFollowCamera.cs | [HandFollowCamera.cs](../source/HandFollowCamera.cs) | Assign provider and camera transform |

Keep [GestureState](../source/GestureState.cs) and [GestureInput](../source/GestureInput.cs) in the same assembly as the components. If importing into a fresh scene, enable the Input System and bind the original game actions to G, J, Space, K, Q, E and the left mouse button. The Windows bridge emits operating-system input. Test with the player foregrounded. Avoid running two instances of a controller.

## Hardware checklist

1. Calibrate by moving the left palm vertically. Repeat with the hand out of frame and check that the previous range remains usable.
2. Hold a left fist and pinch with the right hand. Release either hand first. The click should end only when the second hand releases.
3. Hold both fists for two seconds. Verify a single view change. Release and repeat to return.
4. In the cockpit, test a two-hand push, downward press and sustained pinch. Move a hand out of frame during each action.
5. Turn with a single upturned palm. Raise both palms to move forward. Check that focus loss, disabling the component and switching back to command view stop held inputs.

The console suite exercises the input rules. It does not run the scene or check the sensor, camera alignment or end-to-end latency.
