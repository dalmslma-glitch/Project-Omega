#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "OmegaAmmoPickup.generated.h"

class USphereComponent;
class UStaticMeshComponent;
class UStaticMesh;

UCLASS()
class PROJECTOMEGA_API AOmegaAmmoPickup : public AActor
{
    GENERATED_BODY()

public:
    AOmegaAmmoPickup();

protected:
    virtual void BeginPlay() override;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Pickup")
    TObjectPtr<USphereComponent> PickupSphere;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Pickup")
    TObjectPtr<UStaticMeshComponent> PickupVisual;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Pickup", meta=(ClampMin="1"))
    int32 AmmoAmount = 30;

    UFUNCTION()
    void HandlePickupOverlap(UPrimitiveComponent* OverlappedComponent, AActor* OtherActor,
                             UPrimitiveComponent* OtherComp, int32 OtherBodyIndex,
                             bool bFromSweep, const FHitResult& SweepResult);
};
