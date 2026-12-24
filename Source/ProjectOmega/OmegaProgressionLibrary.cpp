#include "OmegaProgressionLibrary.h"

#include "OmegaSaveGame.h"
#include "OmegaSaveGameLibrary.h"

namespace
{
    UOmegaSaveGame* LoadProgress(int32 UserIndex)
    {
        return UOmegaSaveGameLibrary::LoadCampaignProgress(UserIndex);
    }

    bool CommitProgress(UOmegaSaveGame* SaveData, int32 UserIndex)
    {
        if (!SaveData)
        {
            return false;
        }

        SaveData->SaveSchemaVersion = 4;
        return UOmegaSaveGameLibrary::SaveCampaignProgress(SaveData, UserIndex);
    }

    void SetNameInArray(TArray<FName>& Values, FName Value, bool bEnabled)
    {
        if (Value.IsNone())
        {
            return;
        }

        if (bEnabled)
        {
            Values.AddUnique(Value);
        }
        else
        {
            Values.Remove(Value);
        }
    }
}

bool UOmegaProgressionLibrary::SetMissionUnlocked(FName MissionId, bool bUnlocked, int32 UserIndex)
{
    if (MissionId.IsNone()) return false;
    UOmegaSaveGame* SaveData = LoadProgress(UserIndex);
    if (!SaveData) return false;
    SetNameInArray(SaveData->UnlockedMissionIds, MissionId, bUnlocked);
    return CommitProgress(SaveData, UserIndex);
}

bool UOmegaProgressionLibrary::SetVehicleUnlocked(FName VehicleId, bool bUnlocked, int32 UserIndex)
{
    if (VehicleId.IsNone()) return false;
    UOmegaSaveGame* SaveData = LoadProgress(UserIndex);
    if (!SaveData) return false;
    SetNameInArray(SaveData->UnlockedVehicleIds, VehicleId, bUnlocked);
    return CommitProgress(SaveData, UserIndex);
}

bool UOmegaProgressionLibrary::SetMissionChoice(FName MissionId, int32 ChoiceValue, int32 UserIndex)
{
    if (MissionId.IsNone()) return false;
    UOmegaSaveGame* SaveData = LoadProgress(UserIndex);
    if (!SaveData) return false;
    SaveData->MissionChoiceValues.Add(MissionId, ChoiceValue);
    return CommitProgress(SaveData, UserIndex);
}

bool UOmegaProgressionLibrary::SetEquippedCosmetic(FName SlotId, FName CosmeticId, int32 UserIndex)
{
    if (SlotId.IsNone()) return false;
    UOmegaSaveGame* SaveData = LoadProgress(UserIndex);
    if (!SaveData) return false;

    if (CosmeticId.IsNone())
    {
        SaveData->EquippedCosmeticIds.Remove(SlotId);
    }
    else
    {
        SaveData->EquippedCosmeticIds.Add(SlotId, CosmeticId);
    }
    return CommitProgress(SaveData, UserIndex);
}

bool UOmegaProgressionLibrary::SetWorldPresentation(FName WeatherPresetId, float TimeOfDayHours, int32 UserIndex)
{
    if (WeatherPresetId.IsNone()) return false;
    UOmegaSaveGame* SaveData = LoadProgress(UserIndex);
    if (!SaveData) return false;
    SaveData->SelectedWeatherPreset = WeatherPresetId;
    SaveData->SelectedTimeOfDayHours = FMath::Clamp(TimeOfDayHours, 0.0f, 23.99f);
    return CommitProgress(SaveData, UserIndex);
}

bool UOmegaProgressionLibrary::SetLastVisitedHubStation(FName StationId, int32 UserIndex)
{
    if (StationId.IsNone()) return false;
    UOmegaSaveGame* SaveData = LoadProgress(UserIndex);
    if (!SaveData) return false;
    SaveData->LastVisitedHubStation = StationId;
    return CommitProgress(SaveData, UserIndex);
}

bool UOmegaProgressionLibrary::SetPhotoModeUnlocked(bool bUnlocked, int32 UserIndex)
{
    UOmegaSaveGame* SaveData = LoadProgress(UserIndex);
    if (!SaveData) return false;
    SaveData->bPhotoModeUnlocked = bUnlocked;
    return CommitProgress(SaveData, UserIndex);
}
