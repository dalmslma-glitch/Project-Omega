#include "OmegaTopDown2DPawn.h"

#include "Omega2DAnimationStateComponent.h"
#include "Omega2DTopDownCameraComponent.h"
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
    }
}

bool AOmegaTopDown2DPawn::ActivateTopDownCamera()
{
    return TopDownCamera && TopDownCamera->ActivateTopDownView();
}
