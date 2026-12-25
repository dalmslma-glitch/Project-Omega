# Modular Human Character Appearance

## Runtime API
- `UOmegaCharacterAppearanceProfile` is a reusable Data Asset containing a body Skeletal Mesh, optional head Skeletal Mesh, animation class, material overrides, and socket-attached static gear parts.
- `UOmegaCharacterAppearanceComponent::ApplyAppearance` applies a profile to an `ACharacter`.
- `ClearModularAppearance` removes the currently spawned head and gear components.

## Authoring workflow
1. Import an original, licensed human body and head with compatible skeleton/pose conventions.
2. Create a Data Asset based on `OmegaCharacterAppearanceProfile`.
3. Assign body/head meshes, animation class, skin/cloth material instances, and gear meshes.
4. Set gear socket names to match the selected skeleton (for example helmet, spine/back, or chest sockets).
5. Add `OmegaCharacterAppearanceComponent` to the squad character Blueprint and call `ApplyAppearance` during initialization.
6. Create multiple profiles with distinct face meshes, body variants, uniforms, and equipment for commander and squad members.

## Important compatibility notes
- The head mesh must use a compatible skeleton and matching reference pose for leader-pose deformation; verify neck seam, scale, and facial rig behavior in Unreal.
- Static gear requires correctly authored sockets and per-character offsets.
- The profile does not create face geometry, textures, hair, rigging, animations, or licensed assets. Those must be supplied by the asset pipeline.
- Unreal Engine 5.6 compile, animation validation, visual seam review, and Android performance QA remain required.
