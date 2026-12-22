# Galaxy Shooter

A 2D arcade space shooter built with Unity and C#. Shoot the opening asteroid to start spawning enemies, collect power-ups, and try to beat your score before running out of lives.

## Gameplay demo

[Watch the Galaxy Shooter gameplay demo](https://github.com/user-attachments/assets/f55bc347-b463-4133-afc2-ada8eaaa3dbe)

## Run in Unity

The project was saved with Unity `6000.0.32f1`. To build a player for distribution, open a copy of the project in Unity 6.0 LTS `6000.0.58f2` or later within the same release line. That patch includes Unity's [player security fix](https://unity.com/security/sept-2025-01).

1. Clone the repository.
2. In Unity Hub, add the root folder containing `Assets`, `Packages`, and `ProjectSettings`. Wait for Unity to import the packages.
3. Open [`Assets/Scenes/Main_Menu.unity`](Assets/Scenes/Main_Menu.unity).
4. Enter Play Mode and choose **New Game**. Shoot the asteroid near the top of the gameplay scene to start spawning enemies and power-ups.

| Action | Controls |
| --- | --- |
| Move | WASD or arrow keys |
| Fire | Space |
| Restart after game over | R |

To make a desktop build, open **File → Build Profiles**, select the target platform, and build with `Main_Menu` followed by `SampleScene` in the scene list.

## Gameplay

- Destroy enemies with your laser to earn 10 points each.
- Dodge enemies to retain your three lives. A shield pickup absorbs one hit.
- Triple shot and speed boost last five seconds. Picking up another of the same kind refreshes the timer.

## Project structure

| Path | Responsibility |
| --- | --- |
| [`Assets/Scenes`](Assets/Scenes) | Main menu and gameplay |
| [`Assets/Scripts`](Assets/Scripts) | Movement, firing, spawning, collisions, power-ups, and the HUD |
| [`Assets/Prefabs`](Assets/Prefabs) | Enemies, projectiles, asteroid, and pickups |
