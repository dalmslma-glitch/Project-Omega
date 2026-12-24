#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Pawn.h"
#include "OmegaArcadeVehiclePawn.generated.h"

class ACharacter;
class UBoxComponent;
class UCameraComponent;
class UFloatingPawnMovement;
class USpringArmComponent;
class UStaticMeshComponent;

/**
 * Lightweight arcade vehicle prototype for mobile gameplay wiring.
 * This is not a Chaos/WheeledVehicle physics implementation.
 */
UCLASS()
class PROJECTOMEGA_API AOmegaArcadeVehiclePawn : public APawn
{
    GENERATED_BODY()

public:
    AOmegaArcadeVehiclePawn();

    virtual void Tick(float DeltaSeconds) override;
    virtual void SetupPlayerInputComponent(UInputComponent* PlayerInputComponent) override;

    UFUNCTION(BlueprintPure, Category="Omega|Vehicle")
    bool CanEnterVehicle() const;

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle")
    bool EnterVehicle(ACharacter* Character);

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle")
    bool ExitVehicle();

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle|Mobile")
    void TouchDrive(float Value);

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle|Mobile")
    void TouchSteer(float Value);

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle|Mobile")
    void TouchBrake(bool bPressed);

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle|Mobile")
    void TouchExitVehicle();

protected:
    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle")
    TObjectPtr<UBoxComponent> CollisionRoot;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle")
    TObjectPtr<UStaticMeshComponent> VehicleVisual;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle")
    TObjectPtr<UFloatingPawnMovement> ArcadeMovement;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Camera")
    TObjectPtr<USpringArmComponent> CameraBoom;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Camera")
    TObjectPtr<UCameraComponent> VehicleCamera;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Tuning", meta=(ClampMin="100.0"))
    float ArcadeTopSpeed = 1800.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Tuning", meta=(ClampMin="0.0", ClampMax="180.0"))
    float SteeringDegreesPerSecond = 85.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Tuning", meta=(ClampMin="50.0"))
    float BrakingSpeed = 220.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Tuning", meta=(ClampMin="50.0"))
    float ExitDistance = 220.0f;

private:
    UPROPERTY(Transient)
    TObjectPtr<ACharacter> OccupantCharacter;

    float ThrottleInput = 0.0f;
    float SteeringInput = 0.0f;
    bool bBrakePressed = false;

    void HandleThrottleAxis(float Value);
    void HandleSteeringAxis(float Value);
};
