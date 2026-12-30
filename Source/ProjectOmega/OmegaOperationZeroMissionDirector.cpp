#include "OmegaOperationZeroMissionDirector.h"

#include "OmegaMissionObjectiveActor.h"
#include "OmegaSaveGame.h"
#include "OmegaSaveGameLibrary.h"
#include "EngineUtils.h"

AOmegaOperationZeroMissionDirector::AOmegaOperationZeroMissionDirector()
{
    PrimaryActorTick.bCanEverTick = false;
    ObjectiveSequence = {
        TEXT("OZ_REACH_COMMAND_CAMP"),
        TEXT("OZ_COMPLETE_INFANTRY_RANGE"),
        TEXT("OZ_REACH_VEHICLE_PAD"),
        TEXT("OZ_RESCUE_OUTPOST"),
        TEXT("OZ_REACH_EXTRACTION")
    };
}

void AOmegaOperationZeroMissionDirector::BeginPlay()
{
    Super::BeginPlay();
    LoadSavedProgress();
    RefreshObjectiveBindings();
    OnProgressChanged.Broadcast(CompletedObjectiveIds.Num(), ObjectiveSequence.Num(), NAME_None);
    if (!ObjectiveSequence.IsEmpty() && CompletedObjectiveIds.Num() >= ObjectiveSequence.Num())
    {
        OnMissionFinished.Broadcast();
    }
}

void AOmegaOperationZeroMissionDirector::RefreshObjectiveBindings()
{
    if (!GetWorld()) return;
    for (TActorIterator<AOmegaMissionObjectiveActor> It(GetWorld()); It; ++It)
    {
        AOmegaMissionObjectiveActor* Objective = *It;
        if (IsValid(Objective))
        {
            Objective->OnObjectiveCompleted.AddUniqueDynamic(
                this, &AOmegaOperationZeroMissionDirector::HandleObjectiveCompleted);
        }
    }
}

FName AOmegaOperationZeroMissionDirector::GetCurrentObjectiveId() const
{
    return ObjectiveSequence.IsValidIndex(CompletedObjectiveIds.Num())
        ? ObjectiveSequence[CompletedObjectiveIds.Num()] : NAME_None;
}

bool AOmegaOperationZeroMissionDirector::CanAcceptObjective(FName ObjectiveId) const
{
    return !ObjectiveId.IsNone() && ObjectiveId == GetCurrentObjectiveId();
}

void AOmegaOperationZeroMissionDirector::NotifyTrainingTargetDestroyed(AActor* CompletingActor)
{
    if (!IsValid(CompletingActor) || GetCurrentObjectiveId() != FName(TEXT("OZ_COMPLETE_INFANTRY_RANGE")))
    {
        return;
    }

    TrainingTargetsDestroyed = FMath::Min(TrainingTargetsRequired, TrainingTargetsDestroyed + 1);
    OnProgressChanged.Broadcast(CompletedObjectiveIds.Num(), ObjectiveSequence.Num(),
        FName(TEXT("OZ_TRAINING_TARGET_DESTROYED")));

    if (TrainingTargetsDestroyed < TrainingTargetsRequired || !GetWorld())
    {
        return;
    }

    for (TActorIterator<AOmegaMissionObjectiveActor> It(GetWorld()); It; ++It)
    {
        AOmegaMissionObjectiveActor* Objective = *It;
        if (IsValid(Objective) && Objective->GetObjectiveId() == FName(TEXT("OZ_COMPLETE_INFANTRY_RANGE")))
        {
            Objective->CompleteObjective(CompletingActor);
            break;
        }
    }
}

void AOmegaOperationZeroMissionDirector::HandleObjectiveCompleted(FName ObjectiveId, AActor* CompletingActor)
{
    if (!IsValid(CompletingActor) || ObjectiveId != GetCurrentObjectiveId()) return;
    if (CompletedObjectiveIds.Contains(ObjectiveId)) return;

    CompletedObjectiveIds.Add(ObjectiveId);
    SaveProgress();
    OnProgressChanged.Broadcast(CompletedObjectiveIds.Num(), ObjectiveSequence.Num(), ObjectiveId);

    if (!ObjectiveSequence.IsEmpty() && CompletedObjectiveIds.Num() >= ObjectiveSequence.Num())
    {
        OnMissionFinished.Broadcast();
    }
}

void AOmegaOperationZeroMissionDirector::LoadSavedProgress()
{
    UOmegaSaveGame* SaveData = UOmegaSaveGameLibrary::LoadCampaignProgress(LocalUserIndex);
    if (!SaveData) return;
    CompletedObjectiveIds.Reset();
    for (const FName Id : ObjectiveSequence)
    {
        if (SaveData->OperationZeroCompletedObjectiveIds.Contains(Id))
        {
            CompletedObjectiveIds.Add(Id);
        }
        else
        {
            break;
        }
    }
    TrainingTargetsDestroyed = CompletedObjectiveIds.Contains(FName(TEXT("OZ_COMPLETE_INFANTRY_RANGE")))
        ? TrainingTargetsRequired : 0;
}

void AOmegaOperationZeroMissionDirector::SaveProgress() const
{
    UOmegaSaveGame* SaveData = UOmegaSaveGameLibrary::LoadCampaignProgress(LocalUserIndex);
    if (!SaveData) return;
    SaveData->OperationZeroCompletedObjectiveIds = CompletedObjectiveIds;
    UOmegaSaveGameLibrary::SaveCampaignProgress(SaveData, LocalUserIndex);
}
