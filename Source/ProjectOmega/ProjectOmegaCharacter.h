#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Character.h"
#include "ProjectOmegaCharacter.generated.h"

class AOmegaArcadeVehiclePawn;
class AOmegaChaos4x4VehiclePawn;
class UCameraComponent;
class UOmegaCombatComponent;
class UOmegaHealthComponent;
class UOmegaWeaponVisualComponent;
class USpringArmComponent;
class USkeletalMesh;
class UAnimInstance;
class UAnimSequence;

UCLASS()
class PROJECTOMEGA_API AProjectOmegaCharacter : public ACharacter
{
    GENERATED_BODY()

public:
    AProjectOmegaCharacter();

    UFUNCTION(BlueprintCallable, Category = "Camera")
    void ToggleCameraPerspective();

    UFUNCTION(BlueprintPure, Category = "Camera")
    bool IsFirstPerson() const { return bFirstPerson; }

    UFUNCTION(BlueprintCallable, Category = "Mobile Input")
    void TouchMove(float Forward, float Right);

    UFUNCTION(BlueprintCallable, Category = "Mobile Input")
    void TouchSprint(bool bSprinting);

    UFUNCTION(BlueprintPure, Category = "Mobile Input")
    bool IsTouchSprinting() const { return bTouchSprinting; }

    UFUNCTION(BlueprintPure, Category = "Mobile Input")
    bool IsTouchAiming() const { return bTouchAiming; }

    UFUNCTION(BlueprintPure, Category = "Mobile Input")
    bool IsTouchFiring() const { return bTouchFiring; }

    UFUNCTION(BlueprintCallable, Category = "Mobile Input")
    void TouchLook(float YawDelta, float PitchDelta);

    UFUNCTION(BlueprintCallable, Category = "Mobile Input")
    void TouchFire();

    UFUNCTION(BlueprintCallable, Category = "Mobile Input")
    void TouchStopFire();

    UFUNCTION(BlueprintCallable, Category = "Mobile Input")
    void TouchAim(bool bAiming);

    UFUNCTION(BlueprintCallable, Category = "Mobile Input")
    void TouchReload();

    UFUNCTION(BlueprintCallable, Category = "Mobile Input")
    void TouchJump();

    UFUNCTION(BlueprintCallable, Category = "Mobile Input")
    void TouchCrouch();

    UFUNCTION(BlueprintCallable, Category = "Mobile Input")
    void TouchSquadOrder(uint8 OrderValue);

    /** Traces from the active player view and activates a Citadel station if targeted. */
    UFUNCTION(BlueprintCallable, Category = "Omega|Citadel")
    bool TouchInteract();

    UFUNCTION(BlueprintCallable, Category = "Omega|Vehicle")
    bool TouchEnterVehicle();

    UFUNCTION(BlueprintCallable, Category = "Omega|Squad|Revive")
    bool TouchReviveNearbySquadMember();

protected:
    virtual void BeginPlay() override;
    virtual void Tick(float DeltaSeconds) override;
    virtual void SetupPlayerInputComponent(UInputComponent* PlayerInputComponent) override;

    void MoveForward(float Value);
    void MoveRight(float Value);
    void Turn(float Value);
    void LookUp(float Value);
    void ApplyCameraMode();
    UAnimSequence* ValidateFallbackAnimation(UAnimSequence* Animation, const TCHAR* ClipName) const;
    void InitializeFallbackAnimationDriver();
    void UpdateFallbackAnimation();
    UAnimSequence* SelectFallbackAnimation() const;

    UFUNCTION()
    void HandleHealthDepleted();

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Combat")
    TObjectPtr<UOmegaCombatComponent> CombatComponent;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Health")
    TObjectPtr<UOmegaHealthComponent> HealthComponent;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Combat|Weapon Visual")
    TObjectPtr<UOmegaWeaponVisualComponent> WeaponVisualComponent;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Camera")
    TObjectPtr<USpringArmComponent> ThirdPersonArm;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Camera")
    TObjectPtr<UCameraComponent> ThirdPersonCamera;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Camera")
    TObjectPtr<UCameraComponent> FirstPersonCamera;

