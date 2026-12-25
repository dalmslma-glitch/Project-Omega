#include "Omega2DAnimationStateComponent.h"

UOmega2DAnimationStateComponent::UOmega2DAnimationStateComponent()
{
    PrimaryComponentTick.bCanEverTick = false;
}

void UOmega2DAnimationStateComponent::SetPlanarVelocity(FVector2D Velocity)
{
    PlanarVelocity = Velocity;
    RefreshAnimationState();
}

void UOmega2DAnimationStateComponent::SetFacingVector(FVector2D Direction)
{
    if (!Direction.IsNearlyZero())
    {
        const float AngleRadians = FMath::Atan2(Direction.Y, Direction.X);
        const int32 Octant = FMath::RoundToInt(AngleRadians / (PI / 4.0f));
        const int32 WrappedOctant = (Octant % 8 + 8) % 8;
        CurrentFacing = static_cast<EOmega2DFacing>(WrappedOctant);
    }
}

void UOmega2DAnimationStateComponent::SetStance(EOmega2DStance NewStance)
{
    CurrentStance = NewStance;
    RefreshAnimationState();
}

void UOmega2DAnimationStateComponent::SetCombatAction(EOmega2DCombatAction NewAction)
{
    CurrentCombatAction = NewAction;
    RefreshAnimationState();
}

void UOmega2DAnimationStateComponent::RefreshAnimationState()
{
    // Action states take priority over locomotion; death is always dominant.
    switch (CurrentCombatAction)
    {
    case EOmega2DCombatAction::Dead:
        CurrentState = EOmega2DAnimationState::Dead;
        return;
    case EOmega2DCombatAction::Hit:
        CurrentState = EOmega2DAnimationState::Hit;
        return;
    case EOmega2DCombatAction::Reloading:
        CurrentState = EOmega2DAnimationState::Reload;
        return;
    case EOmega2DCombatAction::Firing:
        CurrentState = EOmega2DAnimationState::Fire;
        return;
    case EOmega2DCombatAction::Aiming:
        CurrentState = EOmega2DAnimationState::Aim;
        return;
    default:
        break;
    }

    switch (CurrentStance)
    {
    case EOmega2DStance::Prone:
        CurrentState = EOmega2DAnimationState::Prone;
        return;
    case EOmega2DStance::Crouching:
        CurrentState = EOmega2DAnimationState::Crouch;
        return;
    default:
        break;
    }

    const float SpeedSquared = PlanarVelocity.SizeSquared();
    if (SpeedSquared <= FMath::Square(MovementDeadZone))
    {
        CurrentState = EOmega2DAnimationState::Idle;
    }
    else if (FMath::Sqrt(SpeedSquared) >= RunSpeedThreshold)
    {
        CurrentState = EOmega2DAnimationState::Run;
    }
    else
    {
        CurrentState = EOmega2DAnimationState::Walk;
    }
}
