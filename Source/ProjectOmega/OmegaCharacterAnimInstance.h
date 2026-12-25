#pragma once
#include "CoreMinimal.h"
#include "Animation/AnimInstance.h"
#include "OmegaCharacterAnimInstance.generated.h"

UCLASS(Blueprintable, Transient)
class PROJECTOMEGA_API UOmegaCharacterAnimInstance : public UAnimInstance
{
    GENERATED_BODY()

public:
    virtual void NativeUpdateAnimation(float DeltaSeconds) override;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Movement")
    float GroundSpeed = 0.0f;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Movement")
    float Direction = 0.0f;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Movement")
    bool bIsInAir = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Movement")
    bool bIsCrouched = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Movement")
    bool bIsAccelerating = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Movement")
    bool bIsSprinting = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Movement")
    float VerticalSpeed = 0.0f;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Movement")
    float AimPitch = 0.0f;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Movement")
    float AimYaw = 0.0f;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Movement")
    bool bIsMoving = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Squad")
    bool bIsSquadCharacter = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Squad")
    uint8 SquadRole = 0;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Movement")
    bool bWantsRun = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Stance")
    bool bSquadCrouchMode = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Stance")
    bool bSquadProneMode = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Stance")
    bool bIsProne = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Sniper")
    bool bSquadSniperAiming = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Sniper")
    bool bSquadSniperFiring = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Sniper")
    bool bSquadSniperReloading = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Weapon")
    bool bIsWeaponAiming = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Weapon")
    bool bIsWeaponFiring = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Weapon")
    bool bIsWeaponReloading = false;

    UPROPERTY(BlueprintReadOnly, Category="Omega|Animation|Weapon")
    bool bIsFirstPerson = false;
};
