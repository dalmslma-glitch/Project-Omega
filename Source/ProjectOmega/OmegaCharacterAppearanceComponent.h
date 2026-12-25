#pragma once

#include "CoreMinimal.h"
#include "Components/ActorComponent.h"
#include "OmegaCharacterAppearanceComponent.generated.h"

class UOmegaCharacterAppearanceProfile;
class USkeletalMeshComponent;
class UStaticMeshComponent;

UCLASS(ClassGroup=(Omega), meta=(BlueprintSpawnableComponent))
class PROJECTOMEGA_API UOmegaCharacterAppearanceComponent : public UActorComponent
{
    GENERATED_BODY()

public:
    UOmegaCharacterAppearanceComponent();

    UFUNCTION(BlueprintCallable, Category="Omega|Appearance")
    bool ApplyAppearance(UOmegaCharacterAppearanceProfile* Profile);

    UFUNCTION(BlueprintCallable, Category="Omega|Appearance")
    void ClearModularAppearance();

protected:
    UPROPERTY(Transient)
    TObjectPtr<USkeletalMeshComponent> HeadComponent = nullptr;

    UPROPERTY(Transient)
    TArray<TObjectPtr<UStaticMeshComponent>> GearComponents;
};
