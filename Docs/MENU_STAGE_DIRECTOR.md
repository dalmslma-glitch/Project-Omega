# Main Menu Stage Director — Runtime Integration

**Status:** C++ staging/camera controller added; Unreal Editor scene assembly and validation pending.

## What the code provides

- `AOmegaMenuStageDirector` is a placeable actor for the future `/Game/Maps/L_MainMenu` level.
- Its camera begins at a configurable wide offset and performs a smooth seven-second dolly toward the authored final framing.
- The intro can be skipped through the Blueprint-callable `SkipIntro` function.
- An optional helicopter rotor scene component can be spun independently; the speed is configurable for mobile performance.
- The director exposes instance references for the Commander, squad, helicopter, and tank so the editor scene can be wired without hard-coded asset paths.
- `StartCampaign` opens only the explicitly configured campaign map and checks that the package exists first. If it is missing, it logs a warning and calls the Blueprint event `NotifyCampaignMapUnavailable` rather than guessing a map.

## Editor wiring

1. Compile the ProjectOmega module in Unreal Engine 5.6.
2. Create `/Game/Maps/L_MainMenu` and place one `AOmegaMenuStageDirector`.
3. Add the approved Commander and companion actors, helicopter and tank staging actors; assign their references on the director.
4. Assign the helicopter's rotor scene component if the imported model exposes one.
5. Set camera offsets/rotation after framing the actual character and vehicles.
6. Implement the menu widget's Skip action with `SkipIntro`, and its Start action with `StartCampaign`.
7. Set CampaignMap only after `/Game/Maps/L_OperationZero` exists and has been validated.
8. Implement `NotifyCampaignMapUnavailable` in the menu Blueprint to show a localized development-safe message.

## Not included / not claimed

The repository currently has no authored `.umap` or `.uasset` scene assets. This C++ director does not create character meshes, the user's face, squad models, vehicles, smoke, dust, animations, Sequencer tracks, or menu buttons. It is not yet compiled or tested in Unreal, and it does not produce an APK. Keep the Commander face slot neutral until the user's approved reference is accessible.
