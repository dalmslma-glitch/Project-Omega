# PROJECT OMEGA — Soldier Medical and Revive System

## Components
- `SoldierHealth`: health, downed threshold, revive, final death, and health-state events.
- `SoldierBleedout`: starts a countdown while downed; a successful revive cancels it.
- `SoldierReviveInteractor`: searches for a nearby downed ally and performs a timed revive.

## Setup
1. Add `SoldierHealth` and `SoldierBleedout` to each soldier prefab.
2. Set `maxHealth` and `downedThreshold` on SoldierHealth.
3. Set the bleed-out duration on SoldierBleedout.
4. Add `TeamMember` to allied soldiers and assign the same teamId.
5. Add `SoldierReviveInteractor` to the player root. Assign its rescuer TeamMember and SoldierHealth if automatic parent lookup is not suitable.
6. Assign the interactor to `MobileCombatInput.reviveInteractor`.
7. Connect the mobile revive button to `MobileCombatInput.RevivePressed`. Optionally connect cancel UI to `CancelRevive`.

## Gameplay rules
- Damage below the configured threshold downs a soldier instead of immediately eliminating them.
- Further damage can eliminate a downed soldier.
- A teammate must be within revive range and remain there for the full revive duration.
- Taking damage, moving out of range, target elimination, or disabling the interactor cancels the revive.
- Revive restores the configured health amount and cancels bleed-out.

## Events for HUD
Use `SoldierHealth.onHealthChanged`, `onDowned`, `onRevived`, and `onDeath` for health bars, downed indicators and elimination UI. Use `SoldierBleedout.onBleedoutTimerChanged` for the countdown display.
