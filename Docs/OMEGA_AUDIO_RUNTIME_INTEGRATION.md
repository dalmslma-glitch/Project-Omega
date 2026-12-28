# PROJECT OMEGA — Runtime Audio Hookup

This update extends the existing Unreal Engine 5.6 gameplay code; it does not switch the production project to Unity.

## Weapon audio
Each `FOmegaWeaponSlotDefinition` now exposes optional Fire, Reload, Equip, and Empty Magazine sounds. Fire playback already uses `UGameplayStatics::PlaySoundAtLocation`; reload, equip, and empty-magazine cues are now hooked to their gameplay events. Assign licensed, authored SoundBase assets in the weapon definitions/Blueprint defaults.

## Ground vehicle engine
`AOmegaArcadeVehiclePawn` now owns a spatial `UAudioComponent` and an optional looping engine sound. When an engine loop is assigned, volume follows vehicle motion/possession and pitch follows normalized speed. The component is attached to the vehicle root, so Unreal spatialization follows its world position.

## Mobile/audio production notes
- Leave sound references empty until approved audio assets are imported; no fake recordings or placeholder claims.
- Configure Sound Attenuation assets for weapon reports and engine loops in the Editor for desired indoor/outdoor falloff and occlusion.
- Dialogue remains on the existing `UOmegaDialogueSubsystem` language pipeline; commander/character recordings must pass import and in-engine QA for Arabic, Turkish, and English separately.
- This is source-level integration only. Unreal compilation, asset assignment, audio mix tuning, and Android listening tests remain required.
