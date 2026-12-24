#include "OmegaSquadAIController.h"

#include "GameFramework/Pawn.h"
#include "Navigation/PathFollowingComponent.h"

AOmegaSquadAIController::AOmegaSquadAIController()
{
    PrimaryActorTick.bCanEverTick = true;
}

void AOmegaSquadAIController::OnPossess(APawn* InPawn)
{
    Super::OnPossess(InPawn);
    if (!SquadLeader && GetWorld())
    {
        APawn* PlayerPawn = GetWorld()->GetFirstPlayerController()
            ? GetWorld()->GetFirstPlayerController()->GetPawn() : nullptr;
        if (PlayerPawn && PlayerPawn != InPawn) SquadLeader = PlayerPawn;
    }
}

void AOmegaSquadAIController::SetSquadOrder(EOmegaSquadOrder NewOrder, APawn* Leader)
{
    CurrentOrder = NewOrder;
    if (Leader) SquadLeader = Leader;
    RepathCooldown = 0.0f;

    if (CurrentOrder == EOmegaSquadOrder::HoldPosition)
    {
        StopMovement();
    }
    else if (CurrentOrder == EOmegaSquadOrder::Regroup && SquadLeader)
    {
        MoveToActor(SquadLeader, RegroupDistance, true);
    }
}

void AOmegaSquadAIController::Tick(float DeltaSeconds)
{
    Super::Tick(DeltaSeconds);
    if (!SquadLeader && GetWorld() && GetWorld()->GetFirstPlayerController())\n    {\n        SquadLeader = GetWorld()->GetFirstPlayerController()->GetPawn();\n    }\n    if (!SquadLeader || !GetPawn() || CurrentOrder == EOmegaSquadOrder::HoldPosition) return;

    RepathCooldown -= DeltaSeconds;
    if (RepathCooldown > 0.0f) return;
    RepathCooldown = 0.65f;

    const float Distance = FVector::Dist(GetPawn()->GetActorLocation(), SquadLeader->GetActorLocation());
    if (CurrentOrder == EOmegaSquadOrder::Regroup)
    {
        if (Distance <= RegroupDistance) CurrentOrder = EOmegaSquadOrder::Follow;
        else MoveToActor(SquadLeader, RegroupDistance, true);
        return;
    }

    if (Distance > FollowDistance * 1.5f)
    {
        MoveToActor(SquadLeader, FollowDistance, true);
    }
    else if (Distance < FollowDistance * 0.75f)
    {
        StopMovement();
    }
}
