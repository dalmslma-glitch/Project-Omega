#include "OmegaHealthComponent.h"

#include "GameFramework/Actor.h"
#include "Kismet/GameplayStatics.h"
#include "Sound/SoundBase.h"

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

    if (AActor* Owner = GetOwner())
    {
        if (DamageSound)
        {
            UGameplayStatics::PlaySoundAtLocation(this, DamageSound, Owner->GetActorLocation());
        }
    }
    if (CurrentHealth <= 0.0f)
    {
        bDead = true;
        if (AActor* Owner = GetOwner())
        {
            if (DeathSound)
            {
                UGameplayStatics::PlaySoundAtLocation(this, DeathSound, Owner->GetActorLocation());
            }
        }
        OnHealthDepleted.Broadcast();
    }
}

void UOmegaHealthComponent::RestoreHealth(float Amount)
{
    if (bDead || Amount <= 0.0f) return;
    CurrentHealth = FMath::Clamp(CurrentHealth + Amount, 0.0f, MaxHealth);
    OnHealthChanged.Broadcast(CurrentHealth, MaxHealth);
}

bool UOmegaHealthComponent::Revive(float Amount)
{
    if (!bDead || Amount <= 0.0f) return false;

    bDead = false;
    CurrentHealth = FMath::Clamp(Amount, 1.0f, MaxHealth);
    OnHealthChanged.Broadcast(CurrentHealth, MaxHealth);

    if (AActor* Owner = GetOwner())
    {
        if (ReviveSound)
        {
            UGameplayStatics::PlaySoundAtLocation(this, ReviveSound, Owner->GetActorLocation());
        }
    }

    OnRevived.Broadcast();
    return true;
}
