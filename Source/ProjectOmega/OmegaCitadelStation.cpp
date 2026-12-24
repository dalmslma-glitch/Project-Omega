#include "OmegaCitadelStation.h"

#include "GameFramework/Character.h"
#include "OmegaProgressionLibrary.h"

AOmegaCitadelStation::AOmegaCitadelStation()
{
    PrimaryActorTick.bCanEverTick = false;
}

bool AOmegaCitadelStation::Interact(AActor* InteractingActor, int32 UserIndex)
{
    if (!IsValid(InteractingActor) || StationId.IsNone())
    {
        return false;
    }

    if (bRequireCharacterActor && !Cast<ACharacter>(InteractingActor))
    {
        return false;
    }

    if (!UOmegaProgressionLibrary::SetLastVisitedHubStation(StationId, UserIndex))
    {
        return false;
    }

    OnStationActivated.Broadcast(InteractingActor, StationType);
    return true;
}
