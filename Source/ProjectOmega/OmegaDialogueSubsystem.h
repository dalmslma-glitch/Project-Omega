#pragma once

#include "CoreMinimal.h"
#include "Subsystems/GameInstanceSubsystem.h"
#include "OmegaDialogueTypes.h"
#include "OmegaDialogueSubsystem.generated.h"

class UOmegaDialogueBank;
class UOmegaSaveGame;

DECLARE_DYNAMIC_MULTICAST_DELEGATE_TwoParams(FOmegaSubtitleChanged, FName, DialogueId, FText, Subtitle);

UCLASS()
class PROJECTOMEGA_API UOmegaDialogueSubsystem : public UGameInstanceSubsystem
{
    GENERATED_BODY()

public:
    virtual void Initialize(FSubsystemCollectionBase& Collection) override;

    UFUNCTION(BlueprintCallable, Category="Omega|Dubbing")
    void SetDialogueBank(UOmegaDialogueBank* NewDialogueBank);

    UFUNCTION(BlueprintCallable, Category="Omega|Dubbing")
    void SetVoiceLanguage(EOmegaVoiceLanguage NewLanguage);

    UFUNCTION(BlueprintPure, Category="Omega|Dubbing")
    EOmegaVoiceLanguage GetVoiceLanguage() const { return VoiceLanguage; }

    UFUNCTION(BlueprintCallable, Category="Omega|Dubbing")
    bool PlayDialogue(FName DialogueId);

    UFUNCTION(BlueprintPure, Category="Omega|Dubbing")
    FText GetDialogueSubtitle(FName DialogueId) const;

    UFUNCTION(BlueprintCallable, Category="Omega|Dubbing")
    void ApplySavedVoiceLanguage(const UOmegaSaveGame* SaveData);

    UFUNCTION(BlueprintCallable, Category="Omega|Dubbing")
    void WriteVoiceLanguageToSave(UOmegaSaveGame* SaveData) const;

    UPROPERTY(BlueprintAssignable, Category="Omega|Dubbing")
    FOmegaSubtitleChanged OnSubtitleChanged;

private:
    const FOmegaLocalizedDialogue* FindLocalizedLine(FName DialogueId) const;
    static EOmegaVoiceLanguage ParseLanguage(const FString& LanguageName);
    static FString LanguageToString(EOmegaVoiceLanguage Language);

    UPROPERTY()
    TObjectPtr<UOmegaDialogueBank> DialogueBank = nullptr;

    UPROPERTY()
    EOmegaVoiceLanguage VoiceLanguage = EOmegaVoiceLanguage::Arabic;
};
