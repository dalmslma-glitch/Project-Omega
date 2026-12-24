#pragma once

#include "CoreMinimal.h"
#include "Engine/DataAsset.h"
#include "OmegaMissionCatalog.generated.h"

class UWorld;

USTRUCT(BlueprintType)
struct PROJECTOMEGA_API FOmegaMissionDefinition
{
    GENERATED_BODY()

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Omega|Missions")
    FName MissionId = NAME_None;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Omega|Missions")
    FText DisplayName;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Omega|Missions", meta = (MultiLine = "true"))
    FText Briefing;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Omega|Missions", meta = (ClampMin = "0"))
    int32 ChapterIndex = 0;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Omega|Missions")
    FText DifficultyLabel;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Omega|Missions")
    TSoftObjectPtr<UWorld> MissionMap;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Omega|Missions")
    bool bUnlockedByDefault = false;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Omega|Missions")
    TArray<FName> RequiredCompletedMissionIds;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Omega|Missions")
    TArray<FName> MissionIdsToUnlockOnCompletion;
};

USTRUCT(BlueprintType)
struct PROJECTOMEGA_API FOmegaMissionBoardEntry
{
    GENERATED_BODY()

    UPROPERTY(BlueprintReadOnly, Category = "Omega|Missions")
    FOmegaMissionDefinition Mission;

    UPROPERTY(BlueprintReadOnly, Category = "Omega|Missions")
    bool bIsUnlocked = false;

    UPROPERTY(BlueprintReadOnly, Category = "Omega|Missions")
    bool bIsCompleted = false;
};

UCLASS(BlueprintType)
class PROJECTOMEGA_API UOmegaMissionCatalog : public UDataAsset
{
    GENERATED_BODY()

public:
    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Omega|Missions")
    TArray<FOmegaMissionDefinition> Missions;
};
