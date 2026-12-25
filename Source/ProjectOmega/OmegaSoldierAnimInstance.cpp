#include "OmegaSoldierAnimInstance.h"\n#include "ProjectOmegaCharacter.h"

#include "GameFramework/Character.h"
#include "GameFramework/CharacterMovementComponent.h"

void UOmegaSoldierAnimInstance::NativeUpdateAnimation(float DeltaSeconds)
{
    Super::NativeUpdateAnimation(DeltaSeconds);

    ACharacter* Character = CachedCharacter.Get();
    if (!Character)
    {
        Character = Cast<ACharacter>(TryGetPawnOwner());
        CachedCharacter = Character;
    }

    if (!IsValid(Character))
    {
        GroundSpeed = 0.0f;
        Direction = 0.0f;
        bIsMoving = false;
        bIsInAir = false;
        bIsCrouched = false;
        bIsSprinting = false;
        bIsAiming = false;
        return;
    }

    const FVector Velocity = Character->GetVelocity();
    const FVector PlanarVelocity(Velocity.X, Velocity.Y, 0.0f);
    GroundSpeed = PlanarVelocity.Size();
    bIsMoving = GroundSpeed > 5.0f;
    bIsCrouched = Character->bIsCrouched;

    const UCharacterMovementComponent* Movement = Character->GetCharacterMovement();
    bIsInAir = Movement && Movement->IsFalling();
    const AProjectOmegaCharacter* OmegaCharacter = Cast<AProjectOmegaCharacter>(Character);\n    bIsSprinting = OmegaCharacter && OmegaCharacter->IsTouchSprinting();\n    bIsAiming = OmegaCharacter && OmegaCharacter->IsTouchAiming();

    const FRotator ActorYaw(0.0f, Character->GetActorRotation().Yaw, 0.0f);
    const FVector LocalVelocity = ActorYaw.UnrotateVector(PlanarVelocity);
    Direction = bIsMoving
        ? FMath::RadiansToDegrees(FMath::Atan2(LocalVelocity.Y, LocalVelocity.X))
        : 0.0f;
}
