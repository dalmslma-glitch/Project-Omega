#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Character.h"
#include "OmegaEnemyCharacter.generated.h"

UCLASS()
class PROJECTOMEGA_API AOmegaEnemyCharacter : public ACharacter
{
    GENERATED_BODY()

public:
    AOmegaEnemyCharacter();

    UFUNCTION(BlueprintPure, Category="Health")
    float GetCurrentHealth() const { return CurrentHealth; }

    UFUNCTION(BlueprintPure, Category="Health")
    bool IsEliminated() const { return bEliminated; }

    UFUNCTION(BlueprintPure, Category="Health")
    bool WasEliminatedByPlayer() const { return bEliminatedByPlayer; }

protected:
    virtual void BeginPlay() override;

    UFUNCTION()
    void HandleAnyDamage(AActor* DamagedActor, float Damage, const UDamageType* DamageType,
                         AController* InstigatedBy, AActor* DamageCauser);

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Health", meta=(ClampMin="1.0"))
    float MaxHealth = 100.0f;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Health")
    float CurrentHealth = 100.0f;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Health")
    bool bEliminated = false;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Health")
    bool bEliminatedByPlayer = false;
};