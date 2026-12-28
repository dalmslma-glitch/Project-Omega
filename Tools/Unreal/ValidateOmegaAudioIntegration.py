#!/usr/bin/env python3
"""Static integration checks for weapon and vehicle audio; not an Unreal runtime test."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
combat_h = (ROOT / "Source/ProjectOmega/OmegaCombatComponent.h").read_text(encoding="utf-8")
combat_cpp = (ROOT / "Source/ProjectOmega/OmegaCombatComponent.cpp").read_text(encoding="utf-8")
vehicle_h = (ROOT / "Source/ProjectOmega/OmegaArcadeVehiclePawn.h").read_text(encoding="utf-8")
vehicle_cpp = (ROOT / "Source/ProjectOmega/OmegaArcadeVehiclePawn.cpp").read_text(encoding="utf-8")
health_h = (ROOT / "Source/ProjectOmega/OmegaHealthComponent.h").read_text(encoding="utf-8")
health_cpp = (ROOT / "Source/ProjectOmega/OmegaHealthComponent.cpp").read_text(encoding="utf-8")
squad_h = (ROOT / "Source/ProjectOmega/OmegaSquadCharacter.h").read_text(encoding="utf-8")
squad_cpp = (ROOT / "Source/ProjectOmega/OmegaSquadCharacter.cpp").read_text(encoding="utf-8")
squad_manager_h = (ROOT / "Source/ProjectOmega/OmegaSquadManager.h").read_text(encoding="utf-8")
squad_manager_cpp = (ROOT / "Source/ProjectOmega/OmegaSquadManager.cpp").read_text(encoding="utf-8")
player_h = (ROOT / "Source/ProjectOmega/ProjectOmegaCharacter.h").read_text(encoding="utf-8")
player_cpp = (ROOT / "Source/ProjectOmega/ProjectOmegaCharacter.cpp").read_text(encoding="utf-8")
hud_h = (ROOT / "Source/ProjectOmega/OmegaMobileHUDWidget.h").read_text(encoding="utf-8")
hud_cpp = (ROOT / "Source/ProjectOmega/OmegaMobileHUDWidget.cpp").read_text(encoding="utf-8")

squad_ai_h = (ROOT / "Source/ProjectOmega/OmegaSquadAIController.h").read_text(encoding="utf-8")
squad_ai_cpp = (ROOT / "Source/ProjectOmega/OmegaSquadAIController.cpp").read_text(encoding="utf-8")

checks = {
    "medic support exposes configurable revive range and health": "MedicAutoReviveRange" in squad_ai_h and "MedicAutoReviveHealth" in squad_ai_h,
    "medic AI only self-supports when alive and assigned medic role": "GetSquadRole() != EOmegaSquadRole::Medic" in squad_ai_cpp and "HealthComponent->IsDead()" in squad_ai_cpp,
    "medic AI revives nearby downed squad members from its position": "HasDownedSoldierWithinRangeFrom" in squad_ai_cpp and "ReviveNearestDownedSoldierFrom" in squad_ai_cpp,

    "squad AI exposes configurable threat and cover radii": "AutoCoverThreatRadius" in squad_ai_h and "AutoCoverSearchRadius" in squad_ai_h,
    "squad AI scans living enemies for combat threats": "HasVisibleEnemyThreat" in squad_ai_cpp and "Enemy->IsEliminated()" in squad_ai_cpp,
    "squad AI requires line of sight before auto-cover": "OmegaSquadThreatCheck" in squad_ai_cpp and "Hit.GetActor() == Enemy" in squad_ai_cpp,
    "automatic cover supplements follow and regroup only": "CurrentOrder != EOmegaSquadOrder::Follow && CurrentOrder != EOmegaSquadOrder::Regroup" in squad_ai_cpp,
    "automatic cover uses authored cover anchors": "MoveToNearestCover(AutoCoverSearchRadius)" in squad_ai_cpp,
    "weapon fire sound property": "FireSound" in combat_h,
    "weapon reload sound property": "ReloadSound" in combat_h,
    "weapon equip sound property": "EquipSound" in combat_h,
    "empty magazine sound property": "EmptyMagazineSound" in combat_h,
    "fire sound uses world location": "PlaySoundAtLocation(this, Weapon->FireSound" in combat_cpp,
    "reload sound event hook": "PlaySoundAtLocation(this, Weapon->ReloadSound" in combat_cpp,
    "equip sound event hook": "PlaySoundAtLocation(this, NewWeapon->EquipSound" in combat_cpp,
    "empty magazine event hook": "PlaySoundAtLocation(this, Weapon->EmptyMagazineSound" in combat_cpp,
    "health damage/death/revive sound properties": all(name in health_h for name in ("DamageSound", "DeathSound", "ReviveSound")),
    "damage sound is spatial": "PlaySoundAtLocation(this, DamageSound" in health_cpp,
    "death sound is spatial": "PlaySoundAtLocation(this, DeathSound" in health_cpp,
    "revive sound is spatial": "PlaySoundAtLocation(this, ReviveSound" in health_cpp,
    "revive restores living state": "bDead = false;" in health_cpp and "OnRevived.Broadcast();" in health_cpp,
    "squad soldiers own health component": "CreateDefaultSubobject<UOmegaHealthComponent>" in squad_cpp,
    "squad death stops movement": "HandleSquadHealthDepleted" in squad_cpp and "DisableMovement()" in squad_cpp,
    "squad revive restores movement": "HandleSquadRevived" in squad_cpp and "SetMovementMode(MOVE_Walking)" in squad_cpp,
    "squad manager exposes revive command": "ReviveNearestDownedSoldier" in squad_manager_h,
    "squad revive is range limited": "FMath::Square(MaxDistance)" in squad_manager_cpp and "HealthComponent->Revive(ReviveHealth)" in squad_manager_cpp,
    "player exposes touch revive action": "TouchReviveNearbySquadMember" in player_h,
    "player binds revive input": '"ReviveSquad"' in player_cpp and "BindAction" in player_cpp,
    "touch revive calls squad manager": "ReviveNearestDownedSoldierFrom(GetActorLocation(), 300.0f, 50.0f)" in player_cpp,
    "squad status summary reports health and downed state": "GetSquadStatusSummary" in squad_manager_h and "DOWNED" in squad_manager_cpp and "GetHealth()" in squad_manager_cpp,
    "mobile HUD displays per-soldier status": "SquadDetailText" in hud_h and "GetSquadStatusSummary()" in hud_cpp,
    "squad detail panel uses centered top HUD anchor": "DetailSlot->SetAnchors(FAnchors(0.5f, 0.0f))" in hud_cpp,
    "squad status summary includes alive and downed counts": "READY %d  |  DOWNED %d" in squad_manager_cpp,
    "squad revive proximity query": "HasDownedSoldierWithinRangeFrom" in squad_manager_h and "FVector::DistSquared" in squad_manager_cpp,
    "player revive is centered on player position": "ReviveNearestDownedSoldierFrom(GetActorLocation()" in player_cpp,
    "mobile revive prompt is centered on player position": "HasDownedSoldierWithinRangeFrom(GetOmegaCharacter()->GetActorLocation()" in hud_cpp,
    "mobile HUD revive button exists": "ReviveButton" in hud_h and 'TEXT("REVIVE")' in hud_cpp,
    "mobile HUD revive action is bound": "PressRevive" in hud_cpp and "TouchReviveNearbySquadMember" in hud_cpp,
    "mobile HUD only shows revive in range": "HasDownedSoldierWithinRangeFrom(GetOmegaCharacter()->GetActorLocation(), 300.0f)" in hud_cpp and "ESlateVisibility::Collapsed" in hud_cpp,
    "mobile revive button uses bottom-right safe anchor": "ReviveSlot->SetAnchors(FAnchors(1.0f, 1.0f))" in hud_cpp,
    "vehicle spatial audio component": "UAudioComponent" in vehicle_h and "SetupAttachment(CollisionRoot)" in vehicle_cpp,
    "vehicle engine loop configurable": "EngineLoopSound" in vehicle_h,
    "engine pitch follows speed": "SetPitchMultiplier" in vehicle_cpp,
    "engine volume follows motion": "SetVolumeMultiplier" in vehicle_cpp,
}
missing = [name for name, ok in checks.items() if not ok]
if missing:
    raise SystemExit("FAIL: " + ", ".join(missing))
print("PASS: weapon, health-state, squad revive/medic/combat-cover, and speed-responsive spatial vehicle audio hooks are wired.")
print("NOTE: authored SoundBase assets, Unreal compilation, attenuation tuning, and Android playback QA remain unverified.")
