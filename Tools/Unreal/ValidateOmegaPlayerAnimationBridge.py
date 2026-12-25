#!/usr/bin/env python3
"""Static checks for player-to-animation state wiring; not an Unreal runtime test."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
ANIM = (ROOT / "Source/ProjectOmega/OmegaCharacterAnimInstance.cpp").read_text(encoding="utf-8")
ANIM_H = (ROOT / "Source/ProjectOmega/OmegaCharacterAnimInstance.h").read_text(encoding="utf-8")
PLAYER_H = (ROOT / "Source/ProjectOmega/ProjectOmegaCharacter.h").read_text(encoding="utf-8")
PLAYER_CPP = (ROOT / "Source/ProjectOmega/ProjectOmegaCharacter.cpp").read_text(encoding="utf-8")

checks = {
    "player sprint state": "PlayerCharacter->IsTouchSprinting()" in ANIM,
    "player aim state": "PlayerCharacter->IsTouchAiming()" in ANIM,
    "player firing state": "PlayerCharacter->IsTouchFiring()" in ANIM,
    "player camera perspective": "PlayerCharacter->IsFirstPerson()" in ANIM,
    "reload state": "Combat->IsReloading()" in ANIM,
    "touch firing getter": "bool IsTouchFiring() const" in PLAYER_H,
    "touch fire press state": "bTouchFiring = true;" in PLAYER_CPP,
    "touch fire release state": "bTouchFiring = false;" in PLAYER_CPP,
    "first-person animation variable": "bool bIsFirstPerson" in ANIM_H,
}
missing = [name for name, ok in checks.items() if not ok]
if missing:
    raise SystemExit("FAIL: missing animation state wiring: " + ", ".join(missing))
print("PASS: player sprint, aim, fire, reload, and camera states feed the native animation instance.")
print("NOTE: Animation Blueprint graphs, imported clips, Unreal compilation, and device playback remain untested.")
