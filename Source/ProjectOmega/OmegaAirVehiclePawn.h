#pragma once
#include "CoreMinimal.h"
#include "GameFramework/Pawn.h"
#include "OmegaAirVehiclePawn.generated.h"
class ACharacter;
class AOmegaSquadCharacter;
class UBoxComponent;
class UCameraComponent;
class UFloatingPawnMovement;
class USceneComponent;
class USpringArmComponent;
class UStaticMeshComponent;
class UStaticMesh;
UCLASS()
class PROJECTOMEGA_API AOmegaAirVehiclePawn : public APawn
{
 GENERATED_BODY()
public:
 AOmegaAirVehiclePawn();
 virtual void BeginPlay() override;
 virtual void Tick(float DeltaSeconds) override;
 virtual void SetupPlayerInputComponent(UInputComponent* PlayerInputComponent) override;
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Mobile") void TouchThrottle(float Value);
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Mobile") void TouchYaw(float Value);
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Mobile") void TouchPitch(float Value);
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Mobile") void TouchRoll(float Value);
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Mobile") void TouchBrake(bool bPressed);
 UFUNCTION(BlueprintPure, Category="Omega|Air Vehicle|Boarding") bool CanEnterVehicle() const;
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Boarding") bool EnterVehicle(ACharacter* Character);
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Boarding") bool ExitVehicle();
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Boarding") void TouchExitVehicle();
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Passengers") bool BoardPassenger(AOmegaSquadCharacter* Soldier);
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Passengers") int32 DisembarkAllPassengers();
 UFUNCTION(BlueprintPure, Category="Omega|Air Vehicle|Passengers") int32 GetPassengerCount() const;
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Flight Assist") void SetAltitudeHoldEnabled(bool bEnabled);
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Flight Assist") void SetReturnToHomeEnabled(bool bEnabled);
 UFUNCTION(BlueprintPure, Category="Omega|Air Vehicle|Flight Assist") float GetBatteryPercent() const;
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Camera") void SetRemoteCameraInput(float Yaw, float Pitch);
 UFUNCTION(BlueprintPure, Category="Omega|Air Vehicle|Camera") float GetSignalPercent() const;
 UFUNCTION(BlueprintPure, Category="Omega|Air Vehicle|Camera") bool IsSignalLost() const { return bSignalLost; }
 UFUNCTION(BlueprintPure, Category="Omega|Air Vehicle|Flight Assist") bool IsAltitudeHoldEnabled() const { return bAltitudeHoldEnabled; }
 UFUNCTION(BlueprintPure, Category="Omega|Air Vehicle|Flight Assist") bool IsReturningHome() const { return bReturnToHome; }
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Mechanics") void SetLandingGearDeployed(bool bDeployed);
 UFUNCTION(BlueprintCallable, Category="Omega|Air Vehicle|Mechanics") void SetDoorOpen(bool bOpen);
protected:
 UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Air Vehicle") TObjectPtr<UBoxComponent> CollisionRoot;
 UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Air Vehicle") TObjectPtr<UStaticMeshComponent> VehicleVisual;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Asset") TSoftObjectPtr<UStaticMesh> VehicleMeshAsset;
 UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Air Vehicle") TObjectPtr<UFloatingPawnMovement> FlightMovement;
 UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Air Vehicle|Camera") TObjectPtr<USpringArmComponent> CameraBoom;
 UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Air Vehicle|Camera") TObjectPtr<UCameraComponent> FollowCamera;
 UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Air Vehicle|Moving Parts") TArray<TObjectPtr<UStaticMeshComponent>> RotorComponents;
 UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Air Vehicle|Moving Parts") TArray<TObjectPtr<USceneComponent>> LandingGearPivots;
 UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Air Vehicle|Moving Parts") TArray<TObjectPtr<USceneComponent>> DoorPivots;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Tuning", meta=(ClampMin="100.0")) float MaximumSpeed=2600.0f;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Tuning", meta=(ClampMin="100.0")) float Acceleration=850.0f;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Tuning", meta=(ClampMin="0.0")) float RotorDegreesPerSecond=1800.0f;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Tuning") FVector RotorSpinAxis=FVector(0,0,1);
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Tuning", meta=(ClampMin="0.0", ClampMax="89.0")) float MaximumPitchDegrees=35.0f;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Tuning", meta=(ClampMin="0.0", ClampMax="89.0")) float MaximumRollDegrees=40.0f;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Flight Assist", meta=(ClampMin="0.1")) float AltitudeHoldGain=0.0015f;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Flight Assist", meta=(ClampMin="0.0")) float ReturnHomeArrivalRadius=250.0f;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Battery", meta=(ClampMin="1.0")) float BatteryCapacitySeconds=1800.0f;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Battery", meta=(ClampMin="0.0")) float BatteryIdleDrainPerSecond=0.003f;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Battery", meta=(ClampMin="0.0")) float BatteryFlightDrainPerSecond=0.018f;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Camera", meta=(ClampMin="100.0")) float RemoteControlRange=12000.0f;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Camera", meta=(ClampMin="1.0", ClampMax="89.0")) float CameraPitchLimit=75.0f;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Camera", meta=(ClampMin="1.0")) float CameraDegreesPerInputSecond=90.0f;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Mechanics") FRotator LandingGearDeployedRotation=FRotator::ZeroRotator;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Mechanics") FRotator LandingGearRetractedRotation=FRotator(0,0,90);
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Mechanics") FRotator DoorClosedRotation=FRotator::ZeroRotator;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Mechanics") FRotator DoorOpenRotation=FRotator(0,0,75);
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Mechanics", meta=(ClampMin="0.1")) float MovingPartInterpSpeed=5.0f;
private:
 UPROPERTY(Transient) TObjectPtr<ACharacter> OccupantCharacter;
 UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Air Vehicle|Passengers", meta=(AllowPrivateAccess="true")) TArray<TObjectPtr<USceneComponent>> PassengerSeatPoints;
 UPROPERTY(Transient) TArray<TObjectPtr<AOmegaSquadCharacter>> PassengerOccupants;
 UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Air Vehicle|Boarding", meta=(AllowPrivateAccess="true", ClampMin="100.0")) float ExitDistance=260.0f;
 float ThrottleInput=0.0f, YawInput=0.0f, PitchInput=0.0f, RollInput=0.0f;
 float BatteryRemainingSeconds=1800.0f, AltitudeHoldTargetZ=0.0f;
 float RemoteCameraYaw=0.0f, RemoteCameraPitch=0.0f;
 bool bSignalLost=false;
 bool bBrakePressed=false, bLandingGearDeployed=true, bDoorOpen=false;
 bool bAltitudeHoldEnabled=false, bReturnToHome=false;
 FVector HomeLocation=FVector::ZeroVector;
 void HandleThrottleAxis(float Value);
 void HandleYawAxis(float Value);
 void HandlePitchAxis(float Value);
 void HandleRollAxis(float Value);
 void UpdateMovingParts(float DeltaSeconds);
};