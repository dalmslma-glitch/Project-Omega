#include "OmegaTrainingTargetActor.h"

#include "ProjectOmegaCharacter.h"
#include "OmegaOperationZeroMissionDirector.h"
#include "Components/StaticMeshComponent.h"
#include "EngineUtils.h"
#include "GameFramework/Controller.h"
#include "GameFramework/Pawn.h"

AOmegaTrainingTargetActor::AOmegaTrainingTargetActor()
{
    PrimaryActorTick.bCanEverTick = false;
    TargetMesh = CreateDefaultSubobject<UStaticMeshComponent>(TEXT("TargetMesh"));
    SetRootComponent(TargetMesh);
    TargetMesh->SetCollisionEnabled(ECollisionEnabled::QueryAndPhysics);
    TargetMesh->SetCollisionObjectType(ECC_WorldDynamic);
    TargetMesh->SetCollisionResponseToAllChannels(ECR_Block);
    TargetMesh->SetGenerateOverlapEvents(false);
}

float AOmegaTrainingTargetActor::TakeDamage(float DamageAmount, FDamageEvent const& DamageEvent,
    AController* EventInstigator, AActor* DamageCauser)
{
    if (bReportedDestroyed || DamageAmount <= 0.0f || !EventInstigator)
    {
        return 0.0f;
    }

    AProjectOmegaCharacter* PlayerCharacter = Cast<AProjectOmegaCharacter>(EventInstigator->GetPawn());
    if (!IsValid(PlayerCharacter))
    {
        return 0.0f;
    }

    // Prevent the player from pre-destroying range targets before the range objective unlocks.
    for (TActorIterator<AOmegaOperationZeroMissionDirector> It(GetWorld()); It; ++It)
    {
        if (IsValid(*It) && !(*It)->CanAcceptTrainingTargetDamage())
        {
            return 0.0f;
        }
    }

    if (RemainingHealth <= 0.0f)
    {
        RemainingHealth = FMath::Max(1.0f, MaximumHealth);
    }
    const float AppliedDamage = FMath::Min(RemainingHealth, DamageAmount);
    RemainingHealth = FMath::Max(0.0f, RemainingHealth - AppliedDamage);
    if (RemainingHealth > 0.0f)
    {
        return AppliedDamage;
    }

    bReportedDestroyed = true;
    for (TActorIterator<AOmegaOperationZeroMissionDirector> It(GetWorld()); It; ++It)
    {
        if (IsValid(*It))
        {
            (*It)->NotifyTrainingTargetDestroyed(PlayerCharacter);
            break;
        }
    }
    Destroy();
    return AppliedDamage;
}
