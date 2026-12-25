#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Pawn.h"
#include "OmegaTopDown2DPawn.generated.h"

class USphereComponent;
class UFloatingPawnMovement;
class UOmega2DAnimationStateComponent;
class UOmega2DTopDownCameraComponent;

/**
 * Isolated playable-pawn foundation for the realistic 2D direct top-down mode.
 * Uses the world XY plane and intentionally does not replace AProjectOmegaCharacter.
 */
UCLASS()
class PROJECTOMEGA_API AOmegaTopDown2DPawn : public APawn
{
    GENERATED_BODY()

public:
    AOmegaTopDown2DPawn();

    virtual void BeginPlay() override;
    virtual void Tick(float DeltaSeconds) override;
    virtual void SetupPlayerInputComponent(UInputComponent* PlayerInputComponent) override;
    virtual void PawnClientRestart() override;

    UFUNCTION(BlueprintCallable, Category="Omega|2D|Movement")
    void TouchMoveTopDown(float Forward, float Right);

    UFUNCTION(BlueprintCallable, Category="Omega|2D|Aim")
    void SetTopDownAimDirection(FVector2D Direction);

    UFUNCTION(BlueprintCallable, Category="Omega|2D|Camera")
    bool ActivateTopDownCamera();

    UFUNCTION(BlueprintPure, Category="Omega|2D")
    UOmega2DAnimationStateComponent* Get2DAnimationState() const { return AnimationState; }

protected:
    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|2D")
    TObjectPtr<USphereComponent> CollisionRoot;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|2D")
    TObjectPtr<UFloatingPawnMovement> MovementComponent;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|2D")
    TObjectPtr<UOmega2DAnimationStateComponent> AnimationState;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|2D")
    TObjectPtr<UOmega2DTopDownCameraComponent> TopDownCamera;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D|Movement", meta=(ClampMin="1.0"))
    float TopDownMaxSpeed = 520.0f;

private:
    void MoveForward(float Value);
    void MoveRight(float Value);

    FVector2D LastMoveInput = FVector2D::ZeroVector;
    bool bHasAimDirection = false;
};
