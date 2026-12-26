# PROJECT OMEGA — Soldier Equipment and Vehicle Garage

## Soldier equipment
1. Add `OmegaSoldierEquipment` to the soldier loadout controller or a persistent loadout manager.
2. Prepare equipment visuals as child GameObjects under the correct soldier rig (helmet, vest, backpack, uniform, etc.).
3. Add one catalogue row per visual item. Use a unique `itemId`, a consistent slot name (for example `helmet`, `vest`, `backpack`, `uniform`), display name, price and the matching visualRoot.
4. Mark at least one item per slot as unlockedByDefault. Its visual is selected and saved on first load if that slot has no saved selection.
5. Connect item cards to `PurchaseOrEquip(itemId)`.
6. Listen to the purchase and equipment events to refresh currency and selected-item UI.

The controller switches pre-existing visual GameObjects. It does not create meshes, rig attachments, materials or prefabs.

## Vehicle garage
1. Add `OmegaVehicleGarage` to a garage/menu scene object.
2. Prepare a separate VehicleController instance for each catalogue vehicle and assign it to the matching entry.
3. Set unique vehicleId values, prices and unlockedByDefault for starter vehicles.
4. Assign a separate free defaultVehicle if the catalogue contains no unlocked vehicle.
5. Connect vehicle cards to `PurchaseOrSelect(vehicleId)`.
6. Keep the garage controller in the garage scene; activating a selected vehicle disables other catalogue vehicle GameObjects.

The garage selects prepared vehicle instances. It does not spawn vehicles, configure wheel colliders, create vehicle models, or transfer the selection into a gameplay scene automatically.

## Persistence
Equipment ownership, equipped slot IDs and vehicle ownership are stored in the existing local PlayerPrefs save. Existing version-1 saves receive empty defaults for the new fields. Currency purchases are local-only and not protected from save editing.

## Testing checklist
- Verify each itemId and vehicleId is unique.
- Confirm every visualRoot points to the correct rig child.
- Confirm one starter item exists for each desired equipment slot.
- Confirm a failed purchase does not consume currency.
- Confirm selected equipment and vehicle remain selected after leaving and reopening the relevant scene.
- Test in Unity Editor and on Android before release.
