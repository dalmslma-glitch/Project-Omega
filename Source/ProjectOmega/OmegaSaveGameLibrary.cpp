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
