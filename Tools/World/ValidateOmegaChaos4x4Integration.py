#!/usr/bin/env python3
"""Static integration checks for the first Chaos 4x4 source implementation."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SRC = ROOT / "Source" / "ProjectOmega"
FILES = {
    "pawn_h": SRC / "OmegaChaos4x4VehiclePawn.h",
    "pawn_cpp": SRC / "OmegaChaos4x4VehiclePawn.cpp",
    "wheel_h": SRC / "OmegaChaos4x4Wheel.h",
    "wheel_cpp": SRC / "OmegaChaos4x4Wheel.cpp",
    "character_cpp": SRC / "ProjectOmegaCharacter.cpp",
    "hud_cpp": SRC / "OmegaMobileHUDWidget.cpp",
    "legacy_cpp": SRC / "OmegaArcadeVehiclePawn.cpp",
}


def require(condition, message):
    if not condition:
        raise SystemExit("FAIL: " + message)


def main():
    source = {key: path.read_text(encoding="utf-8") for key, path in FILES.items()}
    pawn = source["pawn_cpp"]
    wheel = source["wheel_cpp"]
    character = source["character_cpp"]
    hud = source["hud_cpp"]

    require("public AWheeledVehiclePawn" in source["pawn_h"], "4x4 pawn must derive from AWheeledVehiclePawn")
    require("UChaosWheeledVehicleMovementComponent" in pawn, "4x4 pawn is missing Chaos wheeled movement")
    require("UFloatingPawnMovement" not in pawn, "4x4 pawn must not use FloatingPawnMovement")
    require("WheelSetups.SetNum(4)" in pawn, "4x4 must configure exactly four wheel setups")
    for token in ("EngineSetup.MaxTorque", "EngineSetup.MaxRPM", "TransmissionSetup.ForwardGearRatios",
                  "TransmissionSetup.ReverseGearRatios", "DifferentialSetup.DifferentialType = EVehicleDifferential::AllWheelDrive",
                  "SteeringSetup.SteeringType = ESteeringType::Ackermann", "DifferentialSetup.FrontRearSplit",
                  "bReverseAsBrake = false", "CenterOfMassOverride"):
        require(token in pawn, "missing explicit 4x4 drivetrain/chassis setup: " + token)
    for bone in ("FrontLeftWheelBone", "FrontRightWheelBone", "RearLeftWheelBone", "RearRightWheelBone"):
        require(bone in pawn, "missing wheel bone mapping: " + bone)
    for method in ("SetThrottleInput", "SetSteeringInput", "SetBrakeInput", "SetHandbrakeInput"):
        require(method in pawn, "missing Chaos input method: " + method)
    for field in ("SuspensionMaxRaise", "SuspensionMaxDrop", "SpringRate", "SpringPreload", "MaxBrakeTorque"):
        require(field in wheel, "wheel setup missing suspension/brake tuning: " + field)
    require("ChaosVehicle->EnterVehicle(this)" in character, "player interaction does not enter the Chaos 4x4")
    require("Chaos4x4VehiclePawn" in hud and "TouchDrive" in hud and "TouchSteer" in hud,
            "mobile HUD does not route vehicle controls to Chaos 4x4")
    require("VehicleHandbrakeButton" in hud and "TouchHandbrake" in pawn,
            "dedicated mobile handbrake is not wired to Chaos 4x4")
    require("UFloatingPawnMovement" in source["legacy_cpp"], "legacy Arcade pawn should remain available during migration")

    print("PASS: dedicated Chaos 4x4 pawn, four wheel setups and physics inputs are present")
    print("PASS: wheel classes declare suspension, braking and tire handling values")
    print("PASS: player interaction and Android HUD are wired to the Chaos 4x4")
    print("PASS: legacy Arcade pawn remains intact as a migration fallback")
    print("LIMIT: source-only validation; UnrealHeaderTool, compilation, asset import and runtime physics are not verified.")
    print("BLOCKER: a rigged 4x4 Skeletal Mesh with wheel_fl/wheel_fr/wheel_rl/wheel_rr bones, Physics Asset and Wheel Anim Blueprint must be assigned in Unreal Editor.")


if __name__ == "__main__":
    main()
