# Project Omega — Master Design

**Version:** 1.2  
**Status:** Approved working baseline for prototyping, not a completed game.

> This document consolidates the current design baseline. Items marked as proposed or later-phase are not implemented features. The original uploaded DOCX remains the source archive.

## 1. Vision

Project Omega is a cinematic military action game for mobile, with a third-person over-the-shoulder camera by default and an optional first-person camera that the player can switch to during gameplay. The intended release is a complete offline single-player story campaign with replayable PvE operations, a command hub, and specialist squad members.

The first release must prove responsive touch controls, readable combat, stable performance, and a complete short mission before expanding the world.

## 2. Platform and technology

- Initial target: Android.
- Engine direction: Unreal Engine 5, subject to a device-based feasibility test.
- iOS may be evaluated after the Android vertical slice.
- Landscape orientation.
- Arabic, Turkish, and English localization.
- Graphics target: scalable quality tiers. 2K output is a high-end target where supported, not a universal minimum.
- Use platform-tested rendering features. Nanite, Lumen, MetaHuman, Chaos, and high-resolution assets are options to validate, not assumptions that every phone can run them.

## 3. Core design decisions

| Area | Working baseline |
|---|---|
| Camera | Third-person default; switchable first-person |
| Release mode | Offline single-player campaign; no internet required during play |
| First mission | Operation Zero |
| Hub | The Citadel / War Room |
| Squad | Commander plus Saqr, Jabal, Lilith, Omicron |
| Progression | Recruit-to-General rank concept; Command Points |
| Specializations | Commando, Armored, Strategic |
| Online | Not required for the offline campaign; any future online mode is separate and optional |
| World | Modular regions, not a seamless planet-scale map in the first release |

These are the working decisions for the production target. Online co-op, PvP, Battle Royale, and persistent world events are not part of the required offline campaign and must not block it.

## 4. World and story

Working world title: **The Last Conflict Land**.

The campaign begins in fictionalized environments inspired by all 14 Syrian governorates, then expands through fictional international settings inspired by London, Tokyo, New York, and selected cities in Russia and Germany. Regions are delivered as connected, streamed chapters rather than promising one seamless planet-scale map. The story should focus on survival, protecting civilians, rebuilding institutions, truth, trust, and consequences of player choices.

Real locations are sources of visual inspiration only. Missions, factions, targets, and conflict events are fictional. Do not present the game as a simulation of real-world attacks or provide operational real-world guidance.

### Campaign outline

1. **Bootcamp / Operation Zero** — tutorial and team introduction.
2. **Sovereignty Recovery arc** — Operation Silence; Steel Roar; Sky of Fire.
3. **Urban arc** — Concrete Conquest; Bridge of Resolve; The Capital Signal.
4. **Global arc** — The Darkness Protocol (Tokyo); The Fog of Betrayal (London); Steel Horizon / Steel Inferno (New York — title to be resolved).
5. **Post-campaign** — The Citadel, Living Memories, Sovereignty Charter.

Mission names and order are design labels and may change during narrative production.

## 5. First vertical slice: Operation Zero

**Purpose:** teach movement, camera, aiming, interaction, cover as a game mechanic, basic squad commands, and a short choice-driven story beat.

**Target duration:** 8–12 minutes after the prototype is stable.

**Setting:** fictional training facility in mountainous terrain at dawn.

### Player flow

1. Intro radio check and cinematic establishing shot.
2. Move the Commander using touch controls; test camera follow and limited rotation.
3. Practice aiming and equipment switching in a safe virtual range.
4. Learn contextual cover and movement between marked game spaces.
5. Drive a short training vehicle segment only if vehicle controls are ready; otherwise keep it as a non-interactive cinematic.
6. Complete a simulated encounter against training units.
7. Choose between preserving training data or helping a virtual teammate; record the choice for later dialogue.
8. Award Recruit rank and initial Command Points; unlock The Citadel and the next operation selection.

### Squad dialogue anchors

- Commander: “We do not succeed as individuals. We succeed when the whole team comes back.”
- Lt. Saqr: intelligence and objective overview.
- Sgt. Jabal: vehicle and heavy-equipment support.
- Cpl. Lilith: observation and environmental awareness.
- Expert Omicron: simulation systems and technical analysis.

All dialogue must be authored and localized; these lines are initial placeholders.

## 6. London mission concept: The Fog of Betrayal

A fictional investigation into the Shadow Syndicate, focused on evidence, witnesses, dialogue, and player judgment rather than a city invasion.

- **Ghost Walk:** investigate a fictional safe location and choose evidence leads.
- **The Shard Archive:** recover a data record and assist a trapped civilian.
- **False Signal:** decide whether to publish conflicting evidence immediately or verify it first.
- **The Fog Lifts:** a narrative confrontation reveals part of the truth and points toward Tokyo.

## 7. Characters

- **The Commander:** player avatar; customization is preferred. A likeness based on a user-supplied photo requires explicit consent and a suitable reference image.
- **Lt. Saqr:** planning and intelligence.
- **Sgt. Jabal:** vehicles and heavy equipment.
- **Cpl. Lilith:** reconnaissance and precision gameplay.
- **Expert Omicron:** fictional systems, drones, and electronic analysis.

Character skills should create tactical variety without making one role mandatory.

## 8. Arsenal and vehicles — concept inventory

These are fictional working names only; they do not imply existing assets or real-world specifications.

