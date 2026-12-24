#include "ProjectOmegaGameMode.h"
#include "ProjectOmegaCharacter.h"
#include "OmegaMobilePlayerController.h"

AProjectOmegaGameMode::AProjectOmegaGameMode()
{
    DefaultPawnClass = AProjectOmegaCharacter::StaticClass();
    PlayerControllerClass = AOmegaMobilePlayerController::StaticClass();
}
