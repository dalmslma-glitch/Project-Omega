# PROJECT OMEGA — World, Command Hub & Player Experience Expansion

**Status:** Approved scope proposal for production planning. This document does not claim that the features below are implemented.
**Platform:** Offline-first Android single-player, Unreal Engine 5.6 target pending toolchain/device validation.
**Design rule:** Build one complete, optimized vertical slice first; expand only after the slice passes compile, gameplay, and device QA.

## Product direction

Project Omega should feel like a coherent cinematic action adventure rather than a collection of disconnected weapons and vehicles. The player is the Commander. The human squad, command hub, vehicles, world conditions, rescue stories, and campaign progression must share one persistent offline save model.

The eight approved expansion pillars are:
1. A modular open-world-style environment delivered as authored regions and streamed chapters.
2. A human squad command and companion system.
3. A vehicle garage and usable vehicle roster.
4. Dynamic day/night and weather presentation.
5. A cinematic, choice-aware campaign.
6. Commander and squad appearance customization.
7. Rescue, escort, recovery, and extraction mission types.
8. The Citadel command hub and training/garage facilities.

Photo Mode, Survival, and scalable Android graphics remain supporting pillars.

## 1. World and locations

### World structure
- Use connected, authored regions with controlled streaming. Do not promise a seamless planet-scale world on mobile.
- First production region: a compact mountainous training area for Operation Zero.
- Later region kits: desert, forest, rural settlement, dense urban district, and industrial/port environment.
- Each region needs a clear landmark language, traversal routes, mission spaces, ambient life, collision, navigation data, and optimized LODs.
- Real-world locations may inspire visual atmosphere, but factions, incidents, missions, and targets remain fictional.

### Day/night and weather
- Authored time-of-day states: dawn, day, sunset, and night.
- Weather presets: clear, rain, fog, wind, and storm.
- Weather must preserve visibility and objective readability; effects need scalable quality controls.
- Use bounded effects and device-tested lighting rather than assuming every UE rendering feature is affordable on every phone.
- Weather and time changes are mission-authored; no unnecessary always-running simulation in the hub.

## 2. Commander and human squad

- Commander remains the player avatar and occupies the visual foreground in the main-menu presentation.
- Keep a replaceable commander-face slot. A likeness based on the player's photo requires an image supplied or confirmed for that purpose.
- Squadmates must be human characters with distinct faces, body silhouettes, names, voices, roles, and readable equipment.
- Required animation set: idle, walk, run, turns, crouch, prone, kneel, gestures, revive/rescue, vehicle boarding, and disembarking.
- Squad command wheel: Follow, Hold, Regroup, and contextual mission interaction.
- Companions should navigate around obstacles, preserve formation spacing, respond to mission states, and recover from stuck states.
- Appearance customization: uniform sets, helmet, backpack, gloves, insignia, and approved color variants. Cosmetic changes must not silently alter gameplay stats.
- Target visual quality is modern mobile-shooter fidelity, balanced against measured Android memory, GPU, and thermal budgets. Source texture resolution is not a promise of runtime resolution.

## 3. Vehicle garage and vehicle gameplay

The garage is both a hub feature and a controlled entry point to vehicle gameplay.

- Categories: utility 4x4, transport truck, armored transport, infantry fighting vehicle, tracked armor, command/support/recovery vehicle, helicopter, and transport aircraft.
- Vehicle interaction: inspect, select, enter, switch available seats, exit safely, repair/maintain through authored interactions, and save unlocks.
- Each drivable class requires an appropriate Pawn/controller model, collision, movement/physics tuning, camera, mobile input, seat attachment points, audio, damage presentation, LODs, and device QA.
- Aircraft and drone features have separate feasibility gates; do not expose non-functional fly/drive buttons.
- Drone gameplay is a fictional reconnaissance/scouting tool with readable battery, signal, recall, and return states.
- Artillery/heavy emplacement content is authored as fictional game set pieces; avoid real-world firing tables, targeting procedures, or operational instructions.

## 4. The Citadel command hub

