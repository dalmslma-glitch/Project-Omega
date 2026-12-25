# PROJECT OMEGA — Full Execution Roadmap

**Revision:** 2026-12-24  
**Branch:** feature/omega-core-gameplay-spec  
**Purpose:** Convert the current Unreal Engine 5.6 source scaffold into a fully authored, tested offline Android game without declaring unbuilt work complete.

## Current verified repository state

- Unreal project and C++ source scaffold exists.
- Player camera/movement, combat/health, enemy and squad AI, survival wave source, save data, native touch HUD source, graphics profile labels and trilingual dialogue source exist in the repository.
- Vehicle/weapon content catalog data types and a content production plan have been added.
- Operation Zero has a seven-scene trilingual dialogue draft and a 36-line recording manifest.
- GitHub structure-check workflow passed for the latest source/doc commits listed in Actions.
- No successful Unreal C++ compilation, packaged APK, Android device test, imported final 3D character/vehicle/weapon assets, or recorded voice assets has been verified.

## Non-negotiable release principles

1. Offline single-player must work after installation without a mandatory account or online service.
2. Every playable feature must have real assets, implementation, UI, save behavior where applicable, accessibility/localization, and test evidence.
3. No placeholder mesh, silent audio slot, fake recording, or documentation-only catalog may be represented as finished content.
4. All story dialogue and authored narrative barks must be recorded by suitable native-language performers in Arabic, Turkish and English. Subtitles alone do not satisfy the dubbing requirement.
5. Performance targets are hypotheses until measured on named Android devices.
6. The GitHub structure workflow is not an Unreal compiler and cannot validate runtime behavior.

## Phase 0 — Build environment and project health

**Deliverables**
- Open the project in Unreal Engine 5.6 on a supported development workstation.
- Confirm Android SDK, NDK, JDK and Unreal Android toolchain versions.
- Compile Development Editor and Development Android configurations.
- Resolve UHT, C++ API, module, plugin and packaging errors.
- Produce a reproducible build log and document engine/plugin versions.

**Exit gate:** clean editor compile and a minimal ARM64 test package installs and launches on a physical Android device.

## Phase 1 — Core playable vertical slice

- Final player skeleton, rig, face and locomotion/idle/jump/crouch animations.
- Camera collision, first-/third-person transitions and mobile look controls.
- Weapon equip, switch, aim, fire, reload, recoil, hit feedback and inventory UI.
- Enemy behavior, squad follow/hold/regroup, health, death, respawn and checkpoint save.
- Complete mobile HUD with safe-area handling, touch target sizing and localization.
- A small optimized test arena with navigation, lighting and authored encounter.

**Exit gate:** one complete short mission can be played from start to finish on target phones without editor-only dependencies or blocking defects.

## Phase 2 — Ground vehicles and armor

**Order of implementation**
1. Utility 4x4 reference vehicle: enter/exit, driver possession, steering, acceleration, braking, suspension, collision, camera and damage.
2. Transport truck and squad passenger seats, including safe boarding/disembarking.
3. Armored personnel carrier and infantry fighting vehicle.
4. Tracked tank movement and turret presentation as a distinct vehicle type.
5. Recovery, command and support vehicles.

Each finished vehicle requires final exterior/interior meshes, materials, collision and LODs; vehicle-specific physics and handling; entry/exit and seat ownership; mobile controls and camera modes; engine/track/collision/damage audio; damage states; save behavior; Photo Mode support; and Android QA.

**Exit gate:** each vehicle type is independently drivable, enterable/exitable, stable under collision, and tested on device.

## Phase 3 — Helicopters and aircraft

1. Helicopter flight sandbox with hover, yaw, pitch, roll, lift, landing and camera.
2. Transport helicopter passenger flow and scripted extraction.
3. Scout/attack helicopter as authored campaign content.
4. Fixed-wing transport and cinematic aircraft sequences.
5. Optional player-flyable fixed-wing aircraft only after mobile control testing proves usable.

