# PROJECT OMEGA — Arabic, Turkish and English Dubbing

## Runtime system added

The C++ module now contains:
- `EOmegaVoiceLanguage`: Arabic, Turkish, and English voice choices.
- `UOmegaDialogueBank`: a Data Asset containing dialogue IDs, localized subtitles, and optional voice Sound assets for each language.
- `UOmegaDialogueSubsystem`: Blueprint-callable language selection, dialogue playback, subtitle retrieval, and save-game preference integration.
- `OnSubtitleChanged`: event for a UMG subtitle widget or cinematic subtitle track.

Arabic is the default voice language. If a selected language has no entry, the subsystem falls back to another available localized entry. A subtitle can still be shown when a recording is not yet assigned; `PlayDialogue` returns false when the selected line has no playable audio asset.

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

## Honest content status

The language-selection, localized-text, audio-reference, playback, and save-preference code is source implementation only and has not been compiled or tested in Unreal Editor. No final voice recordings or imported Sound Wave assets are included yet. Therefore the project now has a real dubbing integration pipeline, but the game does not yet contain audible finished Arabic, Turkish, or English actor dubbing. Recording and importing those assets is still required.
