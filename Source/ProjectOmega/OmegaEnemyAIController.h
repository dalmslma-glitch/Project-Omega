#pragma once

#include "CoreMinimal.h"
#include "AIController.h"
#include "Perception/AIPerceptionTypes.h"
#include "OmegaEnemyAIController.generated.h"

class UAIPerceptionComponent;
class UAISenseConfig_Sight;

UENUM(BlueprintType)
enum class EOmegaEnemyAIState : uint8
{
    Patrol UMETA(DisplayName="Patrol"),
    Investigate UMETA(DisplayName="Investigate"),
    Engage UMETA(DisplayName="Engage")
};

UCLASS()
class PROJECTOMEGA_API AOmegaEnemyAIController : public AAIController
{
    GENERATED_BODY()

public:
    AOmegaEnemyAIController();

    UFUNCTION(BlueprintPure, Category="Enemy AI")
    EOmegaEnemyAIState GetEnemyAIState() const { return CurrentState; }

protected:
    virtual void OnPossess(APawn* InPawn) override;
    virtual void Tick(float DeltaSeconds) override;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Enemy AI")
    TObjectPtr<UAIPerceptionComponent> Perception;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Enemy AI")
    TObjectPtr<UAISenseConfig_Sight> SightConfig;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Enemy AI|Patrol")
    TArray<TObjectPtr<AActor>> PatrolPoints;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Enemy AI", meta=(ClampMin="100.0"))
    float AttackRange = 1500.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Enemy AI", meta=(ClampMin="0.5"))
    float RepathInterval = 0.6f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Enemy AI|Investigation", meta=(ClampMin="1.0"))
    float InvestigationDuration = 6.0f;\n\n    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Enemy AI|Combat", meta=(ClampMin="0.1"))\n    float AttackInterval = 1.25f;\n\n    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Enemy AI|Combat", meta=(ClampMin="0.0"))\n    float AttackDamage = 8.0f;

private:
    UFUNCTION()
    void HandleTargetPerceptionUpdated(AActor* Actor, FAIStimulus Stimulus);

    void SetState(EOmegaEnemyAIState NewState);
    void MoveToNextPatrolPoint();

    UPROPERTY()
    TObjectPtr<AActor> CurrentTarget;

    FVector LastKnownLocation = FVector::ZeroVector;
    EOmegaEnemyAIState CurrentState = EOmegaEnemyAIState::Patrol;
    int32 PatrolIndex = INDEX_NONE;
    float RepathTimer = 0.0f;
    float InvestigationTimer = 0.0f;\n    float AttackCooldown = 0.0f;
};