**Exit gate:** no aircraft is advertised as flyable until flight controls, camera, collision, landing and Android performance pass device QA.

## Phase 4 — Artillery and heavy emplacements

- Authored campaign set pieces and fictional heavy emplacement interactions.
- Cinematic camera, sound design, visual effects and mission-state integration.
- Clear player feedback, accessibility options and performance budgets.
- No real-world firing tables, targeting procedures or operational instruction.

## Phase 5 — Weapon library and combat presentation

**Families:** sidearms, assault weapons, submachine weapons, precision/marksman weapons, shotguns, support weapons, fictional launchers, heavy emplacements and non-lethal/training equipment.

Each finished weapon requires first- and third-person mesh and attachment sockets; equip, idle, fire, reload, inspect and aim animations; distinct sound design and mix; visual effects; recoil/aim tuning; ammo UI, inventory and save/load behavior; localization, accessibility, gameplay balance and Android QA.

## Phase 6 — Photo Mode and cinematic tools

- Free camera, orbit, focal length and depth-of-field controls.
- Hide/show HUD, time-of-day presets and approved visual filters.
- Screenshot capture path and Android media permission flow.
- Vehicle/character framing and replay-friendly camera bookmarks.

## Phase 7 — Survival and long-form challenges

- Wave pacing, enemy variety, elite/boss encounters and challenge modifiers.
- Pickups, healing, ammo and progression rewards.
- Local save/resume, best score, eliminations and difficulty selection.
- Pause, settings, accessibility and replay flow.
- Long-session thermal, memory and battery testing.

## Phase 8 — Campaign, locations and cinematic narrative

- Build the opening operation and complete one polished region before scaling content.
- Expand the fictional campaign through the planned Syrian governorates, then international locations and fictional cities.
- Every mission needs objectives, encounter design, checkpoints, fail/retry handling, cinematics, subtitles, audio and localization.
- All narrative lines must be tracked by stable dialogue ID and recorded in all three languages before mission sign-off.

## Phase 9 — Full trilingual voice production

**Languages:** Arabic, Turkish and English.

For every dialogue ID:
1. Lock the final source script and approved translations.
2. Cast a suitable voice performer for each character/language.
3. Record clean takes with consistent character identity and pronunciation.
4. Edit, remove noise, normalize and mix to the project's audio standard.
5. Export predictable asset names matching Docs/VOICE_RECORDING_MANIFEST.csv.
6. Import audio assets into Unreal and assign them to the dialogue bank.
7. Time subtitles and validate branch coverage.
8. Play every line in Unreal in all three languages and review the mix.
9. Mark a line complete only after all three language assets are imported and QA approved.

**Recording manifest statuses:** NOT_RECORDED → RECORDED → EDITED → IMPORTED → IN_ENGINE_QA → APPROVED. Never advance a status without the corresponding asset/evidence.

## Phase 10 — Optimization and release

- Five quality presets: Smooth, Balanced, HD, HDR and Ultra HD; verify actual output rather than relying on labels.
- Device matrix across supported GPUs, RAM tiers, screen aspect ratios and Android versions.
- Frame-time, memory, thermal, battery, loading and storage budgets.
- Offline install/launch, save integrity, pause/resume and airplane-mode testing.
- Accessibility, language, subtitle, audio-volume and touch-control review.
- Release candidate, regression report, known-issues list and final signed package.

## Work tracking template

For every feature, track: NOT_STARTED, SOURCE_ADDED, ASSETS_INTEGRATED, COMPILED, PLAYTESTED, ANDROID_TESTED, APPROVED.

A feature may only be called complete at APPROVED.

## Immediate next engineering tasks

1. Establish a real Unreal 5.6 + Android build environment and compile the existing source.
2. Fix compile errors before expanding dependent C++ systems.
3. Import a licensed/owned character and weapon asset set.
4. Build the first utility vehicle as the ground-vehicle reference.
5. Create a voice casting/recording session for the Operation Zero manifest; do not fabricate recordings.
6. Build and validate the first short playable mission before expanding the full world.
