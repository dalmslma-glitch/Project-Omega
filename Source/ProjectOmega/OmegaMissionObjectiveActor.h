#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "OmegaMissionObjectiveActor.generated.h"

class UBoxComponent;
class UPrimitiveComponent;
class UTextRenderComponent;

DECLARE_DYNAMIC_MULTICAST_DELEGATE_TwoParams(FOmegaMissionObjectiveCompleted, FName, ObjectiveId, AActor*, CompletingActor);

/** Simple world objective trigger. Place and configure in an Unreal level or Blueprint. */
UCLASS(Blueprintable)
class PROJECTOMEGA_API AOmegaMissionObjectiveActor : public AActor
{
    GENERATED_BODY()

public:
    AOmegaMissionObjectiveActor();

    UFUNCTION(BlueprintCallable, Category = "Omega|Mission")
    bool CompleteObjective(AActor* CompletingActor);

    UFUNCTION(BlueprintPure, Category = "Omega|Mission")
    FName GetObjectiveId() const { return ObjectiveId; }

    UFUNCTION(BlueprintPure, Category = "Omega|Mission")
    bool IsCompleted() const { return bCompleted; }

    UPROPERTY(BlueprintAssignable, Category = "Omega|Mission")
    FOmegaMissionObjectiveCompleted OnObjectiveCompleted;

protected:
    virtual void BeginPlay() override;

    UFUNCTION()
    void HandleBeginOverlap(UPrimitiveComponent* OverlappedComponent, AActor* OtherActor,
        UPrimitiveComponent* OtherComponent, int32 OtherBodyIndex, bool bFromSweep,
        const FHitResult& SweepResult);

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Mission")
    TObjectPtr<UBoxComponent> Trigger;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Mission")
    TObjectPtr<UTextRenderComponent> Label;

    UPROPERTY(EditInstanceOnly, BlueprintReadOnly, Category = "Mission")
    FName ObjectiveId = TEXT("OZ_ReachCommandCamp");

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Mission")
    FText ObjectiveName;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Mission")
    FText ObjectiveDescription;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Mission")
    bool bCompleteOnPlayerOverlap = true;

    UPROPERTY(VisibleInstanceOnly, BlueprintReadOnly, Category = "Mission")
    bool bCompleted = false;
};
