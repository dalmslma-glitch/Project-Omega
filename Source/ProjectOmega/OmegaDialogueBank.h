#pragma once

#include "CoreMinimal.h"
#include "Engine/DataAsset.h"
#include "OmegaDialogueTypes.h"
#include "OmegaDialogueBank.generated.h"

UCLASS(BlueprintType)
class PROJECTOMEGA_API UOmegaDialogueBank : public UDataAsset
{
    GENERATED_BODY()

public:
    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category="Omega|Dialogue")
    TArray<FOmegaDialogueLine> DialogueLines;

    const FOmegaDialogueLine* FindDialogue(FName DialogueId) const;
};
