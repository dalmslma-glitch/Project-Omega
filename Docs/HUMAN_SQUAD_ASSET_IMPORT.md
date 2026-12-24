# Human Squad Asset Import — PUBG-Level Visual Target

## Visual direction

Build an original OMEGA human squad with the visual quality target of a modern mobile military shooter (PUBG-like fidelity), without copying PUBG characters, logos, uniforms, or proprietary assets.

The target is realistic human anatomy and faces, believable skin response, detailed cloth and equipment materials, natural proportions, and animation that remains convincing at gameplay camera distance.

## Asset candidates and licensing

- **Free prototype only — [G4A Heavy Soldier on Fab](https://www.fab.com/listings/ba4b0d87-5931-4da3-92f6-878b4ea5663c):** free FBX skeletal mesh with 2K textures. The listing reports no LODs. It is suitable only for import-pipeline validation and must not be treated as the final high-fidelity squad.
- **Higher-fidelity candidate — [PMC Soldier on Fab](https://www.fab.com/listings/8ad92ddd-998f-44d5-99eb-5360f0f3b29c):** four mesh variations, 4K PBR textures, and UE5 mannequin rigging are listed. Price and license must be checked while signed in before choosing it.
- **Modular production candidate — [Modular Soldier on Fab](https://www.fab.com/listings/da89fcd4-5b37-4fc1-8809-55e9a0f9b2ec):** 59 skeletal meshes, 16 static parts, 1,848 mixed 2K/4K textures, and UE5 mannequin retarget compatibility. Demo animations are preview-only; a production locomotion/combat animation set is still required. Check current price and license.

No third-party binary has been downloaded or committed. Do not use an asset until its current license explicitly permits the intended game/commercial use.

## OMEGA character quality acceptance

A production squad character is not accepted until all of these are verified in Unreal:

1. **Human appearance:** anatomically credible body, detailed face, eyes, hair/beard where appropriate, hands and fingers; no robot, mannequin, or low-poly placeholder in final scenes.
2. **Equipment:** independently swappable helmet, headset, vest/plates, pouches, backpack, gloves, knee pads, boots, radio and faction insignia; coherent cloth/metal/rubber materials.
3. **Materials:** PBR base color, normal, roughness and ambient-occlusion maps; 4K source textures for hero close-ups with 2K/1K runtime variants for Android.
4. **Rig and face:** compatible humanoid skeleton, clean skin weights, facial blendshapes/rig where licensed, physics asset, and tested IK retargeting.
5. **Animation:** idle, walk, jog, sprint, crouch, prone, turn-in-place, start/stop, hit reaction, reload, weapon-ready, weapon-lowered, gestures, follow/hold/regroup, enter/exit vehicle. These are game animation requirements, not real-world tactical instructions.
6. **Squad identity:** distinguishable silhouettes, faces, callsigns, roles, and restrained OMEGA patches; commander remains a replaceable face slot until the user's own reference image is available.
7. **Quality checks:** inspect close-up face, hands, cloth deformation, gear clipping, foot sliding, retarget pose, and animation transitions in a dedicated preview map.

## Android performance target

Use a scalable character setup rather than forcing desktop-quality assets at full cost on every phone:

- LOD0 for close hero/cinematic shots; progressively simpler LODs for squadmates and distant NPCs.
- 4K source textures may be retained for authoring, but ship platform-sized texture variants (typically 2K hero / 1K or smaller distant NPC, subject to profiling).
- Share materials and texture atlases where practical; avoid excessive unique material slots and draw calls.
- Use animation update-rate optimization, distance-based tick/animation budgets, and reduced facial/cloth simulation for distant characters.
- Profile on representative Android devices for GPU memory, frame time, thermal behavior, and draw calls before setting final budgets.

## Import procedure

1. Download the chosen asset from its publisher and confirm its current license.
2. Copy the main character FBX to `AssetsSource/HumanSquad/Soldier.fbx` under the Unreal project directory.
3. Put optional same-rig animation FBXs in `AssetsSource/HumanSquad/Animations/`; retarget other rigs explicitly.
4. Enable the Unreal Editor Python Script Plugin.
5. Open the project in Unreal Editor and run `Tools/Unreal/ImportHumanSquadAssets.py`.
6. Review imported skeleton, materials, texture compression, scale, collision/physics asset and animation clips.
7. Create and test the Animation Blueprint, then assign the mesh/AnimBP to a Blueprint child of `AOmegaSquadCharacter`.
8. Run the acceptance checklist above and Android profiling before marking the squad production-ready.

## Current verified limits

The importer is an editor-side tool; it does not download third-party assets, grant licenses, create final Animation Blueprints, or create final character .uassets by itself. The repository currently contains no imported production humanoid skeletal mesh or finished squad animation assets. The project has not been opened or built in Unreal Editor in this environment, so import success, visual fidelity, and Android performance are unverified.