    /** Optional imported player mesh. Defaults to the infantry GLB import destination. */
    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category = "Omega|Character")
    TSoftObjectPtr<USkeletalMesh> PlayerSoldierMeshAsset;

    /** Assign a compatible Animation Blueprint after the imported rig and clips are validated. */
    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category = "Omega|Character")
    TSubclassOf<UAnimInstance> PlayerAnimationBlueprintClass;

    UPROPERTY(EditDefaultsOnly, Category = "Omega|Animation")
    TSoftObjectPtr<UAnimSequence> FallbackIdleAnimation;
    UPROPERTY(EditDefaultsOnly, Category = "Omega|Animation")
    TSoftObjectPtr<UAnimSequence> FallbackWalkAnimation;
    UPROPERTY(EditDefaultsOnly, Category = "Omega|Animation")
    TSoftObjectPtr<UAnimSequence> FallbackRunAnimation;
    UPROPERTY(EditDefaultsOnly, Category = "Omega|Animation")
    TSoftObjectPtr<UAnimSequence> FallbackJumpAnimation;
    UPROPERTY(EditDefaultsOnly, Category = "Omega|Animation")
    TSoftObjectPtr<UAnimSequence> FallbackCrouchIdleAnimation;
    UPROPERTY(EditDefaultsOnly, Category = "Omega|Animation")
    TSoftObjectPtr<UAnimSequence> FallbackCrouchWalkAnimation;
    UPROPERTY(EditDefaultsOnly, Category = "Omega|Animation")
    TSoftObjectPtr<UAnimSequence> FallbackAimAnimation;
    UPROPERTY(EditDefaultsOnly, Category = "Omega|Animation")
    TSoftObjectPtr<UAnimSequence> FallbackFireAnimation;
    UPROPERTY(EditDefaultsOnly, Category = "Omega|Animation")
    TSoftObjectPtr<UAnimSequence> FallbackReloadAnimation;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Camera", meta = (ClampMin = "100.0", ClampMax = "600.0"))
    float ThirdPersonDistance = 320.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Camera", meta = (ClampMin = "0.0", ClampMax = "100.0"))
    float FirstPersonEyeHeight = 64.0f;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Camera")
    bool bFirstPerson = false;

private:
    bool bTouchCrouched = false;
    bool bTouchSprinting = false;

    UPROPERTY(EditDefaultsOnly, Category = "Movement", meta = (ClampMin = "100.0", ClampMax = "1000.0"))
    float WalkSpeed = 420.0f;

    UPROPERTY(EditDefaultsOnly, Category = "Movement", meta = (ClampMin = "100.0", ClampMax = "1400.0"))
    float SprintSpeed = 650.0f;
    bool bTouchAiming = false;
    bool bTouchFiring = false;
    bool bFallbackAnimationDriverActive = false;
    TWeakObjectPtr<UAnimSequence> ActiveFallbackAnimation;
    UPROPERTY(Transient) TObjectPtr<UAnimSequence> CachedIdleAnimation;
    UPROPERTY(Transient) TObjectPtr<UAnimSequence> CachedWalkAnimation;
    UPROPERTY(Transient) TObjectPtr<UAnimSequence> CachedRunAnimation;
    UPROPERTY(Transient) TObjectPtr<UAnimSequence> CachedJumpAnimation;
    UPROPERTY(Transient) TObjectPtr<UAnimSequence> CachedCrouchIdleAnimation;
    UPROPERTY(Transient) TObjectPtr<UAnimSequence> CachedCrouchWalkAnimation;
    UPROPERTY(Transient) TObjectPtr<UAnimSequence> CachedAimAnimation;
    UPROPERTY(Transient) TObjectPtr<UAnimSequence> CachedFireAnimation;
    UPROPERTY(Transient) TObjectPtr<UAnimSequence> CachedReloadAnimation;

    UPROPERTY(EditAnywhere, Category = "Camera", meta = (ClampMin = "40.0", ClampMax = "85.0"))
    float AimFieldOfView = 65.0f;

    UPROPERTY(EditAnywhere, Category = "Camera", meta = (ClampMin = "60.0", ClampMax = "110.0"))
    float BaseFieldOfView = 90.0f;

    UPROPERTY(EditAnywhere, Category = "Camera", meta = (ClampMin = "1.0", ClampMax = "30.0"))
    float AimTransitionSpeed = 12.0f;

    UPROPERTY(EditAnywhere, Category = "Omega|Citadel", meta = (ClampMin = "100.0", ClampMax = "1000.0"))
    float InteractionTraceDistance = 450.0f;
};
