#include "OmegaCharacterAnimInstance.h"
#include "OmegaSquadCharacter.h"
#include "GameFramework/Character.h"
#include "GameFramework/CharacterMovementComponent.h"
#include "KismetAnimationLibrary.h"

void UOmegaCharacterAnimInstance::NativeUpdateAnimation(float DeltaSeconds)
{
    Super::NativeUpdateAnimation(DeltaSeconds);

    ACharacter* Character = Cast<ACharacter>(TryGetPawnOwner());
    if (!Character)
    {
        GroundSpeed = 0.0f;
        Direction = 0.0f;
        bIsInAir = false;
        bIsCrouched = false;
        bIsAccelerating = false;
        bIsMoving = false;
        bIsSquadCharacter = false;
        SquadRole = 0;
        bWantsRun = false;
        bSquadCrouchMode = false;
        bSquadProneMode = false;
        bSquadSniperAiming = false;
        bSquadSniperFiring = false;
        bSquadSniperReloading = false;
        return;
    }

    const FVector Velocity = Character->GetVelocity();
    const FVector HorizontalVelocity(Velocity.X, Velocity.Y, 0.0f);
    GroundSpeed = HorizontalVelocity.Size();
    bIsMoving = GroundSpeed > 3.0f;
    Direction = UKismetAnimationLibrary::CalculateDirection(Velocity, Character->GetActorRotation());

    if (const AOmegaSquadCharacter* SquadCharacter = Cast<AOmegaSquadCharacter>(Character))
    {
        bIsSquadCharacter = true;
        SquadRole = static_cast<uint8>(SquadCharacter->GetSquadRole());
        bWantsRun = SquadCharacter->IsSquadRunMode();
        bSquadCrouchMode = SquadCharacter->IsSquadCrouchMode();
        bSquadProneMode = SquadCharacter->IsSquadProneMode();
        bSquadSniperAiming = SquadCharacter->bSquadSniperAiming;
        bSquadSniperFiring = SquadCharacter->bSquadSniperFiring;
        bSquadSniperReloading = SquadCharacter->bSquadSniperReloading;
    }
    else
    {
        bIsSquadCharacter = false;
        SquadRole = 0;
        bWantsRun = false;
        bSquadCrouchMode = false;
        bSquadProneMode = false;
        bSquadSniperAiming = false;
        bSquadSniperFiring = false;
        bSquadSniperReloading = false;
    }

    if (const UCharacterMovementComponent* Movement = Character->GetCharacterMovement())
    {
        bIsInAir = Movement->IsFalling();
        bIsCrouched = Character->bIsCrouched;
        bIsAccelerating = !Movement->GetCurrentAcceleration().IsNearlyZero();
    }
}
