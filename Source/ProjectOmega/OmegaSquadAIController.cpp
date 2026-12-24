#include "OmegaSquadAIController.h"
#include "GameFramework/Pawn.h"
#include "Navigation/PathFollowingComponent.h"
#include "OmegaSquadCharacter.h"

AOmegaSquadAIController::AOmegaSquadAIController()
{
    PrimaryActorTick.bCanEverTick = true;
}

void AOmegaSquadAIController::OnPossess(APawn* InPawn)
{
    Super::OnPossess(InPawn);
    if (const AOmegaSquadCharacter* SquadCharacter = Cast<AOmegaSquadCharacter>(InPawn))
    {
        SetFormationSlotIndex(SquadCharacter->GetFormationSlotIndex());
    }

    if (!SquadLeader && GetWorld())
    {
        APawn* PlayerPawn = GetWorld()->GetFirstPlayerController()
            ? GetWorld()->GetFirstPlayerController()->GetPawn() : nullptr;
        if (PlayerPawn && PlayerPawn != InPawn) SquadLeader = PlayerPawn;
    }
}

bool AOmegaSquadAIController::SetSquadCrouched(bool bShouldCrouch)
{
    AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn());
    return IsValid(Character) && Character->SetSquadCrouchMode(bShouldCrouch);
}

void AOmegaSquadAIController::SetFormationSlotIndex(int32 NewSlotIndex)
{
    FormationSlotIndex = FMath::Max(0, NewSlotIndex);
    RepathCooldown = 0.0f;
}

FVector AOmegaSquadAIController::GetFormationTarget() const
{
    if (!IsValid(SquadLeader)) return FVector::ZeroVector;
    const int32 Row = (FormationSlotIndex / 2) + 1;
    const float SideSign = (FormationSlotIndex % 2 == 0) ? -1.0f : 1.0f;
    const FVector LocalOffset(-FormationDepthSpacing * Row,
        FormationLateralSpacing * SideSign, 0.0f);
    return SquadLeader->GetActorTransform().TransformPosition(LocalOffset);
}

void AOmegaSquadAIController::SetSquadLeader(APawn* NewLeader, bool bExplicitAssignment)
{
    if (!IsValid(NewLeader) || NewLeader == GetPawn())
    {
        return;
    }

    SquadLeader = NewLeader;
    bLeaderAssignedExplicitly = bExplicitAssignment;
    RepathCooldown = 0.0f;
}

void AOmegaSquadAIController::SetSquadOrder(EOmegaSquadOrder NewOrder, APawn* Leader)
{
    CurrentOrder = NewOrder;
    if (IsValid(Leader) && Leader != GetPawn())
    {
        SetSquadLeader(Leader, true);
    }
    RepathCooldown = 0.0f;
    if (CurrentOrder == EOmegaSquadOrder::HoldPosition)
    {
        if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn())) Character->SetSquadRunMode(false);
        StopMovement();
    }
    else if (CurrentOrder == EOmegaSquadOrder::Regroup && SquadLeader)
    {
        if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn())) Character->SetSquadRunMode(true);
        MoveToActor(SquadLeader, RegroupDistance, true);
    }
}

void AOmegaSquadAIController::Tick(float DeltaSeconds)
{
    Super::Tick(DeltaSeconds);
    // Auto-bind to the player only until gameplay code assigns a squad leader.
    // Explicit squad commands must never be silently overwritten by player auto-detection.
    if (!bLeaderAssignedExplicitly && GetWorld() && GetWorld()->GetFirstPlayerController())
    {
        APawn* CurrentPlayerPawn = GetWorld()->GetFirstPlayerController()->GetPawn();
        if (IsValid(CurrentPlayerPawn) && CurrentPlayerPawn != GetPawn()
            && SquadLeader != CurrentPlayerPawn)
        {
            SquadLeader = CurrentPlayerPawn;
            RepathCooldown = 0.0f;
        }
    }
    if (!SquadLeader || !GetPawn() || CurrentOrder == EOmegaSquadOrder::HoldPosition)
    {
        if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn())) Character->SetSquadRunMode(false);
        return;
    }

    RepathCooldown -= DeltaSeconds;
    if (RepathCooldown > 0.0f) return;
    RepathCooldown = 0.65f;

    const float LeaderDistance = FVector::Dist(GetPawn()->GetActorLocation(), SquadLeader->GetActorLocation());
    if (CurrentOrder == EOmegaSquadOrder::Regroup)
    {
        if (LeaderDistance <= RegroupDistance)
        {
            if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn())) Character->SetSquadRunMode(false);
            CurrentOrder = EOmegaSquadOrder::Follow;
            RepathCooldown = 0.0f;
        }
        else
        {
            if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn())) Character->SetSquadRunMode(LeaderDistance > RegroupDistance * 2.0f);
            MoveToActor(SquadLeader, RegroupDistance, true);
        }
        return;
    }

    const FVector FormationTarget = GetFormationTarget();
    const float SlotDistance = FVector::Dist(GetPawn()->GetActorLocation(), FormationTarget);
    if (SlotDistance > FollowDistance)
    {
        if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn())) Character->SetSquadRunMode(SlotDistance > FollowDistance * 2.6f);
        MoveToLocation(FormationTarget, 90.0f);
    }
    else
    {
        if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn())) Character->SetSquadRunMode(false);
        StopMovement();
    }
}
