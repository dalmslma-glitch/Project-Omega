#pragma once
#include "CoreMinimal.h"
#include "Blueprint/UserWidget.h"
#include "OmegaMobileHUDWidget.generated.h"
class UButton;
class AProjectOmegaCharacter;
UCLASS()
class PROJECTOMEGA_API UOmegaMobileHUDWidget : public UUserWidget
{
    GENERATED_BODY()
protected:
    virtual void NativeConstruct() override;
private:
    UButton* AddActionButton(const FName& WidgetName, const FText& Label, const FVector2D& BottomRightOffset);
    AProjectOmegaCharacter* GetOmegaCharacter() const;
    UFUNCTION() void PressFire();
    UFUNCTION() void PressReload();
    UFUNCTION() void PressJump();
    UFUNCTION() void PressCrouch();
    UFUNCTION() void PressCamera();
    UFUNCTION() void PressFollow();
    UFUNCTION() void PressHold();
    UFUNCTION() void PressRegroup();
};
