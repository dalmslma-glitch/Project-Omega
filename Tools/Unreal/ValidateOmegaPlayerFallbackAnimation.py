#!/usr/bin/env python3
"""Static guard for the configurable single-node player animation fallback."""
from pathlib import Path

root = Path(__file__).resolve().parents[2]
header = (root / "Source/ProjectOmega/ProjectOmegaCharacter.h").read_text(encoding="utf-8")
source = (root / "Source/ProjectOmega/ProjectOmegaCharacter.cpp").read_text(encoding="utf-8")

clips = (
    "FallbackIdleAnimation", "FallbackWalkAnimation", "FallbackRunAnimation",
    "FallbackJumpAnimation", "FallbackCrouchIdleAnimation", "FallbackCrouchWalkAnimation",
    "FallbackAimAnimation", "FallbackFireAnimation", "FallbackReloadAnimation",
)
missing = [name for name in clips if name not in header or name not in source]
if missing:
    raise SystemExit("FAIL: fallback animation clip configuration is incomplete: " + ", ".join(missing))

required = (
    "InitializeFallbackAnimationDriver", "SelectFallbackAnimation", "UpdateFallbackAnimation",
    "EAnimationMode::AnimationSingleNode", "GetMesh()->PlayAnimation(DesiredAnimation, bLooping)",
    "CombatComponent->IsReloading()", "bTouchFiring", "bTouchSprinting",
    "Movement->IsFalling()", "bIsCrouched", "ActiveFallbackAnimation.Get() == DesiredAnimation",
)
missing = [token for token in required if token not in source]
if missing:
    raise SystemExit("FAIL: fallback animation runtime wiring missing: " + ", ".join(missing))

if "GetMesh()->SetAnimInstanceClass(PlayerAnimationBlueprintClass);" not in source:
    raise SystemExit("FAIL: configured Animation Blueprint must retain priority over fallback mode")

print("PASS: player has configurable idle/walk/run/jump/crouch/aim/fire/reload fallback clips.")
print("PASS: fallback selects clips from movement and combat state without restarting the active clip.")
print("PASS: configured Animation Blueprint retains priority.")
print("NOTE: clip assets must be assigned to the character and match its Skeleton; this is static validation, not C++ compilation or animation playback QA.")
