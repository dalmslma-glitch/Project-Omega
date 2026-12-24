#include "OmegaCoverAnchor.h"

#include "Components/ArrowComponent.h"
#include "Components/SceneComponent.h"

AOmegaCoverAnchor::AOmegaCoverAnchor()
{
    PrimaryActorTick.bCanEverTick = false;
    SceneRoot = CreateDefaultSubobject<USceneComponent>(TEXT("SceneRoot"));
    SetRootComponent(SceneRoot);

    CoverFacing = CreateDefaultSubobject<UArrowComponent>(TEXT("CoverFacing"));
    CoverFacing->SetupAttachment(SceneRoot);
    CoverFacing->ArrowSize = 1.5f;
    CoverFacing->SetHiddenInGame(true);
}

bool AOmegaCoverAnchor::IsCoverAvailable() const
{
    return !IsValid(ReservedBy);
}

bool AOmegaCoverAnchor::TryReserve(AActor* Requester)
{
    if (!IsValid(Requester) || (IsValid(ReservedBy) && ReservedBy != Requester))
    {
        return false;
    }

    ReservedBy = Requester;
    return true;
}

void AOmegaCoverAnchor::ReleaseReservation(AActor* Requester)
{
    if (ReservedBy == Requester)
    {
        ReservedBy = nullptr;
    }
}

FRotator AOmegaCoverAnchor::GetCoverFacingRotation() const
{
    return IsValid(CoverFacing) ? CoverFacing->GetComponentRotation() : GetActorRotation();
}
