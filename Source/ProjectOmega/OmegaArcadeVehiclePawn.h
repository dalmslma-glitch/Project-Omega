#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Pawn.h"
#include "OmegaArcadeVehiclePawn.generated.h"

class ACharacter;
class UAudioComponent;
class UBoxComponent;
class UCameraComponent;
class UFloatingPawnMovement;
class USpringArmComponent;
class UStaticMeshComponent;
class UStaticMesh;
class USoundBase;
class USceneComponent;

UENUM(BlueprintType)
enum class EOmegaGroundVehicleLayout : uint8
{
    Utility4x4 UMETA(DisplayName="Utility 4x4"),
    CargoTruck UMETA(DisplayName="Cargo Truck"),
    ArmoredPersonnelCarrier UMETA(DisplayName="Armored Personnel Carrier"),
    MainBattleTank UMETA(DisplayName="Main Battle Tank")
};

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
    virtual void BeginPlay() override;
    virtual void SetupPlayerInputComponent(UInputComponent* PlayerInputComponent) override;

    UFUNCTION(BlueprintPure, Category="Omega|Vehicle")
    bool CanEnterVehicle() const;

    UFUNCTION(BlueprintCallable, CallInEditor, Category="Omega|Vehicle|Setup")
    void ApplyVehicleLayoutPreset();

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle")
    bool EnterVehicle(ACharacter* Character);

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle")
    bool ExitVehicle();

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle|Passengers")
    bool BoardPassenger(ACharacter* Character);

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle|Passengers")
    int32 DisembarkAllPassengers();

    UFUNCTION(BlueprintPure, Category="Omega|Vehicle|Passengers")
    int32 GetPassengerCount() const;

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle|Access")
    void SetDoorsOpen(bool bOpen);

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle|Access")
    void SetRearRampOpen(bool bOpen);

    UFUNCTION(BlueprintPure, Category="Omega|Vehicle|Access")
    bool AreDoorsOpen() const { return bDoorsOpen; }

    UFUNCTION(BlueprintPure, Category="Omega|Vehicle|Access")
    bool IsRearRampOpen() const { return bRearRampOpen; }

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle|Mobile")
    void TouchDrive(float Value);

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle|Mobile")
    void TouchSteer(float Value);

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle|Mobile")
    void TouchBrake(bool bPressed);

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle|Mobile")
    void TouchTurretRotate(float Value);

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle|Mobile")
    void TouchBarrelElevate(float Value);

    UFUNCTION(BlueprintCallable, Category="Omega|Vehicle|Mobile")
    void TouchExitVehicle();

protected:
    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle")
    TObjectPtr<UBoxComponent> CollisionRoot;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle")
    TObjectPtr<UStaticMeshComponent> VehicleVisual;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Asset")
    TSoftObjectPtr<UStaticMesh> VehicleMeshAsset;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle")
    TObjectPtr<UFloatingPawnMovement> ArcadeMovement;

    UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Vehicle|Moving Parts")
    TArray<TObjectPtr<UStaticMeshComponent>> WheelComponents;

    UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Vehicle|Moving Parts")
    TArray<TObjectPtr<UStaticMeshComponent>> SteeringWheelPivots;

    UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Vehicle|Moving Parts")
    TArray<TObjectPtr<UStaticMeshComponent>> TrackComponents;

    UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Vehicle|Moving Parts")
    TArray<TObjectPtr<UStaticMeshComponent>> RotorComponents;

    UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Vehicle|Moving Parts")
    TObjectPtr<USceneComponent> TurretYawPivot;

    UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Vehicle|Moving Parts")
    TObjectPtr<USceneComponent> BarrelPitchPivot;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Crew")
    TObjectPtr<USceneComponent> DriverSeatPoint;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Passengers")
    TArray<TObjectPtr<USceneComponent>> PassengerSeatPoints;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Access")
    TArray<TObjectPtr<USceneComponent>> EntryPoints;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Access")
    TArray<TObjectPtr<USceneComponent>> ExitPoints;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Access")
    TArray<TObjectPtr<USceneComponent>> DoorPivots;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Access")
    TObjectPtr<USceneComponent> RearRampPivot;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Camera")
    TObjectPtr<USpringArmComponent> CameraBoom;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Camera")
    TObjectPtr<UCameraComponent> VehicleCamera;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Vehicle|Audio")
    TObjectPtr<UAudioComponent> EngineAudio;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Audio")
    TObjectPtr<USoundBase> EngineLoopSound = nullptr;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Audio", meta=(ClampMin="0.0", ClampMax="1.0"))
    float EngineMaxVolume = 0.65f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Audio", meta=(ClampMin="0.5", ClampMax="2.0"))
    float EngineMinPitch = 0.8f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Audio", meta=(ClampMin="0.5", ClampMax="2.5"))
    float EngineMaxPitch = 1.55f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Setup")
    EOmegaGroundVehicleLayout VehicleLayout = EOmegaGroundVehicleLayout::Utility4x4;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Tuning", meta=(ClampMin="100.0"))
    float ArcadeTopSpeed = 1800.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Tuning", meta=(ClampMin="0.0", ClampMax="180.0"))
    float SteeringDegreesPerSecond = 85.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Tuning", meta=(ClampMin="50.0"))
    float BrakingSpeed = 220.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Tuning", meta=(ClampMin="50.0"))
    float ExitDistance = 220.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Moving Parts", meta=(ClampMin="1.0"))
    float WheelRadiusCm = 45.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Moving Parts")
    FVector WheelSpinAxis = FVector(0.0f, 1.0f, 0.0f);

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Moving Parts")
    FVector RotorSpinAxis = FVector(0.0f, 0.0f, 1.0f);

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Moving Parts", meta=(ClampMin="0.0", ClampMax="90.0"))
    float MaxWheelSteerDegrees = 32.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Moving Parts")
    float TrackScrollRate = 0.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Moving Parts")
    float RotorDegreesPerSecond = 1200.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Moving Parts")
    float TurretDegreesPerSecond = 55.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Moving Parts")
    float BarrelDegreesPerSecond = 30.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Access", meta=(ClampMin="1.0"))
    float AccessAnimationSpeed = 4.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Access", meta=(ClampMin="0.0", ClampMax="120.0"))
    float DoorOpenAngle = 78.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Vehicle|Access", meta=(ClampMin="0.0", ClampMax="100.0"))
    float RearRampOpenAngle = 58.0f;

private:
    UPROPERTY(Transient)
    TObjectPtr<ACharacter> OccupantCharacter;

    UPROPERTY(Transient)
    TArray<TObjectPtr<ACharacter>> PassengerOccupants;

    float ThrottleInput = 0.0f;
    float SteeringInput = 0.0f;
    bool bBrakePressed = false;
    float TurretInput = 0.0f;
    float BarrelInput = 0.0f;
    TArray<FRotator> SteeringPivotBaseRotations;
    TArray<FRotator> DoorPivotBaseRotations;
    FRotator RearRampBaseRotation = FRotator::ZeroRotator;
    bool bDoorsOpen = false;
    bool bRearRampOpen = false;

    void HandleThrottleAxis(float Value);
    void HandleSteeringAxis(float Value);
};
