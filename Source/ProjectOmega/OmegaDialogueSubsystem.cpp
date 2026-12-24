#include "OmegaDialogueSubsystem.h"

#include "OmegaDialogueBank.h"
#include "OmegaSaveGame.h"
#include "Kismet/GameplayStatics.h"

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

    if (const FOmegaLocalizedDialogue* Exact = Line->Localizations.Find(VoiceLanguage))
    {
        return Exact;
    }

    // Fallback order keeps subtitles available when a particular voice recording is missing.
    if (const FOmegaLocalizedDialogue* English = Line->Localizations.Find(EOmegaVoiceLanguage::English))
    {
        return English;
    }
    if (const FOmegaLocalizedDialogue* Arabic = Line->Localizations.Find(EOmegaVoiceLanguage::Arabic))
    {
        return Arabic;
    }
    if (const FOmegaLocalizedDialogue* Turkish = Line->Localizations.Find(EOmegaVoiceLanguage::Turkish))
    {
        return Turkish;
    }
    return nullptr;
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
