#pragma once

#include "CoreMinimal.h"
#include "GameFramework/GameModeBase.h"
#include "OmegaSurvivalGameMode.generated.h"

class AOmegaEnemyCharacter;

UCLASS()
class PROJECTOMEGA_API AOmegaSurvivalGameMode : public AGameModeBase
{
    GENERATED_BODY()

public:
    AOmegaSurvivalGameMode();

    UFUNCTION(BlueprintPure, Category="Survival")
    int32 GetCurrentWave() const { return CurrentWave; }

    UFUNCTION(BlueprintPure, Category="Survival")
    int32 GetAliveEnemyCount() const { return AliveEnemies; }

protected:
    virtual void BeginPlay() override;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Survival|Spawning")
    TSubclassOf<AOmegaEnemyCharacter> EnemyClass;

    UPROPERTY(EditInstanceOnly, BlueprintReadOnly, Category="Survival|Spawning")
    TArray<TObjectPtr<AActor>> EnemySpawnPoints;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Survival|Difficulty", meta=(ClampMin="1"))
    int32 StartingEnemiesPerWave = 3;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Survival|Difficulty", meta=(ClampMin="0"))
    int32 EnemiesAddedPerWave = 2;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Survival|Timing", meta=(ClampMin="0.1"))
    float IntermissionDuration = 8.0f;

    UFUNCTION()
    void HandleEnemyDestroyed(AActor* DestroyedActor);

private:
    void StartNextWave();
    void SpawnWave();

    int32 CurrentWave = 0;
    int32 AliveEnemies = 0;
    FTimerHandle WaveTimer;
};
