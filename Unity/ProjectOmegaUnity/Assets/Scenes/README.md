# PROJECT OMEGA Unity scenes

The editor scene factory is located at `Assets/Editor/OmegaSceneFactory.cs`.

1. Open this folder as a Unity project in Unity Editor.
2. Wait for package import and script compilation. The editor bootstrap automatically creates missing starter scenes.
3. To recreate them manually, run **PROJECT OMEGA > Build Starter Scenes**.
4. The factory creates and registers:
   - `Intro`: PROJECT OMEGA title and intro-video flow controller. A real trailer VideoClip is not bundled yet, so it safely falls through to MainMenu.
   - `MainMenu`: Arabic navigation plus saved music, effects and subtitle settings.
   - `Lobby`: Saqr and Barq greybox stand-ins with saved character selection.
   - `Mission_01`: third-person player, touch movement/look, hold-to-fire/aim/sprint/crouch, starter rifle, ammo and health HUD, hostile AI with a damageable weapon, two objectives (eliminate the hostile and secure the capture zone), pause, defeat/retry and mission-complete flows.

## Important production status

These are starter greybox scenes, not the finished realistic game. The capsule soldiers and primitive city geometry are temporary. Final approved soldier models, animations, weapons, vehicles, terrain/map data, audio and the cinematic trailer still need to be imported and wired. The original Godot project is not modified by this Unity branch.

The repository does not currently record a verified Unity Editor version. Open with a Unity 2022.3 LTS editor only after confirming compatibility with the installed Unity packages and scripts; this version is a suggested starting point, not a verified project setting. The generated scenes are not committed until the factory is run inside the Unity Editor.