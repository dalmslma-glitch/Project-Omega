#pragma once

#include "CoreMinimal.h"
#include "Engine/DataAsset.h"
#include "OmegaSquadAnimationProfile.generated.h"

class UAnimInstance;
class UAnimSequenceBase;

/**
 * Animation content contract for a human squad member.
 * The AnimInstance class must consume movement and tactical state from
 * AOmegaSquadCharacter. Sequence references are authoring/validation data;
 * assigning this profile does not automatically build an AnimBP state machine.
 */
UCLASS(BlueprintType)
class PROJECTOMEGA_API UOmegaSquadAnimationProfile : public UDataAsset
{
    GENERATED_BODY()

public:
    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation")
    TSubclassOf<UAnimInstance> AnimationBlueprintClass;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Locomotion")
    TObjectPtr<UAnimSequenceBase> Idle;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Locomotion")
    TObjectPtr<UAnimSequenceBase> Walk;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Locomotion")
    TObjectPtr<UAnimSequenceBase> Run;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Locomotion")
    TObjectPtr<UAnimSequenceBase> TurnLeft;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Locomotion")
    TObjectPtr<UAnimSequenceBase> TurnRight;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Air")
    TObjectPtr<UAnimSequenceBase> JumpStart;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Air")
    TObjectPtr<UAnimSequenceBase> JumpLoop;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Air")
    TObjectPtr<UAnimSequenceBase> JumpLand;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Transitions")
    TObjectPtr<UAnimSequenceBase> GetUp;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Combat")
    TObjectPtr<UAnimSequenceBase> HitReact;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Combat")
    TObjectPtr<UAnimSequenceBase> Death;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Weapon")
    TObjectPtr<UAnimSequenceBase> WeaponAim;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Weapon")
    TObjectPtr<UAnimSequenceBase> WeaponFire;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Weapon")
    TObjectPtr<UAnimSequenceBase> WeaponReload;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Crouch")
    TObjectPtr<UAnimSequenceBase> CrouchIdle;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Crouch")
    TObjectPtr<UAnimSequenceBase> CrouchWalk;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Prone")
    TObjectPtr<UAnimSequenceBase> ProneIdle;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Prone")
    TObjectPtr<UAnimSequenceBase> ProneCrawl;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Sniper")
    TObjectPtr<UAnimSequenceBase> SniperAim;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Sniper")
    TObjectPtr<UAnimSequenceBase> SniperFire;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation|Sniper")
    TObjectPtr<UAnimSequenceBase> SniperReload;

    UFUNCTION(BlueprintPure, Category="Omega|Animation|Validation")
    bool HasRequiredLocomotionClips() const
    {
        return AnimationBlueprintClass != nullptr &&
            Idle != nullptr && Walk != nullptr && Run != nullptr &&
            TurnLeft != nullptr && TurnRight != nullptr;
    }

    UFUNCTION(BlueprintPure, Category="Omega|Animation|Validation")
    bool HasJumpClips() const
    {
        return JumpStart != nullptr && JumpLoop != nullptr && JumpLand != nullptr;
    }

    UFUNCTION(BlueprintPure, Category="Omega|Animation|Validation")
    bool HasBasicWeaponClips() const
    {
        return WeaponAim != nullptr && WeaponFire != nullptr && WeaponReload != nullptr;
    }

    UFUNCTION(BlueprintPure, Category="Omega|Animation|Validation")
    bool HasCrouchClips() const
    {
        return CrouchIdle != nullptr && CrouchWalk != nullptr;
    }

    UFUNCTION(BlueprintPure, Category="Omega|Animation|Validation")
    bool HasProneClips() const
    {
        return ProneIdle != nullptr && ProneCrawl != nullptr;
    }

    UFUNCTION(BlueprintPure, Category="Omega|Animation|Validation")
    bool HasSniperActionClips() const
    {
        return SniperAim != nullptr && SniperFire != nullptr && SniperReload != nullptr;
    }
};
