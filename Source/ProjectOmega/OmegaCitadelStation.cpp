#include "OmegaCitadelStation.h"

#include "Components/SceneComponent.h"
#include "Components/SphereComponent.h"
#include "GameFramework/Character.h"
#include "OmegaProgressionLibrary.h"

AOmegaCitadelStation::AOmegaCitadelStation()
{
    PrimaryActorTick.bCanEverTick = false;

    SceneRoot = CreateDefaultSubobject<USceneComponent>(TEXT("SceneRoot"));
    SetRootComponent(SceneRoot);

    InteractionVolume = CreateDefaultSubobject<USphereComponent>(TEXT("InteractionVolume"));
    InteractionVolume->SetupAttachment(SceneRoot);
    InteractionVolume->InitSphereRadius(InteractionRadius);
    InteractionVolume->SetCollisionEnabled(ECollisionEnabled::QueryOnly);
    InteractionVolume->SetCollisionObjectType(ECC_WorldDynamic);
    InteractionVolume->SetCollisionResponseToAllChannels(ECR_Ignore);
    InteractionVolume->SetCollisionResponseToChannel(ECC_Visibility, ECR_Block);
    InteractionVolume->SetGenerateOverlapEvents(false);
}

void AOmegaCitadelStation::OnConstruction(const FTransform& Transform)
{
    Super::OnConstruction(Transform);
    if (InteractionVolume)
    {
        InteractionVolume->SetSphereRadius(InteractionRadius);
    }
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
