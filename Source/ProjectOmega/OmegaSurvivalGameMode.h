#pragma once

#include "CoreMinimal.h"
#include "GameFramework/GameModeBase.h"
#include "OmegaSurvivalGameMode.generated.h"

class AOmegaEnemyCharacter;
class AController;
class AProjectOmegaCharacter;

DECLARE_DYNAMIC_MULTICAST_DELEGATE_TwoParams(FOmegaSurvivalStateChanged, int32, CurrentWave, int32, AliveEnemies);
DECLARE_DYNAMIC_MULTICAST_DELEGATE_OneParam(FOmegaSurvivalEliminationsChanged, int32, TotalEliminations);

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

    UFUNCTION(BlueprintPure, Category="Survival")
    int32 GetBestWave() const { return BestWave; }

    UFUNCTION(BlueprintPure, Category="Survival")
    int32 GetSurvivalEliminations() const { return SurvivalEliminations; }

    UPROPERTY(BlueprintAssignable, Category="Survival|HUD")
    FOmegaSurvivalEliminationsChanged OnSurvivalEliminationsChanged;

    UPROPERTY(BlueprintAssignable, Category="Survival|HUD")
    FOmegaSurvivalStateChanged OnSurvivalStateChanged;

    UFUNCTION(BlueprintCallable, Category="Survival|Player")
    void HandlePlayerEliminated(AProjectOmegaCharacter* EliminatedCharacter);

protected:
    virtual void BeginPlay() override;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Survival|Spawning")
    TSubclassOf<AOmegaEnemyCharacter> EnemyClass;

    UPROPERTY(EditInstanceOnly, BlueprintReadOnly, Category="Survival|Spawning")
    TArray<TObjectPtr<AActor>> EnemySpawnPoints;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Survival|Spawning", meta=(ClampMin="500.0"))
    float FallbackSpawnRadius = 3200.0f;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Survival|Spawning", meta=(ClampMin="100.0"))
    float FallbackMinSpawnDistance = 1400.0f;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Survival|Spawning", meta=(ClampMin="100.0"))
    float FallbackSpawnSeparationDistance = 650.0f;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Survival|Spawning", meta=(ClampMin="0.5"))
    float SpawnRetryDelay = 3.0f;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Survival|Difficulty", meta=(ClampMin="1"))
    int32 StartingEnemiesPerWave = 3;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Survival|Difficulty", meta=(ClampMin="0"))
    int32 EnemiesAddedPerWave = 2;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Survival|Difficulty", meta=(ClampMin="1", ClampMax="100"))
    int32 MaxEnemiesPerWave = 40;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Survival|Timing", meta=(ClampMin="0.1"))
    float IntermissionDuration = 8.0f;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Survival|Player", meta=(ClampMin="1.0"))
    float RespawnDelay = 5.0f;

    UFUNCTION()
    void HandleEnemyDestroyed(AActor* DestroyedActor);

private:
    void StartNextWave();
    void SpawnWave();
    void SaveSurvivalProgress();
    void RespawnPlayer();

    int32 CurrentWave = 0;
    int32 AliveEnemies = 0;
    int32 BestWave = 0;
    int32 SurvivalEliminations = 0;
    FTimerHandle WaveTimer;
    FTimerHandle RespawnTimer;
    TWeakObjectPtr<AController> PendingRespawnController;
};
