#pragma once

#include "CoreMinimal.h"
#include "AIController.h"
#include "OmegaSquadAIController.generated.h"

UENUM(BlueprintType)
enum class EOmegaSquadOrder : uint8
{
    Follow UMETA(DisplayName="Follow"),
    HoldPosition UMETA(DisplayName="Hold Position"),
    Regroup UMETA(DisplayName="Regroup")
};

UCLASS()
class PROJECTOMEGA_API AOmegaSquadAIController : public AAIController
{
    GENERATED_BODY()

public:
    AOmegaSquadAIController();

    UFUNCTION(BlueprintCallable, Category="Squad")
    void SetSquadOrder(EOmegaSquadOrder NewOrder, APawn* Leader);

    UFUNCTION(BlueprintPure, Category="Squad")
    EOmegaSquadOrder GetSquadOrder() const { return CurrentOrder; }

protected:
    virtual void OnPossess(APawn* InPawn) override;
    virtual void Tick(float DeltaSeconds) override;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Squad", meta=(ClampMin="100.0"))
    float FollowDistance = 250.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Squad", meta=(ClampMin="100.0"))
    float RegroupDistance = 140.0f;

private:
    UPROPERTY()
    TObjectPtr<APawn> SquadLeader;

    EOmegaSquadOrder CurrentOrder = EOmegaSquadOrder::Follow;
    float RepathCooldown = 0.0f;
};