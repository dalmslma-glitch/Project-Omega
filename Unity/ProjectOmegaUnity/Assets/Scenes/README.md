# PROJECT OMEGA Unity scenes

The editor scene factory is located at `Assets/Editor/OmegaSceneFactory.cs`.

1. Open this folder as a Unity project in Unity Editor.
2. Wait for package import and script compilation.
3. Run **PROJECT OMEGA > Build Starter Scenes**.
4. The factory creates and registers:
   - `Intro`: PROJECT OMEGA title and intro-video flow controller. A real trailer VideoClip is not bundled yet, so it safely falls through to MainMenu.
   - `MainMenu`: Arabic menu buttons for Lobby and Mission 01.
   - `Lobby`: Saqr and Barq greybox stand-ins with character selection.
   - `Mission_01`: a third-person movement greybox with a road, blockout buildings, cover and objective marker.

## Important production status

These are starter greybox scenes, not the finished realistic game. The capsule soldiers and primitive city geometry are temporary. Final approved soldier models, animations, weapons, vehicles, terrain/map data, audio and the cinematic trailer still need to be imported and wired. The original Godot project is not modified by this Unity branch.

The repository does not currently record a verified Unity Editor version. Open with a supported Unity 2022.3 LTS editor only after confirming compatibility with the installed Unity packages and scripts; do not treat that as a previously verified project version.