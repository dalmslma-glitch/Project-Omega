#pragma once
#include "CoreMinimal.h"
#include "GameFramework/Pawn.h"
#include "OmegaAirVehiclePawn.generated.h"
class UBoxComponent;
class UCameraComponent;
class UFloatingPawnMovement;
class USceneComponent;
class USpringArmComponent;
class UStaticMeshComponent;
UCLASS()
class PROJECTOMEGA_API AOmegaAirVehiclePawn : public APawn
{
 GENERATED_BODY()
public:
 AOmegaAirVehiclePawn();
 virtual void Tick(float DeltaSeconds) override;
 virtual void SetupPlayerInputComponent(UInputComponent* PlayerInputComponent) override;
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Mobile") void TouchThrottle(float Value);
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Mobile") void TouchYaw(float Value);
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Mobile") void TouchPitch(float Value);
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Mobile") void TouchRoll(float Value);
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Mobile") void TouchBrake(bool bPressed);
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Mechanics") void SetLandingGearDeployed(bool bDeployed);
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Mechanics") void SetDoorOpen(bool bOpen);
protected:
 UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Air Vehicle") TObjectPtr<UBoxComponent> CollisionRoot;
 UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Air Vehicle") TObjectPtr<UStaticMeshComponent> VehicleVisual;
 UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Air Vehicle") TObjectPtr<UFloatingPawnMovement> FlightMovement;
 UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Air Vehicle|Camera") TObjectPtr<USpringArmComponent> CameraBoom;
 UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Air Vehicle|Camera") TObjectPtr<UCameraComponent> FollowCamera;
 UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Air Vehicle|Moving Parts") TArray<TObjectPtr<UStaticMeshComponent>> RotorComponents;
 UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Air Vehicle|Moving Parts") TArray<TObjectPtr<USceneComponent>> LandingGearPivots;
 UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Air Vehicle|Moving Parts") TArray<TObjectPtr<USceneComponent>> DoorPivots;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Tuning", meta=(ClampMin="100.0")) float MaximumSpeed = 2600.0f;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Tuning", meta=(ClampMin="100.0")) float Acceleration = 850.0f;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Tuning", meta=(ClampMin="0.0")) float RotorDegreesPerSecond = 1800.0f;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Tuning") FVector RotorSpinAxis = FVector(0,0,1);
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Tuning", meta=(ClampMin="0.0", ClampMax="89.0")) float MaximumPitchDegrees = 35.0f;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Tuning", meta=(ClampMin="0.0", ClampMax="89.0")) float MaximumRollDegrees = 40.0f;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Mechanics") FRotator LandingGearDeployedRotation = FRotator::ZeroRotator;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Mechanics") FRotator LandingGearRetractedRotation = FRotator(0,0,90);
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Mechanics") FRotator DoorClosedRotation = FRotator::ZeroRotator;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Mechanics") FRotator DoorOpenRotation = FRotator(0,0,75);
private:
 float ThrottleInput=0, YawInput=0, PitchInput=0, RollInput=0;
 bool bBrakePressed=false, bLandingGearDeployed=true, bDoorOpen=false;
 void HandleThrottleAxis(float Value);
 void HandleYawAxis(float Value);
 void HandlePitchAxis(float Value);
 void HandleRollAxis(float Value);
};
