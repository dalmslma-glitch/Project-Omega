#pragma once

#include "CoreMinimal.h"
#include "Components/ActorComponent.h"
#include "OmegaVehiclePassengerSeatComponent.generated.h"

class ACharacter;

USTRUCT(BlueprintType)
struct FOmegaVehiclePassengerSeat
{
    GENERATED_BODY()

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Seats")
    FName SeatId = NAME_None;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Seats")
    FVector RelativeLocation = FVector::ZeroVector;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Seats")
    FRotator RelativeRotation = FRotator::ZeroRotator;

    UPROPERTY(Transient, BlueprintReadOnly, Category="Omega|Vehicle|Seats")
    TObjectPtr<ACharacter> Occupant = nullptr;
};

/** Blueprint-callable passenger seating for vehicle actors. Configure seat transforms per vehicle Blueprint. */
UCLASS(ClassGroup=(Omega), meta=(BlueprintSpawnableComponent))
class PROJECTOMEGA_API UOmegaVehiclePassengerSeatComponent : public UActorComponent
{
    GENERATED_BODY()

public:
    UOmegaVehiclePassengerSeatComponent();

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle|Seats")
    bool BoardPassenger(ACharacter* Passenger, FName SeatId);

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle|Seats")
    bool UnboardPassenger(FName SeatId);

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle|Seats")
    int32 GetAvailableSeatCount() const;

    UFUNCTION(BlueprintPure, Category="Omega|Vehicle|Seats")
    TArray<FOmegaVehiclePassengerSeat> GetSeats() const { return Seats; }

protected:
    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Seats")
    TArray<FOmegaVehiclePassengerSeat> Seats;
};
