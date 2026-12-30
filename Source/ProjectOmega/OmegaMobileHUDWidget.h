#pragma once
#include "CoreMinimal.h"
#include "Blueprint/UserWidget.h"
#include "OmegaMobileHUDWidget.generated.h"
class UButton;
class UTextBlock;
class UProgressBar;
class UBorder;
class UOmegaHealthComponent;
class UOmegaCombatComponent;
class AProjectOmegaCharacter;
class AOmegaTopDown2DPawn;
class AOmegaAirVehiclePawn;
class AOmegaArcadeVehiclePawn;
class AOmegaChaos4x4VehiclePawn;
class AOmegaSquadManager;
class AOmegaOperationZeroMissionDirector;
UCLASS()
class PROJECTOMEGA_API UOmegaMobileHUDWidget : public UUserWidget
{
    GENERATED_BODY()
protected:
    virtual void NativeConstruct() override;
    virtual void NativeTick(const FGeometry& MyGeometry, float InDeltaTime) override;
    virtual void NativeDestruct() override;
    virtual FReply NativeOnTouchStarted(const FGeometry& InGeometry, const FPointerEvent& InGestureEvent) override;
    virtual FReply NativeOnTouchMoved(const FGeometry& InGeometry, const FPointerEvent& InGestureEvent) override;
    virtual FReply NativeOnTouchEnded(const FGeometry& InGeometry, const FPointerEvent& InGestureEvent) override;
private:
    UButton* AddActionButton(const FName& WidgetName, const FText& Label, const FVector2D& TopRightOffset);
    UTextBlock* AddStatusText(const FName& WidgetName, const FText& InitialText, const FVector2D& Position);
    AProjectOmegaCharacter* GetOmegaCharacter() const;
    AOmegaTopDown2DPawn* GetTopDownPawn() const;
    void TryBindPlayerHealth();
    void TryBindPlayerCombat();
    AOmegaSquadManager* GetSquadManager() const;
    void UpdateSquadStatus();
    void UpdateOperationZeroMissionStatus();
    AOmegaAirVehiclePawn* GetAirVehicle() const;
    void UpdateAirVehicleStatus();
    bool TryIssueMoveToTouchPoint(const FVector2D& ScreenPosition);
    UFUNCTION() void HandleSurvivalStateChanged(int32 CurrentWave, int32 AliveEnemies);
    UFUNCTION() void HandleSurvivalEliminationsChanged(int32 TotalEliminations);
    UFUNCTION() void HandleHealthChanged(float CurrentHealth, float MaxHealth);
    UFUNCTION() void HandleAmmoChanged(int32 MagazineAmmo, int32 ReserveAmmo, bool bReloading);
    UFUNCTION() void PressFire();
    UFUNCTION() void PressRevive();
    UFUNCTION() void ReleaseFire();
    UFUNCTION() void PressAim();
    UFUNCTION() void ReleaseAim();
    UFUNCTION() void PressReload();
    UFUNCTION() void PressJump();
    UFUNCTION() void PressSprint();
    UFUNCTION() void ReleaseSprint();
    UFUNCTION() void PressCrouch();
    UFUNCTION() void PressCamera();
    UFUNCTION() void PressFollow();
    UFUNCTION() void PressHold();
    UFUNCTION() void PressRegroup();
    UFUNCTION() void PressFormation();
    UFUNCTION() void PressCover();
    UFUNCTION() void PressOverwatch();
    UFUNCTION() void ToggleSquadMenu();
    UFUNCTION() void ToggleAltitudeHold();
    UFUNCTION() void ToggleReturnHome();
    UFUNCTION() void ToggleLandingGear();
    UFUNCTION() void ToggleAirDoor();
    UFUNCTION() void PressMove();
    UFUNCTION() void PressRole();
    UFUNCTION() void PressInteract();
    UFUNCTION() void PressVehicle();
    UFUNCTION() void PressAirThrottleUp();
    UFUNCTION() void PressAirThrottleDown();
    UFUNCTION() void ReleaseAirThrottle();
    UFUNCTION() void PressAirYawLeft();
    UFUNCTION() void PressAirYawRight();
    UFUNCTION() void ReleaseAirYaw();
    UFUNCTION() void PressAirPitchUp();
    UFUNCTION() void PressAirPitchDown();
    UFUNCTION() void ReleaseAirPitch();
    UFUNCTION() void PressAirBrake();
    UFUNCTION() void ReleaseAirBrake();
    UFUNCTION() void PressVehicleAccelerate();
    UFUNCTION() void ReleaseVehicleAccelerate();
    UFUNCTION() void PressVehicleReverse();
    UFUNCTION() void ReleaseVehicleReverse();
    UFUNCTION() void PressVehicleSteerLeft();
    UFUNCTION() void PressVehicleSteerRight();
    UFUNCTION() void ReleaseVehicleSteering();
    UFUNCTION() void PressVehicleBrake();
    UFUNCTION() void ReleaseVehicleBrake();
    UFUNCTION() void PressVehicleHandbrake();
    UFUNCTION() void ReleaseVehicleHandbrake();

