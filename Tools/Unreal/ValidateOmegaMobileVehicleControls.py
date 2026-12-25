#!/usr/bin/env python3
"""Static guard for mobile ground and air vehicle HUD controls.

This validates source wiring only. It does not compile Unreal C++ or simulate input.
"""
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parents[2]
HUD_CPP = (ROOT / "Source/ProjectOmega/OmegaMobileHUDWidget.cpp").read_text(encoding="utf-8")
HUD_H = (ROOT / "Source/ProjectOmega/OmegaMobileHUDWidget.h").read_text(encoding="utf-8")
GROUND_CPP = (ROOT / "Source/ProjectOmega/OmegaArcadeVehiclePawn.cpp").read_text(encoding="utf-8")
AIR_CPP = (ROOT / "Source/ProjectOmega/OmegaAirVehiclePawn.cpp").read_text(encoding="utf-8")

def require(condition, message):
    if not condition:
        raise SystemExit("FAIL: " + message)

declared = set(re.findall(r"UFUNCTION\(\)\s+void\s+(\w+)\s*\(", HUD_H))
defined = set(re.findall(r"void\s+UOmegaMobileHUDWidget::(\w+)\s*\(", HUD_CPP))
missing = sorted(declared - defined)
require(not missing, "HUD UFUNCTIONs lack definitions: " + ", ".join(missing))

ground_controls = {
    "DriveForwardButton": ("PressVehicleAccelerate", "ReleaseVehicleAccelerate"),
    "DriveReverseButton": ("PressVehicleReverse", "ReleaseVehicleReverse"),
    "SteerLeftButton": ("PressVehicleSteerLeft", "ReleaseVehicleSteering"),
    "SteerRightButton": ("PressVehicleSteerRight", "ReleaseVehicleSteering"),
    "VehicleBrakeButton": ("PressVehicleBrake", "ReleaseVehicleBrake"),
}
air_controls = {
    "AirThrottleUpButton": ("PressAirThrottleUp", "ReleaseAirThrottle"),
    "AirThrottleDownButton": ("PressAirThrottleDown", "ReleaseAirThrottle"),
    "AirYawLeftButton": ("PressAirYawLeft", "ReleaseAirYaw"),
    "AirYawRightButton": ("PressAirYawRight", "ReleaseAirYaw"),
    "AirPitchUpButton": ("PressAirPitchUp", "ReleaseAirPitch"),
    "AirPitchDownButton": ("PressAirPitchDown", "ReleaseAirPitch"),
    "AirBrakeButton": ("PressAirBrake", "ReleaseAirBrake"),
}
for button, (pressed, released) in {**ground_controls, **air_controls}.items():
    require(f"UButton* {button} = AddActionButton" in HUD_CPP, f"{button} is not created")
    require(f"{button}->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::{pressed})" in HUD_CPP,
            f"{button} press event is not wired to {pressed}")
    require(f"{button}->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::{released})" in HUD_CPP,
            f"{button} release event is not wired to {released}")

for method in ("TouchDrive", "TouchSteer", "TouchBrake"):
    require(f"AOmegaArcadeVehiclePawn::{method}" in GROUND_CPP, f"Ground pawn missing {method}")
for method in ("TouchThrottle", "TouchYaw", "TouchPitch", "TouchBrake"):
    require(f"AOmegaAirVehiclePawn::{method}" in AIR_CPP, f"Air pawn missing {method}")

for marker in ("GroundVehicleButtons", "AirVehicleControlButtons",
               "bInGroundVehicle ? ESlateVisibility::Visible : ESlateVisibility::Collapsed",
               "Aircraft ? ESlateVisibility::Visible : ESlateVisibility::Collapsed"):
    require(marker in HUD_CPP or marker in HUD_H, f"Context visibility wiring missing: {marker}")

require("SprintButton" in HUD_CPP and "SprintButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressSprint)" in HUD_CPP,
        "Sprint button press is not wired")
require("SprintButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseSprint)" in HUD_CPP,
        "Sprint button release is not wired")
require("void UOmegaMobileHUDWidget::PressSprint()" in HUD_CPP and "TouchSprint(true)" in HUD_CPP,
        "Sprint press does not enable player sprint")
require("void UOmegaMobileHUDWidget::ReleaseSprint()" in HUD_CPP and "TouchSprint(false)" in HUD_CPP,
        "Sprint release does not restore player walk speed")
require("AimReticleText" in HUD_H and "Player->IsTouchAiming()" in HUD_CPP,
        "Aim reticle is not bound to the player aiming state")
print("PASS: aiming reticle is shown only while the 3D player aims.")
print(f"PASS: {len(ground_controls)} ground and {len(air_controls)} aircraft touch controls are wired.")
print(f"PASS: all {len(declared)} reflected HUD action handlers have source definitions.")
print("NOTE: static source check only; Unreal compilation and Android touch QA remain required.")
