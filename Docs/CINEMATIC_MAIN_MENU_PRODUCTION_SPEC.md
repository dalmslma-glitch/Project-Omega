# PROJECT OMEGA — Cinematic Main Menu Production Spec

**Status:** implementation specification / editor integration pending  
**Target:** Unreal Engine 5.6, Android ARM64, landscape 16:9 with phone-safe framing  
**Rule:** this document does not claim that a menu, cinematic, character mesh, vehicle, or APK already exists. It defines the exact buildable scene and the evidence required to accept it.

## 1. First screen composition

The first interactive screen is a real-time 3D scene, not a flat poster.

- **Center foreground:** the player Commander, framed from mid-thigh upward, facing the camera with a calm, authoritative idle pose. Keep the face area unobstructed and correctly lit. The final face likeness is a replaceable character asset; do not substitute a random face or claim it matches the player.
- **Commander’s right and left:** the same named elite squad companions used by gameplay, arranged slightly behind the Commander in a shallow V formation. They must be companion characters, not duplicated crowd props.
- **Background left:** a helicopter on a grounded or slow-hover staging mark. Rotor animation and dust are separate controllable components; do not simulate flight until a flyable vehicle asset exists.
- **Background right:** one tank and one support military vehicle, parked at different depths. Use subtle idle effects only; do not imply drivable vehicle gameplay.
- **Atmosphere:** distant smoke, restrained dust, soft volumetric light, low-intensity embers only where appropriate. Keep the Commander’s face and logo readable.
- **Branding:** PROJECT OMEGA title in the upper safe area. Use the approved master icon/logo artwork; do not redraw or replace it.
- **Primary action:** Arabic-localized button labelled «ابدأ اللعبة» at lower center, with safe-area margins. Secondary controls: Settings and Exit. Do not put important controls near display cutouts or gesture edges.

## 2. Camera and motion pass

Use a Sequencer Level Sequence for the non-interactive intro, then blend to a stable menu camera.

1. Start on a wide 16:9 establishing frame with the squad and vehicles visible.
2. Slow camera dolly toward the Commander; avoid rapid cuts and excessive motion on mobile.
3. Add small independent idle motion to the Commander and squad (breathing, weight shift, cloth/gear movement) using authored animation assets.
4. Keep the helicopter rotor, dust, and background smoke on separate timelines so they can be reduced or disabled on low graphics profiles.
5. Finish on a readable medium-wide composition with the Commander centered and all UI inside the safe area.
6. Provide a Skip Intro action and never replay the full sequence every time the player returns to the menu during one app session.

## 3. Interaction and navigation

- The Start button opens the configured campaign entry map only after that map exists and has been validated.
- Settings opens language, audio, graphics, and touch-control settings.
- Exit requests a clean application exit on supported platforms.
- The intro must not block touch input after it finishes or is skipped.
- If the campaign map is not configured, show a clear development-safe message rather than opening a guessed/nonexistent map.
- Menu voice-over must follow the selected language exactly. Missing language audio must remain silent or display subtitles; never silently play another language as a fallback.

## 4. Required Unreal assets and editor work

The repository currently has C++ gameplay scaffolding but no final authored 3D character mesh, face rig, vehicle meshes, map, or Sequencer cinematic. The following assets must be created/imported in Unreal Editor:

| Asset | Suggested content path | Acceptance |
|---|---|---|
| Main menu level | `/Game/Maps/L_MainMenu` | Opens on Android; landscape and safe-area checked |
| Campaign entry level | `/Game/Maps/L_OperationZero` | Valid PlayerStart, navigation, lighting, and gameplay mode |
| Commander character BP | `/Game/Characters/BP_OmegaCommander` | Uses approved skeletal mesh, face/rig, materials, and animation BP |
| Squad companion BP | `/Game/Characters/BP_OmegaSquadmate` | Uses companion AI/animation setup; unique role/appearance |
| Helicopter staging actor | `/Game/Vehicles/BP_MenuHelicopter` | Rotor animation and optional dust; no false drivable claim |
| Tank staging actor | `/Game/Vehicles/BP_MenuTank` | Static staging presentation with LODs |
| Menu sequence | `/Game/Cinematics/LS_MainMenuIntro` | Sequencer camera and actor tracks; skippable |
| Menu widget | `/Game/UI/WBP_MainMenu` | Start, Settings, Exit; Arabic/English/Turkish localization |
| Menu audio | `/Game/Audio/Music/` and `/Game/Dialogue/` | Licensed/original music; selected-language Commander VO |

## 5. Android performance and accessibility

- Use LODs and conservative material complexity for every character and vehicle.
- Use baked lighting where possible; limit dynamic shadow-casting lights and translucent smoke.
- Provide scalability variants: Smooth, Balanced, HD, HDR, Ultra HD labels must not imply validated HDR output or native 4K unless separately tested.
- Reduce or disable dust, smoke, rotor blur, and secondary animation on Smooth.
- Test 16:9 plus tall and wide Android aspect ratios, display cutouts, touch targets, and both Arabic RTL and Turkish/English LTR layouts.
- Ensure text contrast and button focus/pressed states; do not rely on color alone.
- Verify memory, frame pacing, thermals, and loading time on a physical ARM64 Android device.

## 6. Face-likeness handling

The Commander’s face must remain a replaceable asset slot until an accessible, user-approved reference is available. Never invent a likeness, use another person’s face, or label a generated generic face as the user's face. Body silhouette, uniform, armor, pose, and camera blocking can be developed independently.

## 7. Completion gate

Do not mark the cinematic menu complete until all of the following evidence exists:

- [ ] Main menu level and widget exist in the Unreal project.
- [ ] Commander and squad skeletal meshes, rigs, and animation assets are imported and assigned.
- [ ] Approved Commander face asset is assigned, or the face slot is explicitly left neutral/temporary.
- [ ] Helicopter/tank staging actors and optimized effects are present.
- [ ] Sequencer intro plays, skips, and returns control correctly.
- [ ] Start/Settings/Exit controls work and point to real configured destinations.
- [ ] Arabic, Turkish, and English UI and voice behavior are tested independently.
- [ ] Unreal Engine 5.6 C++ build and editor validation pass.
- [ ] ARM64 APK packages, installs, and is tested on a named Android device.

**Current truth:** this specification is committed as the production blueprint only. It is not a rendered scene, imported asset pack, compiled Unreal build, or APK.