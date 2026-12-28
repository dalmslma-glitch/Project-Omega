#pragma once
#include "CoreMinimal.h"
#include "AIController.h"
#include "TimerManager.h"
#include "OmegaSquadAIController.generated.h"

UENUM(BlueprintType)
enum class EOmegaSquadOrder : uint8
{
    Follow UMETA(DisplayName="Follow"),
    HoldPosition UMETA(DisplayName="Hold Position"),
    Regroup UMETA(DisplayName="Regroup"),
    MoveToPoint UMETA(DisplayName="Move To Point")
};

class AOmegaCoverAnchor;

UENUM(BlueprintType)
enum class EOmegaSquadFormation : uint8
{
    Wedge UMETA(DisplayName="Wedge"),
    Column UMETA(DisplayName="Column"),
    Line UMETA(DisplayName="Line"),
    EchelonLeft UMETA(DisplayName="Echelon Left"),
    EchelonRight UMETA(DisplayName="Echelon Right")
};

UCLASS()
class PROJECTOMEGA_API AOmegaSquadAIController : public AAIController
{
    GENERATED_BODY()
public:
    AOmegaSquadAIController();

    UFUNCTION(BlueprintCallable, Category="Squad")
    void SetSquadOrder(EOmegaSquadOrder NewOrder, APawn* Leader);

    UFUNCTION(BlueprintCallable, Category="Squad|Movement")
    void SetSquadMoveDestination(FVector Destination);

    UFUNCTION(BlueprintCallable, Category="Squad")
    void SetSquadLeader(APawn* NewLeader, bool bExplicitAssignment = true);

    UFUNCTION(BlueprintPure, Category="Squad")
    APawn* GetSquadLeader() const { return SquadLeader; }

    UFUNCTION(BlueprintCallable, Category="Squad|Formation")
    void SetFormationSlotIndex(int32 NewSlotIndex);

    UFUNCTION(BlueprintCallable, Category="Squad|Formation")
    void SetSquadFormation(EOmegaSquadFormation NewFormation);

    UFUNCTION(BlueprintCallable, Category="Squad|Formation")
    void SetFormationSpacing(float LateralSpacing, float DepthSpacing, float LineSpacing);

    UFUNCTION(BlueprintPure, Category="Squad|Formation")
    EOmegaSquadFormation GetSquadFormation() const { return SquadFormation; }

    UFUNCTION(BlueprintPure, Category="Squad|Formation")
    FVector GetFormationTargetLocation() const;

    UFUNCTION(BlueprintCallable, Category="Squad|Stance")
    bool SetSquadCrouched(bool bShouldCrouch);

    UFUNCTION(BlueprintCallable, Category="Squad|Cover")
    bool MoveToNearestCover(float SearchRadius = 1800.0f);

    UFUNCTION(BlueprintCallable, Category="Squad|Cover")
    void LeaveCover();

    UFUNCTION(BlueprintCallable, Category="Squad|Sniper")
    bool MoveToBestSniperOverwatchPosition(float SearchRadius = 7000.0f);

    UFUNCTION(BlueprintPure, Category="Squad")
    EOmegaSquadOrder GetSquadOrder() const { return CurrentOrder; }

    UFUNCTION(BlueprintPure, Category="Squad|Formation")
    int32 GetFormationSlotIndex() const { return FormationSlotIndex; }

protected:
    virtual void OnPossess(APawn* InPawn) override;
    virtual void OnUnPossess() override;
    virtual void Tick(float DeltaSeconds) override;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Squad", meta=(ClampMin="100.0"))
    float FollowDistance = 250.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Squad", meta=(ClampMin="100.0"))
    float RegroupDistance = 140.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Squad|Formation", meta=(ClampMin="50.0"))
    float FormationLateralSpacing = 160.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Squad|Formation", meta=(ClampMin="100.0"))
    float FormationDepthSpacing = 190.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Squad|Formation", meta=(ClampMin="50.0"))
    float FormationLineSpacing = 180.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Squad|Formation", meta=(ClampMin="50.0"))
    float FormationFollowTolerance = 95.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Squad|Combat Response", meta=(ClampMin="500.0"))
    float AutoCoverThreatRadius = 2600.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Squad|Combat Response", meta=(ClampMin="500.0"))
    float AutoCoverSearchRadius = 1800.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Squad|Medic Support", meta=(ClampMin="50.0"))
    float MedicAutoReviveRange = 260.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Squad|Medic Support", meta=(ClampMin="1.0"))
    float MedicAutoReviveHealth = 35.0f;

private:
    UPROPERTY()
    TObjectPtr<APawn> SquadLeader;

    UPROPERTY()
    TObjectPtr<AOmegaCoverAnchor> CurrentCoverAnchor;

    bool bEnteredCover = false;

    EOmegaSquadOrder CurrentOrder = EOmegaSquadOrder::Follow;
    EOmegaSquadFormation SquadFormation = EOmegaSquadFormation::Wedge;
    bool bLeaderAssignedExplicitly = false;
    int32 FormationSlotIndex = 0;
    FVector SquadMoveDestination = FVector::ZeroVector;
    float RepathCooldown = 0.0f;
    float CombatCoverDecisionCooldown = 0.0f;
    float MedicSupportCooldown = 0.0f;

    FVector GetFormationTarget() const;
    void UpdateAutomaticCombatCover(float DeltaSeconds);
    void UpdateMedicSupport(float DeltaSeconds);
    bool HasVisibleEnemyThreat() const;
    void UpdateSniperSupport(float DeltaSeconds);
    void FinishSniperFireAnimationState();

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Squad|Sniper", meta=(ClampMin="1000.0"))
    float SniperEngagementRange = 16000.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Squad|Sniper", meta=(ClampMin="0.1"))
    float SniperShotInterval = 2.5f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Squad|Sniper", meta=(ClampMin="1.0"))
    float SniperDamage = 85.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="Squad|Sniper", meta=(ClampMin="1.0", ClampMax="89.0"))
    float SniperHalfAngleDegrees = 65.0f;

    float SniperScanCooldown = 0.0f;
    float SniperShotCooldown = 0.0f;
    int32 SniperMagazineAmmo = 5;
    int32 SniperReserveAmmo = 20;
    float SniperReloadRemaining = 0.0f;
    float SniperReloadDuration = 3.0f;
    FTimerHandle SniperFireStateTimer;
};
