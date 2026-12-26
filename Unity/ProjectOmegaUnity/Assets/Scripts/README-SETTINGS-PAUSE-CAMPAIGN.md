# PROJECT OMEGA — Settings, Pause and Campaign Selection

## OmegaGameSettings
1. Add `OmegaGameSettings` to a persistent settings object or the settings panel.
2. Optional: assign an AudioMixer and expose float parameters named `MusicVolume` and `EffectsVolume`, or enter the parameter names used by your mixer.
3. Assign the music/effects sliders and subtitles Toggle if present.
4. Connect Slider OnValueChanged(float) to `SetMusicVolume` / `SetEffectsVolume`.
5. Connect Toggle OnValueChanged(bool) to `SetSubtitles`.
6. Connect a reset button to `ResetSettings`.

If no AudioMixer is assigned, the preferences are still stored, but separate music/effects routing must be configured in the audio setup.

## OmegaPauseController
1. Add it to an always-active gameplay manager object, not an object that is disabled when the pause panel closes.
2. Assign the pause panel root to `pauseRoot`.
3. Connect the pause button to `Pause`, the resume button to `Resume`.
4. Optional: connect a restart button to `RestartCurrentScene`.
5. For return to lobby, call `QuitToMainMenu` and provide the exact lobby scene name.
6. Add all target scenes to Build Settings. The controller restores timeScale when disabled or destroyed.

## OmegaMissionSelectController
1. Add the controller to the campaign selection scene.
2. Populate the missions array in the Inspector.
3. Give every mission a unique missionId, display name, description and exact scene name.
4. Set requiredCompletedMissions to 0 for the first mission, 1 for the second, and so on.
5. Add every mission scene to Build Settings.
6. Wire each mission card/button to `SelectMission(index)`; wire Play to `LaunchSelectedMission`.
7. Subscribe to `onMissionLocked` to show a locked message.

## Save behaviour
- Character choice, audio levels and subtitles use local PlayerPrefs JSON.
- Mission objectives are saved by missionKey.
- Completed campaign mission unlock count increments only once per unique missionKey.
- This is local device storage, not cloud sync or anti-cheat protected.

## Important
These are runtime scripts and Inspector setup guides. They do not create Unity scenes, UI prefabs, audio mixers, 3D assets, or Build Settings automatically. Compile and test in the target Unity Editor before shipping.
