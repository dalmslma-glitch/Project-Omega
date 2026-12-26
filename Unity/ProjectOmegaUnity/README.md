# PROJECT OMEGA — Unity Port Foundation

This folder is a separate Unity implementation scaffold. The original Godot project under `Godot/ProjectOmegaGodot` is preserved unchanged.

## Status
- Unity C# foundation scripts are being ported incrementally.
- This is not yet a complete Unity project: Unity Editor must create the project metadata/scenes and import assets.
- Godot `.tscn` scenes and `.gd` scripts cannot run directly in Unity; gameplay systems must be recreated in C#.
- 3D assets/audio have not yet been copied or validated in Unity.

## Initial setup
Create a Unity 3D (URP recommended) project, then copy `Assets/Scripts` into its `Assets/Scripts` folder. Add a CharacterController to the player and assign the camera pivot in the Inspector.
