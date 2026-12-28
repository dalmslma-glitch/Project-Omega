#include "OmegaSquadCharacter.h"

#include "OmegaCharacterAppearanceComponent.h"
#include "OmegaCharacterAppearanceProfile.h"
#include "OmegaHealthComponent.h"
#include "Animation/AnimInstance.h"
#include "OmegaSquadAIController.h"
#include "GameFramework/CharacterMovementComponent.h"
#include "Components/CapsuleComponent.h"
#include "Components/SkeletalMeshComponent.h"
#include "Engine/World.h"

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
    HealthComponent = CreateDefaultSubobject<UOmegaHealthComponent>(TEXT("OmegaHealth"));
}

void AOmegaSquadCharacter::BeginPlay()
{
    Super::BeginPlay();
    if (HealthComponent)
    {
        HealthComponent->OnHealthDepleted.AddUniqueDynamic(this, &AOmegaSquadCharacter::HandleSquadHealthDepleted);
        HealthComponent->OnRevived.AddUniqueDynamic(this, &AOmegaSquadCharacter::HandleSquadRevived);
    }
}

void AOmegaSquadCharacter::HandleSquadHealthDepleted()
{
    if (UCharacterMovementComponent* Movement = GetCharacterMovement())
    {
        Movement->DisableMovement();
    }
    if (AOmegaSquadAIController* SquadController = Cast<AOmegaSquadAIController>(GetController()))
    {
        SquadController->StopMovement();
    }
}

