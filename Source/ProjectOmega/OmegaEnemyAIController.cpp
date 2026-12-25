#include "OmegaEnemyAIController.h"

#include "Perception/AIPerceptionComponent.h"
#include "Navigation/PathFollowingComponent.h"
#include "Perception/AISenseConfig_Sight.h"
#include "Perception/AISense.h"
#include "GameFramework/Pawn.h"
#include "GameFramework/Character.h"
#include "Kismet/GameplayStatics.h"

AOmegaEnemyAIController::AOmegaEnemyAIController()
{
    PrimaryActorTick.bCanEverTick = true;
    PrimaryActorTick.TickInterval = 0.2f;

    Perception = CreateDefaultSubobject<UAIPerceptionComponent>(TEXT("EnemyPerception"));
    SightConfig = CreateDefaultSubobject<UAISenseConfig_Sight>(TEXT("EnemySight"));
    SightConfig->SightRadius = 1800.0f;
    SightConfig->LoseSightRadius = 2200.0f;
    SightConfig->PeripheralVisionAngleDegrees = 75.0f;
    SightConfig->SetMaxAge(4.0f);
    SightConfig->DetectionByAffiliation.bDetectEnemies = true;
    SightConfig->DetectionByAffiliation.bDetectFriendlies = true;
    SightConfig->DetectionByAffiliation.bDetectNeutrals = true;
    Perception->ConfigureSense(*SightConfig);
    Perception->SetDominantSense(SightConfig->GetSenseImplementation());
}

void AOmegaEnemyAIController::OnPossess(APawn* InPawn)
{
    Super::OnPossess(InPawn);
    if (Perception)
    {
        // Possession can happen again after respawn/reuse. Keep one perception
        // callback rather than accumulating duplicate handlers.
        Perception->OnTargetPerceptionUpdated.AddUniqueDynamic(
            this, &AOmegaEnemyAIController::HandleTargetPerceptionUpdated);
    }
    MoveToNextPatrolPoint();
}

void AOmegaEnemyAIController::HandleTargetPerceptionUpdated(AActor* Actor, FAIStimulus Stimulus)
{
    if (!Actor || !Actor->IsA<APawn>() || Actor == GetPawn()) return;

    APawn* SeenPawn = Cast<APawn>(Actor);
    if (Stimulus.WasSuccessfullySensed())
    {
        if (!SeenPawn || !SeenPawn->IsPlayerControlled()) return;
        CurrentTarget = Actor;
        LastKnownLocation = Actor->GetActorLocation();
        InvestigationTimer = 0.0f;
        SetState(EOmegaEnemyAIState::Engage);
        RepathTimer = 0.0f;
    }
    else if (CurrentTarget == Actor)
    {
        LastKnownLocation = Actor->GetActorLocation();
        CurrentTarget = nullptr;
        InvestigationTimer = InvestigationDuration;
        SetState(EOmegaEnemyAIState::Investigate);
        RepathTimer = 0.0f;
    }
}

void AOmegaEnemyAIController::SetState(EOmegaEnemyAIState NewState)
{
    if (CurrentState == NewState) return;
    CurrentState = NewState;
    if (NewState == EOmegaEnemyAIState::Engage && CurrentTarget)
    {
        SetFocus(CurrentTarget);
    }
    else
    {
        ClearFocus(EAIFocusPriority::Gameplay);
    }
}

void AOmegaEnemyAIController::MoveToNextPatrolPoint()
{
    if (PatrolPoints.IsEmpty())
    {
        StopMovement();
        return;
    }

    for (int32 Attempt = 0; Attempt < PatrolPoints.Num(); ++Attempt)
    {
        PatrolIndex = (PatrolIndex + 1) % PatrolPoints.Num();
        if (IsValid(PatrolPoints[PatrolIndex]))
        {
            MoveToActor(PatrolPoints[PatrolIndex], 90.0f, true);
            SetState(EOmegaEnemyAIState::Patrol);
            return;
        }
    }
    StopMovement();
}

void AOmegaEnemyAIController::Tick(float DeltaSeconds)
{
    Super::Tick(DeltaSeconds);
    if (!GetPawn()) return;

    RepathTimer -= DeltaSeconds;
    AttackCooldown = FMath::Max(0.0f, AttackCooldown - DeltaSeconds);
    if (CurrentState == EOmegaEnemyAIState::Engage && !IsValid(CurrentTarget))
    {
        // A player pawn may be destroyed during death/respawn. Do not leave the
        // controller stuck in Engage with no valid target.
        CurrentTarget = nullptr;
        InvestigationTimer = InvestigationDuration;
        RepathTimer = 0.0f;
        SetState(EOmegaEnemyAIState::Investigate);
    }

    if (CurrentState == EOmegaEnemyAIState::Engage && IsValid(CurrentTarget))
    {
        LastKnownLocation = CurrentTarget->GetActorLocation();
        const float Distance = FVector::Dist(GetPawn()->GetActorLocation(), LastKnownLocation);
        if (Distance <= AttackRange)
        {
            // The enemy can only land an attack when it has a clear line of sight.
            FVector EyeLocation;
            FRotator EyeRotation;
            GetPawn()->GetActorEyesViewPoint(EyeLocation, EyeRotation);

            FHitResult Hit;
            FCollisionQueryParams QueryParams(SCENE_QUERY_STAT(OmegaEnemyAttack), true, GetPawn());
            const FVector TargetLocation = CurrentTarget->GetActorLocation();
            const bool bHasLineOfSight = GetWorld()->LineTraceSingleByChannel(
                Hit, EyeLocation, TargetLocation, ECC_Visibility, QueryParams)
                && Hit.GetActor() == CurrentTarget;

            if (bHasLineOfSight && AttackCooldown <= 0.0f)
            {
                UGameplayStatics::ApplyDamage(
                    CurrentTarget, AttackDamage, this, GetPawn(), nullptr);
                AttackCooldown = AttackInterval;
            }
            else if (!bHasLineOfSight && RepathTimer <= 0.0f)
            {
                MoveToActor(CurrentTarget, AttackRange * 0.65f, true);
                RepathTimer = RepathInterval;
            }
        }
        else if (RepathTimer <= 0.0f)
        {
            MoveToActor(CurrentTarget, AttackRange * 0.75f, true);
            RepathTimer = RepathInterval;
        }
        return;
    }

    if (CurrentState == EOmegaEnemyAIState::Investigate)
    {
        if (RepathTimer <= 0.0f)
        {
            MoveToLocation(LastKnownLocation, 100.0f);
            RepathTimer = RepathInterval;
        }
        InvestigationTimer -= DeltaSeconds;
        const bool bReachedLocation = FVector::Dist(GetPawn()->GetActorLocation(), LastKnownLocation) <= 140.0f;
        if (InvestigationTimer <= 0.0f && bReachedLocation)
        {
            MoveToNextPatrolPoint();
        }
        else if (InvestigationTimer <= -InvestigationDuration)
        {
            MoveToNextPatrolPoint();
        }
        return;
    }

    if (CurrentState == EOmegaEnemyAIState::Patrol && GetMoveStatus() == EPathFollowingStatus::Idle)
    {
        MoveToNextPatrolPoint();
    }
}
