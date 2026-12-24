#include "ProjectOmegaGameMode.h"
#include "ProjectOmegaCharacter.h"

AProjectOmegaGameMode::AProjectOmegaGameMode()
{
    DefaultPawnClass = AProjectOmegaCharacter::StaticClass();
}
