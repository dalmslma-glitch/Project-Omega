#include "OmegaHealthComponent.h"

#include "GameFramework/Actor.h"

UOmegaHealthComponent::UOmegaHealthComponent()
{
    PrimaryComponentTick.bCanEverTick = false;
}

void UOmegaHealthComponent::BeginPlay()
{
    Super::BeginPlay();
    CurrentHealth = MaxHealth;
    if (AActor* Owner = GetOwner())
    {
        Owner->OnTakeAnyDamage.AddUniqueDynamic(this, &UOmegaHealthComponent::HandleOwnerDamage);
    }
    OnHealthChanged.Broadcast(CurrentHealth, MaxHealth);
}

void UOmegaHealthComponent::HandleOwnerDamage(AActor*, float Damage, const UDamageType*, AController*, AActor*)
{
    if (bDead || Damage <= 0.0f) return;
    CurrentHealth = FMath::Clamp(CurrentHealth - Damage, 0.0f, MaxHealth);
    OnHealthChanged.Broadcast(CurrentHealth, MaxHealth);
    if (CurrentHealth <= 0.0f)
    {
        bDead = true;
        OnHealthDepleted.Broadcast();
    }
}

void UOmegaHealthComponent::RestoreHealth(float Amount)
{
    if (bDead || Amount <= 0.0f) return;
    CurrentHealth = FMath::Clamp(CurrentHealth + Amount, 0.0f, MaxHealth);
    OnHealthChanged.Broadcast(CurrentHealth, MaxHealth);
}
