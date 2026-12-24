#include "OmegaCharacterAnimInstance.h"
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
        return;
    }

    const FVector Velocity = Character->GetVelocity();
    const FVector HorizontalVelocity(Velocity.X, Velocity.Y, 0.0f);
    GroundSpeed = HorizontalVelocity.Size();
    Direction = UKismetAnimationLibrary::CalculateDirection(Velocity, Character->GetActorRotation());

    if (const UCharacterMovementComponent* Movement = Character->GetCharacterMovement())
    {
        bIsInAir = Movement->IsFalling();
        bIsCrouched = Character->bIsCrouched;
        bIsAccelerating = !Movement->GetCurrentAcceleration().IsNearlyZero();
    }
}
