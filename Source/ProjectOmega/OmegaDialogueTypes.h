#pragma once

#include "CoreMinimal.h"
#include "Sound/SoundBase.h"
#include "OmegaDialogueTypes.generated.h"

UENUM(BlueprintType)
enum class EOmegaVoiceLanguage : uint8
{
    Arabic UMETA(DisplayName="العربية"),
    Turkish UMETA(DisplayName="Türkçe"),
    English UMETA(DisplayName="English")
};

USTRUCT(BlueprintType)
struct PROJECTOMEGA_API FOmegaLocalizedDialogue
{
    GENERATED_BODY()

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Dialogue")
    FText Subtitle;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Dialogue")
    TObjectPtr<USoundBase> VoiceAudio = nullptr;
};

USTRUCT(BlueprintType)
struct PROJECTOMEGA_API FOmegaDialogueLine
{
    GENERATED_BODY()

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Dialogue")
    FName DialogueId = NAME_None;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Dialogue")
    TMap<EOmegaVoiceLanguage, FOmegaLocalizedDialogue> Localizations;
};
