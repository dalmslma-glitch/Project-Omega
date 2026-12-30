#!/usr/bin/env python3
"""Static safety checks for ground-vehicle passenger boarding rollback."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "Source" / "ProjectOmega" / "OmegaArcadeVehiclePawn.cpp"


def validate():
    if not SOURCE.is_file():
        raise SystemExit("FAIL: missing ground vehicle source")
    text = SOURCE.read_text(encoding="utf-8")
    required = (
        "bool AOmegaArcadeVehiclePawn::BoardPassenger(ACharacter* Character)",
        "FVector::DistSquared(Character->GetActorLocation(), GetActorLocation()) > FMath::Square(1800.0f)",
        "Character->GetAttachParentActor() != nullptr",
        "if (!Character->AttachToComponent(Seat, FAttachmentTransformRules::SnapToTargetNotIncludingScale))",
        "Character->SetActorEnableCollision(true);",
        "Capsule->SetCollisionEnabled(ECollisionEnabled::QueryAndPhysics)",
        "CharacterMovement->SetMovementMode(MOVE_Walking);",
        "PassengerOccupants[Index] = Character;",
    )
    missing = [token for token in required if token not in text]
    if missing:
        raise SystemExit("FAIL: passenger boarding safety checks missing: " + "; ".join(missing))
    board = text.split("bool AOmegaArcadeVehiclePawn::BoardPassenger(ACharacter* Character)", 1)[1]
    board = board.split("int32 AOmegaArcadeVehiclePawn::DisembarkAllPassengers()", 1)[0]
    if board.index("if (!Character->AttachToComponent") > board.index("PassengerOccupants[Index] = Character;"):
        raise SystemExit("FAIL: passenger seat is reserved before attachment succeeds")
    print("PASS: ground-vehicle passenger distance, attachment and rollback safety source checks")
    print("LIMIT: static source checks only; collision, animation and vehicle runtime remain untested.")


if __name__ == "__main__":
    validate()
