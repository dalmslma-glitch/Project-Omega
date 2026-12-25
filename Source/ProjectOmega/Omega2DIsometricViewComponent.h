#pragma once

#include "CoreMinimal.h"
#include "Components/ActorComponent.h"
#include "Omega2DIsometricViewComponent.generated.h"

class UCameraComponent;
class USpringArmComponent;

/**
 * Optional isometric 2D presentation adapter.
 * It configures an orthographic camera and maps screen-relative movement input
 * onto the ground plane. It does not replace or modify the current player.
 */
UCLASS(ClassGroup=(Omega), BlueprintType, Blueprintable, meta=(BlueprintSpawnableComponent))
class PROJECTOMEGA_API UOmega2DIsometricViewComponent : public UActorComponent
{
    GENERATED_BODY()

public:
    UOmega2DIsometricViewComponent();

    /** Configure an existing camera boom/camera pair for a fixed isometric view. */
    UFUNCTION(BlueprintCallable, Category="Omega|2D|Camera")
    bool ConfigureIsometricCamera(USpringArmComponent* CameraBoom, UCameraComponent* Camera);

    /** Convert forward/right screen input into a normalized world-ground direction. */
    UFUNCTION(BlueprintPure, Category="Omega|2D|Camera")
    FVector GetGroundMoveDirection(FVector2D ScreenInput, FRotator ViewRotation) const;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D|Camera", meta=(ClampMin="10.0", ClampMax="85.0"))
    float CameraPitch = 55.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D|Camera", meta=(ClampMin="-180.0", ClampMax="180.0"))
    float CameraYaw = -45.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D|Camera", meta=(ClampMin="300.0", ClampMax="3000.0"))
    float CameraArmLength = 1400.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D|Camera", meta=(ClampMin="500.0", ClampMax="10000.0"))
    float OrthographicWidth = 2400.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D|Camera")
    bool bEnableCameraLag = true;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D|Camera", meta=(ClampMin="0.1", ClampMax="30.0"))
    float CameraLagSpeed = 8.0f;
};
