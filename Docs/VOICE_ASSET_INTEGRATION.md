# Voice asset integration — engineering handoff

**Date:** 2026-12-24  
**Scope:** Operation Zero, first clean Commander takes.

## Repository source files — verified committed

The following binary WAV files are present in `Content/Audio/Voice/` on branch `feature/omega-core-gameplay-spec`:

| Dialogue ID | Language | Repository file | Size | Tracker key | State |
|---|---|---|---:|---|---|
| OPZ_002 | Arabic | `Omega Commander Arabic Clean.wav` | 428,646 bytes | `VO_OPZ_002_AR` | Source committed; Unreal import pending |
| OPZ_002 | Turkish | `Omega Commander Turkish Clean.wav` | 383,590 bytes | `VO_OPZ_002_TR` | Source committed; Unreal import pending |
| OPZ_002 | English | Not available | — | `VO_OPZ_002_EN` | Awaiting a real English take |

The Arabic and Turkish repository files match the sizes of the clean WAVs supplied for this project. Their current filenames are descriptive and map to the tracker keys above.

Original HeyGen Library references:
- Arabic item: `a5df7baa-0451-49fc-8b8d-463540b48061` (4.688 s).
- Turkish item: `a66d326b-de0a-4f99-9491-6b6b4f69134d` (4.177 s).

Clean source lines:
- AR: “أسمعك بوضوح. الفريق جاهز، وننتظر الإشارة.”
- TR: “Seni net duyuyorum. Ekip hazır, işareti bekliyoruz.”
- EN: “Loud and clear. The team is ready and standing by.” (English take has not been generated.)

## Unreal Editor integration procedure

1. Open the project in Unreal Editor. Enable **Python Editor Script Plugin** and **Editor Scripting Utilities** if they are not already enabled, then restart the editor.
2. Run `Tools/Unreal/ImportCommanderVoice.py` using **Tools → Execute Python Script**. The script imports the committed WAV sources if needed, creates/updates `/Game/Dialogue/DA_OperationZero_DialogueBank`, assigns Arabic and Turkish SoundWave references to `OPZ_002`, and saves the Data Asset.
3. Confirm that Unreal created native SoundWave assets under `/Game/Audio/Voice`. Verify sample rate, bit depth, channel count, and that each asset plays in the editor.
4. Confirm that `/Game/Dialogue/DA_OperationZero_DialogueBank` contains `OPZ_002`, with Arabic audio/subtitle paired only with Arabic and Turkish paired only with Turkish. English remains unassigned.
5. `UOmegaDialogueSubsystem::Initialize` now attempts to load this fixed Data Asset path automatically. Restart PIE after the asset exists and verify the subsystem has the bank. Set the saved voice language before mission dialogue is played.
6. Verify in PIE: Arabic selection plays Arabic audio and subtitle; Turkish selection plays Turkish audio and subtitle; English selection does not play an Arabic/Turkish substitute; missing audio fails safely; repeat playback works.
7. Package ARM64 and repeat the language/playback checks on a physical Android device.
8. Only after successful import and runtime checks, change tracker ImportStatus to `IMPORTED` and InEngineQA to `QA_PASSED`.

## Current technical boundary

The C++ dialogue types and subsystem support localized subtitle lookup, language selection, and `USoundBase` playback. They do not automatically discover WAV files, create SoundWave imports, create a DialogueBank Data Asset, or assign that bank at startup. The repository now contains the two source WAVs, but no editor-generated SoundWave/`.uasset` references or in-engine playback verification have been produced in this workspace.

## Production coverage

Operation Zero has 36 dialogue IDs × 3 languages = 108 planned voice assets. The two committed takes cover 2 of 108 slots. The remaining 106 slots require real approved audio generation/recording. No scenario is complete until its required language takes are imported and pass in-engine QA.