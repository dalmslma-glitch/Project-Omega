# PROJECT OMEGA — Godot Full-3D Prototype

This is the new Android-oriented Godot 4 project created to support a free, phone-only development path.

## Non-negotiable visual/gameplay direction
- Fully three-dimensional world, terrain, buildings, characters and vehicles.
- Third-person camera; right-side touch drag rotates the camera.
- Left-side touch drag controls soldier movement.
- Existing GLB assets are copied into `Assets/` and remain source assets.
- No sprites, 2D map, top-down gameplay, or flat character substitutes.

## Current prototype contents
- Godot 4 project configuration using the mobile-friendly Compatibility renderer.
- A 3D test arena with collision, lighting, ground and solid 3D blockout buildings.
- A CharacterBody3D player controller.
- The existing infantry GLB is instantiated as the player visual.
- Idle/Walk/Run animation playback is attempted when those clips are present in the imported GLB.

The blockout geometry is temporary greybox only. It is not final environment art. The prototype has not yet been opened in the Godot editor, run on Android, or exported as an APK.

## Source asset inventory
The project contains copies of all 23 GLB source files already present in the repository, including soldiers, vehicles, helicopters, aircraft and the additional squad source.

## Free build approach
The intended path is Godot's free/open-source editor and command-line Android export, automated through public-repository CI where the available free quota permits. No paid build service, paid engine license, subscription, or credit card is part of the plan.

## Release gates
Do not call the game playable or the APK complete until:
1. Godot imports the GLB assets without errors.
2. The 3D scene opens and runs.
3. Player movement, collision, camera and touch controls are tested.
4. Android ARM64 export succeeds.
5. The APK installs and runs on a real phone.

Unreal files and history remain in the repository as legacy/reference material until the Godot path is validated.