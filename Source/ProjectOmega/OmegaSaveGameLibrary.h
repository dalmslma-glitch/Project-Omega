#pragma once

#include "CoreMinimal.h"
#include "Kismet/BlueprintFunctionLibrary.h"
#include "OmegaSaveGameLibrary.generated.h"

class UOmegaSaveGame;

UCLASS()
class PROJECTOMEGA_API UOmegaSaveGameLibrary : public UBlueprintFunctionLibrary
{
    GENERATED_BODY()

public:
    UFUNCTION(BlueprintCallable, Category = "Omega|Save")
    static bool SaveCampaignProgress(UOmegaSaveGame* SaveData, int32 UserIndex = 0);

    UFUNCTION(BlueprintCallable, Category = "Omega|Save")
    static UOmegaSaveGame* LoadCampaignProgress(int32 UserIndex = 0);

    UFUNCTION(BlueprintCallable, Category = "Omega|Campaign")
    static bool CompleteCampaignMission(UOmegaSaveGame* SaveData, const FString& MissionId, int32 CommandPointReward = 0, int32 UserIndex = 0);

    UFUNCTION(BlueprintCallable, Category = "Omega|Campaign")
    static bool SaveCampaignCheckpoint(UOmegaSaveGame* SaveData, const FString& CheckpointId, int32 UserIndex = 0);

    UFUNCTION(BlueprintCallable, Category = "Omega|Campaign")
    static bool AddCampaignCommandPoints(UOmegaSaveGame* SaveData, int32 Amount, int32 UserIndex = 0);
};
