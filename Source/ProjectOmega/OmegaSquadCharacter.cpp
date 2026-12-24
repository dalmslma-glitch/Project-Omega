#include "OmegaSquadCharacter.h"
#include "OmegaSquadAIController.h"
#include "GameFramework/CharacterMovementComponent.h"

AOmegaSquadCharacter::AOmegaSquadCharacter()
{
    PrimaryActorTick.bCanEverTick = false;
    AIControllerClass = AOmegaSquadAIController::StaticClass();
    AutoPossessAI = EAutoPossessAI::PlacedInWorldOrSpawned;
    GetCharacterMovement()->MaxWalkSpeed = 390.0f;
}