**Vehicles:** Titan-X Heavy Tank, Desert Ghost APC, Cyclone Missile Carrier.  
**Weapons:** Omega-1 Assault Rifle, Death Silence Sniper, Earthquake LMG, The Whisper EMP Pistol.  
**Aircraft:** Black Falcon Jet, The Raven Helicopter, Atlas Transport.  
**Robotic systems:** Omega-Walker, Steel-Spider, Swarmer-X, Eye-in-the-Sky.

For the first vertical slice, use placeholder assets and a minimal loadout. Do not build the entire inventory before the core loop is proven.

## 9. Gameplay systems

- **Command Points:** progression currency for ranks and unlocks; avoid pay-to-win advantages.
- **Specializations:** Commando, Armored, Strategic.
- **The Citadel / War Room:** equipment, training, mission selection, resources, and player records.
- **Living Memories:** archive of mission outcomes and player choices.
- **Sovereignty Charter:** narrative values (dignity, knowledge, justice, peace) influencing dialogue and endings.
- **Open Ops:** replayable PvE missions built from tested objective templates.
- **PvP:** separate competitive ruleset, server-authoritative validation, and independent balancing.
- **Co-op:** later milestone after single-player reliability and network feasibility are proven.

## 10. Audio and localization

Languages: Arabic, Turkish, English.

Mandatory production rule: **every authored story scenario and every player-facing narrative exchange must have complete recorded voice acting in Arabic, Turkish, and English before that scenario is marked content-complete.** This includes opening/ending cinematics, mission briefings, in-mission conversations, squad banter, radio/comms, civilian and antagonist dialogue, rescue/exploration scenes, survival-mode narrative events, side missions, and branching/choice-dependent lines. No silent placeholder dialogue may be presented as finished content.

Production sequence:
1. Localized UI, menus, subtitles, and text.
2. Lock each scenario script and its stable dialogue IDs.
3. Record separate native-speaker performances for every speaking character in Arabic, Turkish, and English; include alternate takes, radio variants, and branching lines where needed.
4. Import, mix, subtitle-time, and QA every language version in-engine. A scenario is voice-complete only when all required language recordings are assigned and checked.

Use original or properly licensed music and sound effects. The adaptive orchestral direction may blend regional instruments with modern electronic textures. Never clone a real person's voice without explicit consent and rights.

## 11. Technical constraints and quality

- Graphics presets exposed in the in-game settings: Smooth, Balanced, HD, HDR, and Ultra HD. These are selectable quality profiles, not promises that every device supports every profile.
- Smooth prioritizes frame stability and lower thermal/power load; Balanced balances image quality and performance; HD increases texture/effect quality; HDR enables supported high-dynamic-range rendering and its associated quality profile; Ultra HD is reserved for capable devices and may use higher-resolution assets/render targets where supported.
- Detect device capabilities and show only profiles that pass compatibility checks; otherwise clearly mark unavailable profiles rather than allowing a broken setting.
- Keep frame-rate limits and resolution controls separate from the graphics preset. Use dynamic resolution and scalable effects where supported.
- Validate every preset on a representative Android device matrix, measuring frame time, memory, thermal behavior, battery use, loading, and visual quality. Never promise a fixed FPS or Ultra HD support without device testing.
- Profile touch latency as well as frame time, memory, thermal behavior, battery use, and loading.
- Prefer LODs, efficient materials, baked lighting, and controlled effects when required.
- Start with modular, bounded play spaces; expand only after memory and streaming tests.
- Begin with limited authored destruction rather than fully destructible environments.
- Treat 2K as an output target for capable devices and cinematics, not a requirement for every device.

## 12. Production roadmap

### Milestone A — Vertical Slice
One training area, one playable character, companion squad presence, movement, camera, aiming, interaction, basic combat, HUD, and a complete Operation Zero.

### Milestone B — Core Game
Save/load, progression, equipment, The Citadel, two additional PvE missions, settings, accessibility, and localization polish.

### Milestone C — Content Expansion
First fictionalized regional environment, more mission types, characters, and selected vehicles.

### Milestone D — Online Feasibility
Prototype co-op networking; only then plan dedicated servers, moderation, anti-cheat, and PvP.

### Milestone E — Global Campaign
London, Tokyo, and New York-inspired fictional settings after the core systems are stable.

### Milestone F — Polish and Release
Device matrix, performance and thermal testing, security review, localization QA, accessibility, and staged release.

## 13. Vertical-slice acceptance criteria

- Runs on a named Android reference device with recorded hardware and OS.
- Operation Zero can be completed from start to finish without a blocker.
- Touch controls are configurable and do not obscure important gameplay.
- Save/load preserves prototype progress.
- Arabic RTL, Turkish, and English UI do not clip or overlap.
- Frame time, memory, thermal behavior, and battery usage are measured.
- Known defects and test evidence are recorded before scope expansion.

## 14. Open decisions

1. Is Project Omega the final public title?
2. What exact Android reference device and minimum specification should be supported?
3. Is the Commander fully customizable or based on a supplied likeness?
4. Keep the first milestone single-player only (recommended); confirm co-op after the slice.
5. Confirm regional map sequence and fictionalization boundaries before environment production.
6. Define monetization; recommended starting principle is cosmetic-only purchases with no competitive power advantage.

## 15. Immediate next step

Establish a reproducible Unreal Engine 5.6 + Android build environment, compile the current source scaffold, fix compiler/API issues, and implement/test the Operation Zero vertical slice. The repository now contains a UE 5.6 project descriptor, C++ gameplay/dialogue source, Android configuration, production manifests, and two Commander source WAV files. It does not yet contain a verified Unreal compile, editor-authored playable maps/Blueprint assets, packaged APK, or device-tested playable build. No online service or finished playable game is claimed.
