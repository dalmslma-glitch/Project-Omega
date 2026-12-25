#include "OmegaTopDown2DPawn.h"

#include "Omega2DAnimationStateComponent.h"
#include "Omega2DTopDownCameraComponent.h"
#include "Omega2DSpritePresentationComponent.h"
#include "OmegaCombatComponent.h"
#include "OmegaHealthComponent.h"
#include "Components/InputComponent.h"
#include "Components/SphereComponent.h"
#include "GameFramework/FloatingPawnMovement.h"

AOmegaTopDown2DPawn::AOmegaTopDown2DPawn()
{
    PrimaryActorTick.bCanEverTick = true;

    CollisionRoot = CreateDefaultSubobject<USphereComponent>(TEXT("TopDownCollision"));
    SetRootComponent(CollisionRoot);
    CollisionRoot->InitSphereRadius(38.0f);
    CollisionRoot->SetCollisionEnabled(ECollisionEnabled::QueryAndPhysics);
    CollisionRoot->SetCollisionObjectType(ECC_Pawn);
    CollisionRoot->SetCollisionResponseToAllChannels(ECR_Block);
    CollisionRoot->SetSimulatePhysics(false);

    MovementComponent = CreateDefaultSubobject<UFloatingPawnMovement>(TEXT("TopDownMovement"));
    MovementComponent->SetUpdatedComponent(CollisionRoot);
    MovementComponent->MaxSpeed = TopDownMaxSpeed;
    MovementComponent->Acceleration = 1800.0f;
    MovementComponent->Deceleration = 2200.0f;
    MovementComponent->TurningBoost = 8.0f;

    AnimationState = CreateDefaultSubobject<UOmega2DAnimationStateComponent>(TEXT("2DAnimationState"));
    TopDownCamera = CreateDefaultSubobject<UOmega2DTopDownCameraComponent>(TEXT("TopDownCameraAdapter"));
    SpritePresentation = CreateDefaultSubobject<UOmega2DSpritePresentationComponent>(TEXT("TopDownSpritePresentation"));
    CombatComponent = CreateDefaultSubobject<UOmegaCombatComponent>(TEXT("TopDownCombat"));
    HealthComponent = CreateDefaultSubobject<UOmegaHealthComponent>(TEXT("TopDownHealth"));

    AutoPossessPlayer = EAutoReceiveInput::Disabled;
    bUseControllerRotationYaw = false;
}

void AOmegaTopDown2DPawn::BeginPlay()
{
    Super::BeginPlay();
    if (MovementComponent)
    {
        MovementComponent->MaxSpeed = TopDownMaxSpeed;
    }
    if (CombatComponent)
    {
        CombatComponent->OnAmmoChanged.AddUniqueDynamic(this, &AOmegaTopDown2DPawn::HandleTopDownAmmoChanged);
        CombatComponent->SetFiringDirectionOverride(FVector(0.0f, -1.0f, 0.0f));
    }
    if (HealthComponent)
    {
        HealthComponent->OnHealthDepleted.AddUniqueDynamic(this, &AOmegaTopDown2DPawn::HandleTopDownHealthDepleted);
    }
}

void AOmegaTopDown2DPawn::PawnClientRestart()
{
    Super::PawnClientRestart();
    // Possession is now established; camera component has already initialized in BeginPlay.
    ActivateTopDownCamera();
}

void AOmegaTopDown2DPawn::Tick(float DeltaSeconds)
{
    Super::Tick(DeltaSeconds);

    if (AnimationState)
    {
        const FVector Velocity = GetVelocity();
        AnimationState->SetPlanarVelocity(FVector2D(Velocity.X, Velocity.Y));

        if (!bHasAimDirection && !LastMoveInput.IsNearlyZero())
        {
            AnimationState->SetFacingVector(LastMoveInput);
        }
    }
}

