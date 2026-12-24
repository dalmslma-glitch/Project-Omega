# Voice asset integration — engineering handoff

**Date:** 2026-12-24  
**Scope:** Operation Zero, first clean Commander takes.

## Approved generated sources

| Dialogue ID | Language | Project asset name | HeyGen Library item | Duration | Current state |
|---|---|---|---|---:|---|
| OPZ_002 | Arabic | VO_OPZ_002_AR.wav | a5df7baa-0451-49fc-8b8d-463540b48061 | 4.688 s | Generated; not imported |
| OPZ_002 | Turkish | VO_OPZ_002_TR.wav | a66d326b-de0a-4f99-9491-6b6b4f69134d | 4.177 s | Generated; not imported |
| OPZ_002 | English | VO_OPZ_002_EN.wav | — | — | Blocked: free speech allowance exhausted |

The generated scripts are the clean source lines, without spoken direction tags:
- AR: “أسمعك بوضوح. الفريق جاهز، وننتظر الإشارة.”
- TR: “Seni net duyuyorum. Ekip hazır, işareti bekliyoruz.”
- EN: “Loud and clear. The team is ready and standing by.”

## Required integration procedure

1. Download the two ready WAV assets from the HeyGen Library. The signed download URLs are temporary; use the item IDs above to obtain fresh links when importing.
2. Inspect each WAV's actual encoding. The production target is 48 kHz, 24-bit PCM, mono. Convert only when necessary; preserve the untouched source masters outside the Unreal import folder.
3. Place the approved files in `Content/Audio/Voice/` using the exact tracker asset names.
4. Import through Unreal Editor so Unreal creates native SoundWave assets. Do not hand-author fake `.uasset` files or commit placeholders.
5. Create/update an editor-authored `UOmegaDialogueBank` Data Asset. For `OPZ_002`, add Arabic and Turkish subtitles plus their matching SoundWave references. Leave English voice empty until the real take exists; subtitle fallback must not imply that an English recording exists.
6. Bind the DialogueBank to `UOmegaDialogueSubsystem` during GameInstance startup. Set the user's saved language before playing mission dialogue.
7. Verify subtitle language, audio language, timing, missing-asset behavior, repeat playback, and save/load in PIE. Then package ARM64 and repeat on a physical Android device.
8. Only after the above checks pass, update tracker fields to `IMPORTED` and `QA_PASSED`.

## Current technical boundary

The C++ dialogue types and subsystem provide language selection, localized subtitle lookup, SoundBase playback, fallback and saved language preference. They do not automatically discover WAV files or create Unreal Data Assets. The two generated files are currently stored in HeyGen, not in this Git repository, and are not yet audible in-game.

## Production coverage

Operation Zero currently has 36 dialogue IDs × 3 languages = 108 planned voice assets. The two generated takes cover only 2 of 108 slots. The remaining 106 require real approved audio generation/recording. No scenario is complete until all of its required language takes are imported and pass in-engine QA.
