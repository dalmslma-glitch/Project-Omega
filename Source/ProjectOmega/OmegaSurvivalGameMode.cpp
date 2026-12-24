#include "OmegaSurvivalGameMode.h"

#include "OmegaEnemyCharacter.h"
#include "OmegaSaveGame.h"
#include "ProjectOmegaCharacter.h"
#include "OmegaMobilePlayerController.h"
#include "GameFramework/PlayerController.h"
#include "GameFramework/Actor.h"
#include "GameFramework/Controller.h"
#include "GameFramework/Pawn.h"
#include "Kismet/GameplayStatics.h"
#include "NavigationSystem.h"
#include "TimerManager.h"
#include "Engine/World.h"

AOmegaSurvivalGameMode::AOmegaSurvivalGameMode()
{
    DefaultPawnClass = AProjectOmegaCharacter::StaticClass();
    PlayerControllerClass = AOmegaMobilePlayerController::StaticClass();
    EnemyClass = AOmegaEnemyCharacter::StaticClass();
}

void AOmegaSurvivalGameMode::BeginPlay()
{
    Super::BeginPlay();

    if (UOmegaSaveGame* SaveData = Cast<UOmegaSaveGame>(UGameplayStatics::LoadGameFromSlot(TEXT("OmegaCampaign"), 0)))
    {
        BestWave = FMath::Max(0, SaveData->SurvivalBestWave);
        SurvivalEliminations = FMath::Max(0, SaveData->SurvivalEliminations);
        CurrentWave = FMath::Max(0, SaveData->SurvivalLastWave - 1);
    }

    OnSurvivalEliminationsChanged.Broadcast(SurvivalEliminations);
    StartNextWave();
}

void AOmegaSurvivalGameMode::StartNextWave()
{
    if (!GetWorld()) return;

    ++CurrentWave;
    SaveSurvivalProgress();
    OnSurvivalStateChanged.Broadcast(CurrentWave, AliveEnemies);

    const float Delay = CurrentWave == 1 ? 2.0f : IntermissionDuration;
    GetWorld()->GetTimerManager().SetTimer(WaveTimer, this, &AOmegaSurvivalGameMode::SpawnWave, Delay, false);
}

void AOmegaSurvivalGameMode::SpawnWave()
{
    if (!GetWorld() || !EnemyClass)
    {
        OnSurvivalStateChanged.Broadcast(CurrentWave, 0);
        return;
    }

    // Use a wide intermediate and a configurable ceiling to avoid integer overflow
    // or runaway actor spawning in long survival sessions.
    const int64 RequestedEnemyCount = static_cast<int64>(FMath::Max(1, StartingEnemiesPerWave))
        + static_cast<int64>(FMath::Max(0, CurrentWave - 1)) * FMath::Max(0, EnemiesAddedPerWave);
    const int32 EnemyCount = static_cast<int32>(FMath::Clamp<int64>(
        RequestedEnemyCount, 1, FMath::Clamp(MaxEnemiesPerWave, 1, 100)));
    TArray<FTransform> SpawnTransforms;
    SpawnTransforms.Reserve(EnemyCount);

    // Keep authored markers, but reject overlapping locations. If there are too
    // few markers for this wave, fill the remaining slots with separated NavMesh
    // positions instead of repeatedly spawning enemies at the same transforms.
    const float MinSeparationSquared = FMath::Square(FallbackSpawnSeparationDistance);
    for (AActor* SpawnPoint : EnemySpawnPoints)
    {
        if (!IsValid(SpawnPoint))
        {
            continue;
        }

        const FVector MarkerLocation = SpawnPoint->GetActorLocation();
        const bool bTooCloseToAnotherSpawn = SpawnTransforms.ContainsByPredicate(
            [&MarkerLocation, MinSeparationSquared](const FTransform& ExistingTransform)
            {
                return FVector::DistSquared2D(ExistingTransform.GetLocation(), MarkerLocation)
                    < MinSeparationSquared;
            });
        if (!bTooCloseToAnotherSpawn)
        {
            SpawnTransforms.Add(SpawnPoint->GetActorTransform());
        }
    }

    const bool bNeedsNavMeshFill = SpawnTransforms.Num() < EnemyCount;
    if (bNeedsNavMeshFill)
    {
        APawn* PlayerPawn = UGameplayStatics::GetPlayerPawn(this, 0);
        UNavigationSystemV1* NavigationSystem = UNavigationSystemV1::GetCurrent(GetWorld());

        if (PlayerPawn && NavigationSystem)
        {
            const FVector PlayerLocation = PlayerPawn->GetActorLocation();
            constexpr int32 AttemptsPerEnemy = 12;

            for (int32 EnemyIndex = SpawnTransforms.Num(); EnemyIndex < EnemyCount; ++EnemyIndex)
            {
                bool bFoundSpawn = false;
                for (int32 Attempt = 0; Attempt < AttemptsPerEnemy; ++Attempt)
                {
                    FNavLocation Candidate;
                    if (!NavigationSystem->GetRandomReachablePointInRadius(
                            PlayerLocation, FallbackSpawnRadius, Candidate))
                    {
                        continue;
                    }

                    if (FVector::DistSquared2D(Candidate.Location, PlayerLocation)
                        < FMath::Square(FallbackMinSpawnDistance))
                    {
                        continue;
                    }

                    const bool bTooCloseToAnotherSpawn = SpawnTransforms.ContainsByPredicate(
                        [&Candidate, MinSeparationSquared](const FTransform& ExistingTransform)
                        {
                            return FVector::DistSquared2D(ExistingTransform.GetLocation(), Candidate.Location)
                                < MinSeparationSquared;
                        });
                    if (bTooCloseToAnotherSpawn)
                    {
                        continue;
                    }

                    const FRotator FacingPlayer = (PlayerLocation - Candidate.Location).Rotation();
                    SpawnTransforms.Add(FTransform(FacingPlayer, Candidate.Location));
                    bFoundSpawn = true;
                    break;
                }

                if (!bFoundSpawn)
                {
                    break;
                }
            }
        }
    }

    if (SpawnTransforms.IsEmpty())
    {
        AliveEnemies = 0;
        OnSurvivalStateChanged.Broadcast(CurrentWave, AliveEnemies);
        UE_LOG(LogTemp, Warning,
            TEXT("Omega Survival: no valid enemy spawn locations. Add EnemySpawnPoints or a NavMesh around the player; retrying."));
        GetWorld()->GetTimerManager().SetTimer(
            WaveTimer, this, &AOmegaSurvivalGameMode::SpawnWave, SpawnRetryDelay, false);
        return;
    }

    AliveEnemies = 0;
    // Spawn only at distinct validated transforms. If NavMesh cannot provide
    // enough safe positions, this wave is smaller rather than overlapping actors.
    const int32 SpawnCount = SpawnTransforms.Num();

    if (SpawnCount < EnemyCount)
    {
        UE_LOG(LogTemp, Warning,
            TEXT("Omega Survival: spawning %d of %d enemies because only distinct safe locations were found."),
            SpawnCount, EnemyCount);
    }

    for (int32 Index = 0; Index < SpawnCount; ++Index)
    {
        const FTransform& SpawnTransform = SpawnTransforms[Index];

        FActorSpawnParameters Params;
        Params.SpawnCollisionHandlingOverride = ESpawnActorCollisionHandlingMethod::AdjustIfPossibleButAlwaysSpawn;
        AOmegaEnemyCharacter* Enemy = GetWorld()->SpawnActor<AOmegaEnemyCharacter>(
            EnemyClass, SpawnTransform, Params);
        if (Enemy)
        {
            ++AliveEnemies;
            Enemy->OnDestroyed.AddDynamic(this, &AOmegaSurvivalGameMode::HandleEnemyDestroyed);
        }
    }

    OnSurvivalStateChanged.Broadcast(CurrentWave, AliveEnemies);
    if (AliveEnemies == 0)
    {
        GetWorld()->GetTimerManager().SetTimer(
            WaveTimer, this, &AOmegaSurvivalGameMode::StartNextWave, IntermissionDuration, false);
    }
}

