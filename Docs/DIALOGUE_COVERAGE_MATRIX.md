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
| Sovereignty Recovery — Operation Silence | Commander, squad, allies, civilians, fictional antagonists | Pending | Pending | Pending | Planned |
| Sovereignty Recovery — Steel Roar | Commander, squad, allies, civilians, fictional antagonists | Pending | Pending | Pending | Planned |
| Sovereignty Recovery — Sky of Fire | Commander, squad, allies, civilians, fictional antagonists | Pending | Pending | Pending | Planned |
| Urban arc — Concrete Conquest | Commander, squad, civilians, fictional antagonists | Pending | Pending | Pending | Planned |
| Urban arc — Bridge of Resolve | Commander, squad, civilians, fictional antagonists | Pending | Pending | Pending | Planned |
| Urban arc — The Capital Signal | Commander, squad, civilians, fictional antagonists | Pending | Pending | Pending | Planned |
| Tokyo-inspired — The Darkness Protocol | Commander, squad, local characters, allies, fictional antagonists | Pending | Pending | Pending | Planned |
| London arc — The Fog of Betrayal (chapter umbrella) | Commander, squad, witnesses, civilians, fictional antagonists | Pending | Pending | Pending | Planned |
| London sub-mission — Ghost Walk | Commander, witnesses, local contacts | Pending | Pending | Pending | Planned |
| London sub-mission — The Shard Archive | Commander, trapped civilian, local contacts | Pending | Pending | Pending | Planned |
| London sub-mission — False Signal | Commander, witnesses, squad, conflicting sources | Pending | Pending | Pending | Planned |
| London sub-mission — The Fog Lifts | Commander, revealed character(s), squad | Pending | Pending | Pending | Planned |
| New York-inspired — Steel Horizon / Steel Inferno (title unresolved) | Commander, squad, civilians, allies, fictional antagonists | Pending | Pending | Pending | Planned |
| The Citadel / War Room | Commander, squad, mission staff, visitors | Pending | Pending | Pending | Planned |
| Living Memories — mission outcome archive interactions | Commander, squad, recorded characters | Pending | Pending | Pending | Planned |
| Sovereignty Charter — values and ending branches | Commander, squad, branching character cast | Pending | Pending | Pending | Planned |
| Living Memories / post-campaign scenes | Commander, squad, recorded characters | Pending | Pending | Pending | Planned |
| Sovereignty Charter / endings | Commander, squad, branching character cast | Pending | Pending | Pending | Planned |
| Survival mode and long challenges | Commander, squad, announcer, event characters | Pending | Pending | Pending | Planned |
| Side missions and optional encounters | All characters with spoken lines | Pending | Pending | Pending | Planned |

## Regional environment coverage — Syria-inspired chapter set

The approved design calls for fictionalized environments inspired by all 14 Syrian governorates. These are regional environment coverage items, not an assumption that each governorate must become a separate mission. Narrative mission names, speaking cast, and sequence for each region remain to be authored and approved.

| Region inspiration | Scenario / dialogue coverage |
|---|---|
| Damascus | Planned — fictionalized setting; mission breakdown pending |
| Rural Damascus | Planned — fictionalized setting; mission breakdown pending |
| Aleppo | Planned — fictionalized setting; mission breakdown pending |
| Homs | Planned — fictionalized setting; mission breakdown pending |
| Hama | Planned — fictionalized setting; mission breakdown pending |
| Latakia | Planned — fictionalized setting; mission breakdown pending |
| Tartus | Planned — fictionalized setting; mission breakdown pending |
| Idlib | Planned — fictionalized setting; mission breakdown pending |
| Deir ez-Zor | Planned — fictionalized setting; mission breakdown pending |
| Raqqa | Planned — fictionalized setting; mission breakdown pending |
| Hasakah | Planned — fictionalized setting; mission breakdown pending |
| Daraa | Planned — fictionalized setting; mission breakdown pending |
| Suwayda | Planned — fictionalized setting; mission breakdown pending |
| Quneitra | Planned — fictionalized setting; mission breakdown pending |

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
