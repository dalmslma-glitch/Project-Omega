#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "OmegaHealthPickup.generated.h"

class USphereComponent;
class UStaticMeshComponent;
class UStaticMesh;

UCLASS()
class PROJECTOMEGA_API AOmegaHealthPickup : public AActor
{
    GENERATED_BODY()

public:
    AOmegaHealthPickup();

protected:
    virtual void BeginPlay() override;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Pickup")
    TObjectPtr<USphereComponent> PickupSphere;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Pickup")
    TObjectPtr<UStaticMeshComponent> PickupVisual;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Pickup", meta=(ClampMin="1.0"))
    float HealAmount = 35.0f;

    UFUNCTION()
    void HandlePickupOverlap(UPrimitiveComponent* OverlappedComponent, AActor* OtherActor,
                             UPrimitiveComponent* OtherComp, int32 OtherBodyIndex,
                             bool bFromSweep, const FHitResult& SweepResult);
};
