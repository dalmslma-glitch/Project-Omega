#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Character.h"
#include "OmegaSquadAnimationProfile.h"
#include "OmegaSquadCharacter.generated.h"

class UOmegaCharacterAppearanceComponent;
class UOmegaCharacterAppearanceProfile;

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

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Appearance")
    TObjectPtr<UOmegaCharacterAppearanceProfile> DefaultAppearanceProfile = nullptr;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Animation")
    TObjectPtr<UOmegaSquadAnimationProfile> DefaultSquadAnimationProfile = nullptr;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Appearance")
    TObjectPtr<UOmegaCharacterAppearanceComponent> AppearanceComponent = nullptr;

    UFUNCTION(BlueprintCallable, Category="Omega|Appearance")
    bool ApplyAppearanceProfile(UOmegaCharacterAppearanceProfile* Profile);

    UFUNCTION(BlueprintCallable, Category="Omega|Appearance")
    bool ApplyDefaultAppearanceProfile();

    UFUNCTION(BlueprintCallable, Category="Omega|Animation")
    bool ApplySquadAnimationProfile(UOmegaSquadAnimationProfile* Profile);

    UFUNCTION(BlueprintCallable, Category="Omega|Animation")
    bool ApplyDefaultSquadAnimationProfile();

    UFUNCTION(BlueprintPure, Category="Omega|Squad")
    int32 GetFormationSlotIndex() const { return FMath::Max(0, FormationSlotIndex); }
};
