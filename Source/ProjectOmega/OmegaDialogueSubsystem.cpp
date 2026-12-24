#include "OmegaDialogueSubsystem.h"

#include "OmegaDialogueBank.h"
#include "OmegaSaveGame.h"
#include "Kismet/GameplayStatics.h"

void UOmegaDialogueSubsystem::Initialize(FSubsystemCollectionBase& Collection)
{
    Super::Initialize(Collection);

    // The editor import script creates this bank after importing the committed WAV sources.
    // Keep the subsystem safe when the asset has not been created yet.
    static const TCHAR* DefaultDialogueBankPath =
        TEXT("/Game/Dialogue/DA_OperationZero_DialogueBank.DA_OperationZero_DialogueBank");
    DialogueBank = LoadObject<UOmegaDialogueBank>(nullptr, DefaultDialogueBankPath);
}

void UOmegaDialogueSubsystem::SetDialogueBank(UOmegaDialogueBank* NewDialogueBank)
{
    DialogueBank = NewDialogueBank;
}

void UOmegaDialogueSubsystem::SetVoiceLanguage(EOmegaVoiceLanguage NewLanguage)
{
    VoiceLanguage = NewLanguage;
}

const FOmegaLocalizedDialogue* UOmegaDialogueSubsystem::FindLocalizedLine(FName DialogueId) const
{
    if (!DialogueBank) return nullptr;

    const FOmegaDialogueLine* Line = DialogueBank->FindDialogue(DialogueId);
    if (!Line) return nullptr;

    // Never fall back to another language: a missing localized take must not play
    // dialogue in a language different from the player's selected language.
    return Line->Localizations.Find(VoiceLanguage);
}

bool UOmegaDialogueSubsystem::PlayDialogue(FName DialogueId)
{
    const FOmegaLocalizedDialogue* Localized = FindLocalizedLine(DialogueId);
    if (!Localized) return false;

    OnSubtitleChanged.Broadcast(DialogueId, Localized->Subtitle);

    if (!Localized->VoiceAudio || !GetWorld()) return false;

    return UGameplayStatics::SpawnSound2D(this, Localized->VoiceAudio) != nullptr;
}

FText UOmegaDialogueSubsystem::GetDialogueSubtitle(FName DialogueId) const
{
    const FOmegaLocalizedDialogue* Localized = FindLocalizedLine(DialogueId);
    return Localized ? Localized->Subtitle : FText::GetEmpty();
}

void UOmegaDialogueSubsystem::ApplySavedVoiceLanguage(const UOmegaSaveGame* SaveData)
{
    if (!SaveData) return;
    VoiceLanguage = ParseLanguage(SaveData->VoiceLanguage);
}

void UOmegaDialogueSubsystem::WriteVoiceLanguageToSave(UOmegaSaveGame* SaveData) const
{
    if (!SaveData) return;
    SaveData->VoiceLanguage = LanguageToString(VoiceLanguage);
}

EOmegaVoiceLanguage UOmegaDialogueSubsystem::ParseLanguage(const FString& LanguageName)
{
    if (LanguageName.Equals(TEXT("Turkish"), ESearchCase::IgnoreCase) ||
        LanguageName.Equals(TEXT("Türkçe"), ESearchCase::IgnoreCase))
    {
        return EOmegaVoiceLanguage::Turkish;
    }
    if (LanguageName.Equals(TEXT("English"), ESearchCase::IgnoreCase))
    {
        return EOmegaVoiceLanguage::English;
    }
    return EOmegaVoiceLanguage::Arabic;
}

FString UOmegaDialogueSubsystem::LanguageToString(EOmegaVoiceLanguage Language)
{
    switch (Language)
    {
    case EOmegaVoiceLanguage::Turkish: return TEXT("Turkish");
    case EOmegaVoiceLanguage::English: return TEXT("English");
    case EOmegaVoiceLanguage::Arabic:
    default: return TEXT("Arabic");
    }
}
