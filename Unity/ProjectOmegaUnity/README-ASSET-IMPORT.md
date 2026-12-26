# PROJECT OMEGA — Unity source asset preparation

The repository already contains source assets outside the Unity project:

- Root-level `.glb` files for soldiers, tanks, trucks, APCs, helicopters, aircraft and drones.
- `AssetsSource/HumanSquad/Animations/*.fbx` animation source files.

When the Unity Editor opens, `Assets/Editor/OmegaAssetBootstrap.cs` copies these files into:

- `Assets/ProjectOmega/Models`
- `Assets/ProjectOmega/Animations`

It never overwrites a newer destination file. FBX files can be imported by Unity's built-in model importer. GLB files require a compatible glTF importer such as Unity glTFast; the bootstrap reports GLB files for which Unity has no importer.

## Important limits

Copying/importing source assets does not automatically rig characters, create Animator Controllers, bind animations to the Saqr/Barq character prefabs, generate collision meshes, or replace greybox objects in scenes. Those steps require the imported asset hierarchy and rig to be inspected in Unity Editor.

The project does not pin a Unity Editor version yet. Do not add a glTFast package version until the Unity Editor version is selected and compatibility is checked. Current glTFast documentation states that the current package line requires Unity 6, while older releases have different compatibility requirements.

## Manual menu

After the project opens, use `PROJECT OMEGA > Prepare Source Assets` to repeat the safe copy step.
