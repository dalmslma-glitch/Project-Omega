# PROJECT OMEGA — Armory and Rank Progression

## XP and ranks
1. Add `OmegaProgressionSystem` to a persistent gameplay manager.
2. Set the XP thresholds in ascending order. The first threshold advances the player from rank 1 to rank 2.
3. Listen to `onExperienceChanged` and `onRankChanged` to refresh rank/XP UI.
4. Use `AwardExperience(amount)` for approved gameplay rewards.
5. `MissionDirector` awards its configured XP and currency once when a uniquely keyed campaign mission is first completed.

## Weapon armory
1. Add `OmegaWeaponArmory` to the loadout/armory screen.
2. Assign the soldier's `WeaponInventory`.
3. Add one catalogue entry per weapon. Each entry needs a unique stable `weaponId`, display name, price, description and its matching `WeaponController`.
4. Mark the starter weapon as `unlockedByDefault`.
5. Connect each weapon card/button to `PurchaseOrEquip` and pass its exact weaponId.
6. Listen to `onPurchaseFailed`, `onPurchaseSucceeded` and `onWeaponEquipped` to update the UI.
7. Ensure each catalogue weapon is registered in the assigned WeaponInventory. The controller can register referenced weapons at startup.

## Save data
- XP, currency and owned weapon IDs are stored locally through PlayerPrefs JSON.
- Existing version-1 saves remain readable; newly introduced fields default to zero/empty.
- Ownership and progression are local-device only. They are not secure against save editing and are not synchronized between devices.

## Important integration limits
- These scripts do not create weapon models, animations, icons, balancing data, shop UI, rank badges or prefabs.
- Weapon references must point to valid configured WeaponController components.
- Test purchase, insufficient-currency, equip switching, reload and scene transitions in Unity before release.