void AOmegaSquadCharacter::HandleSquadRevived()
{
    if (UCharacterMovementComponent* Movement = GetCharacterMovement())
    {
        Movement->SetMovementMode(MOVE_Walking);
    }
    if (AOmegaSquadAIController* SquadController = Cast<AOmegaSquadAIController>(GetController()))
    {
        SquadController->SetSquadOrder(SquadController->GetSquadOrder(), SquadController->GetSquadLeader());
    }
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
    if (const UCapsuleComponent* Capsule = GetCapsuleComponent())
    {
        StandingCapsuleHalfHeight = Capsule->GetUnscaledCapsuleHalfHeight();
    }
    if (const USkeletalMeshComponent* CharacterMesh = GetMesh())
    {
        StandingMeshRelativeLocation = CharacterMesh->GetRelativeLocation();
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

void AOmegaSquadCharacter::SetSquadWeaponAiming(bool bAiming)
{
    bSquadWeaponAiming = bAiming && !bSquadWeaponReloading;
}

void AOmegaSquadCharacter::SetSquadWeaponFiring(bool bFiring)
{
    bSquadWeaponFiring = bFiring && !bSquadWeaponReloading;
}

void AOmegaSquadCharacter::SetSquadWeaponReloading(bool bReloading)
{
    bSquadWeaponReloading = bReloading;
    if (bReloading)
    {
        bSquadWeaponAiming = false;
        bSquadWeaponFiring = false;
    }
}

void AOmegaSquadCharacter::SetSquadSniperAiming(bool bAiming)
{
    bSquadSniperAiming = bAiming;
    SetSquadWeaponAiming(bAiming);
}

void AOmegaSquadCharacter::SetSquadSniperFiring(bool bFiring)
{
    bSquadSniperFiring = bFiring;
    SetSquadWeaponFiring(bFiring);
}

void AOmegaSquadCharacter::SetSquadSniperReloading(bool bReloading)
{
    bSquadSniperReloading = bReloading;
    SetSquadWeaponReloading(bReloading);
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
        const float BaseSpeed = bSquadProneMode ? SquadProneSpeed
            : (bSquadCrouchMode ? SquadCrouchSpeed
                : (bSquadRunMode ? SquadRunSpeed : SquadWalkSpeed));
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
    bSquadRunMode = bShouldRun && !bSquadCrouchMode && !bSquadProneMode;
    if (UCharacterMovementComponent* Movement = GetCharacterMovement())
    {
        const float BaseSpeed = bSquadProneMode ? SquadProneSpeed
            : (bSquadCrouchMode ? SquadCrouchSpeed : (bSquadRunMode ? SquadRunSpeed : SquadWalkSpeed));
        Movement->MaxWalkSpeed = BaseSpeed * GetRoleMoveSpeedScale();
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

    if (bSquadProneMode && !SetSquadProneMode(false))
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

bool AOmegaSquadCharacter::SetSquadProneMode(bool bShouldProne)
{
    UCapsuleComponent* Capsule = GetCapsuleComponent();
    UCharacterMovementComponent* Movement = GetCharacterMovement();
    USkeletalMeshComponent* CharacterMesh = GetMesh();
    if (!Capsule || !Movement || !CharacterMesh || StandingCapsuleHalfHeight <= 0.0f)
    {
        return false;
    }

    if (bShouldProne)
    {
        if (bSquadProneMode)
        {
            return true;
        }
        if (Movement->IsFalling())
        {
            return false;
        }
        if (bIsCrouched)
        {
            UnCrouch(false);
            if (bIsCrouched)
            {
                return false;
            }
        }

        const float Radius = Capsule->GetUnscaledCapsuleRadius();
        const float CurrentHalfHeight = Capsule->GetUnscaledCapsuleHalfHeight();
        const float ProneHalfHeight = FMath::Max(Radius + 2.0f, StandingCapsuleHalfHeight * 0.52f);
        const float LowerBy = CurrentHalfHeight - ProneHalfHeight;
        if (LowerBy <= KINDA_SMALL_NUMBER)
        {
            return false;
        }

        const FVector OriginalLocation = GetActorLocation();
        Capsule->SetCapsuleHalfHeight(ProneHalfHeight, true);
        const FVector ProneLocation = OriginalLocation - FVector(0.0f, 0.0f, LowerBy);
        FHitResult MoveHit;
        SetActorLocation(ProneLocation, true, &MoveHit);
        if (FVector::DistSquared(GetActorLocation(), ProneLocation) > 1.0f)
        {
            SetActorLocation(OriginalLocation, false, nullptr, ETeleportType::TeleportPhysics);
            Capsule->SetCapsuleHalfHeight(CurrentHalfHeight, true);
            return false;
        }

        CharacterMesh->SetRelativeLocation(StandingMeshRelativeLocation + FVector(0.0f, 0.0f, LowerBy));
        bSquadProneMode = true;
        bSquadCrouchMode = false;
        bSquadRunMode = false;
        Movement->MaxWalkSpeed = SquadProneSpeed * GetRoleMoveSpeedScale();
        return true;
    }

    if (!bSquadProneMode)
    {
        return true;
    }

    const float CurrentHalfHeight = Capsule->GetUnscaledCapsuleHalfHeight();
    const float RaiseBy = StandingCapsuleHalfHeight - CurrentHalfHeight;
    const FVector StandingLocation = GetActorLocation() + FVector(0.0f, 0.0f, RaiseBy);
    FCollisionQueryParams QueryParams(SCENE_QUERY_STAT(OmegaProneStandCheck), false, this);
    UWorld* World = GetWorld();
    if (!World)
    {
        return false;
    }

    const bool bStandingSpaceBlocked = World->OverlapBlockingTestByChannel(
        StandingLocation, GetActorQuat(), ECC_Pawn,
        FCollisionShape::MakeCapsule(Capsule->GetUnscaledCapsuleRadius(), StandingCapsuleHalfHeight),
        QueryParams);
    if (bStandingSpaceBlocked)
    {
        return false;
    }

    const FVector ProneLocation = GetActorLocation();
    FHitResult MoveHit;
    SetActorLocation(StandingLocation, true, &MoveHit);
    if (FVector::DistSquared(GetActorLocation(), StandingLocation) > 1.0f)
    {
        // A swept move may stop partway. Restore the exact prone transform so
        // the actor never remains between stance heights with a short capsule.
        SetActorLocation(ProneLocation, false, nullptr, ETeleportType::TeleportPhysics);
        return false;
    }

    Capsule->SetCapsuleHalfHeight(StandingCapsuleHalfHeight, true);
    CharacterMesh->SetRelativeLocation(StandingMeshRelativeLocation);
    bSquadProneMode = false;
    Movement->MaxWalkSpeed = (bSquadCrouchMode ? SquadCrouchSpeed
        : (bSquadRunMode ? SquadRunSpeed : SquadWalkSpeed)) * GetRoleMoveSpeedScale();
    return true;
}
