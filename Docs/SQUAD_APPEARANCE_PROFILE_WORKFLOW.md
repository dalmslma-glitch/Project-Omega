# Squad Appearance Profile Workflow

This change exposes the modular appearance component through `AOmegaSquadCharacter` so a level designer or gameplay Blueprint can assign a distinct human appearance to each squad member.

## Assigning profiles

1. Create a Data Asset using the `OmegaCharacterAppearanceProfile` class.
2. Set a compatible body skeletal mesh. The body mesh is required for application.
3. Add the matching animation class and body materials.
4. Optionally add a head skeletal mesh and head materials. The head must use a compatible skeleton/leader-pose layout with the body.
5. Add gear parts and set each attachment socket and relative transform.
6. Select the profile in an `AOmegaSquadCharacter` instance's **Default Appearance Profile** property.
7. Call **Apply Default Appearance Profile** from the character's spawn/setup Blueprint after the character has been initialized. Alternatively, call **Apply Appearance Profile** with a chosen profile.

Each character instance can reference a different profile, allowing unique faces, body meshes, uniforms, and equipment across the squad.

## Runtime contract and limitations

- `ApplyAppearanceProfile` returns false if the component, profile, or required body mesh is missing.
- The component owns the runtime head and gear components it creates; applying another profile clears those modular components first.
- A profile changes the character's body skeletal mesh. Ensure its skeleton, sockets, materials, and animation blueprint are compatible with the character's movement/animation setup.
- Head leader-pose compatibility must be verified in Unreal Editor; matching skeleton asset names alone are not sufficient proof.
- This is profile assignment plumbing, not a bundled character-art drop. The repository still needs production-quality human body/head meshes, textures, gear, animations, LODs, and collision assets.
- Unreal Engine 5.6 compilation, in-editor visual review, animation validation, and Android performance/device testing remain required. No playable APK is produced by this source change.
