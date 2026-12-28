#include "OmegaSquadAIController.h"
#include "OmegaCoverAnchor.h"
#include "EngineUtils.h"
#include "GameFramework/Pawn.h"
#include "Navigation/PathFollowingComponent.h"
#include "OmegaSquadCharacter.h"
#include "OmegaEnemyCharacter.h"
#include "OmegaSquadManager.h"
#include "OmegaHealthComponent.h"
#include "Kismet/GameplayStatics.h"
#include "GameFramework/Controller.h"
#include "TimerManager.h"

AOmegaSquadAIController::AOmegaSquadAIController()
{
    PrimaryActorTick.bCanEverTick = true;
}

void AOmegaSquadAIController::OnUnPossess()
{
    LeaveCover();
    Super::OnUnPossess();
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

bool AOmegaSquadAIController::MoveToNearestCover(float SearchRadius)
{
    if (!GetPawn() || !GetWorld() || SearchRadius <= 0.0f)
    {
        return false;
    }

    LeaveCover();
    AOmegaCoverAnchor* BestAnchor = nullptr;
    float BestDistanceSquared = FMath::Square(SearchRadius);
    for (TActorIterator<AOmegaCoverAnchor> It(GetWorld()); It; ++It)
    {
        AOmegaCoverAnchor* Candidate = *It;
        if (!IsValid(Candidate) || !Candidate->IsCoverAvailable())
        {
            continue;
        }

        const float DistanceSquared = FVector::DistSquared(GetPawn()->GetActorLocation(), Candidate->GetActorLocation());
        if (DistanceSquared < BestDistanceSquared)
        {
            BestDistanceSquared = DistanceSquared;
            BestAnchor = Candidate;
        }
    }

    if (!IsValid(BestAnchor) || !BestAnchor->TryReserve(this))
    {
        return false;
    }

    CurrentCoverAnchor = BestAnchor;
    bEnteredCover = false;
    if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn()))
    {
        Character->SetSquadRunMode(false);
        Character->SetSquadCrouchMode(false);
    }

    const EPathFollowingRequestResult::Type Result = MoveToLocation(BestAnchor->GetActorLocation(), 80.0f);
    if (Result == EPathFollowingRequestResult::Failed)
    {
        LeaveCover();
        return false;
    }
    return true;
}



bool AOmegaSquadAIController::MoveToBestSniperOverwatchPosition(float SearchRadius)
{
    const AOmegaSquadCharacter* Sniper = Cast<AOmegaSquadCharacter>(GetPawn());
    if (!IsValid(Sniper) || Sniper->GetSquadRole() != EOmegaSquadRole::Sniper || !IsValid(SquadLeader) || !GetWorld() || SearchRadius <= 0.0f) return false;
    AOmegaCoverAnchor* BestAnchor = nullptr;
    float BestScore = -TNumericLimits<float>::Max();
    for (TActorIterator<AOmegaCoverAnchor> It(GetWorld()); It; ++It)
    {
        AOmegaCoverAnchor* Candidate = *It;
        if (!IsValid(Candidate) || !Candidate->IsCoverAvailable() || !Candidate->IsSniperOverwatchPosition()) continue;
        const FVector Delta = Candidate->GetActorLocation() - SquadLeader->GetActorLocation();
        const float Distance = Delta.Size();
        if (Distance > SearchRadius || Delta.Z < 150.0f) continue;
        const float Score = Delta.Z - Distance * 0.08f;
        if (Score > BestScore) { BestScore = Score; BestAnchor = Candidate; }
    }
    if (!IsValid(BestAnchor)) return false;
    LeaveCover();
    if (!BestAnchor->TryReserve(this)) return false;
    CurrentCoverAnchor = BestAnchor;
    bEnteredCover = false;
    CurrentOrder = EOmegaSquadOrder::HoldPosition;
    if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn()))
    {
        Character->SetSquadRunMode(false);
        Character->SetSquadSniperAiming(false);
        Character->SetSquadSniperFiring(false);
    }
    const EPathFollowingRequestResult::Type Result = MoveToLocation(BestAnchor->GetActorLocation(), 80.0f);
    if (Result == EPathFollowingRequestResult::Failed) { LeaveCover(); return false; }
    return true;
}

