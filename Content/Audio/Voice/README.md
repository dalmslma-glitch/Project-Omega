# PROJECT OMEGA — Voice Asset Folder

Approved clean WAV source files for Operation Zero are committed here. Unreal Editor must import them to create native SoundWave assets; the WAV files alone are not yet linked to a DialogueBank Data Asset.

Required languages: Arabic (AR), Turkish (TR), English (EN).
Preferred production master: WAV, 48 kHz, 24-bit PCM, mono. Verify source encoding before any conversion; preserve clean masters and keep radio-processed variants separate.

## OPZ_002 — Commander (source files committed)

| Language | Committed source file | Size | Dialogue asset key | State |
|---|---|---:|---|---|
| Arabic | `Omega Commander Arabic Clean.wav` | 428,646 bytes | `VO_OPZ_002_AR` | SOURCE_COMMITTED_PENDING_UE_IMPORT |
| Turkish | `Omega Commander Turkish Clean.wav` | 383,590 bytes | `VO_OPZ_002_TR` | SOURCE_COMMITTED_PENDING_UE_IMPORT |
| English | Not available | — | `VO_OPZ_002_EN` | Awaiting a real English take |

The Arabic and Turkish files match the clean source file sizes previously supplied to the project. Their repository filenames are descriptive; the tracker asset keys remain `VO_OPZ_002_AR` and `VO_OPZ_002_TR`.

## Required next steps in Unreal Editor

1. Open the project in Unreal Editor and allow both WAV files to import from this folder.
2. Confirm the resulting SoundWave assets appear under `/Game/Audio/Voice` and inspect their imported sample rate, bit depth, and channel count.
3. Open or create the editor-authored `UOmegaDialogueBank` Data Asset.
4. Add dialogue ID `OPZ_002`; assign the Arabic SoundWave only to Arabic and the Turkish SoundWave only to Turkish. Do not populate English with a substitute.
5. Bind the bank to `UOmegaDialogueSubsystem`, then test language selection, subtitles, playback, missing-language behavior, and repeat playback in PIE.
6. Package and test on Android before marking the rows `IMPORTED` / `QA_PASSED`.

Do not fabricate .uasset files or mark a take QA-passed before it is heard in-engine.