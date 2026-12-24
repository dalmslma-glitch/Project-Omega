#include "OmegaEnemyCharacter.h"
#include "OmegaEnemyAIController.h"

#include "GameFramework/CharacterMovementComponent.h"
#include "GameFramework/Controller.h"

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
    OnTakeAnyDamage.AddUniqueDynamic(this, &AOmegaEnemyCharacter::HandleAnyDamage);
}

void AOmegaEnemyCharacter::HandleAnyDamage(AActor*, float Damage, const UDamageType*, AController* InstigatedBy, AActor*)
{
    if (bEliminated || Damage <= 0.0f) return;
    CurrentHealth = FMath::Clamp(CurrentHealth - Damage, 0.0f, MaxHealth);
    if (CurrentHealth <= 0.0f)
    {
        // Credit the elimination to the controller that delivered the lethal hit,
        // not to an earlier player hit followed by environmental/AI damage.
        bEliminatedByPlayer = InstigatedBy && InstigatedBy->IsPlayerController();
        bEliminated = true;
        GetCharacterMovement()->DisableMovement();
        SetActorEnableCollision(false);
        SetLifeSpan(2.0f);
    }
}