void AOmegaSquadAIController::LeaveCover()
{
    if (IsValid(CurrentCoverAnchor))
    {
        CurrentCoverAnchor->ReleaseReservation(this);
    }
    CurrentCoverAnchor = nullptr;
    bEnteredCover = false;
    if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn()))
    {
        Character->SetSquadProneMode(false);
        Character->SetSquadCrouchMode(false);
    }
}

void AOmegaSquadAIController::SetFormationSlotIndex(int32 NewSlotIndex)
{
    FormationSlotIndex = FMath::Max(0, NewSlotIndex);
    RepathCooldown = 0.0f;
}

void AOmegaSquadAIController::SetFormationSpacing(float LateralSpacing, float DepthSpacing, float LineSpacing)
{
    FormationLateralSpacing = FMath::Max(50.0f, LateralSpacing);
    FormationDepthSpacing = FMath::Max(100.0f, DepthSpacing);
    FormationLineSpacing = FMath::Max(50.0f, LineSpacing);
    RepathCooldown = 0.0f;
}

void AOmegaSquadAIController::SetSquadFormation(EOmegaSquadFormation NewFormation)
{
    if (SquadFormation == NewFormation) return;
    SquadFormation = NewFormation;
    RepathCooldown = 0.0f;
}

FVector AOmegaSquadAIController::GetFormationTargetLocation() const
{
    return GetFormationTarget();
}

FVector AOmegaSquadAIController::GetFormationTarget() const
{
    if (!IsValid(SquadLeader)) return FVector::ZeroVector;

    const int32 Row = (FormationSlotIndex / 2) + 1;
    const float SideSign = (FormationSlotIndex % 2 == 0) ? -1.0f : 1.0f;
    float Lateral = 0.0f;
    float Depth = 0.0f;

    switch (SquadFormation)
    {
    case EOmegaSquadFormation::Column:
        Depth = -FormationDepthSpacing * (FormationSlotIndex + 1);
        break;
    case EOmegaSquadFormation::Line:
        Lateral = SideSign * FormationLineSpacing * (static_cast<float>(FormationSlotIndex / 2) + 1.0f);
        break;
    case EOmegaSquadFormation::EchelonLeft:
        Lateral = -FormationLateralSpacing * (FormationSlotIndex + 1);
        Depth = -FormationDepthSpacing * (FormationSlotIndex + 1) * 0.65f;
        break;
    case EOmegaSquadFormation::EchelonRight:
        Lateral = FormationLateralSpacing * (FormationSlotIndex + 1);
        Depth = -FormationDepthSpacing * (FormationSlotIndex + 1) * 0.65f;
        break;
    case EOmegaSquadFormation::Wedge:
    default:
        Lateral = FormationLateralSpacing * SideSign * Row;
        Depth = -FormationDepthSpacing * Row;
        break;
    }

    if (const AOmegaSquadCharacter* Soldier = Cast<AOmegaSquadCharacter>(GetPawn()))
    {
        Depth *= Soldier->GetRoleFormationDepthScale();
        Lateral *= Soldier->GetRoleFormationLateralScale();
    }

    const FVector LocalOffset(Depth, Lateral, 0.0f);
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

void AOmegaSquadAIController::SetSquadMoveDestination(FVector Destination)
{
    if (!Destination.IsFinite() || !GetPawn()) return;
    LeaveCover();
    SquadMoveDestination = Destination;
    CurrentOrder = EOmegaSquadOrder::MoveToPoint;
    RepathCooldown = 0.0f;
    if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn()))
    {
        Character->SetSquadCrouchMode(false);
        Character->SetSquadRunMode(true);
    }
}

