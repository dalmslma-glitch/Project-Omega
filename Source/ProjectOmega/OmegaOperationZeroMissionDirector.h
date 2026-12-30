#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "OmegaOperationZeroMissionDirector.generated.h"

class AOmegaMissionObjectiveActor;

DECLARE_DYNAMIC_MULTICAST_DELEGATE_ThreeParams(FOmegaOperationZeroProgressChanged, int32, CompletedCount, int32, TotalCount, FName, LastObjectiveId);
DECLARE_DYNAMIC_MULTICAST_DELEGATE(FOmegaOperationZeroMissionFinished);

/** Ordered Operation Zero objective coordinator with campaign-save persistence. */
UCLASS(Blueprintable)
class PROJECTOMEGA_API AOmegaOperationZeroMissionDirector : public AActor
{
    GENERATED_BODY()

public:
    AOmegaOperationZeroMissionDirector();

    UFUNCTION(BlueprintCallable, Category = "Omega|Operation Zero")
    void RefreshObjectiveBindings();

    UFUNCTION(BlueprintPure, Category = "Omega|Operation Zero")
    int32 GetCompletedObjectiveCount() const { return CompletedObjectiveIds.Num(); }

    UFUNCTION(BlueprintPure, Category = "Omega|Operation Zero")
    int32 GetTotalObjectiveCount() const { return ObjectiveSequence.Num(); }

    UFUNCTION(BlueprintPure, Category = "Omega|Operation Zero")
    FName GetCurrentObjectiveId() const;

    UFUNCTION(BlueprintPure, Category = "Omega|Operation Zero")
    bool CanAcceptObjective(FName ObjectiveId) const;

    UPROPERTY(BlueprintAssignable, Category = "Omega|Operation Zero")
    FOmegaOperationZeroProgressChanged OnProgressChanged;

    UPROPERTY(BlueprintAssignable, Category = "Omega|Operation Zero")
    FOmegaOperationZeroMissionFinished OnMissionFinished;

protected:
    virtual void BeginPlay() override;

    UFUNCTION()
    void HandleObjectiveCompleted(FName ObjectiveId, AActor* CompletingActor);

    UPROPERTY(EditInstanceOnly, BlueprintReadOnly, Category = "Omega|Operation Zero")
    TArray<FName> ObjectiveSequence;

    UPROPERTY(VisibleInstanceOnly, BlueprintReadOnly, Category = "Omega|Operation Zero")
    TArray<FName> CompletedObjectiveIds;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Omega|Operation Zero")
    int32 LocalUserIndex = 0;

private:
    void LoadSavedProgress();
    void SaveProgress() const;
};
