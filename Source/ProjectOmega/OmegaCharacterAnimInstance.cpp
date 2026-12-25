#include "OmegaCharacterAnimInstance.h"
#include "OmegaSquadCharacter.h"
#include "ProjectOmegaCharacter.h"
#include "OmegaCombatComponent.h"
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
        bIsSprinting = false;
        VerticalSpeed = 0.0f;
        AimPitch = 0.0f;
        AimYaw = 0.0f;
        bIsMoving = false;
        bIsSquadCharacter = false;
        SquadRole = 0;
        bWantsRun = false;
        bSquadCrouchMode = false;
        bSquadProneMode = false;
        bIsProne = false;
        bSquadSniperAiming = false;
        bSquadSniperFiring = false;
        bSquadSniperReloading = false;
        bIsWeaponAiming = false;
        bIsWeaponFiring = false;
        bIsWeaponReloading = false;
        bIsFirstPerson = false;
        return;
    }

    const FVector Velocity = Character->GetVelocity();
    const FVector HorizontalVelocity(Velocity.X, Velocity.Y, 0.0f);
    GroundSpeed = HorizontalVelocity.Size();
    bIsMoving = GroundSpeed > 3.0f;
    VerticalSpeed = Velocity.Z;
    Direction = UKismetAnimationLibrary::CalculateDirection(Velocity, Character->GetActorRotation());

    const FRotator AimDelta = (Character->GetBaseAimRotation() - Character->GetActorRotation()).GetNormalized();
    AimPitch = FMath::Clamp(AimDelta.Pitch, -89.0f, 89.0f);
    AimYaw = FMath::Clamp(AimDelta.Yaw, -90.0f, 90.0f);

    bIsWeaponReloading = false;
    if (const AProjectOmegaCharacter* PlayerCharacter = Cast<AProjectOmegaCharacter>(Character))
    {
        bIsSprinting = PlayerCharacter->IsTouchSprinting() && bIsMoving && !Character->bIsCrouched;
        bWantsRun = PlayerCharacter->IsTouchSprinting();
        bIsWeaponAiming = PlayerCharacter->IsTouchAiming();
        bIsWeaponFiring = PlayerCharacter->IsTouchFiring();
        bIsFirstPerson = PlayerCharacter->IsFirstPerson();
        if (const UOmegaCombatComponent* Combat = PlayerCharacter->FindComponentByClass<UOmegaCombatComponent>())
        {
            bIsWeaponReloading = Combat->IsReloading();
        }
    }
    else
    {
        bIsFirstPerson = false;
    }

    if (const AOmegaSquadCharacter* SquadCharacter = Cast<AOmegaSquadCharacter>(Character))
    {
        bIsSquadCharacter = true;
        SquadRole = static_cast<uint8>(SquadCharacter->GetSquadRole());
        bWantsRun = SquadCharacter->IsSquadRunMode();
        bSquadCrouchMode = SquadCharacter->IsSquadCrouchMode();
        bSquadProneMode = SquadCharacter->IsSquadProneMode();
        bIsProne = bSquadProneMode;
        bSquadSniperAiming = SquadCharacter->bSquadSniperAiming;
        bSquadSniperFiring = SquadCharacter->bSquadSniperFiring;
        bSquadSniperReloading = SquadCharacter->bSquadSniperReloading;
        bIsWeaponAiming = SquadCharacter->bSquadWeaponAiming;
        bIsWeaponFiring = SquadCharacter->bSquadWeaponFiring;
        bIsWeaponReloading = SquadCharacter->bSquadWeaponReloading;
    }
    else
    {
        bIsSquadCharacter = false;
        SquadRole = 0;
        bSquadCrouchMode = false;
        bSquadProneMode = false;
        bIsProne = false;
        bSquadSniperAiming = false;
        bSquadSniperFiring = false;
        bSquadSniperReloading = false;
        if (!Cast<AProjectOmegaCharacter>(Character))
        {
            bWantsRun = false;
            bIsWeaponAiming = false;
            bIsWeaponFiring = false;
            bIsWeaponReloading = false;
        }
    }

    if (bIsSquadCharacter)
    {
        bIsSprinting = bWantsRun && bIsMoving && !bSquadCrouchMode && !bSquadProneMode;
    }
    else if (!Cast<AProjectOmegaCharacter>(Character))
    {
        bIsSprinting = false;
    }

    if (const UCharacterMovementComponent* Movement = Character->GetCharacterMovement())
    {
        bIsInAir = Movement->IsFalling();
        bIsCrouched = Character->bIsCrouched;
        bIsAccelerating = !Movement->GetCurrentAcceleration().IsNearlyZero();
    }
}
