#include "OmegaMobileHUDWidget.h"
#include "ProjectOmegaCharacter.h"
#include "Blueprint/WidgetTree.h"
#include "Components/Button.h"
#include "Components/CanvasPanel.h"
#include "Components/CanvasPanelSlot.h"
#include "Components/TextBlock.h"

void UOmegaMobileHUDWidget::NativeConstruct()
{
    Super::NativeConstruct();
    if (!WidgetTree) return;
    UCanvasPanel* Root = WidgetTree->ConstructWidget<UCanvasPanel>(UCanvasPanel::StaticClass(), TEXT("OmegaTouchRoot"));
    WidgetTree->RootWidget = Root;

    UButton* Fire = AddActionButton(TEXT("FireButton"), FText::FromString(TEXT("FIRE")), FVector2D(-24.0f, -110.0f));
    UButton* Reload = AddActionButton(TEXT("ReloadButton"), FText::FromString(TEXT("RELOAD")), FVector2D(-124.0f, -110.0f));
    UButton* JumpButton = AddActionButton(TEXT("JumpButton"), FText::FromString(TEXT("JUMP")), FVector2D(-24.0f, -188.0f));
    UButton* CrouchButton = AddActionButton(TEXT("CrouchButton"), FText::FromString(TEXT("CROUCH")), FVector2D(-124.0f, -188.0f));
    UButton* CameraButton = AddActionButton(TEXT("CameraButton"), FText::FromString(TEXT("CAM")), FVector2D(-224.0f, -110.0f));
    UButton* FollowButton = AddActionButton(TEXT("FollowButton"), FText::FromString(TEXT("FOLLOW")), FVector2D(-24.0f, -266.0f));
    UButton* HoldButton = AddActionButton(TEXT("HoldButton"), FText::FromString(TEXT("HOLD")), FVector2D(-124.0f, -266.0f));
    UButton* RegroupButton = AddActionButton(TEXT("RegroupButton"), FText::FromString(TEXT("REGROUP")), FVector2D(-224.0f, -188.0f));

    if (Fire) Fire->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressFire);
    if (Reload) Reload->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressReload);
    if (JumpButton) JumpButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressJump);
    if (CrouchButton) CrouchButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressCrouch);
    if (CameraButton) CameraButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressCamera);
    if (FollowButton) FollowButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressFollow);
    if (HoldButton) HoldButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressHold);
    if (RegroupButton) RegroupButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressRegroup);
}

UButton* UOmegaMobileHUDWidget::AddActionButton(const FName& WidgetName, const FText& Label, const FVector2D& Offset)
{
    if (!WidgetTree || !WidgetTree->RootWidget) return nullptr;
    UCanvasPanel* Root = Cast<UCanvasPanel>(WidgetTree->RootWidget);
    if (!Root) return nullptr;
    UButton* Button = WidgetTree->ConstructWidget<UButton>(UButton::StaticClass(), WidgetName);
    UTextBlock* Text = WidgetTree->ConstructWidget<UTextBlock>(UTextBlock::StaticClass());
    Text->SetText(Label);
    Text->SetColorAndOpacity(FSlateColor(FLinearColor::White));
    Text->SetJustification(ETextJustify::Center);
    Button->SetContent(Text);
    Button->SetBackgroundColor(FLinearColor(0.015f, 0.09f, 0.075f, 0.82f));
    UCanvasPanelSlot* Slot = Root->AddChildToCanvas(Button);
    Slot->SetAnchors(FAnchors(1.0f, 1.0f));
    Slot->SetAlignment(FVector2D(1.0f, 1.0f));
    Slot->SetPosition(Offset);
    Slot->SetSize(FVector2D(88.0f, 64.0f));
    return Button;
}

AProjectOmegaCharacter* UOmegaMobileHUDWidget::GetOmegaCharacter() const
{
    return Cast<AProjectOmegaCharacter>(GetOwningPlayerPawn());
}
void UOmegaMobileHUDWidget::PressFire() { if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchFire(); }
void UOmegaMobileHUDWidget::PressReload() { if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchReload(); }
void UOmegaMobileHUDWidget::PressJump() { if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchJump(); }
void UOmegaMobileHUDWidget::PressCrouch() { if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchCrouch(); }
void UOmegaMobileHUDWidget::PressCamera() { if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->ToggleCameraPerspective(); }
void UOmegaMobileHUDWidget::PressFollow() { if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchSquadOrder(0); }
void UOmegaMobileHUDWidget::PressHold() { if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchSquadOrder(1); }
void UOmegaMobileHUDWidget::PressRegroup() { if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchSquadOrder(2); }
