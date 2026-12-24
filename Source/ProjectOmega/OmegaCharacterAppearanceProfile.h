#pragma once

#include "CoreMinimal.h"
#include "Engine/DataAsset.h"
#include "OmegaCharacterAppearanceProfile.generated.h"

class UAnimInstance;
class UMaterialInterface;
class USkeletalMesh;
class UStaticMesh;

USTRUCT(BlueprintType)
struct FOmegaCharacterGearPart
{
    GENERATED_BODY()

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Appearance")
    FName PartId = NAME_None;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Appearance")
    TObjectPtr<UStaticMesh> Mesh = nullptr;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Appearance")
    FName AttachSocket = NAME_None;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Appearance")
    FTransform RelativeTransform = FTransform::Identity;
};

/** Authored, reusable appearance preset for an original OMEGA human character. */
UCLASS(BlueprintType)
class PROJECTOMEGA_API UOmegaCharacterAppearanceProfile : public UDataAsset
{
    GENERATED_BODY()

public:
    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Appearance")
    TObjectPtr<USkeletalMesh> BodyMesh = nullptr;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Appearance")
    TObjectPtr<USkeletalMesh> HeadMesh = nullptr;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Appearance")
    TSubclassOf<UAnimInstance> BodyAnimationClass;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Appearance")
    TArray<TObjectPtr<UMaterialInterface>> BodyMaterials;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Appearance")
    TArray<TObjectPtr<UMaterialInterface>> HeadMaterials;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Appearance")
    TArray<FOmegaCharacterGearPart> GearParts;
};
