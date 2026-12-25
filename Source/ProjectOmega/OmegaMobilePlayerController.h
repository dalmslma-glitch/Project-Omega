#pragma once
#include "CoreMinimal.h"
#include "GameFramework/PlayerController.h"
#include "OmegaMobilePlayerController.generated.h"
class UOmegaMobileHUDWidget;
UCLASS()
class PROJECTOMEGA_API AOmegaMobilePlayerController : public APlayerController
{
    GENERATED_BODY()
protected:
    virtual void BeginPlay() override;
private:
    UPROPERTY()
    TObjectPtr<UOmegaMobileHUDWidget> MobileHUDWidget;
};
