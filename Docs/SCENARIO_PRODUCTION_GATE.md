# PROJECT OMEGA — Scenario & Dialogue Production Gate

**Purpose:** prevent any mission, cinematic, branch, side activity, or survival event from being called complete while its story, localization, audio, gameplay triggers, or QA is missing.

## 1. Scenario identity and narrative lock

Every scenario must have:
- A stable ScenarioId, title, campaign/region, sequence position, and prerequisite/unlock condition.
- A one-paragraph narrative purpose, player objective, stakes, and continuity notes.
- A start trigger, playable beats, checkpoints, success/failure conditions, retry behavior, and debrief/exit state.
- A cast list with stable SpeakerIds and character pronunciation notes.
- A list of every spoken line, radio call, cinematic line, combat bark, acknowledgement, subtitle-only cue, and optional conversation.
- A branch map for every player choice, including mutually exclusive lines and shared convergence lines.
- Explicitly marked silent beats; silence must never be represented by an accidentally missing dialogue asset.

## 2. Dialogue line record

Every spoken line must have:
- Stable unique DialogueId, ScenarioId, SpeakerId, scene/sequence, and trigger/branch condition.
- Locked source-language text and reviewed Arabic, Turkish, and English adaptations.
- Performance direction: emotional intent, delivery, pace, pronunciation, radio/cinematic treatment.
- Three independent language-specific audio slots (AR/TR/EN); no language may borrow another language's recording.
- Audio source filename, take/version, duration, sample rate, bit depth, channel count, loudness review, and rights/consent metadata.
- Subtitle text and timing/visibility rules, including safe-area and RTL review.
- Recording, edit, import, integration, and in-engine QA states with evidence.

## 3. Recording and localization gate

- Use a distinct approved performance in Arabic, Turkish, and English for each spoken line.
- Review meaning, character intent, names, idioms, and continuity with a fluent reviewer for each language.
- Record clean masters; create radio processing as a separate variant, not destructive processing of the master.
- Check clipping, noise, breath edits, intelligibility, perceived loudness, and phone-speaker playback.
- Preserve the same character identity across languages while allowing natural localized phrasing.
- Never mark a line recorded from a script, placeholder, silent file, or generated metadata. The actual audio bytes must exist.

## 4. Unreal integration gate

- Import each approved WAV through Unreal Editor to create native SoundWave assets.
- Confirm each asset opens and plays in the editor; inspect imported encoding and duration.
- Add all localized subtitle/audio references to the DialogueBank Data Asset.
- Bind the bank at runtime and verify that the packaged build cooks all dynamically loaded dialogue/audio assets.
- Connect line events to the actual mission, cinematic, radio, branch, and gameplay triggers.
- Bind subtitle events to a real UMG subtitle widget with timing, speaker labels where required, RTL layout, safe areas, and accessibility settings.
- Confirm a missing language take fails safely and never plays a different language.

## 5. Branch and continuity gate

For every choice:
- Test each branch independently from a clean save.
- Verify only the selected branch's dialogue plays.
- Verify shared follow-up lines play once and in the correct order.
- Verify the selected choice and consequences persist through save/load and mission restart.
- Verify skip, replay, pause/resume, and subtitle/audio settings do not desynchronize dialogue.
- Verify no line is orphaned, duplicated, unreachable, or triggered after the scenario has ended.

## 6. Required QA evidence

A scenario may be marked APPROVED only after:
- Script and all three translations are locked.
- Every spoken line has three real approved language recordings.
- Every recording is imported and referenced by the correct language entry.
- All branches, subtitles, timing, and event triggers pass in Unreal PIE.
- The complete scenario is played through in Arabic, Turkish, and English.
- Packaged ARM64 Android playback is checked on a named physical device.
- Performance, memory, thermal behavior, touch controls, save/load, and failure/retry paths are checked.
- Evidence is attached: build/commit, device/OS, test date, language, branch path, and issue list.

## 7. Current baseline — Operation Zero

- Scenario: `OPZERO_MAIN`; Draft 01; seven scenes including both choice branches.
- Script/manifest integrity: 36 unique DialogueIds; 108 language slots; script IDs match tracker IDs exactly.
- Actual source audio: OPZ_002 Arabic and Turkish WAV files are committed in `Content/Audio/Voice/`.
- Remaining voice gaps: 106 of 108 language slots have no approved audio.
- Unreal import, Data Asset creation by editor script, subtitle widget, event wiring, PIE playback, Android package, and device QA remain pending.
- Therefore Operation Zero remains **SCRIPT DRAFT / NOT INTEGRATED / NOT QA PASSED**.

## 8. Scenario status vocabulary

Use these states consistently:
`PLANNED` → `SCRIPT_DRAFT` → `SCRIPT_LOCKED` → `PARTIAL_RECORDED` → `RECORDED_ALL_LANGUAGES` → `IMPORTED` → `INTEGRATED` → `PIE_QA_PASSED` → `ANDROID_QA_PASSED` → `APPROVED`.

A state may advance only when its exit evidence exists. A CI structural check is not a substitute for Unreal compilation, recording review, or device QA.
