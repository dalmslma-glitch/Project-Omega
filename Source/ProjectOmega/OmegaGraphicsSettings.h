#pragma once

#include "CoreMinimal.h"
#include "GameFramework/GameUserSettings.h"
#include "OmegaGraphicsSettings.generated.h"

UENUM(BlueprintType)
enum class EOmegaGraphicsPreset : uint8
{
    Smooth UMETA(DisplayName = "Smooth"),
    Balanced UMETA(DisplayName = "Balanced"),
    HD UMETA(DisplayName = "HD"),
    HDR UMETA(DisplayName = "HDR"),
    UltraHD UMETA(DisplayName = "Ultra HD")
};

UCLASS(config = GameUserSettings)
class PROJECTOMEGA_API UOmegaGraphicsSettings : public UGameUserSettings
{
    GENERATED_BODY()

public:
    UFUNCTION(BlueprintCallable, Category = "Omega|Graphics")
    void ApplyOmegaPreset(EOmegaGraphicsPreset Preset);

    UFUNCTION(BlueprintPure, Category = "Omega|Graphics")
    EOmegaGraphicsPreset GetOmegaPreset() const { return ActivePreset; }

    UFUNCTION(BlueprintCallable, Category = "Omega|Graphics")
    void ApplyAndSaveOmegaPreset(EOmegaGraphicsPreset Preset);

protected:
    UPROPERTY(Config)
    EOmegaGraphicsPreset ActivePreset = EOmegaGraphicsPreset::Balanced;
};
