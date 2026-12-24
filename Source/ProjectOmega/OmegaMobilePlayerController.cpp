#include "OmegaMobilePlayerController.h"
#include "OmegaMobileHUDWidget.h"
void AOmegaMobilePlayerController::BeginPlay()
{
    Super::BeginPlay();
#if PLATFORM_ANDROID
    bEnableTouchEvents = true;
    bEnableClickEvents = true;
    bShowMouseCursor = false;
    MobileHUDWidget = CreateWidget<UOmegaMobileHUDWidget>(this, UOmegaMobileHUDWidget::StaticClass());
    if (MobileHUDWidget) MobileHUDWidget->AddToViewport(100);
#endif
}