void AOmegaSquadAIController::SetSquadOrder(EOmegaSquadOrder NewOrder, APawn* Leader)
{
    LeaveCover();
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
    UpdateSniperSupport(DeltaSeconds);
    UpdateAutomaticCombatCover(DeltaSeconds);
    UpdateMedicSupport(DeltaSeconds);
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
    if (IsValid(CurrentCoverAnchor) && GetPawn())
    {
        const float CoverDistance = FVector::Dist(GetPawn()->GetActorLocation(), CurrentCoverAnchor->GetActorLocation());
        if (CoverDistance <= 115.0f)
        {
            if (!bEnteredCover)
            {
                GetPawn()->SetActorRotation(CurrentCoverAnchor->GetCoverFacingRotation());
                if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn()))
                {
                    const bool bEnteredProne = CurrentCoverAnchor->ShouldProneAtCover()
                        ? Character->SetSquadProneMode(true) : false;
                    if (!bEnteredProne)
                    {
                        Character->SetSquadCrouchMode(CurrentCoverAnchor->ShouldCrouchAtCover());
                    }
                    Character->SetSquadRunMode(false);
                }
                bEnteredCover = true;
            }
            StopMovement();
            return;
        }
    }

    if (CurrentCoverAnchor && !IsValid(CurrentCoverAnchor))
    {
        CurrentCoverAnchor = nullptr;
        bEnteredCover = false;
    }

    if (IsValid(CurrentCoverAnchor))
    {
        RepathCooldown -= DeltaSeconds;
        if (RepathCooldown <= 0.0f)
        {
            RepathCooldown = 0.65f;
            MoveToLocation(CurrentCoverAnchor->GetActorLocation(), 80.0f);
        }
        return;
    }

    if (CurrentOrder == EOmegaSquadOrder::MoveToPoint && GetPawn())
    {
        const float DestinationDistance = FVector::Dist(GetPawn()->GetActorLocation(), SquadMoveDestination);
        if (DestinationDistance <= 110.0f)
        {
            CurrentOrder = EOmegaSquadOrder::HoldPosition;
            if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn())) Character->SetSquadRunMode(false);
            StopMovement();
            return;
        }
        RepathCooldown -= DeltaSeconds;
        if (RepathCooldown <= 0.0f)
        {
            RepathCooldown = 0.65f;
            MoveToLocation(SquadMoveDestination, 90.0f);
        }
        return;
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
        MoveToLocation(FormationTarget, FormationFollowTolerance * 0.75f);
    }
    else
    {
        if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn())) Character->SetSquadRunMode(false);
        StopMovement();
    }
}



bool AOmegaSquadAIController::HasVisibleEnemyThreat() const
{
    const APawn* SquadPawn = GetPawn();
    UWorld* World = GetWorld();
    if (!IsValid(SquadPawn) || !World)
    {
        return false;
    }

    FVector EyeLocation;
    FRotator EyeRotation;
    SquadPawn->GetActorEyesViewPoint(EyeLocation, EyeRotation);

    const float ThreatRadiusSquared = FMath::Square(AutoCoverThreatRadius);
    for (TActorIterator<AOmegaEnemyCharacter> It(GetWorld()); It; ++It)
    {
        AOmegaEnemyCharacter* Enemy = *It;
        if (!IsValid(Enemy) || Enemy->IsEliminated()
            || FVector::DistSquared(SquadPawn->GetActorLocation(), Enemy->GetActorLocation()) > ThreatRadiusSquared)
        {
            continue;
        }

        const FVector ThreatPoint = Enemy->GetActorLocation() + FVector(0.0f, 0.0f, 55.0f);
        FHitResult Hit;
        FCollisionQueryParams Params(SCENE_QUERY_STAT(OmegaSquadThreatCheck), true, SquadPawn);
        Params.AddIgnoredActor(SquadLeader);
        if (World->LineTraceSingleByChannel(Hit, EyeLocation, ThreatPoint, ECC_Visibility, Params)
            && Hit.GetActor() == Enemy)
        {
            return true;
        }
    }
    return false;
}

