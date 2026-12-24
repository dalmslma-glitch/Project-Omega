#include "OmegaSquadCharacter.h"

#include "OmegaCharacterAppearanceComponent.h"
#include "OmegaCharacterAppearanceProfile.h"
#include "Animation/AnimInstance.h"
#include "OmegaSquadAIController.h"
#include "GameFramework/CharacterMovementComponent.h"

AOmegaSquadCharacter::AOmegaSquadCharacter()
{
    PrimaryActorTick.bCanEverTick = false;
    AIControllerClass = AOmegaSquadAIController::StaticClass();
    AutoPossessAI = EAutoPossessAI::PlacedInWorldOrSpawned;
    UCharacterMovementComponent* Movement = GetCharacterMovement();
    Movement->MaxWalkSpeed = SquadWalkSpeed;
    Movement->GetNavAgentPropertiesRef().bCanCrouch = true;
    Movement->MaxAcceleration = 1200.0f;
    Movement->BrakingDecelerationWalking = 1400.0f;
    Movement->GroundFriction = 7.0f;
    Movement->bOrientRotationToMovement = true;
    Movement->bUseRVOAvoidance = bEnableSquadRVOAvoidance;
    Movement->AvoidanceConsiderationRadius = SquadAvoidanceRadius;
    Movement->AvoidanceWeight = SquadAvoidanceWeight;
    Movement->RotationRate = FRotator(0.0f, 540.0f, 0.0f);
    bUseControllerRotationYaw = false;

    AppearanceComponent = CreateDefaultSubobject<UOmegaCharacterAppearanceComponent>(TEXT("OmegaAppearance"));
}

void AOmegaSquadCharacter::PostInitializeComponents()
{
    Super::PostInitializeComponents();
    if (SquadRoleType == EOmegaSquadRole::Rifleman)
    {
        const FString LegacyRole = SquadRole.ToString();
        if (LegacyRole.Equals(TEXT("Medic"), ESearchCase::IgnoreCase)) SquadRoleType = EOmegaSquadRole::Medic;
        else if (LegacyRole.Equals(TEXT("Sniper"), ESearchCase::IgnoreCase)) SquadRoleType = EOmegaSquadRole::Sniper;
        else if (LegacyRole.Equals(TEXT("Support"), ESearchCase::IgnoreCase)) SquadRoleType = EOmegaSquadRole::Support;
    }
    SetSquadRole(SquadRoleType);
    SetSquadAvoidanceEnabled(bEnableSquadRVOAvoidance);
    SetSquadRunMode(bSquadRunMode);
}

bool AOmegaSquadCharacter::ApplyAppearanceProfile(UOmegaCharacterAppearanceProfile* Profile)
{
    return IsValid(AppearanceComponent) && AppearanceComponent->ApplyAppearance(Profile);
}

bool AOmegaSquadCharacter::ApplyDefaultAppearanceProfile()
{
    return ApplyAppearanceProfile(DefaultAppearanceProfile);
}

bool AOmegaSquadCharacter::ApplySquadAnimationProfile(UOmegaSquadAnimationProfile* Profile)
{
    if (!IsValid(Profile) || !Profile->HasRequiredLocomotionClips() || !GetMesh())
    {
        return false;
    }

    GetMesh()->SetAnimationMode(EAnimationMode::AnimationBlueprint);
    GetMesh()->SetAnimInstanceClass(Profile->AnimationBlueprintClass);
    return GetMesh()->GetAnimClass() == Profile->AnimationBlueprintClass;
}

bool AOmegaSquadCharacter::ApplyDefaultSquadAnimationProfile()
{
    return ApplySquadAnimationProfile(DefaultSquadAnimationProfile);
}

