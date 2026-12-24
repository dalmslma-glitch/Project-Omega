# PROJECT OMEGA — Arabic, Turkish and English Dubbing

## Runtime system added

The C++ module now contains:
- `EOmegaVoiceLanguage`: Arabic, Turkish, and English voice choices.
- `UOmegaDialogueBank`: a Data Asset containing dialogue IDs, localized subtitles, and optional voice Sound assets for each language.
- `UOmegaDialogueSubsystem`: Blueprint-callable language selection, dialogue playback, subtitle retrieval, and save-game preference integration.
- `OnSubtitleChanged`: event for a UMG subtitle widget or cinematic subtitle track.

Arabic is the default voice language. The subsystem requires an exact selected-language entry and never substitutes another language's audio. `PlayDialogue` broadcasts the selected subtitle when the localized line exists, then returns false if its audio asset is missing or no world is available. This makes missing recordings visible as production gaps rather than silently playing the wrong language.

## Mandatory coverage rule — every scenario

Dubbing is a release requirement for **100% of authored scenarios**, not only the Commander or the main cinematic scenes. A scenario cannot be marked complete while any required spoken line lacks a recorded Arabic, Turkish, and English version. This applies to:

- Main campaign cinematics, introductions, transitions, and endings.
- Every mission briefing, objective update, debrief, and choice branch.
- Commander, squad, allies, civilians, antagonists, and other speaking characters.
- Combat barks, acknowledgements, warnings, rescue conversations, exploration dialogue, and radio communications.
- Survival mode, challenge events, side missions, hub/War Room conversations, and replay variations.

Each spoken line must use one stable DialogueId across languages. Each language gets its own native-speaker performance; translated subtitles alone do not count as dubbing. If a line is intentionally silent, mark it as non-spoken in the script/coverage manifest rather than leaving a missing audio slot.

## Unreal Editor content setup

1. Compile the ProjectOmega C++ module in Unreal Engine 5.6 before running editor automation.
2. Enable Python Editor Script Plugin and Editor Scripting Utilities, then restart Unreal Editor.
3. Run `Tools/Unreal/ImportCommanderVoice.py` through **Tools → Execute Python Script**. It imports the two committed OPZ_002 WAV sources and creates/updates `/Game/Dialogue/DA_OperationZero_DialogueBank` with language-matched SoundWave references and subtitles.
4. Confirm the imported assets and Data Asset in the Content Browser. The script currently covers only OPZ_002 Arabic and Turkish; it intentionally leaves English unassigned.
5. `UOmegaDialogueSubsystem::Initialize` attempts to load `/Game/Dialogue/DA_OperationZero_DialogueBank` at GameInstance startup. The cook configuration includes the dialogue and voice directories so dynamically loaded assets are included in packaged builds.
6. Bind `OnSubtitleChanged` to a real UMG subtitle widget (not yet authored in this source scaffold), and call `PlayDialogue` from mission/cinematic events. Offer Arabic/Turkish/English selection with `SetVoiceLanguage`.
7. Load the save game and call `ApplySavedVoiceLanguage`; before saving, call `WriteVoiceLanguageToSave`.
8. Test exact-language audio/subtitle pairing, missing-take behavior, repeat playback, PIE, and a packaged ARM64 Android build.

## OMEGA Elite Anime Commander — locked voice direction

The Commander is a **new fictional male character voice**, not a processed copy of the user's voice. Cast a male performer with a smooth, warm low-mid register, clear resonance, confident diction, and a controlled anime-cinematic delivery. The sound must feel authoritative and youthful/mature rather than elderly, with **no heavy rasp, gravel, distortion, or constant shouting**.

### Commander performance map
- Briefing and calm dialogue: warm, composed, intimate; medium-low energy.
- Team leadership: firm, reassuring, precise; slightly stronger projection.
- Urgent alerts: faster articulation and focused urgency, not screaming.
- Emotional choices: softer onset, natural breath, sincere pauses.
- Mission climax: elevated intensity and cinematic presence while retaining vocal clarity.
- Radio lines: same performance identity with a subtle radio treatment; do not change the underlying character voice.

### Audio post-production target
- Preserve natural timbre; do not pitch-shift aggressively.
- Gentle high-pass cleanup around 70–90 Hz where appropriate; remove room rumble.
- Light subtractive EQ for boxiness/mud only when heard in the recording; modest presence lift for intelligibility.
- Transparent compression (approximately 2:1 to 3:1) with restrained gain reduction; avoid pumping.
- De-ess only when sibilance is distracting.
- Very subtle room/cinematic reverb on non-radio dialogue; short, controlled radio ambience on comms.
- Peak and loudness-match all language versions; check phone speakers and headphones.
- Never use distortion, extreme bass boost, or heavy artificial rasp as a shortcut to authority.

### Character voice palette
- Commander: smooth, resonant, confident anime-cinematic male voice.
- Saqr: precise, calm, intelligent, measured.
- Jabal: warm, sturdy, friendly, lightly textured but not harsh.
- Lilith: clear, alert, confident, concise.
- Omicron: thoughtful, even-paced, technical without sounding robotic.
- Training Control: neutral, professional broadcast/radio delivery.
- Simulated Teammate: natural young-adult urgency, with emotional control.

## Recording and cinematic direction

- Record separate native-speaker performances for every character and language; do not machine-translate actor intent or reuse one language's recording as another.
- Keep the same character identity, emotional intention, timing, and scene context across all three language versions.
- Use consistent naming, sample rate, loudness targets, and audio import settings. Mix dialogue above ambience and effects, with optional ducking during speech.
- Record radio-filtered variants separately where a mission uses comms.
- Use subtitle timing and line IDs consistently so localization does not break cinematic sequencing.

## Scenario completion gate

A scenario is voice-complete only after its script is locked, every spoken line has Arabic/Turkish/English recordings assigned, subtitles are checked against the final performance, radio/ambience mix is reviewed, and all three language versions are played through in Unreal. The coverage matrix in `Docs/DIALOGUE_COVERAGE_MATRIX.md` is the tracking source; keep its status updated as scripts and recordings are produced.

## Honest content status

The language-selection, localized-text, audio-reference, playback, and save-preference code is source implementation only and has not been compiled or tested in Unreal Editor. No final voice recordings or imported Sound Wave assets are included yet. Therefore the project now has a real dubbing integration pipeline, but the game does not yet contain audible finished Arabic, Turkish, or English actor dubbing. Recording and importing those assets is still required.


## Current repository voice assets and integration boundary

Two clean source WAVs are committed under `Content/Audio/Voice/`: Arabic `Omega Commander Arabic Clean.wav` (428,646 bytes) and Turkish `Omega Commander Turkish Clean.wav` (383,590 bytes), both for `OPZ_002`. The tracker correctly remains `GENERATED_HEYGEN / NOT_IMPORTED / NOT_TESTED`: a committed WAV source is not the same thing as an Unreal-imported SoundWave or a verified in-game take.

The editor import script and startup bank-load code are committed. They have not yet been executed/compiled in Unreal in this environment. The subtitle UMG widget, complete cinematic/mission event wiring, and Android playback QA remain outstanding.
