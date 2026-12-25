#pragma once

#include "CoreMinimal.h"
#include "Animation/AnimInstance.h"
#include "OmegaSoldierAnimInstance.generated.h"

/**
 * Animation data bridge for the 3D player soldier.
 * Assign this class to the imported soldier Skeletal Mesh/Animation Blueprint
 * after a compatible rigged asset has been imported into Unreal.
 */
UCLASS(Blueprintable, Transient)
class PROJECTOMEGA_API UOmegaSoldierAnimInstance : public UAnimInstance
{
    GENERATED_BODY()

public:
    virtual void NativeUpdateAnimation(float DeltaSeconds) override;

    UPROPERTY(BlueprintReadOnly, Category = "Omega|Locomotion")
    float GroundSpeed = 0.0f;

    UPROPERTY(BlueprintReadOnly, Category = "Omega|Locomotion")
    float Direction = 0.0f;

    UPROPERTY(BlueprintReadOnly, Category = "Omega|Locomotion")
    bool bIsMoving = false;

    UPROPERTY(BlueprintReadOnly, Category = "Omega|Locomotion")
    bool bIsInAir = false;

    UPROPERTY(BlueprintReadOnly, Category = "Omega|Locomotion")
    bool bIsCrouched = false;

    UPROPERTY(BlueprintReadOnly, Category = "Omega|Locomotion")
    bool bIsSprinting = false;

    UPROPERTY(BlueprintReadOnly, Category = "Omega|Combat")
    bool bIsAiming = false;

private:
    TWeakObjectPtr<class ACharacter> CachedCharacter;
};
