#!/usr/bin/env python3
"""Static integration checks for weapon and vehicle audio; not an Unreal runtime test."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
combat_h = (ROOT / "Source/ProjectOmega/OmegaCombatComponent.h").read_text(encoding="utf-8")
combat_cpp = (ROOT / "Source/ProjectOmega/OmegaCombatComponent.cpp").read_text(encoding="utf-8")
vehicle_h = (ROOT / "Source/ProjectOmega/OmegaArcadeVehiclePawn.h").read_text(encoding="utf-8")
vehicle_cpp = (ROOT / "Source/ProjectOmega/OmegaArcadeVehiclePawn.cpp").read_text(encoding="utf-8")

checks = {
    "weapon fire sound property": "FireSound" in combat_h,
    "weapon reload sound property": "ReloadSound" in combat_h,
    "weapon equip sound property": "EquipSound" in combat_h,
    "empty magazine sound property": "EmptyMagazineSound" in combat_h,
    "fire sound uses world location": "PlaySoundAtLocation(this, Weapon->FireSound" in combat_cpp,
    "reload sound event hook": "PlaySoundAtLocation(this, Weapon->ReloadSound" in combat_cpp,
    "equip sound event hook": "PlaySoundAtLocation(this, NewWeapon->EquipSound" in combat_cpp,
    "empty magazine event hook": "PlaySoundAtLocation(this, Weapon->EmptyMagazineSound" in combat_cpp,
    "vehicle spatial audio component": "UAudioComponent" in vehicle_h and "SetupAttachment(CollisionRoot)" in vehicle_cpp,
    "vehicle engine loop configurable": "EngineLoopSound" in vehicle_h,
    "engine pitch follows speed": "SetPitchMultiplier" in vehicle_cpp,
    "engine volume follows motion": "SetVolumeMultiplier" in vehicle_cpp,
}
missing = [name for name, ok in checks.items() if not ok]
if missing:
    raise SystemExit("FAIL: " + ", ".join(missing))
print("PASS: weapon event cues and speed-responsive spatial vehicle engine audio are wired.")
print("NOTE: authored SoundBase assets, Unreal compilation, attenuation tuning, and Android playback QA remain unverified.")