Build the hub as a small, optimized, navigable space with distinct functional stations:
- War Room: mission board, briefing, objectives, difficulty, campaign status, and mission results.
- Garage: vehicle display, inspection, selection, and repair presentation.
- Equipment room: Commander and squad loadouts.
- Training yard: movement, camera, interaction, and vehicle tutorials.
- Helipad: authored extraction/arrival scenes and aircraft display.

Hub interactions must be usable on touch screens, support Arabic RTL/Turkish/English UI, and persist unlocked content and loadouts in the offline SaveGame.

## 5. Rescue, escort, and extraction

Add mission templates for:
- Locate and assist a missing character.
- Escort a non-combatant through a fictional story space.
- Recover a separated squadmate.
- Stabilize/assist an injured companion using a simplified game interaction.
- Reach an extraction point and resolve mission outcomes.

These are narrative/gameplay systems, not real-world medical or tactical training. Every objective needs clear state transitions, subtitles/voice coverage, checkpoints, fail/retry behavior, and a recorded outcome.

## 6. Cinematic campaign and narrative continuity

- Finish Operation Zero as the first polished end-to-end mission.
- Use authored chapters and modular regions; each mission includes briefing, objectives, encounters, character beats, checkpoints, ending, and results.
- Choices may affect later dialogue, hub reactions, squad trust, and mission availability, but must be understandable and locally saved.
- All authored dialogue, radio calls, briefings, cinematics, and required squad barks must be recorded in Arabic, Turkish, and English.
- A line is not complete until all three language recordings are approved, imported into Unreal, routed to the correct event, subtitled, and heard in a device test.
- Existing WAV source takes are source material only until imported and verified in-game.

## 7. Photo Mode and Survival

### Photo Mode
- Free/orbit camera, focal length, depth-of-field, hide HUD, approved visual filters, character/vehicle framing, and screenshot capture.
- Respect Android media permissions and storage availability.

### Survival
- Continue the existing wave mode with balanced pacing, enemy variety, elite encounters, pickups, perks, difficulty, local resume, and long-session profiling.
- Campaign and Survival share character presentation and settings but have separate progression rules where needed.

## 8. Android performance and accessibility

- Graphics presets: Low, Medium, High, with per-device tuning based on measured results.
- HDR/Ultra labels are not claims of validated HDR output or 4K rendering.
- Profile CPU/GPU frame time, memory, shader compilation, loading, battery, heat, and storage on named phones.
- Provide adjustable sensitivity, aim assistance options where appropriate, subtitles, voice/music/SFX levels, UI scale, safe-area layout, and touch target sizing.
- The game must launch and preserve core single-player progress without an internet connection.

## 9. Production order and acceptance gates

| Gate | Priority | Acceptance evidence |
|---|---|---|
| A. Feasibility | P0 | UE 5.6 editor compile, Android toolchain report, blank ARM64 package on a physical device |
| B. Operation Zero | P1 | One complete short mission playable start-to-finish with touch controls and local save |
| C. Human squad | P2 | Final human meshes/rigs/animations imported; squad commands and obstacle recovery tested |
| D. Citadel | P3 | Navigable hub stations, mission board, loadouts, garage, and persistent unlocks |
| E. First drivable vehicle | P4 | Enter/exit, mobile driving, collision, camera, seat flow, and device QA |
| F. First world region | P5 | Streaming, navigation, weather/time presets, visual readability, and memory budget |
| G. Rescue campaign beat | P6 | Complete rescue/escort/extraction mission with checkpoint and recorded outcome |
| H. Full campaign | P7 | Mission-by-mission narrative, cinematics, and approved three-language voice coverage |
| I. Presentation/replay | P8 | Photo Mode and Survival acceptance plus performance and storage testing |

## 10. Explicit non-claims

At the time this scope was added, the repository contains source scaffolding and design documents, but no verified Unreal Editor compile, packaged Android APK, final imported human/vehicle/world art, playable vehicle roster, complete hub, dynamic weather implementation, Photo Mode, or full trilingual in-game dubbing. Passing GitHub source/structure checks does not prove these runtime features.

**Release rule:** never mark a feature complete based only on a document, enum, placeholder, asset candidate link, or CI structure check.