    UPROPERTY() TObjectPtr<UTextBlock> WaveText;
    UPROPERTY() TObjectPtr<UTextBlock> EnemyText;
    UPROPERTY() TObjectPtr<UTextBlock> EliminationsText;
    UPROPERTY() TObjectPtr<UTextBlock> BestWaveText;
    UPROPERTY() TObjectPtr<UTextBlock> HealthText;
    UPROPERTY() TObjectPtr<UTextBlock> CriticalHealthText;
    UPROPERTY() TObjectPtr<UTextBlock> AmmoText;
    UPROPERTY() TObjectPtr<UTextBlock> SquadText;
    UPROPERTY() TObjectPtr<UTextBlock> SquadDetailText;
    UPROPERTY() TObjectPtr<UTextBlock> SpecialistText;
    UPROPERTY() TObjectPtr<UTextBlock> OperationZeroMissionText;
    UPROPERTY() TObjectPtr<UTextBlock> AirVehicleText;
    UPROPERTY() TObjectPtr<UTextBlock> AimReticleText;
    UPROPERTY() TObjectPtr<UButton> AltitudeHoldButton;
    UPROPERTY() TObjectPtr<UButton> ReturnHomeButton;
    UPROPERTY() TObjectPtr<UButton> AircraftGearButton;
    UPROPERTY() TObjectPtr<UButton> AircraftDoorButton;
    UPROPERTY() TObjectPtr<UButton> ReviveButton;
    UPROPERTY() TArray<TObjectPtr<UButton>> SquadCommandButtons;
    UPROPERTY() TArray<TObjectPtr<UButton>> GroundVehicleButtons;
    UPROPERTY() TArray<TObjectPtr<UButton>> AirVehicleControlButtons;
    bool bSquadMenuOpen = false;
    bool bHUDLandingGearDeployed = true;
    bool bHUDAirDoorOpen = false;
    UPROPERTY() TObjectPtr<UProgressBar> HealthBar;
    UPROPERTY() TObjectPtr<UBorder> MovementStickBase;
    UPROPERTY() TObjectPtr<UBorder> MovementStickKnob;
    TWeakObjectPtr<UOmegaHealthComponent> BoundHealthComponent;
    TWeakObjectPtr<UOmegaCombatComponent> BoundCombatComponent;
    bool bAwaitingMoveDestination = false;
    float SquadStatusRefreshTimer = 0.0f;
    int32 RoleCycleIndex = 0;
    int32 LookTouchPointerIndex = INDEX_NONE;
    FVector2D LastLookTouchPosition = FVector2D::ZeroVector;
    int32 TopDownMovePointerIndex = INDEX_NONE;
    int32 TopDownAimPointerIndex = INDEX_NONE;
    FVector2D TopDownMoveOrigin = FVector2D::ZeroVector;
    // Camera-relative virtual joystick input for the 3D player character.
    FVector2D PlayerMoveInput = FVector2D::ZeroVector;
    FVector2D PlayerMoveTouchPosition = FVector2D::ZeroVector;
    FVector2D TopDownAimOrigin = FVector2D::ZeroVector;
    float TopDownJoystickRadius = 90.0f;
    UPROPERTY(EditDefaultsOnly, Category = "Mobile Controls", meta = (ClampMin = "0.0", ClampMax = "0.5"))
    float TouchMoveDeadZone = 0.10f;

    UPROPERTY(EditDefaultsOnly, Category = "Mobile Controls", meta = (ClampMin = "0.01", ClampMax = "1.0"))
    float TouchLookSensitivity = 0.12f;
};
