#include "OmegaSurvivalGameMode.h"

#include "OmegaEnemyCharacter.h"
#include "Engine/World.h"
#include "GameFramework/Actor.h"
#include "TimerManager.h"

AOmegaSurvivalGameMode::AOmegaSurvivalGameMode()
{
    EnemyClass = AOmegaEnemyCharacter::StaticClass();
}

void AOmegaSurvivalGameMode::BeginPlay()
{
    Super::BeginPlay();
    StartNextWave();
}

void AOmegaSurvivalGameMode::StartNextWave()
{
    if (!GetWorld()) return;
    ++CurrentWave;
    const float Delay = CurrentWave == 1 ? 2.0f : IntermissionDuration;
    GetWorld()->GetTimerManager().SetTimer(WaveTimer, this, &AOmegaSurvivalGameMode::SpawnWave, Delay, false);
}

void AOmegaSurvivalGameMode::SpawnWave()
{
    if (!GetWorld() || !EnemyClass || EnemySpawnPoints.IsEmpty()) return;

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

    if (AliveEnemies == 0)
    {
        GetWorld()->GetTimerManager().SetTimer(WaveTimer, this, &AOmegaSurvivalGameMode::StartNextWave, IntermissionDuration, false);
    }
}

void AOmegaSurvivalGameMode::HandleEnemyDestroyed(AActor*)
{
    AliveEnemies = FMath::Max(0, AliveEnemies - 1);
    if (AliveEnemies == 0 && GetWorld())
    {
        GetWorld()->GetTimerManager().SetTimer(WaveTimer, this, &AOmegaSurvivalGameMode::StartNextWave, IntermissionDuration, false);
    }
}
