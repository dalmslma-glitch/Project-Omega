#pragma once

#include "CoreMinimal.h"
#include "Engine/DataAsset.h"
#include "OmegaSquadAnimationProfile.generated.h"

class UAnimInstance;
class UAnimSequenceBase;

/**
 * Locomotion authoring contract for a human squad member.
 * The AnimInstance class must consume CharacterMovement velocity/state;
 * the sequences are required-content references for validation and review.
 */
UCLASS(BlueprintType)
class PROJECTOMEGA_API UOmegaSquadAnimationProfile : public UDataAsset
{
    GENERATED_BODY()

public:
    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation")
    TSubclassOf<UAnimInstance> AnimationBlueprintClass;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation")
    TObjectPtr<UAnimSequenceBase> Idle;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation")
    TObjectPtr<UAnimSequenceBase> Walk;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation")
    TObjectPtr<UAnimSequenceBase> Run;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation")
    TObjectPtr<UAnimSequenceBase> TurnLeft;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Animation")
    TObjectPtr<UAnimSequenceBase> TurnRight;

    UFUNCTION(BlueprintPure, Category="Omega|Animation")
    bool HasRequiredLocomotionClips() const
    {
        return AnimationBlueprintClass != nullptr &&
            Idle != nullptr && Walk != nullptr && Run != nullptr &&
            TurnLeft != nullptr && TurnRight != nullptr;
    }
};
