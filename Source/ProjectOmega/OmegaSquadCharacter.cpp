#include "OmegaSquadCharacter.h"

#include "OmegaCharacterAppearanceComponent.h"
#include "OmegaCharacterAppearanceProfile.h"
#include "OmegaSquadAIController.h"
#include "GameFramework/CharacterMovementComponent.h"

AOmegaSquadCharacter::AOmegaSquadCharacter()
{
    PrimaryActorTick.bCanEverTick = false;
    AIControllerClass = AOmegaSquadAIController::StaticClass();
    AutoPossessAI = EAutoPossessAI::PlacedInWorldOrSpawned;
    GetCharacterMovement()->MaxWalkSpeed = 390.0f;

    AppearanceComponent = CreateDefaultSubobject<UOmegaCharacterAppearanceComponent>(TEXT("OmegaAppearance"));
}

bool AOmegaSquadCharacter::ApplyAppearanceProfile(UOmegaCharacterAppearanceProfile* Profile)
{
    return IsValid(AppearanceComponent) && AppearanceComponent->ApplyAppearance(Profile);
}

bool AOmegaSquadCharacter::ApplyDefaultAppearanceProfile()
{
    return ApplyAppearanceProfile(DefaultAppearanceProfile);
}