void AOmegaSquadAIController::UpdateAutomaticCombatCover(float DeltaSeconds)
{
    CombatCoverDecisionCooldown = FMath::Max(0.0f, CombatCoverDecisionCooldown - DeltaSeconds);
    if (CurrentCoverAnchor || CombatCoverDecisionCooldown > 0.0f
        || (CurrentOrder != EOmegaSquadOrder::Follow && CurrentOrder != EOmegaSquadOrder::Regroup)
        || !HasVisibleEnemyThreat())
    {
        return;
    }

    // Avoid fighting explicit player orders: automatic cover only supplements Follow/Regroup.
    CombatCoverDecisionCooldown = 2.5f;
    // If no authored cover anchor is available, keep the current order unchanged.
    // The level must provide real cover anchors; the AI does not fabricate cover locations.
    MoveToNearestCover(AutoCoverSearchRadius);
}


void AOmegaSquadAIController::UpdateMedicSupport(float DeltaSeconds)
{
    MedicSupportCooldown = FMath::Max(0.0f, MedicSupportCooldown - DeltaSeconds);
    if (MedicSupportCooldown > 0.0f)
    {
        return;
    }

    AOmegaSquadCharacter* Medic = Cast<AOmegaSquadCharacter>(GetPawn());
    if (!IsValid(Medic) || Medic->GetSquadRole() != EOmegaSquadRole::Medic
        || (Medic->HealthComponent && Medic->HealthComponent->IsDead()) || !GetWorld())
    {
        return;
    }

    for (TActorIterator<AOmegaSquadManager> It(GetWorld()); It; ++It)
    {
        AOmegaSquadManager* Manager = *It;
        if (!IsValid(Manager) || !Manager->HasDownedSoldierWithinRangeFrom(
            Medic->GetActorLocation(), MedicAutoReviveRange))
        {
            continue;
        }

        MedicSupportCooldown = 2.0f;
        if (Manager->ReviveNearestDownedSoldierFrom(
            Medic->GetActorLocation(), MedicAutoReviveRange, MedicAutoReviveHealth))
        {
            return;
        }
    }
}

