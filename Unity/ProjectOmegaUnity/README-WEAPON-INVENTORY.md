# Weapon inventory and AI weapon setup

## Player weapon slots
1. Add one WeaponInventory component to the player root.
2. Add each WeaponController to a weapon object under the player, or drag the components into the inventory's Weapons list in slot order.
3. Set Starting Slot to the desired initial weapon. The inventory enables only the selected WeaponController.
4. Add MobileCombatInput to the player and assign its WeaponInventory field.
5. Connect UI Button OnClick events to NextWeaponPressed, PreviousWeaponPressed, or SelectWeaponSlot (use an integer argument for the slot).
6. Connect Fire Pointer Down/Up to FireDown and FireUp, and Reload OnClick to ReloadPressed.

The inventory switches the weapon controller component. Weapon model visibility, animator layers, hand sockets and weapon-specific audio still need to be configured in the scene.

## Ammo HUD
- Connect WeaponController.onAmmoChanged to a HUD method that displays the current magazine count.
- Connect WeaponController.onReserveAmmoChanged to a HUD method that displays reserve ammunition.
- onReserveAmmoChanged fires on initialization, successful ammo pickup and reload completion.
- CurrentAmmo, MagazineSize and ReserveAmmo are also readable properties for a HUD refresh.

## Enemy ranged weapon
1. Add a WeaponController to the enemy soldier and assign its muzzle/aim origin, range, fire rate, damage and hit layers.
2. Add EnemyAI to the same soldier and assign the rangedWeapon field.
3. Configure lineOfSightBlockers so walls and terrain block vision; avoid including unrelated trigger volumes.
4. Configure the enemy's TeamMember with a team ID different from the player's team.
5. The AI calls FireAt(target.position + Vector3.up) on its attack cadence. The weapon still applies its own fire-rate and ammunition checks.
6. Use onAttackRequested for muzzle flashes, voice lines, alert effects or other scene events.

## Cover reservations
- Place CoverPoint objects behind solid level geometry.
- Keep coverObstacleLayers limited to actual cover geometry, and configure navigation layers/agent settings for the level.
- Enable multiple occupants only for broad cover positions; each soldier is tracked separately.

## Validation required
These are source-level systems. Build scenes, assign prefabs and layer masks, compile in the intended Unity version, and test on Android. No Unity compilation or APK/device test has been performed yet.
