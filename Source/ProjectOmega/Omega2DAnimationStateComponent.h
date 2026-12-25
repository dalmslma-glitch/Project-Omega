#pragma once

#include "CoreMinimal.h"
#include "Components/ActorComponent.h"
#include "Omega2DAnimationStateComponent.generated.h"

/** Presentation-neutral movement states for the realistic 2D sprite pipeline. */
UENUM(BlueprintType)
enum class EOmega2DAnimationState : uint8
{
    Idle,
    Walk,
    Run,
    Crouch,
    Prone,
    Aim,
    Fire,
    Reload,
    Hit,
    Dead
};

/** Eight-way facing in the 2D gameplay plane (X = right, Y = up). */
UENUM(BlueprintType)
enum class EOmega2DFacing : uint8
{
    East,
    NorthEast,
    North,
    NorthWest,
    West,
    SouthWest,
    South,
    SouthEast
};

UENUM(BlueprintType)
enum class EOmega2DStance : uint8
{
    Standing,
    Crouching,
    Prone
};

UENUM(BlueprintType)
enum class EOmega2DCombatAction : uint8
{
    None,
    Aiming,
    Firing,
    Reloading,
    Hit,
    Dead
};

/**
 * Computes a stable 2D animation state and facing direction without depending
 * on Paper2D or changing the existing 3D character/squad classes.
 *
 * A future Paper2D renderer can read the state/facing pair and select the
 * corresponding directional flipbook or layered sprite animation.
 */
UCLASS(ClassGroup=(Omega), BlueprintType, Blueprintable, meta=(BlueprintSpawnableComponent))
class PROJECTOMEGA_API UOmega2DAnimationStateComponent : public UActorComponent
{
    GENERATED_BODY()

public:
    UOmega2DAnimationStateComponent();

    UFUNCTION(BlueprintCallable, Category="Omega|2D Animation")
    void SetPlanarVelocity(FVector2D Velocity);

    UFUNCTION(BlueprintCallable, Category="Omega|2D Animation")
    void SetFacingVector(FVector2D Direction);

    UFUNCTION(BlueprintCallable, Category="Omega|2D Animation")
    void SetStance(EOmega2DStance NewStance);

    UFUNCTION(BlueprintCallable, Category="Omega|2D Animation")
    void SetCombatAction(EOmega2DCombatAction NewAction);

    UFUNCTION(BlueprintPure, Category="Omega|2D Animation")
    EOmega2DAnimationState GetAnimationState() const { return CurrentState; }

    UFUNCTION(BlueprintPure, Category="Omega|2D Animation")
    EOmega2DFacing GetFacingDirection() const { return CurrentFacing; }

    UFUNCTION(BlueprintPure, Category="Omega|2D Animation")
    FVector2D GetPlanarVelocity() const { return PlanarVelocity; }

    UFUNCTION(BlueprintPure, Category="Omega|2D Animation")
    bool IsMoving() const { return PlanarVelocity.SizeSquared() > FMath::Square(MovementDeadZone); }

protected:
    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D Animation", meta=(ClampMin="0.0"))
    float MovementDeadZone = 5.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D Animation", meta=(ClampMin="1.0"))
    float RunSpeedThreshold = 360.0f;

private:
    void RefreshAnimationState();

    UPROPERTY(VisibleInstanceOnly, BlueprintReadOnly, Category="Omega|2D Animation", meta=(AllowPrivateAccess="true"))
    EOmega2DAnimationState CurrentState = EOmega2DAnimationState::Idle;

    UPROPERTY(VisibleInstanceOnly, BlueprintReadOnly, Category="Omega|2D Animation", meta=(AllowPrivateAccess="true"))
    EOmega2DFacing CurrentFacing = EOmega2DFacing::South;

    UPROPERTY(VisibleInstanceOnly, BlueprintReadOnly, Category="Omega|2D Animation", meta=(AllowPrivateAccess="true"))
    EOmega2DStance CurrentStance = EOmega2DStance::Standing;

    UPROPERTY(VisibleInstanceOnly, BlueprintReadOnly, Category="Omega|2D Animation", meta=(AllowPrivateAccess="true"))
    EOmega2DCombatAction CurrentCombatAction = EOmega2DCombatAction::None;

    FVector2D PlanarVelocity = FVector2D::ZeroVector;
};
