# L7 - Puzzle Game

**First Light** is a one-scene, 2D puzzle-platformer from Silent Planet Games. Guide Scooter, a square with two black eyes, through three gates on a mountain causeway. Each gate opens when Scooter fits the empty square and matches its color.

![First Light opening layout with Scooter, a white socket and the first gate](Docs/FirstLight.jpg)

*Layout preview assembled from the scene artwork. The running game adds scrolling, dust, pulsing light and animated gates.*

## Play in Unity

1. Clone the repository. In Unity Hub, add the folder containing `Assets`, `Packages` and `ProjectSettings`.
2. Open it with [Unity 6.3 LTS, 6000.3.5f2](https://unity.com/releases/editor/whats-new/6000.3.5f2). Allow Unity to resolve packages and complete the first import.
3. Open [FirstLight.unity](Assets/_SPG/Scenes/FirstLight.unity) and press **Play**. Click the Game view to focus it.

| Action | Keyboard | Gamepad |
| --- | --- | --- |
| Move | A / D or left / right arrows | Left stick or D-pad |
| Jump | Space, W or up arrow | Bottom face button |
| Restart or replay | R | Select / View |

Walk into the first outline. Watch for the droplet above each paint pad. The three squares in the upper right fill as you open gates. Restarting restores the white color and closes every gate.

<details>
<summary>Full solution</summary>

1. Walk right through the white outline to lower the first gate.
2. Step on the green pad, then walk through the green outline. If you jump over the pad, return to it.
3. Jump onto the low ledge. The outline there requires white. Drop down to the right and step on the white pad. Jump back left onto the ledge and pass through the outline.
4. Head right through the last gate and follow the glowing arrows to finish.

</details>

## Tune the graybox

Select **Scooter** in the Hierarchy. Start with **Move Speed** and **Jump Speed** on **Scooter Motor**. Change scene values outside Play Mode and save the scene to keep them. [Inspector guide](Docs/Grayboxing.md)

The project uses Unity 2D physics, the Input System and the Built-in Render Pipeline. The four backdrop sprites, gates, sockets, pads and player are authored in the scene. The soft backlight uses a sprite, so it needs no post-processing setup.

## Verification

Open **Window → General → Test Runner → PlayMode** and run the [First Light tests](Assets/_SPG/Tests/PlayMode/FirstLightTests.cs). They cover jumping and landing, completing the entire route with movement and two jumps, rejecting mismatched colors, keeping solved gates open, and resetting on scene reload.

The initial source handoff passed C# syntax and scene-reference checks. A separate Box2D simulation checked the route. The first Unity import, Play Mode test run and desktop build still need verification.

## Credits

Game concept and direction by Silent Planet Games. The initial project, original game artwork and tests were developed with Codex assistance. [DM Sans](Assets/_SPG/Art/Fonts/OFL.txt) is distributed under the SIL Open Font License 1.1.
