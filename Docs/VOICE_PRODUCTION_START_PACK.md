# PROJECT OMEGA — Voice Production Start Pack

**Production status:** PRE-PRODUCTION PACKAGE WITH TWO SOURCE TAKES — two clean HeyGen Commander takes (Arabic and Turkish for OPZ_002) are generated and committed as WAV source files; neither is imported into Unreal or QA-tested.
**Scope in this pack:** Operation Zero, 36 dialogue IDs, 3 languages, 108 individual voice assets.

## Locked creative direction

### Commander — OMEGA Elite Anime Commander
A distinct fictional male character voice, not a copy or transformation of the user's voice. Smooth, warm low-mid register; clear resonance; confident anime-cinematic authority. Avoid heavy rasp, gravel, distortion, excessive bass, and constant shouting. The performance should sound composed and charismatic, with controlled intensity and natural breath.

### Language casting
Record separate native or fluent professional performances for Arabic, Turkish, and English. Keep character identity and emotional intention consistent, while allowing natural phrasing in each language. Do not use one language's take as a substitute for another.

## Recording deliverables

- 108 language-specific voice assets for the current Operation Zero script (36 DialogueIds × 3 languages). OPZ_002 currently has two source WAVs (AR/TR); 106 language slots remain without approved audio.
- Preferred master: WAV, 48 kHz, 24-bit PCM, mono.
- Capture clean, dry dialogue with no music, ambience, or baked-in reverb.
- Record two takes per line: natural/intimate and cinematic/stronger. Mark the selected take in notes.
- Leave approximately 0.5 seconds of clean room tone at the head and tail.
- Keep peaks safely below clipping; no normalization that raises noise.
- Deliver radio-filter variants as separate files only where required; preserve clean master takes.
- File names must match the AssetName column in the manifest exactly.

## Character direction
- **Commander:** Smooth warm low-mid male; resonant, confident anime-cinematic; no heavy rasp; emotional range calm to decisive.
- **Saqr:** Clear measured male; intelligent, composed, precise diction.
- **Jabal:** Warm sturdy male; friendly and reassuring; mild texture only.
- **Lilith:** Clear confident female; alert, concise, controlled urgency.
- **Omicron:** Thoughtful measured voice; technical, calm, never robotic.
- **Training Control:** Neutral broadcast voice; clean diction; radio variant as separate mix.
- **Simulated Teammate:** Natural young-adult voice; vulnerable urgency; emotionally believable.

## Mix and QA
- Dialogue intelligibility takes priority over effects and music.
- Use corrective EQ only where needed; gentle high-pass around 70–90 Hz if rumble exists.
- Use transparent compression around 2:1–3:1, modest gain reduction, and careful de-essing.
- Keep reverb subtle on cinematic dialogue; radio processing is separate and restrained.
- Loudness-match the three language versions by perceived level, not merely peak.
- Review on phone speakers and headphones.
- A line passes only when the correct language, speaker, subtitle, timing, and audio asset all match in Unreal.

## Unreal import and integration
1. Import WAV masters into the project's voice content folder using the exact manifest asset names.
2. Create/update the OmegaDialogueBank Data Asset with the same stable DialogueId.
3. Assign Arabic, Turkish, and English Sound assets to their matching localized entries.
4. Verify language selection, subtitle event, playback, fallback behavior, and save/load.
5. Play every branch in all three languages in Unreal; attach QA evidence before marking complete.

## Current blockers
- No audio-generation or voice-recording service is connected in this workspace.
- No actor takes have been supplied for these 108 slots.
- Therefore this pack starts and organizes production, but it does not fabricate audio or mark recordings as complete.
