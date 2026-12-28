#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "TimerManager.h"
#include "OmegaSquadAIController.h"

class AOmegaArcadeVehiclePawn;
#include "OmegaSquadCharacter.h"
#include "OmegaSquadManager.generated.h"

UCLASS()
class PROJECTOMEGA_API AOmegaSquadManager : public AActor
{
    GENERATED_BODY()

public:
    AOmegaSquadManager();

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager")
    void RefreshSquad();

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager")
    bool RegisterSoldier(AOmegaSquadCharacter* Soldier);

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager")
    void UnregisterSoldier(AOmegaSquadCharacter* Soldier);

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager")
    void SetFormationForSquad(EOmegaSquadFormation NewFormation);

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager")
    void SetOrderForSquad(EOmegaSquadOrder NewOrder);

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager|Formation")
    void SetFormationSpacingForSquad(float LateralSpacing, float DepthSpacing, float LineSpacing);

    UFUNCTION(BlueprintPure, Category="Omega|Squad Manager")
    int32 GetRegisteredSoldierCount() const;

    UFUNCTION(BlueprintPure, Category="Omega|Squad Manager")
    EOmegaSquadFormation GetCurrentFormation() const { return InitialFormation; }

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager|Cover")
    int32 MoveSquadToNearestCover(float SearchRadius = 1800.0f);

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager|Sniper")
    int32 SendSnipersToOverwatch(float SearchRadius = 7000.0f);

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager|Vehicles")
    int32 BoardSquadIntoAircraft(AOmegaAirVehiclePawn* Aircraft);

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager|Vehicles")
    int32 DisembarkSquadFromAircraft(AOmegaAirVehiclePawn* Aircraft);

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager|Vehicles")
    int32 BoardSquadIntoGroundVehicle(AOmegaArcadeVehiclePawn* Vehicle);

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager|Vehicles")
    int32 DisembarkSquadFromGroundVehicle(AOmegaArcadeVehiclePawn* Vehicle);

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager|Movement")
    int32 MoveSquadToLocation(FVector Destination);

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager|Roles")
    int32 AssignRoleToNextSoldier(EOmegaSquadRole NewRole);

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager|Roles")
    void AssignDefaultSquadRoles();

    UFUNCTION(BlueprintPure, Category="Omega|Squad Manager|Roles")
    EOmegaSquadRole GetSoldierRoleAt(int32 SoldierIndex) const;

    UFUNCTION(BlueprintPure, Category="Omega|Squad Manager")
    APawn* GetSquadLeader() const { return SquadLeader; }

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager|Revive", meta=(ClampMin="100.0", ClampMax="1000.0"))
    bool ReviveNearestDownedSoldier(float MaxDistance = 300.0f, float ReviveHealth = 50.0f);

    UFUNCTION(BlueprintPure, Category="Omega|Squad Manager|Revive")
    bool HasDownedSoldierWithinRange(float MaxDistance = 300.0f) const;

    UFUNCTION(BlueprintPure, Category="Omega|Squad Manager|Status")
    FString GetSquadStatusSummary() const;

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager|Revive")
    bool ReviveNearestDownedSoldierFrom(const FVector& SearchCenter, float MaxDistance = 300.0f, float ReviveHealth = 50.0f);

    UFUNCTION(BlueprintPure, Category="Omega|Squad Manager|Revive")
    bool HasDownedSoldierWithinRangeFrom(const FVector& SearchCenter, float MaxDistance = 300.0f) const;

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager|Specialists")
    bool TryMedicHealPlayer();

    UFUNCTION(BlueprintCallable, Category="Omega|Squad Manager|Specialists")
    bool TrySupportResupplyPlayer();

protected:
    virtual void BeginPlay() override;

    UPROPERTY(EditInstanceOnly, BlueprintReadOnly, Category="Omega|Squad Manager")
    TObjectPtr<APawn> SquadLeader = nullptr;

    UPROPERTY(EditInstanceOnly, BlueprintReadOnly, Category="Omega|Squad Manager")
    bool bDiscoverPlacedSoldiersOnBeginPlay = true;

    UPROPERTY(EditInstanceOnly, BlueprintReadOnly, Category="Omega|Squad Manager")
    EOmegaSquadFormation InitialFormation = EOmegaSquadFormation::Wedge;

    UPROPERTY(EditInstanceOnly, BlueprintReadOnly, Category="Omega|Squad Manager")
    EOmegaSquadOrder InitialOrder = EOmegaSquadOrder::Follow;

    UPROPERTY(EditInstanceOnly, BlueprintReadOnly, Category="Omega|Squad Manager|Formation", meta=(ClampMin="50.0"))
    float SquadLateralSpacing = 190.0f;

    UPROPERTY(EditInstanceOnly, BlueprintReadOnly, Category="Omega|Squad Manager|Formation", meta=(ClampMin="100.0"))
    float SquadDepthSpacing = 230.0f;

    UPROPERTY(EditInstanceOnly, BlueprintReadOnly, Category="Omega|Squad Manager|Formation", meta=(ClampMin="50.0"))
    float SquadLineSpacing = 210.0f;

private:
    UPROPERTY(VisibleInstanceOnly, BlueprintReadOnly, Category="Omega|Squad Manager", meta=(AllowPrivateAccess="true"))
    TArray<TObjectPtr<AOmegaSquadAIController>> RegisteredControllers;

    FTimerHandle StartupRefreshTimer;
    int32 NextRoleAssignmentIndex = 0;
    float LastMedicHealTime = -100000.0f;
    float LastSupportResupplyTime = -100000.0f;

    void ResolveLeader();
    void ApplyCurrentCommand(AOmegaSquadAIController* Controller);
};
