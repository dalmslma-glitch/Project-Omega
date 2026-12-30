#include "OmegaMobilePlayerController.h"
#include "OmegaMobileHUDWidget.h"
#include "OmegaSquadManager.h"
#include "Engine/World.h"
#include "EngineUtils.h"

void AOmegaMobilePlayerController::BeginPlay()
{
    Super::BeginPlay();
#if PLATFORM_ANDROID
    bEnableTouchEvents = true;
    bEnableClickEvents = true;
    bShowMouseCursor = false;

    // Keep gameplay input active while the touch HUD receives UI interaction.
    FInputModeGameAndUI InputMode;
    SetInputMode(InputMode);

    bool bHasSquadManager = false;
    for (TActorIterator<AOmegaSquadManager> It(GetWorld()); It; ++It)
    {
        if (IsValid(*It))
        {
            bHasSquadManager = true;
            break;
        }
    }
    if (!bHasSquadManager && GetWorld())
    {
        GetWorld()->SpawnActor<AOmegaSquadManager>();
    }

    MobileHUDWidget = CreateWidget<UOmegaMobileHUDWidget>(this, UOmegaMobileHUDWidget::StaticClass());
    if (MobileHUDWidget) MobileHUDWidget->AddToViewport(100);
#endif
}
