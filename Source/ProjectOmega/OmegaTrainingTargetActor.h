#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "OmegaTrainingTargetActor.generated.h"

class UStaticMeshComponent;

/** Damageable range target used by the Operation Zero infantry qualification objective. */
UCLASS(Blueprintable)
class PROJECTOMEGA_API AOmegaTrainingTargetActor : public AActor
{
    GENERATED_BODY()

public:
    AOmegaTrainingTargetActor();

    virtual float TakeDamage(float DamageAmount, FDamageEvent const& DamageEvent,
        AController* EventInstigator, AActor* DamageCauser) override;

    UFUNCTION(BlueprintPure, Category="Omega|Training")
    float GetRemainingHealth() const { return RemainingHealth; }

protected:
    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Training")
    TObjectPtr<UStaticMeshComponent> TargetMesh;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Training", meta=(ClampMin="1.0"))
    float MaximumHealth = 60.0f;

    UPROPERTY(VisibleInstanceOnly, BlueprintReadOnly, Category="Training")
    float RemainingHealth = 60.0f;

private:
    bool bReportedDestroyed = false;
};
