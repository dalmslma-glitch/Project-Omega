#include "OmegaEnemyCharacter.h"
#include "OmegaEnemyAIController.h"

#include "GameFramework/CharacterMovementComponent.h"

AOmegaEnemyCharacter::AOmegaEnemyCharacter()
{
    PrimaryActorTick.bCanEverTick = false;
    AutoPossessAI = EAutoPossessAI::PlacedInWorldOrSpawned;
    AIControllerClass = AOmegaEnemyAIController::StaticClass();
    GetCharacterMovement()->MaxWalkSpeed = 300.0f;
}

void AOmegaEnemyCharacter::BeginPlay()
{
    Super::BeginPlay();
    CurrentHealth = MaxHealth;
    OnTakeAnyDamage.AddDynamic(this, &AOmegaEnemyCharacter::HandleAnyDamage);
}

void AOmegaEnemyCharacter::HandleAnyDamage(AActor*, float Damage, const UDamageType*, AController*, AActor*)
{
    if (bEliminated || Damage <= 0.0f) return;
    CurrentHealth = FMath::Clamp(CurrentHealth - Damage, 0.0f, MaxHealth);
    if (CurrentHealth <= 0.0f)
    {
        bEliminated = true;
        GetCharacterMovement()->DisableMovement();
        SetActorEnableCollision(false);
        SetLifeSpan(2.0f);
    }
}
