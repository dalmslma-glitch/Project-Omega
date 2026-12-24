#pragma once

#include "CoreMinimal.h"
#include "GameFramework/SaveGame.h"
#include "OmegaSaveGame.generated.h"

UCLASS()
class PROJECTOMEGA_API UOmegaSaveGame : public USaveGame
{
    GENERATED_BODY()

public:
    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Save")
    FString SaveSlotName = TEXT("OmegaCampaign");

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Progress")
    int32 CampaignChapter = 0;

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Progress")
    int32 CompletedMissions = 0;

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Progress")
    TArray<FString> CompletedMissionIds;

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Progress")
    int32 CommandPoints = 0;

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Progress")
    FString LastCheckpointId;

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Survival")
    int32 SurvivalBestWave = 0;

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Survival")
    int32 SurvivalLastWave = 0;

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Survival")
    int32 SurvivalEliminations = 0;

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Profile")
    FString CommanderCallsign = TEXT("Commander");

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Audio")
    FString VoiceLanguage = TEXT("Arabic");

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Profile")
    int32 SaveSchemaVersion = 4;
};
