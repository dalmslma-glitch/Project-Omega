#include "OmegaMissionObjectiveActor.h"
#include "ProjectOmegaCharacter.h"
#include "OmegaOperationZeroMissionDirector.h"
#include "EngineUtils.h"

#include "Components/BoxComponent.h"
#include "Components/TextRenderComponent.h"

AOmegaMissionObjectiveActor::AOmegaMissionObjectiveActor()
{
    PrimaryActorTick.bCanEverTick = false;
    Trigger = CreateDefaultSubobject<UBoxComponent>(TEXT("ObjectiveTrigger"));
    SetRootComponent(Trigger);
    Trigger->SetBoxExtent(FVector(220.0f, 220.0f, 160.0f));
    Trigger->SetCollisionEnabled(ECollisionEnabled::QueryOnly);
    Trigger->SetCollisionObjectType(ECC_WorldDynamic);
    Trigger->SetCollisionResponseToAllChannels(ECR_Ignore);
    Trigger->SetCollisionResponseToChannel(ECC_Pawn, ECR_Overlap);
    Trigger->SetGenerateOverlapEvents(true);

    Label = CreateDefaultSubobject<UTextRenderComponent>(TEXT("ObjectiveLabel"));
    Label->SetupAttachment(Trigger);
    Label->SetRelativeLocation(FVector(0.0f, 0.0f, 190.0f));
    Label->SetHorizontalAlignment(EHTA_Center);
    Label->SetWorldSize(42.0f);
    Label->SetText(FText::FromString(TEXT("MISSION OBJECTIVE")));
}

void AOmegaMissionObjectiveActor::BeginPlay()
{
    Super::BeginPlay();
    Trigger->OnComponentBeginOverlap.AddDynamic(this, &AOmegaMissionObjectiveActor::HandleBeginOverlap);
    if (!ObjectiveName.IsEmpty())
    {
        Label->SetText(ObjectiveName);
    }
    else if (!ObjectiveDescription.IsEmpty())
    {
        Label->SetText(ObjectiveDescription);
    }
}

void AOmegaMissionObjectiveActor::HandleBeginOverlap(UPrimitiveComponent* OverlappedComponent,
    AActor* OtherActor, UPrimitiveComponent* OtherComponent, int32 OtherBodyIndex,
    bool bFromSweep, const FHitResult& SweepResult)
{
    if (!bCompleteOnPlayerOverlap || !IsValid(OtherActor) ||
        !OtherActor->IsA(AProjectOmegaCharacter::StaticClass()))
    {
        return;
    }

    // If a mission director is present, later objectives stay inactive until
    // every earlier objective in the configured sequence has been accepted.
    for (TActorIterator<AOmegaOperationZeroMissionDirector> It(GetWorld()); It; ++It)
    {
        const AOmegaOperationZeroMissionDirector* Director = *It;
        if (IsValid(Director) && !Director->CanAcceptObjective(ObjectiveId))
        {
            return;
        }
    }
    CompleteObjective(OtherActor);
}

bool AOmegaMissionObjectiveActor::CompleteObjective(AActor* CompletingActor)
{
    if (bCompleted || ObjectiveId.IsNone() || !IsValid(CompletingActor))
    {
        return false;
    }
    bCompleted = true;
    Trigger->SetCollisionEnabled(ECollisionEnabled::NoCollision);
    OnObjectiveCompleted.Broadcast(ObjectiveId, CompletingActor);
    return true;
}