void AOmegaSquadAIController::UpdateSniperSupport(float DeltaSeconds)
{
    const AOmegaSquadCharacter* Sniper = Cast<AOmegaSquadCharacter>(GetPawn());
    if (!IsValid(Sniper) || Sniper->GetSquadRole() != EOmegaSquadRole::Sniper || !GetWorld())
    {
        return;
    }

    if (SniperReloadRemaining > 0.0f)
    {
        SniperReloadRemaining = FMath::Max(0.0f, SniperReloadRemaining - DeltaSeconds);
        if (SniperReloadRemaining <= 0.0f && SniperReserveAmmo > 0)
        {
            const int32 Reloaded = FMath::Min(5 - SniperMagazineAmmo, SniperReserveAmmo);
            SniperMagazineAmmo += Reloaded;
            SniperReserveAmmo -= Reloaded;
        }
        if (SniperReloadRemaining <= 0.0f)
        {
            if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn())) Character->SetSquadSniperReloading(false);
        }
        return;
    }
    if (SniperMagazineAmmo <= 0)
    {
        if (SniperReserveAmmo > 0)
        {
            SniperReloadRemaining = SniperReloadDuration;
            if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn()))
            {
                Character->SetSquadSniperAiming(false);
                Character->SetSquadSniperReloading(true);
            }
        }
        if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn())) Character->SetSquadSniperAiming(false);
        return;
    }
    SniperScanCooldown = FMath::Max(0.0f, SniperScanCooldown - DeltaSeconds);
    SniperShotCooldown = FMath::Max(0.0f, SniperShotCooldown - DeltaSeconds);
    if (SniperScanCooldown > 0.0f || SniperShotCooldown > 0.0f || !IsValid(SquadLeader))
    {
        return;
    }
    SniperScanCooldown = 0.35f;

    AController* PlayerInstigator = SquadLeader->GetController();
    if (!IsValid(PlayerInstigator) || !PlayerInstigator->IsPlayerController())
    {
        PlayerInstigator = GetWorld()->GetFirstPlayerController();
    }
    if (!IsValid(PlayerInstigator) || !PlayerInstigator->IsPlayerController())
    {
        return;
    }

    FVector EyeLocation;
    FRotator EyeRotation;
    GetPawn()->GetActorEyesViewPoint(EyeLocation, EyeRotation);
    const FVector Forward = EyeRotation.Vector().GetSafeNormal();
    const float MinForwardDot = FMath::Cos(FMath::DegreesToRadians(SniperHalfAngleDegrees));

    AOmegaEnemyCharacter* BestTarget = nullptr;
    float BestDistanceSquared = FMath::Square(SniperEngagementRange);
    for (TActorIterator<AOmegaEnemyCharacter> It(GetWorld()); It; ++It)
    {
        AOmegaEnemyCharacter* Candidate = *It;
        if (!IsValid(Candidate) || Candidate->IsEliminated())
        {
            continue;
        }

        const FVector AimPoint = Candidate->GetActorLocation() + FVector(0.0f, 0.0f, 65.0f);
        const FVector ToTarget = AimPoint - EyeLocation;
        const float DistanceSquared = ToTarget.SizeSquared();
        if (DistanceSquared <= KINDA_SMALL_NUMBER || DistanceSquared >= BestDistanceSquared)
        {
            continue;
        }
        if (FVector::DotProduct(Forward, ToTarget.GetSafeNormal()) < MinForwardDot)
        {
            continue;
        }

        FHitResult Hit;
        FCollisionQueryParams Params(SCENE_QUERY_STAT(OmegaSniperSupport), true, GetPawn());
        Params.AddIgnoredActor(SquadLeader);
        const bool bVisible = GetWorld()->LineTraceSingleByChannel(
            Hit, EyeLocation, AimPoint, ECC_Visibility, Params) && Hit.GetActor() == Candidate;
        if (bVisible)
        {
            BestTarget = Candidate;
            BestDistanceSquared = DistanceSquared;
        }
    }

    if (!IsValid(BestTarget))
    {
        if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn())) Character->SetSquadSniperAiming(false);
        return;
    }
    if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn()))
    {
        Character->SetSquadSniperAiming(true);
        const FVector Facing = (BestTarget->GetActorLocation() - Character->GetActorLocation()).GetSafeNormal();
        Character->SetActorRotation(FRotator(0.0f, Facing.Rotation().Yaw, 0.0f));
    }

    const FVector ShotDirection = (BestTarget->GetActorLocation() - EyeLocation).GetSafeNormal();
    FHitResult Hit;
    FCollisionQueryParams Params(SCENE_QUERY_STAT(OmegaSniperShot), true, GetPawn());
    Params.AddIgnoredActor(SquadLeader);
    const FVector AimPoint = BestTarget->GetActorLocation() + FVector(0.0f, 0.0f, 65.0f);
    if (GetWorld()->LineTraceSingleByChannel(Hit, EyeLocation, AimPoint, ECC_Visibility, Params)
        && Hit.GetActor() == BestTarget)
    {
        UGameplayStatics::ApplyPointDamage(
            BestTarget, SniperDamage, ShotDirection, Hit, PlayerInstigator, GetPawn(), nullptr);
        --SniperMagazineAmmo;
        SniperShotCooldown = SniperShotInterval;
        if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn())) Character->SetSquadSniperFiring(true);
        GetWorldTimerManager().SetTimer(SniperFireStateTimer, this, &AOmegaSquadAIController::FinishSniperFireAnimationState, 0.18f, false);
        if (SniperMagazineAmmo <= 0 && SniperReserveAmmo > 0)
        {
            SniperReloadRemaining = SniperReloadDuration;
            if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn()))
            {
                Character->SetSquadSniperAiming(false);
                Character->SetSquadSniperReloading(true);
            }
        }
    }
}


void AOmegaSquadAIController::FinishSniperFireAnimationState()
{
    if (AOmegaSquadCharacter* Character = Cast<AOmegaSquadCharacter>(GetPawn())) Character->SetSquadSniperFiring(false);
}
