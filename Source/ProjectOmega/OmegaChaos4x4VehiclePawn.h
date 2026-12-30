#pragma once

#include "CoreMinimal.h"
#include "WheeledVehiclePawn.h"
#include "OmegaChaos4x4VehiclePawn.generated.h"

class ACharacter;
class UCameraComponent;
class USpringArmComponent;
class USceneComponent;
class USkeletalMesh;
class UAnimInstance;
class UOmegaVehiclePassengerSeatComponent;

/**
 * First production wheeled-vehicle migration target.
 * Requires a skeletal vehicle mesh with wheel_fl, wheel_fr, wheel_rl and wheel_rr bones,
 * a valid Physics Asset, and a wheel animation blueprint before it can run in-game.
 */
UCLASS()
class PROJECTOMEGA_API AOmegaChaos4x4VehiclePawn : public AWheeledVehiclePawn
{
    GENERATED_BODY()

public:
    AOmegaChaos4x4VehiclePawn();

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle")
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
    void TouchHandbrake(bool bPressed);

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle|Mobile")
    void TouchExitVehicle() { ExitVehicle(); }

    UFUNCTION(BlueprintPure, Category="Omega|Vehicle")
    float GetVehicleSpeedKmh() const;

protected:
    virtual void BeginPlay() override;
    virtual void SetupPlayerInputComponent(UInputComponent* PlayerInputComponent) override;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Camera")
    TObjectPtr<USpringArmComponent> CameraBoom;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Camera")
    TObjectPtr<UCameraComponent> VehicleCamera;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Seats")
    TObjectPtr<USceneComponent> DriverSeatPoint;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Seats")
    TObjectPtr<UOmegaVehiclePassengerSeatComponent> PassengerSeats;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Rig")
    TSoftObjectPtr<USkeletalMesh> VehicleSkeletalMesh;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Rig")
    TSubclassOf<UAnimInstance> VehicleAnimationClass;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Rig")
    FName FrontLeftWheelBone = TEXT("wheel_fl");

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Rig")
    FName FrontRightWheelBone = TEXT("wheel_fr");

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Rig")
    FName RearLeftWheelBone = TEXT("wheel_rl");

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Rig")
    FName RearRightWheelBone = TEXT("wheel_rr");

private:
    UPROPERTY(Transient)
    TObjectPtr<ACharacter> OccupantCharacter;

    void HandleThrottleAxis(float Value);
    void HandleSteeringAxis(float Value);
    void HandleBrakeAxis(float Value);
};
