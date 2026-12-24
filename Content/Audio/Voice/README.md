# PROJECT OMEGA — Voice Asset Drop Folder

Place approved, clean WAV master recordings here, preserving the exact `AssetName` values in `Docs/VOICE_PRODUCTION_TRACKER.csv`.

Required languages: Arabic (AR), Turkish (TR), English (EN).
Preferred format: WAV, 48 kHz, 24-bit PCM, mono. Keep radio-processed variants separate from clean masters. Do not commit placeholder, silent, or fabricated files as completed dialogue.

## Current import state — 2026-12-24

Two clean HeyGen Commander takes have been generated for `OPZ_002`:
- Arabic `VO_OPZ_002_AR`: 4.688 seconds; HeyGen Library item `a5df7baa-0451-49fc-8b8d-463540b48061`.
- Turkish `VO_OPZ_002_TR`: 4.177 seconds; HeyGen Library item `a66d326b-de0a-4f99-9491-6b6b4f69134d`.

These are external HeyGen Library assets, not files in this directory yet. They must be downloaded, checked for sample rate/bit depth/channel count, normalized to the project's master spec if needed, copied here under the exact names above, imported into Unreal as SoundWave assets, assigned to the corresponding language entries in a DialogueBank Data Asset, and tested in PIE and on Android before their tracker state can become IMPORTED / QA_PASSED.

No placeholder or generated metadata file is a substitute for the actual WAV bytes.
