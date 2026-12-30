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

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Progress")
    TArray<FName> UnlockedMissionIds;

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Garage")
    TArray<FName> UnlockedVehicleIds;

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Garage")
    FName SelectedVehicleId = NAME_None;

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Progress")
    TArray<FName> CompletedMissionIds;

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Operation Zero")
    TArray<FName> OperationZeroCompletedObjectiveIds;

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Progress")
    TMap<FName, int32> MissionChoiceValues;

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Customization")
    TMap<FName, FName> EquippedCosmeticIds;

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|World")
    FName SelectedWeatherPreset = TEXT("Clear");

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|World", meta = (ClampMin = "0.0", ClampMax = "23.99"))
    float SelectedTimeOfDayHours = 12.0f;

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Hub")
    FName LastVisitedHubStation = TEXT("WarRoom");

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|PhotoMode")
    bool bPhotoModeUnlocked = false;

    UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Omega|Profile")
    int32 SaveSchemaVersion = 6;
};
