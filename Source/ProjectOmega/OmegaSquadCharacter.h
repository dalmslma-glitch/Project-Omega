#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Character.h"
#include "OmegaSquadCharacter.generated.h"

class UOmegaCharacterAppearanceComponent;

UCLASS()
class PROJECTOMEGA_API AOmegaSquadCharacter : public ACharacter
{
    GENERATED_BODY()

public:
    AOmegaSquadCharacter();

    UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Squad")
    FText SquadCallsign = FText::FromString(TEXT("Omega Soldier"));

    UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Squad")
    FName SquadRole = TEXT("Rifleman");

    UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Squad", meta=(ClampMin="0"))
    int32 FormationSlotIndex = 0;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Appearance")
    TObjectPtr<UOmegaCharacterAppearanceComponent> AppearanceComponent = nullptr;

    UFUNCTION(BlueprintPure, Category="Omega|Squad")
    int32 GetFormationSlotIndex() const { return FMath::Max(0, FormationSlotIndex); }
};
