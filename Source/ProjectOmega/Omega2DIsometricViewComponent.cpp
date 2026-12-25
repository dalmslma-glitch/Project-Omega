#include "Omega2DIsometricViewComponent.h"

#include "Camera/CameraComponent.h"
#include "GameFramework/SpringArmComponent.h"

UOmega2DIsometricViewComponent::UOmega2DIsometricViewComponent()
{
    PrimaryComponentTick.bCanEverTick = false;
}

bool UOmega2DIsometricViewComponent::ConfigureIsometricCamera(
    USpringArmComponent* CameraBoom,
    UCameraComponent* Camera)
{
    if (!IsValid(CameraBoom) || !IsValid(Camera))
    {
        return false;
    }

    CameraBoom->bUsePawnControlRotation = false;
    CameraBoom->bInheritPitch = false;
    CameraBoom->bInheritYaw = false;
    CameraBoom->bInheritRoll = false;
    CameraBoom->bEnableCameraLag = bEnableCameraLag;
    CameraBoom->CameraLagSpeed = FMath::Max(0.1f, CameraLagSpeed);
    CameraBoom->TargetArmLength = FMath::Max(300.0f, CameraArmLength);
    CameraBoom->SetRelativeRotation(FRotator(-FMath::Abs(CameraPitch), CameraYaw, 0.0f));

    Camera->bUsePawnControlRotation = false;
    Camera->SetProjectionMode(ECameraProjectionMode::Orthographic);
    Camera->SetOrthoWidth(FMath::Max(500.0f, OrthographicWidth));
    return true;
}

FVector UOmega2DIsometricViewComponent::GetGroundMoveDirection(
    FVector2D ScreenInput,
    FRotator ViewRotation) const
{
    const FVector2D ClampedInput = ScreenInput.GetClampedToMaxSize(1.0f);
    if (ClampedInput.IsNearlyZero())
    {
        return FVector::ZeroVector;
    }

    // Use yaw only: movement remains on the gameplay plane despite camera pitch.
    const FRotator GroundRotation(0.0f, ViewRotation.Yaw, 0.0f);
    const FVector Forward = FRotationMatrix(GroundRotation).GetUnitAxis(EAxis::X);
    const FVector Right = FRotationMatrix(GroundRotation).GetUnitAxis(EAxis::Y);
    return (Forward * ClampedInput.X + Right * ClampedInput.Y).GetSafeNormal();
}
