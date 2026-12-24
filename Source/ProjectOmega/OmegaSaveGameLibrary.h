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
};
