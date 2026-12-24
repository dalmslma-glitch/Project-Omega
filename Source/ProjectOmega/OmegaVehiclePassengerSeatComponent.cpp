#include "OmegaVehiclePassengerSeatComponent.h"

#include "GameFramework/Actor.h"
#include "GameFramework/Character.h"
#include "GameFramework/CharacterMovementComponent.h"
#include "Components/SceneComponent.h"

UOmegaVehiclePassengerSeatComponent::UOmegaVehiclePassengerSeatComponent()
{
    PrimaryComponentTick.bCanEverTick = false;

    Seats.SetNum(3);
    Seats[0].SeatId = TEXT("PassengerLeft");
    Seats[0].RelativeLocation = FVector(-35.0f, -55.0f, 65.0f);
    Seats[1].SeatId = TEXT("PassengerRight");
    Seats[1].RelativeLocation = FVector(-35.0f, 55.0f, 65.0f);
    Seats[2].SeatId = TEXT("RearPassenger");
    Seats[2].RelativeLocation = FVector(-115.0f, 0.0f, 65.0f);
}

bool UOmegaVehiclePassengerSeatComponent::BoardPassenger(ACharacter* Passenger, FName SeatId)
{
    AActor* Vehicle = GetOwner();
    if (!IsValid(Vehicle) || !IsValid(Passenger) || SeatId.IsNone() || Passenger == Vehicle)
        return false;

    for (const FOmegaVehiclePassengerSeat& Seat : Seats)
        if (Seat.Occupant == Passenger)
            return false;

    FOmegaVehiclePassengerSeat* Seat = Seats.FindByPredicate(
        [SeatId](const FOmegaVehiclePassengerSeat& Candidate) { return Candidate.SeatId == SeatId; });

    if (!Seat || IsValid(Seat->Occupant) || !Vehicle->GetRootComponent())
        return false;

    if (!Passenger->AttachToComponent(Vehicle->GetRootComponent(), FAttachmentTransformRules::KeepWorldTransform))
        return false;

    Passenger->SetActorRelativeLocation(Seat->RelativeLocation);
    Passenger->SetActorRelativeRotation(Seat->RelativeRotation);
    Passenger->SetActorEnableCollision(false);

    if (UCharacterMovementComponent* Movement = Passenger->GetCharacterMovement())
    {
        Movement->StopMovementImmediately();
        Movement->DisableMovement();
    }

    Seat->Occupant = Passenger;
    return true;
}

bool UOmegaVehiclePassengerSeatComponent::UnboardPassenger(FName SeatId)
{
    AActor* Vehicle = GetOwner();
    if (!IsValid(Vehicle) || SeatId.IsNone())
        return false;

    FOmegaVehiclePassengerSeat* Seat = Seats.FindByPredicate(
        [SeatId](const FOmegaVehiclePassengerSeat& Candidate) { return Candidate.SeatId == SeatId; });

    if (!Seat || !IsValid(Seat->Occupant))
        return false;

    ACharacter* Passenger = Seat->Occupant;
    const FVector Right = Vehicle->GetActorRightVector();
    const FVector Forward = Vehicle->GetActorForwardVector();
    const FVector Candidates[] =
    {
        Vehicle->GetActorLocation() + Right * 260.0f,
        Vehicle->GetActorLocation() - Right * 260.0f,
        Vehicle->GetActorLocation() - Forward * 300.0f
    };

    Passenger->DetachFromActor(FDetachmentTransformRules::KeepWorldTransform);
    Passenger->SetActorEnableCollision(true);

    bool bPlaced = false;
    for (const FVector& Candidate : Candidates)
    {
        if (Passenger->TeleportTo(Candidate, Vehicle->GetActorRotation(), false, false))
        {
            bPlaced = true;
            break;
        }
    }

    if (!bPlaced)
    {
        Passenger->AttachToComponent(Vehicle->GetRootComponent(), FAttachmentTransformRules::KeepWorldTransform);
        Passenger->SetActorEnableCollision(false);
        return false;
    }

    if (UCharacterMovementComponent* Movement = Passenger->GetCharacterMovement())
        Movement->SetMovementMode(MOVE_Walking);

    Seat->Occupant = nullptr;
    return true;
}

int32 UOmegaVehiclePassengerSeatComponent::GetAvailableSeatCount() const
{
    int32 Available = 0;
    for (const FOmegaVehiclePassengerSeat& Seat : Seats)
        if (!IsValid(Seat.Occupant))
            ++Available;
    return Available;
}
