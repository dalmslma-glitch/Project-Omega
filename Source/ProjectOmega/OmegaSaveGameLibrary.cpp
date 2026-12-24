#include "OmegaSaveGameLibrary.h"
#include "OmegaSaveGame.h"
#include "Kismet/GameplayStatics.h"

bool UOmegaSaveGameLibrary::SaveCampaignProgress(UOmegaSaveGame* SaveData, int32 UserIndex)
{
    if (!SaveData) return false;
    return UGameplayStatics::SaveGameToSlot(SaveData, SaveData->SaveSlotName, UserIndex);
}

UOmegaSaveGame* UOmegaSaveGameLibrary::LoadCampaignProgress(int32 UserIndex)
{
    const FString SlotName = TEXT("OmegaCampaign");
    if (UGameplayStatics::DoesSaveGameExist(SlotName, UserIndex))
    {
        return Cast<UOmegaSaveGame>(UGameplayStatics::LoadGameFromSlot(SlotName, UserIndex));
    }

    return Cast<UOmegaSaveGame>(UGameplayStatics::CreateSaveGameObject(UOmegaSaveGame::StaticClass()));
}
