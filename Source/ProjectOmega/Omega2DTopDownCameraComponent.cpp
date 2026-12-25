#include "Omega2DTopDownCameraComponent.h"

#include "Camera/CameraComponent.h"
#include "GameFramework/Actor.h"
#include "GameFramework/Pawn.h"
#include "GameFramework/PlayerController.h"
#include "Components/SceneComponent.h"

UOmega2DTopDownCameraComponent::UOmega2DTopDownCameraComponent()
{
    PrimaryComponentTick.bCanEverTick = false;
}

void UOmega2DTopDownCameraComponent::BeginPlay()
{
    Super::BeginPlay();

    AActor* Owner = GetOwner();
    USceneComponent* Root = Owner ? Owner->GetRootComponent() : nullptr;
    if (!Owner || !Root || TopDownCamera)
    {
        return;
    }

    TopDownCamera = NewObject<UCameraComponent>(Owner, TEXT("Omega2DTopDownCamera"));
    if (!TopDownCamera)
    {
        return;
    }

    TopDownCamera->SetupAttachment(Root);
    TopDownCamera->SetRelativeLocation(FVector(0.0f, 0.0f, CameraHeight));
    // Unreal's camera looks along local +X; -90 pitch points it straight down -Z.
    TopDownCamera->SetRelativeRotation(FRotator(-90.0f, 0.0f, 0.0f));
    TopDownCamera->bUsePawnControlRotation = false;
    TopDownCamera->SetProjectionMode(ECameraProjectionMode::Orthographic);
    TopDownCamera->SetOrthoWidth(OrthographicWidth);
    TopDownCamera->bAutoActivate = false;
    TopDownCamera->RegisterComponent();
}

bool UOmega2DTopDownCameraComponent::ActivateTopDownView()
{
    if (!TopDownCamera || !GetOwner())
    {
        return false;
    }

    APawn* OwnerPawn = Cast<APawn>(GetOwner());
    APlayerController* PC = OwnerPawn ? Cast<APlayerController>(OwnerPawn->GetController()) : nullptr;
    if (!PC)
    {
        return false;
    }

    PC->SetViewTarget(GetOwner());
    TopDownCamera->Activate(true);
    return true;
}

void UOmega2DTopDownCameraComponent::DeactivateTopDownView()
{
    if (TopDownCamera)
    {
        TopDownCamera->Deactivate();
    }
}
