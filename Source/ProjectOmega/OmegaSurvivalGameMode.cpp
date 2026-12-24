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

    StartNextWave();
}

void AOmegaSurvivalGameMode::StartNextWave()
{
    if (!GetWorld()) return;

    ++CurrentWave;
    OnSurvivalStateChanged.Broadcast(CurrentWave, AliveEnemies);
    SaveSurvivalProgress();

    const float Delay = CurrentWave == 1 ? 2.0f : IntermissionDuration;
    GetWorld()->GetTimerManager().SetTimer(WaveTimer, this, &AOmegaSurvivalGameMode::SpawnWave, Delay, false);
}

void AOmegaSurvivalGameMode::SpawnWave()
{
    if (!GetWorld() || !EnemyClass || EnemySpawnPoints.IsEmpty())
    {
        OnSurvivalStateChanged.Broadcast(CurrentWave, 0);
        return;
    }

    const int32 EnemyCount = StartingEnemiesPerWave + (CurrentWave - 1) * EnemiesAddedPerWave;
    AliveEnemies = 0;

    for (int32 Index = 0; Index < EnemyCount; ++Index)
    {
        AActor* SpawnPoint = EnemySpawnPoints[Index % EnemySpawnPoints.Num()];
        if (!IsValid(SpawnPoint)) continue;

        FActorSpawnParameters Params;
        Params.SpawnCollisionHandlingOverride = ESpawnActorCollisionHandlingMethod::AdjustIfPossibleButAlwaysSpawn;
        AOmegaEnemyCharacter* Enemy = GetWorld()->SpawnActor<AOmegaEnemyCharacter>(
            EnemyClass, SpawnPoint->GetActorTransform(), Params);
        if (Enemy)
        {
            ++AliveEnemies;
            Enemy->OnDestroyed.AddDynamic(this, &AOmegaSurvivalGameMode::HandleEnemyDestroyed);
        }
    }

    OnSurvivalStateChanged.Broadcast(CurrentWave, AliveEnemies);
    if (AliveEnemies == 0)
    {
        GetWorld()->GetTimerManager().SetTimer(WaveTimer, this, &AOmegaSurvivalGameMode::StartNextWave, IntermissionDuration, false);
    }
}

void AOmegaSurvivalGameMode::HandleEnemyDestroyed(AActor*)
{
    AliveEnemies = FMath::Max(0, AliveEnemies - 1);
    ++SurvivalEliminations;
    OnSurvivalStateChanged.Broadcast(CurrentWave, AliveEnemies);
    SaveSurvivalProgress();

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