void AOmegaSquadCharacter::SetSquadRole(EOmegaSquadRole NewRole)
{
    SquadRoleType = NewRole;
    switch (NewRole)
    {
    case EOmegaSquadRole::Medic: SquadRole = TEXT("Medic"); break;
    case EOmegaSquadRole::Sniper: SquadRole = TEXT("Sniper"); break;
    case EOmegaSquadRole::Support: SquadRole = TEXT("Support"); break;
    case EOmegaSquadRole::Rifleman:
    default: SquadRole = TEXT("Rifleman"); break;
    }

    const float RoleSpeedScale = GetRoleMoveSpeedScale();
    if (UCharacterMovementComponent* Movement = GetCharacterMovement())
    {
        const float BaseSpeed = bSquadCrouchMode ? SquadCrouchSpeed
            : (bSquadRunMode ? SquadRunSpeed : SquadWalkSpeed);
        Movement->MaxWalkSpeed = BaseSpeed * RoleSpeedScale;
    }
}

float AOmegaSquadCharacter::GetRoleMoveSpeedScale() const
{
    switch (SquadRoleType)
    {
    case EOmegaSquadRole::Sniper: return 0.90f;
    case EOmegaSquadRole::Support: return 0.95f;
    case EOmegaSquadRole::Medic:
    case EOmegaSquadRole::Rifleman:
    default: return 1.0f;
    }
}

float AOmegaSquadCharacter::GetRoleFormationDepthScale() const
{
    switch (SquadRoleType)
    {
    case EOmegaSquadRole::Medic: return 0.78f;
    case EOmegaSquadRole::Sniper: return 1.30f;
    case EOmegaSquadRole::Support: return 1.05f;
    case EOmegaSquadRole::Rifleman:
    default: return 1.0f;
    }
}

float AOmegaSquadCharacter::GetRoleFormationLateralScale() const
{
    switch (SquadRoleType)
    {
    case EOmegaSquadRole::Medic: return 0.85f;
    case EOmegaSquadRole::Sniper: return 1.20f;
    case EOmegaSquadRole::Support: return 1.10f;
    case EOmegaSquadRole::Rifleman:
    default: return 1.0f;
    }
}

void AOmegaSquadCharacter::SetSquadAvoidanceEnabled(bool bEnabled)
{
    bEnableSquadRVOAvoidance = bEnabled;
    if (UCharacterMovementComponent* Movement = GetCharacterMovement())
    {
        Movement->bUseRVOAvoidance = bEnabled;
        Movement->AvoidanceConsiderationRadius = FMath::Max(100.0f, SquadAvoidanceRadius);
        Movement->AvoidanceWeight = FMath::Clamp(SquadAvoidanceWeight, 0.0f, 1.0f);
    }
}

void AOmegaSquadCharacter::SetSquadRunMode(bool bShouldRun)
{
    bSquadRunMode = bShouldRun && !bSquadCrouchMode;
    if (UCharacterMovementComponent* Movement = GetCharacterMovement())
    {
        Movement->MaxWalkSpeed = (bSquadCrouchMode ? SquadCrouchSpeed : (bSquadRunMode ? SquadRunSpeed : SquadWalkSpeed)) * GetRoleMoveSpeedScale();
    }
}

float AOmegaSquadCharacter::GetSquadPlanarSpeed() const
{
    const FVector Velocity = GetVelocity();
    return FVector(Velocity.X, Velocity.Y, 0.0f).Size();
}

bool AOmegaSquadCharacter::SetSquadCrouchMode(bool bShouldCrouch)
{
    UCharacterMovementComponent* Movement = GetCharacterMovement();
    if (!Movement || !Movement->GetNavAgentPropertiesRef().bCanCrouch)
    {
        return false;
    }

    if (bShouldCrouch)
    {
        bSquadRunMode = false;
        Movement->MaxWalkSpeed = SquadCrouchSpeed * GetRoleMoveSpeedScale();
        Crouch(false);
        bSquadCrouchMode = bIsCrouched;
        return bSquadCrouchMode;
    }

    UnCrouch(false);
    bSquadCrouchMode = bIsCrouched;
    Movement->MaxWalkSpeed = (bSquadCrouchMode ? SquadCrouchSpeed : (bSquadRunMode ? SquadRunSpeed : SquadWalkSpeed)) * GetRoleMoveSpeedScale();
    return !bSquadCrouchMode;
}
