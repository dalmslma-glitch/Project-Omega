#pragma once

#include "CoreMinimal.h"
#include "Components/ActorComponent.h"
#include "OmegaHealthComponent.generated.h"

DECLARE_DYNAMIC_MULTICAST_DELEGATE_TwoParams(FOmegaHealthChanged, float, CurrentHealth, float, MaxHealth);
DECLARE_DYNAMIC_MULTICAST_DELEGATE(FOmegaHealthDepleted);

UCLASS(ClassGroup=(Omega), meta=(BlueprintSpawnableComponent))
class PROJECTOMEGA_API UOmegaHealthComponent : public UActorComponent
{
    GENERATED_BODY()

public:
    UOmegaHealthComponent();

    UFUNCTION(BlueprintPure, Category="Health")
    float GetHealth() const { return CurrentHealth; }

    UFUNCTION(BlueprintPure, Category="Health")
    float GetMaxHealth() const { return MaxHealth; }

    UFUNCTION(BlueprintPure, Category="Health")
    bool IsDead() const { return bDead; }

    UFUNCTION(BlueprintCallable, Category="Health")
    void RestoreHealth(float Amount);

    UPROPERTY(BlueprintAssignable, Category="Health")
    FOmegaHealthChanged OnHealthChanged;

    UPROPERTY(BlueprintAssignable, Category="Health")
    FOmegaHealthDepleted OnHealthDepleted;

protected:
    virtual void BeginPlay() override;

    UFUNCTION()
    void HandleOwnerDamage(AActor* DamagedActor, float Damage, const UDamageType* DamageType,
                           AController* InstigatedBy, AActor* DamageCauser);

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Health", meta=(ClampMin="1.0"))
    float MaxHealth = 100.0f;

private:
    float CurrentHealth = 100.0f;
    bool bDead = false;
};
