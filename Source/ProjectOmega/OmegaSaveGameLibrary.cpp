#include "OmegaSaveGameLibrary.h"
#include "OmegaSaveGame.h"
#include "Kismet/GameplayStatics.h"

namespace
{
    const FString PrimaryCampaignSlot = TEXT("OmegaCampaign");
    const FString BackupCampaignSlot = TEXT("OmegaCampaign_Backup");
}

bool UOmegaSaveGameLibrary::SaveCampaignProgress(UOmegaSaveGame* SaveData, int32 UserIndex)
{
    if (!SaveData) return false;

    // Write the recovery copy first so an interrupted primary write does not
    // leave the only valid save vulnerable to corruption.
    SaveData->SaveSlotName = PrimaryCampaignSlot;
    UGameplayStatics::SaveGameToSlot(SaveData, BackupCampaignSlot, UserIndex);
    return UGameplayStatics::SaveGameToSlot(SaveData, PrimaryCampaignSlot, UserIndex);
}

UOmegaSaveGame* UOmegaSaveGameLibrary::LoadCampaignProgress(int32 UserIndex)
{
    if (UGameplayStatics::DoesSaveGameExist(PrimaryCampaignSlot, UserIndex))
    {
        if (UOmegaSaveGame* PrimarySave = Cast<UOmegaSaveGame>(
            UGameplayStatics::LoadGameFromSlot(PrimaryCampaignSlot, UserIndex)))
        {
            PrimarySave->SaveSlotName = PrimaryCampaignSlot;
            return PrimarySave;
        }
    }

    // Recover from a missing, unreadable, or incompatible primary slot.
    if (UGameplayStatics::DoesSaveGameExist(BackupCampaignSlot, UserIndex))
    {
        if (UOmegaSaveGame* BackupSave = Cast<UOmegaSaveGame>(
            UGameplayStatics::LoadGameFromSlot(BackupCampaignSlot, UserIndex)))
        {
            BackupSave->SaveSlotName = PrimaryCampaignSlot;
            return BackupSave;
        }
    }

    return Cast<UOmegaSaveGame>(
        UGameplayStatics::CreateSaveGameObject(UOmegaSaveGame::StaticClass()));
}

bool UOmegaSaveGameLibrary::CompleteCampaignMission(UOmegaSaveGame* SaveData, const FString& MissionId, int32 CommandPointReward, int32 UserIndex)
{
    if (!SaveData || MissionId.TrimStartAndEnd().IsEmpty() || SaveData->CompletedMissionIds.Contains(MissionId))
    {
        return false;
    }

    const int32 PreviousCompletedMissions = SaveData->CompletedMissions;
    const int32 PreviousCommandPoints = SaveData->CommandPoints;
    const int64 RewardedPoints = static_cast<int64>(SaveData->CommandPoints) + FMath::Max(0, CommandPointReward);

    SaveData->CompletedMissionIds.Add(MissionId);
    const int64 CompletedCount = static_cast<int64>(FMath::Max(0, SaveData->CompletedMissions)) + 1;
    SaveData->CompletedMissions = static_cast<int32>(FMath::Min<int64>(CompletedCount, MAX_int32));
    SaveData->CommandPoints = static_cast<int32>(FMath::Min<int64>(RewardedPoints, MAX_int32));

    if (SaveCampaignProgress(SaveData, UserIndex))
    {
        return true;
    }

    SaveData->CompletedMissionIds.RemoveSingle(MissionId);
    SaveData->CompletedMissions = PreviousCompletedMissions;
    SaveData->CommandPoints = PreviousCommandPoints;
    return false;
}

bool UOmegaSaveGameLibrary::SaveCampaignCheckpoint(UOmegaSaveGame* SaveData, const FString& CheckpointId, int32 UserIndex)
{
    if (!SaveData || CheckpointId.TrimStartAndEnd().IsEmpty())
    {
        return false;
    }

    const FString PreviousCheckpointId = SaveData->LastCheckpointId;
    SaveData->LastCheckpointId = CheckpointId;

    if (SaveCampaignProgress(SaveData, UserIndex))
    {
        return true;
    }

    SaveData->LastCheckpointId = PreviousCheckpointId;
    return false;
}

bool UOmegaSaveGameLibrary::AddCampaignCommandPoints(UOmegaSaveGame* SaveData, int32 Amount, int32 UserIndex)
{
    if (!SaveData || Amount <= 0)
    {
        return false;
    }

    const int32 PreviousCommandPoints = SaveData->CommandPoints;
    const int64 UpdatedPoints = static_cast<int64>(SaveData->CommandPoints) + Amount;
    SaveData->CommandPoints = static_cast<int32>(FMath::Min<int64>(UpdatedPoints, MAX_int32));

    if (SaveCampaignProgress(SaveData, UserIndex))
    {
        return true;
    }

    SaveData->CommandPoints = PreviousCommandPoints;
    return false;
}
