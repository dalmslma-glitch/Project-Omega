# PROJECT OMEGA — Dialogue & Dubbing Coverage Matrix

**Policy:** 100% of authored narrative scenarios must receive recorded Arabic, Turkish, and English voice performances. This matrix tracks coverage; listing a scenario does not mean its script or recordings exist yet.

## Status key

- `Planned`: scenario is named in the current design; full dialogue script is not locked.
- `Script draft`: dialogue text is being authored and reviewed.
- `Recorded`: all required character performances have been recorded in all three languages.
- `Integrated`: audio assets, subtitles, and playback events are wired in Unreal.
- `QA passed`: all three language versions have been played and checked in-engine.

No scenario may be called voice-complete before `QA passed`.

## Campaign and hub coverage

| Scenario / content group | Required speaking roles / coverage | Arabic | Turkish | English | Overall |
|---|---|---:|---:|---:|---|
| Bootcamp / Operation Zero | Commander, Saqr, Jabal, Lilith, Omicron, training voices | Pending | Pending | Pending | Script draft (Draft 01) |
| Sovereignty Recovery — Operation Silence | Commander, squad, allies, civilians, antagonists | Pending | Pending | Pending | Planned |
| Sovereignty Recovery — Steel Roar | Commander, squad, allies, civilians, antagonists | Pending | Pending | Pending | Planned |
| Sovereignty Recovery — Sky of Fire | Commander, squad, allies, civilians, antagonists | Pending | Pending | Pending | Planned |
| Urban arc — Concrete Conquest | Commander, squad, allies, civilians, antagonists | Pending | Pending | Pending | Planned |
| Urban arc — Bridge of Resolve | Commander, squad, allies, civilians, antagonists | Pending | Pending | Pending | Planned |
| Urban arc — The Capital Signal | Commander, squad, allies, civilians, antagonists | Pending | Pending | Pending | Planned |
| Tokyo-inspired — The Darkness Protocol | Commander, squad, local characters, allies, antagonists | Pending | Pending | Pending | Planned |
| London-inspired — The Fog of Betrayal | Commander, squad, witnesses, civilians, antagonists | Pending | Pending | Pending | Planned |
| New York-inspired — Steel Horizon / Steel Inferno | Commander, squad, civilians, allies, antagonists | Pending | Pending | Pending | Planned |
| The Citadel / War Room | Commander, squad, mission staff, visitors | Pending | Pending | Pending | Planned |
| Living Memories / post-campaign scenes | Commander, squad, recorded characters | Pending | Pending | Pending | Planned |
| Sovereignty Charter / endings | Commander, squad, branching character cast | Pending | Pending | Pending | Planned |
| Survival mode and long challenges | Commander, squad, announcer, event characters | Pending | Pending | Pending | Planned |
| Side missions and optional encounters | All characters with spoken lines | Pending | Pending | Pending | Planned |

## Required line-level manifest fields

Every line in the dialogue bank must have:

- Stable `DialogueId` and scenario ID.
- Character / speaker ID and language.
- Final script text and subtitle text.
- Performance direction (emotion, delivery, pace).
- Audio asset path and recording/take identifier.
- Optional radio filter / cinematic context.
- Branch condition or gameplay trigger, if applicable.
- Review state: script, recording, integration, and in-engine QA.

## Recording standards

- Use separate native-speaker actors for Arabic, Turkish, and English.
- Preserve character identity and emotional intent across language versions; adapt phrasing naturally rather than translating word-for-word where it sounds unnatural.
- Record clean dialogue and radio-filtered variants when the scene requires comms.
- Capture alternate takes for major emotional or branching scenes.
- Never synthesize or clone a real person's voice without explicit permission and rights.
- Track actor consent, usage rights, session metadata, and asset ownership.

## Current truthful status

The repository contains the dialogue data structures, strict language selection/playback source pipeline, subtitle event, and save preference. Operation Zero has a trilingual script draft with 36 unique DialogueIds, matched exactly by 108 tracker slots (36 × AR/TR/EN). Two clean Commander source WAVs for OPZ_002 (Arabic and Turkish) are committed in Content/Audio/Voice, but remain NOT_IMPORTED and NOT_TESTED. The remaining 106 language slots have no approved recordings. Complete campaign scripts, imported SoundWave assets, the in-engine subtitle widget/event wiring, and voice QA are not complete. Scenario-level language columns therefore remain Pending. The structural GitHub workflow validates source/manifest integrity; it is not a voice-recording or Unreal compilation test.
