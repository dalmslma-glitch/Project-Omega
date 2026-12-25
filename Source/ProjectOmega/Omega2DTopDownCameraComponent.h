#pragma once

#include "CoreMinimal.h"
#include "Components/ActorComponent.h"
#include "Omega2DTopDownCameraComponent.generated.h"

class UCameraComponent;

/**
 * Optional orthographic camera adapter for the approved direct top-down 2D view.
 * Add only to a dedicated 2D pawn after its XY movement/collision plane is ready.
 * It does not replace or modify the legacy third-person player camera.
 */
UCLASS(ClassGroup=(Omega), BlueprintType, Blueprintable, meta=(BlueprintSpawnableComponent))
class PROJECTOMEGA_API UOmega2DTopDownCameraComponent : public UActorComponent
{
    GENERATED_BODY()

public:
    UOmega2DTopDownCameraComponent();

    virtual void BeginPlay() override;

    /** Activates this camera and makes its owner the local player's view target. */
    UFUNCTION(BlueprintCallable, Category="Omega|2D|Camera")
    bool ActivateTopDownView();

    /** Deactivates this camera. The caller should select another view target if needed. */
    UFUNCTION(BlueprintCallable, Category="Omega|2D|Camera")
    void DeactivateTopDownView();

    UFUNCTION(BlueprintPure, Category="Omega|2D|Camera")
    UCameraComponent* GetTopDownCamera() const { return TopDownCamera; }

protected:
    /** Height above the XY gameplay plane, in Unreal centimeters. */
    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D|Camera", meta=(ClampMin="100.0"))
    float CameraHeight = 1800.0f;

    /** Horizontal world-space width visible through the orthographic camera. */
    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D|Camera", meta=(ClampMin="100.0"))
    float OrthographicWidth = 2400.0f;

private:
    UPROPERTY(Transient)
    TObjectPtr<UCameraComponent> TopDownCamera;
};
