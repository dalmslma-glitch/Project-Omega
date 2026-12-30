#pragma once

#include "CoreMinimal.h"
#include "Components/ActorComponent.h"
#include "OmegaWeaponVisualComponent.generated.h"

class UStaticMesh;
class UStaticMeshComponent;

USTRUCT(BlueprintType)
struct PROJECTOMEGA_API FOmegaWeaponVisualBinding
{
    GENERATED_BODY()

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Weapon Visual")
    FName WeaponId = NAME_None;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Weapon Visual")
    TSoftObjectPtr<UStaticMesh> Mesh;
};

/** Attaches the visual mesh matching the active combat slot to the owning soldier. */
UCLASS(ClassGroup=(Omega), meta=(BlueprintSpawnableComponent))
class PROJECTOMEGA_API UOmegaWeaponVisualComponent : public UActorComponent
{
    GENERATED_BODY()

public:
    UOmegaWeaponVisualComponent();

protected:
    virtual void BeginPlay() override;
    virtual void EndPlay(const EEndPlayReason::Type EndPlayReason) override;

    UFUNCTION()
    void HandleWeaponChanged(int32 WeaponIndex, FName WeaponId, FText DisplayName);

    void RefreshWeapon(FName WeaponId);

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Weapon Visual")
    TArray<FOmegaWeaponVisualBinding> WeaponVisuals;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Weapon Visual")
    FName WeaponSocketName = TEXT("hand_r");

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Weapon Visual")
    FVector WeaponRelativeLocation = FVector(0.0f, 0.0f, 0.0f);

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Weapon Visual")
    FRotator WeaponRelativeRotation = FRotator::ZeroRotator;

private:
    UPROPERTY(Transient)
    TObjectPtr<UStaticMeshComponent> WeaponVisualComponent;
};
