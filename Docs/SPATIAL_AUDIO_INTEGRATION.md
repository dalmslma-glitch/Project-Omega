# PROJECT OMEGA — Spatial Audio Integration

## Runtime components
- `OmegaSpatialAudioManager`: persistent runtime service, pooled one-shot sources, logarithmic 3D attenuation, optional mixer routing, and saved volume preferences.
- `OmegaAmbientZone`: trigger volume for authored local ambience such as indoor machinery, wind shelters, rain cover, or distant battle beds.

## Unity setup
1. Add one `OmegaSpatialAudioManager` GameObject to the bootstrap/lobby scene. It persists across scene loads.
2. Create an Audio Mixer with groups named Master, SFX, Ambience, Voice, and Music; assign the corresponding group references in the Inspector.
3. Add authored, licensed AudioClips to weapon, explosion, vehicle, voice, and environment components and call the manager methods from their gameplay events.
4. Add `OmegaAmbientZone` to a trigger volume and assign its loop clip. Ensure the player collider uses the Player tag.
5. Keep dialogue language selection in `OmegaRadioVoiceController`; route its selected language clip to `PlayVoiceAt` or a dedicated voice source.

## Integration boundary
This commit supplies the reusable audio runtime and zone primitive only. It does not create or claim any recorded gunshots, engines, weather loops, or Arabic/Turkish/English voice performances. Audio Mixer assets, authored recordings, scene references, and event hookups still require Unity Editor integration and listening QA on Android.

## Notes
- Pool size is intentionally bounded to avoid unbounded AudioSource creation on mobile.
- One-shot playback is spatial by default; music and global ambience remain 2D.
- `SetWorldAmbience(null)` stops the current loop. A future ambience-state controller should restore the correct global weather bed after leaving a zone.
- Mixer groups should implement exposed volume parameters if live slider control is needed; saved scalar values are currently retained as runtime preferences.
