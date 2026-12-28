#pragma once

#include "CoreMinimal.h"
#include "Components/ActorComponent.h"
#include "OmegaHealthComponent.generated.h"

class USoundBase;

DECLARE_DYNAMIC_MULTICAST_DELEGATE_TwoParams(FOmegaHealthChanged, float, CurrentHealth, float, MaxHealth);
DECLARE_DYNAMIC_MULTICAST_DELEGATE(FOmegaHealthDepleted);
DECLARE_DYNAMIC_MULTICAST_DELEGATE(FOmegaHealthRevived);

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

    UFUNCTION(BlueprintCallable, Category="Health")
    bool Revive(float Amount = 50.0f);

    UPROPERTY(BlueprintAssignable, Category="Health")
    FOmegaHealthChanged OnHealthChanged;

    UPROPERTY(BlueprintAssignable, Category="Health")
    FOmegaHealthDepleted OnHealthDepleted;

    UPROPERTY(BlueprintAssignable, Category="Health")
    FOmegaHealthRevived OnRevived;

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

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Health|Audio", meta=(AllowPrivateAccess="true"))
    TObjectPtr<USoundBase> DamageSound = nullptr;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Health|Audio")
    TObjectPtr<USoundBase> DeathSound = nullptr;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Health|Audio")
    TObjectPtr<USoundBase> ReviveSound = nullptr;
};
