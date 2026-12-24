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
};
