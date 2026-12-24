# PROJECT OMEGA — Arabic, Turkish and English Dubbing

## Runtime system added

The C++ module now contains:
- `EOmegaVoiceLanguage`: Arabic, Turkish, and English voice choices.
- `UOmegaDialogueBank`: a Data Asset containing dialogue IDs, localized subtitles, and optional voice Sound assets for each language.
- `UOmegaDialogueSubsystem`: Blueprint-callable language selection, dialogue playback, subtitle retrieval, and save-game preference integration.
- `OnSubtitleChanged`: event for a UMG subtitle widget or cinematic subtitle track.

Arabic is the default voice language. If a selected language has no entry, the subsystem falls back to another available localized entry. A subtitle can still be shown when a recording is not yet assigned; `PlayDialogue` returns false when the selected line has no playable audio asset.

## Mandatory coverage rule — every scenario

Dubbing is a release requirement for **100% of authored scenarios**, not only the Commander or the main cinematic scenes. A scenario cannot be marked complete while any required spoken line lacks a recorded Arabic, Turkish, and English version. This applies to:

- Main campaign cinematics, introductions, transitions, and endings.
- Every mission briefing, objective update, debrief, and choice branch.
- Commander, squad, allies, civilians, antagonists, and other speaking characters.
- Combat barks, acknowledgements, warnings, rescue conversations, exploration dialogue, and radio communications.
- Survival mode, challenge events, side missions, hub/War Room conversations, and replay variations.

Each spoken line must use one stable DialogueId across languages. Each language gets its own native-speaker performance; translated subtitles alone do not count as dubbing. If a line is intentionally silent, mark it as non-spoken in the script/coverage manifest rather than leaving a missing audio slot.

## Unreal Editor content setup

1. Compile the ProjectOmega C++ module in Unreal Engine 5.6.
2. Create a Data Asset based on `OmegaDialogueBank`, for example `DA_OmegaDialogue_Main`.
3. Add stable IDs such as `INTRO_COMMANDER_001`, `MISSION_SYRIA_BRIEF_001`, and `SQUAD_CONTACT_001`.
4. For every ID, add Arabic, Turkish, and English localized entries.
5. Enter professionally translated subtitles and assign the matching imported Sound Wave or Dialogue Voice asset to each `VoiceAudio` field.
6. In the main menu/settings Blueprint, get the Game Instance subsystem `OmegaDialogueSubsystem`, call `SetDialogueBank`, and offer Arabic/Turkish/English selection with `SetVoiceLanguage`.
7. Bind `OnSubtitleChanged` to the subtitle widget. Call `PlayDialogue` from mission events and cinematic sequences.
8. Load the save game and call `ApplySavedVoiceLanguage`; before saving, call `WriteVoiceLanguageToSave`.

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
