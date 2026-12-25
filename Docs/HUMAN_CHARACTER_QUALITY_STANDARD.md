# OMEGA Human Character Quality Standard

## Visual target
Create original, licensed characters at the visual fidelity expected from a modern mobile third-person shooter. PUBG is a quality reference only; do not copy its characters, uniforms, logos, maps, or proprietary assets.

## Character requirements
- Human anatomy and believable body proportions; distinct silhouettes and body types.
- Distinct, non-repeating faces with coherent eyes, eyelids, brows, lips, ears, skin response, and hair/beard grooming.
- PBR skin, cloth, leather, polymer, and metal materials with authored roughness/normal details.
- Modular clothing and equipment: helmet, vest, pouches, backpack, gloves, boots, radio, and cosmetic variants.
- A production humanoid skeleton compatible with the project's chosen animation retarget pipeline.
- Locomotion and combat animation set: idle, walk, run, sprint, turn-in-place, crouch, prone, aim, reload, hit reaction, death, seated passenger, and enter/exit vehicle.
- Facial blendshapes or a supported facial rig for close-up cinematics and dialogue.

## Source and Android delivery targets
- Keep high-quality source textures (up to 4K where the source asset and license permit).
- Author Android runtime texture variants, normally 2K for hero/commander assets and 1K or lower for distant squad members where profiling supports it.
- Provide at least three useful skeletal-mesh LODs; profile screen-size thresholds and material complexity on target devices.
- Use appropriate texture streaming, material instances, animation budgets, and visibility-based update rates.
- Do not force 4K on every texture: use it where close-up shots justify memory and bandwidth cost.

## Asset licensing
Every imported character must have a recorded source URL, creator, license, attribution requirement, allowed commercial use, and modification permission. No ripped PUBG assets or unverified marketplace downloads.

## Automated editor audit
Run Tools/Unreal/AuditHumanCharacterAssets.py after importing assets under /Game/Characters. It checks baseline skeletal mesh setup and reports issues. It is a readiness aid, not a substitute for visual review or Android profiling.

## Acceptance gates
1. Asset/license provenance recorded.
2. Mesh, skeleton, physics asset, materials, and LODs inspected.
3. Faces and skin reviewed at close range; no placeholder mannequin faces.
4. Animation retargeting and all required locomotion/vehicle poses tested.
5. LOD transitions, memory, frame time, and thermal behavior profiled on Android.
6. No character is marked production-ready before all gates pass.

Current repository status: this change adds a quality specification and editor audit script. It does not add character meshes, textures, animations, or certify PUBG-level visual quality. Those require licensed asset acquisition/import and hands-on Unreal/Android QA.
