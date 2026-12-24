# Combat System — Initial Runtime Implementation

## Included in source
- Player-owned combat component with magazine and reserve ammunition.
- Fire-rate limiting, reload timer, configurable damage and trace range.
- Camera/eye-view hitscan trace on the Visibility channel.
- Point damage routed through Unreal's damage system.
- Blueprint-callable Fire/Reload methods and read-only ammunition state.

## Integration
The component is attached to the default player character. Input actions are configured in DefaultInput.ini for keyboard/gamepad testing. A production weapon still needs authored weapon meshes, animation montages, muzzle/impact effects, audio, recoil, aim-down-sights, weapon switching, touch HUD controls, and balancing.

## Limitations / verification
This is a first functional gameplay code layer, not a finished weapon experience. It has not been compiled with Unreal Engine 5.6 or tested in PIE/Android. Target actors must implement damage handling for visible health effects. Mobile touch controls and network/multiplayer behavior are out of scope; the game is offline single-player.