void AOmegaTopDown2DPawn::SetupPlayerInputComponent(UInputComponent* PlayerInputComponent)
{
    Super::SetupPlayerInputComponent(PlayerInputComponent);
    check(PlayerInputComponent);

    PlayerInputComponent->BindAxis("MoveForward", this, &AOmegaTopDown2DPawn::MoveForward);
    PlayerInputComponent->BindAxis("MoveRight", this, &AOmegaTopDown2DPawn::MoveRight);
}

void AOmegaTopDown2DPawn::MoveForward(float Value)
{
    const float Clamped = FMath::Clamp(Value, -1.0f, 1.0f);
    LastMoveInput.X = Clamped;
    AddMovementInput(FVector::XAxisVector, Clamped);
}

void AOmegaTopDown2DPawn::MoveRight(float Value)
{
    const float Clamped = FMath::Clamp(Value, -1.0f, 1.0f);
    LastMoveInput.Y = Clamped;
    AddMovementInput(FVector::YAxisVector, Clamped);
}

void AOmegaTopDown2DPawn::TouchMoveTopDown(float Forward, float Right)
{
    MoveForward(Forward);
    MoveRight(Right);
}

void AOmegaTopDown2DPawn::SetTopDownAimDirection(FVector2D Direction)
{
    if (Direction.IsNearlyZero())
    {
        bHasAimDirection = false;
        return;
    }

    bHasAimDirection = true;
    if (AnimationState)
    {
        AnimationState->SetFacingVector(Direction);
        const EOmega2DAnimationState Current = AnimationState->GetAnimationState();
        if (Current != EOmega2DAnimationState::Fire && Current != EOmega2DAnimationState::Reload)
            AnimationState->SetCombatAction(EOmega2DCombatAction::Aiming);
    }
    if (CombatComponent) CombatComponent->SetFiringDirectionOverride(FVector(Direction.X, Direction.Y, 0.0f));
}

void AOmegaTopDown2DPawn::StartTopDownFire()
{
    if (HealthComponent && HealthComponent->IsDead()) return;
    if (CombatComponent) CombatComponent->StartFiring();
    if (AnimationState) AnimationState->SetCombatAction(EOmega2DCombatAction::Firing);
}
void AOmegaTopDown2DPawn::StopTopDownFire()
{
    if (CombatComponent) CombatComponent->StopFiring();
    if (AnimationState) AnimationState->SetCombatAction(bHasAimDirection ? EOmega2DCombatAction::Aiming : EOmega2DCombatAction::None);
}
void AOmegaTopDown2DPawn::ReloadTopDownWeapon()
{
    if (HealthComponent && HealthComponent->IsDead()) return;
    if (CombatComponent && !CombatComponent->IsReloading())
    {
        CombatComponent->Reload();
        if (CombatComponent->IsReloading() && AnimationState) AnimationState->SetCombatAction(EOmega2DCombatAction::Reloading);
    }
}
void AOmegaTopDown2DPawn::SetTopDownAiming(bool bAiming)
{
    if (!AnimationState) return;
    const EOmega2DAnimationState Current = AnimationState->GetAnimationState();
    if (!bAiming && (Current == EOmega2DAnimationState::Fire || Current == EOmega2DAnimationState::Reload)) return;
    AnimationState->SetCombatAction(bAiming ? EOmega2DCombatAction::Aiming : EOmega2DCombatAction::None);
}
void AOmegaTopDown2DPawn::HandleTopDownAmmoChanged(int32, int32, bool bReloading)
{
    if (AnimationState && !bReloading && AnimationState->GetAnimationState() == EOmega2DAnimationState::Reload)
        AnimationState->SetCombatAction(bHasAimDirection ? EOmega2DCombatAction::Aiming : EOmega2DCombatAction::None);
}

void AOmegaTopDown2DPawn::HandleTopDownHealthDepleted()
{
    if (CombatComponent) CombatComponent->StopFiring();
    if (AnimationState) AnimationState->SetCombatAction(EOmega2DCombatAction::Dead);
}

bool AOmegaTopDown2DPawn::ActivateTopDownCamera()
{
    return TopDownCamera && TopDownCamera->ActivateTopDownView();
}
