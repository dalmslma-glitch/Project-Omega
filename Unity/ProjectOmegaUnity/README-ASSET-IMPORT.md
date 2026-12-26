# PROJECT OMEGA — Unity source asset preparation

The repository already contains source assets outside the Unity project:

- Root-level `.glb` files for soldiers, tanks, trucks, APCs, helicopters, aircraft and drones.
- `AssetsSource/HumanSquad/Military_Male_01 (1).glb` — the main HumanSquad soldier model.
- `AssetsSource/HumanSquad/Animations/*.fbx` animation source files.
- `Content/Audio/Voice/*.(wav|mp3)` existing Arabic and Turkish voice sources.

When the Unity Editor opens, `Assets/Editor/OmegaAssetBootstrap.cs` copies these files into:

- `Assets/ProjectOmega/Models` (vehicle, aircraft, soldier and prop GLBs from the repository root)
- `Assets/ProjectOmega/Models/Characters` (the main HumanSquad soldier GLB)
- `Assets/ProjectOmega/Animations`
- `Assets/ProjectOmega/Audio/Voice`

It never overwrites a newer destination file. FBX files can be imported by Unity's built-in model importer. GLB files require a compatible glTF importer such as Unity glTFast; the bootstrap reports GLB files for which Unity has no importer.

Existing voice files are staged for Unity import, but they are not yet connected to a dialogue bank or tested in playback. The repository currently has Arabic and Turkish commander takes; an English take is not available. The final cinematic trailer/video clip is also not present.

## Important limits

Copying/importing source assets does not automatically rig characters, create Animator Controllers, bind animations to the Saqr/Barq character prefabs, generate collision meshes, or replace greybox objects in scenes. Those steps require the imported asset hierarchy and rig to be inspected in Unity Editor.

The project does not pin a Unity Editor version yet. Do not add a glTFast package version until the Unity Editor version is selected and compatibility is checked. Current glTFast documentation states that the current package line requires Unity 6, while older releases have different compatibility requirements.

## Readiness audit

After the Unity Editor has finished importing, use `PROJECT OMEGA > Diagnostics > Run Readiness Check`. The audit reports the editor version, whether a glTF package is declared, imported GLB/FBX counts, Animator Controller presence, opening video presence, required scenes and enabled Build Settings scenes. It is read-only and does not claim that a successful import means a character rig is correctly bound.

## Manual menu

After the project opens, use `PROJECT OMEGA > Prepare Source Assets` to repeat the safe copy step.