void AOmegaSurvivalGameMode::HandleEnemyDestroyed(AActor* DestroyedActor)
{
    AliveEnemies = FMath::Max(0, AliveEnemies - 1);

    // Only award an elimination when the enemy's health logic confirmed a kill.
    // Despawns, cleanup, or other actor destruction must not inflate the counter.
    const AOmegaEnemyCharacter* DestroyedEnemy = Cast<AOmegaEnemyCharacter>(DestroyedActor);
    if (DestroyedEnemy && DestroyedEnemy->IsEliminated() && DestroyedEnemy->WasEliminatedByPlayer())
    {
        ++SurvivalEliminations;
        OnSurvivalEliminationsChanged.Broadcast(SurvivalEliminations);
        SaveSurvivalProgress();
    }

    OnSurvivalStateChanged.Broadcast(CurrentWave, AliveEnemies);

    if (AliveEnemies == 0 && GetWorld())
    {
        GetWorld()->GetTimerManager().SetTimer(WaveTimer, this, &AOmegaSurvivalGameMode::StartNextWave, IntermissionDuration, false);
    }
}

void AOmegaSurvivalGameMode::HandlePlayerEliminated(AProjectOmegaCharacter* EliminatedCharacter)
{
    if (!EliminatedCharacter || !GetWorld() || GetWorld()->GetTimerManager().IsTimerActive(RespawnTimer)) return;

    PendingRespawnController = EliminatedCharacter->GetController();
    if (APlayerController* PlayerController = Cast<APlayerController>(PendingRespawnController.Get()))
    {
        PlayerController->SetIgnoreMoveInput(true);
        PlayerController->SetIgnoreLookInput(true);
    }
    EliminatedCharacter->SetActorEnableCollision(false);
    EliminatedCharacter->SetLifeSpan(0.25f);

    GetWorld()->GetTimerManager().SetTimer(
        RespawnTimer, this, &AOmegaSurvivalGameMode::RespawnPlayer, RespawnDelay, false);
}

void AOmegaSurvivalGameMode::RespawnPlayer()
{
    AController* Controller = PendingRespawnController.Get();
    if (!Controller || !GetWorld()) return;

    RestartPlayer(Controller);
    if (APlayerController* PlayerController = Cast<APlayerController>(Controller))
    {
        PlayerController->SetIgnoreMoveInput(false);
        PlayerController->SetIgnoreLookInput(false);
    }
    PendingRespawnController.Reset();
}

void AOmegaSurvivalGameMode::SaveSurvivalProgress()
{
    BestWave = FMath::Max(BestWave, CurrentWave);

    UOmegaSaveGame* SaveData = Cast<UOmegaSaveGame>(UGameplayStatics::LoadGameFromSlot(TEXT("OmegaCampaign"), 0));
    if (!SaveData)
    {
        SaveData = Cast<UOmegaSaveGame>(UGameplayStatics::CreateSaveGameObject(UOmegaSaveGame::StaticClass()));
    }
    if (!SaveData) return;

    SaveData->SurvivalLastWave = CurrentWave;
    SaveData->SurvivalBestWave = BestWave;
    SaveData->SurvivalEliminations = SurvivalEliminations;
    UGameplayStatics::SaveGameToSlot(SaveData, TEXT("OmegaCampaign"), 0);
}
