# First Light · Grayboxing guide

Open `Assets/_SPG/Scenes/FirstLight.unity`. The floor is at Y = 0 and Scooter is one world unit across. A 16:9 Game view shows 20 units horizontally.

## Inspector map

| Select | Component or asset | What to try |
| --- | --- | --- |
| Scooter | Scooter Motor | Move Speed starts at 6.5 units/s. Jump Speed starts at 10.5 units/s. Try 5.5 for a slower walk or 11 for a taller jump. |
| Scooter | Scooter Motor | Raise Ground Braking for a shorter stop. Lower Fall Gravity Scale for a softer descent. Coyote Time and Jump Buffer are in seconds. |
| Scooter | Scooter View | Adjust Halo Strength, Halo Size, dust Spacing, Lifetime and Landing Count. Pool Size takes effect on the next play. |
| Scooter | Scooter Input | Raise Stick Dead Zone if a controller drifts. |
| 01 Fit, 02 Forest or 03 Return → Socket | Match Socket | Set Required and assign its Door. Tolerance controls how closely Scooter must line up. |
| 02 Forest or 03 Return → Paint Pad | Paint Pad | Set Color. Tune pulse speed, glow and droplet height. A grounded player touching the pad takes its pigment. |
| Any Door | Sliding Door | Adjust Open Time and Travel. Set Travel slightly greater than the panel height so it disappears below the floor. |
| Main Camera | Trail Camera | Adjust Look Ahead and Smooth Time. In Layers, zero keeps a layer fixed on screen and one moves it at world speed. |
| Main Camera | Tutorial Hud | Adjust Hint Scale, directions and Show Controls. The hints follow the three gates in this level. |
| Daybreak | Level Exit | Keep the three socket references in play order. The exit checks that each one is solved. |
| Assets → _SPG → ScriptableObjects → FirstLight | Palette | Forest starts at `#2A7053`. Forest Light controls the more visible outline and halo. Matching uses the pigment ID, so the swatches can change safely. |

## Moving pieces

- Move the socket parent so its sensor, light and outline stay together. Put its center 0.5 units above the walking surface.
- The raised **Step** is 0.95 units tall. Move its socket by the same amount when changing the height. The default jump rises about 1.5 units.
- Keep solid colliders on **World** and Scooter on **Default**. The foot probe ignores triggers and Scooter's own layer.
- Move the door parent to reposition the panel and blocking collider together. Avoid changing the panel alone.
- The sky, peaks, pines and foreground ridge scroll at different rates. Check both ends of the level after changing the camera limits or zoom.

## Two-minute smoke test

1. Walk right, check that the first door retracts and watch Scooter kick up dust. Stop and verify that the dust fades.
2. Jump over the green pad. The green square should stay empty and the door should block you. Return to the pad and try again.
3. Reach the raised square while green. Wash back to white on the far side, jump left onto the step and return to the right. Verify the exit locks movement and offers replay.
4. Press **R** and verify a fresh white start. Repeat with the Game view set to 16:10 and check the edges of the background.
5. Run the Play Mode tests with the default layout. The full-route test jumps near X = 34.6. Update that takeoff point if the step moves.

## First desktop build

Use **File → Build Profiles** and select your installed desktop target. Confirm that the shared scene list contains only **FirstLight**, enabled at index zero. Choose **Build And Run** and write the output under `Builds/`. Verify movement, replay and the full route once more in the standalone player.

After the first successful import, review Unity's generated settings and `Packages/packages-lock.json` together. Commit the resolved lockfile with any project settings you keep. Leave the per-machine Library and build output untracked.
