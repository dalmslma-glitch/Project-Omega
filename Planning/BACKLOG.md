# Project Omega — Engineering Backlog

This backlog is ordered to reduce technical risk. A task is not complete until its result is committed, compiled where applicable, and tested on a documented target device.

## P0 — Project feasibility
- [ ] Record the exact Android reference phone, chipset, RAM, Android version, screen resolution, and GPU.
- [ ] Select and document a UE5 version based on Android support and hardware feasibility.
- [ ] Verify Unreal Engine installation and Android toolchain (SDK, NDK, JDK) on the development machine.
- [ ] Create a clean Android-targeted UE project and produce a blank test build.
- [ ] Record build steps, engine version, device, and any errors.

## P1 — Operation Zero playable vertical slice
- [ ] Landscape game mode and input mapping.
- [ ] Third-person camera follow, bounds, collision, and optional first-person transition.
- [ ] Touch movement, camera/aim input, safe-area layout, and accessible touch targets.
- [ ] One production-quality human character with rig, face, materials, and locomotion animation state machine.
- [ ] Interaction points, objective tracker, subtitles, and mission-state flow.
- [ ] Basic fictional training encounter and squad command tutorial.
- [ ] Minimal HUD, pause/settings screen, and complete start-to-finish mission.
- [ ] Local save of settings, mission choice, checkpoint, and progression.

## P2 — Mobile quality, accessibility, and localization
- [ ] Arabic RTL, Turkish, and English UI/text tables and font coverage.
- [ ] UI scaling, safe-area, aspect-ratio, and touch-target tests on multiple Android devices.
- [ ] Low/Medium/High graphics tiers with measured frame-time and memory budgets.
- [ ] Audio routing, independent music/voice/SFX levels, and subtitle options.
- [ ] Thermal, battery, storage, and long-session profiling.
- [ ] Offline-first validation: campaign, hub, saves, and settings work without network access.

## P3 — Commander, squad, and character customization
- [ ] Commander appearance system with a replaceable, consent-based face reference slot.
- [ ] Human squad members with distinct faces, body proportions, gear, names, roles, and readable silhouettes.
- [ ] Animation coverage: idle, walk, run, turn, crouch, prone, kneel, gestures, revive, board, and disembark.
- [ ] Modular cosmetic loadout: uniforms, helmets, packs, gloves, insignia, and color variants.
- [ ] Squad command wheel: follow, hold, regroup, and contextual mission interactions.
- [ ] Companion navigation, formation spacing, obstacle handling, and recovery from stuck states.
- [ ] Injury/rescue state and safe return-to-squad flow.

## P4 — The Citadel command hub and garage
- [ ] Build The Citadel as a modular, navigable hub with a War Room, garage, equipment store room, training yard, and helipad.
- [ ] Mission board with unlocked operations, briefing, objectives, difficulty, and mission results.
- [ ] Garage inspection, vehicle selection, cosmetic preview, and repair/maintenance presentation.
- [ ] Character and squad loadout stations with clear save/apply/cancel behavior.
- [ ] Training range and movement/vehicle practice activities.
- [ ] Hub state and unlocked content persist in local SaveGame data.

## P5 — Ground vehicle gameplay
- [ ] Utility 4x4 prototype: enter/exit, driver possession, steering, acceleration, braking, collision, camera, and damage.
- [ ] Passenger seats, squad boarding/disembarking, seat ownership, and safe exit checks.
- [ ] Transport truck, armored personnel carrier, infantry fighting vehicle, and support/recovery vehicles.
- [ ] Tracked tank handling and presentation as a separate vehicle class.
- [ ] Vehicle audio, damage states, repair interactions, LODs, collision meshes, and mobile HUD.
- [ ] Vehicle input remapping and touch controls tested on target phones.

## P6 — Helicopters, aircraft, and reconnaissance systems
- [ ] Helicopter flight sandbox with stable mobile controls, camera, landing, and collision.
- [ ] Transport helicopter passenger flow and scripted extraction.
- [ ] Authored aircraft cinematic sequences; player flight only after a separate mobile usability gate.
- [ ] Reconnaissance drone as a fictional scouting gameplay tool with clear battery, signal, and recall feedback.
- [ ] All vehicle/aircraft/drone features require real imported assets and in-game QA before being called playable.

## P7 — Weather, day/night, and world regions
- [ ] Build a polished first region before expanding the world; use modular streamed chapters, not a promised planet-scale seamless map.
- [ ] Author distinct terrain sets: mountain, desert, forest, rural village, and urban district.
- [ ] Day/night cycle with authored sunrise, sunset, and night lighting states.
- [ ] Weather states: clear, rain, fog, wind, and storm, with gameplay readability and performance controls.
- [ ] Environment interaction: doors, safe traversal routes, mission props, and readable landmarks.
- [ ] Region streaming, memory budgets, fallback settings, and Android device profiling.
- [ ] Weather/time-of-day changes persist only where mission design requires them.

## P8 — Rescue, extraction, and story consequences
- [ ] Mission framework for search, escort, rescue, recovery, and extraction objectives.
- [ ] Civilian protection and assistance beats handled as fictional narrative/gameplay, not real-world tactical instruction.
- [ ] Injured squad member state, stabilization interaction, carry/escort abstraction, and extraction outcome.
- [ ] Mission choices recorded locally and reflected in later dialogue, hub reactions, and mission results.
- [ ] Fail/retry/checkpoint paths and clear player feedback for every objective.

## P9 — Campaign, cinematics, and complete trilingual dubbing
- [ ] Finish Operation Zero as a polished short mission before scaling campaign scope.
- [ ] Build the campaign as connected authored chapters with distinct objectives and encounter pacing.
- [ ] Cinematic intro/outro, in-engine dialogue, radio conversations, mission briefings, and squad barks.
- [ ] Every authored narrative line recorded separately in Arabic, Turkish, and English, imported, routed, subtitled, and tested in-game.
- [ ] Voice manifest must track recording, edit approval, import, localization review, and device QA per line/language.
- [ ] No mission is considered content-complete while any required language voice slot is missing or untested.

## P10 — Photo Mode, replay, and presentation
- [ ] Photo Mode free camera, orbit, focal length, depth of field, and hide/show HUD.
- [ ] Character/vehicle framing, time-of-day presets, approved filters, and camera bookmarks.
- [ ] Screenshot capture and Android media permission flow.
- [ ] Replay/cinematic camera support where performance and storage budgets permit.

## P11 — Survival and long-form challenges
- [ ] Wave pacing, enemy variety, elite/boss encounters, and challenge modifiers.
- [ ] Pickups, healing, ammunition, perks, and progression rewards.
- [ ] Local save/resume, best score, eliminations, difficulty selection, pause, and replay.
- [ ] Long-session thermal, memory, and battery testing.

## Definition of Done
- Scope is implemented in the Unreal project, not merely described or catalogued.
- Required meshes, materials, animations, audio, UI, localization, and save behavior are present.
- C++ compiles in the documented Unreal version; content opens and runs in the editor.
- Android package installs and the feature is exercised on a named physical device.
- Build/test result, performance, known limitations, and evidence are documented.
- A documentation-only entry, catalog enum, placeholder asset, or passing GitHub structure check is never treated as a playable feature.
