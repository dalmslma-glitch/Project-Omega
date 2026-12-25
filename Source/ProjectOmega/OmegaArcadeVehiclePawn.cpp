#include "OmegaArcadeVehiclePawn.h"

#include "Camera/CameraComponent.h"
#include "Components/BoxComponent.h"
#include "Components/InputComponent.h"
#include "Components/StaticMeshComponent.h"
#include "GameFramework/Character.h"
#include "GameFramework/Controller.h"
#include "GameFramework/FloatingPawnMovement.h"
#include "GameFramework/SpringArmComponent.h"
#include "Components/SceneComponent.h"

AOmegaArcadeVehiclePawn::AOmegaArcadeVehiclePawn()
{
    PrimaryActorTick.bCanEverTick = true;

    CollisionRoot = CreateDefaultSubobject<UBoxComponent>(TEXT("VehicleCollision"));
    SetRootComponent(CollisionRoot);
    CollisionRoot->SetBoxExtent(FVector(180.0f, 95.0f, 65.0f));
    CollisionRoot->SetCollisionProfileName(TEXT("Pawn"));

    VehicleVisual = CreateDefaultSubobject<UStaticMeshComponent>(TEXT("VehicleVisual"));
    VehicleVisual->SetupAttachment(CollisionRoot);
    VehicleVisual->SetCollisionEnabled(ECollisionEnabled::NoCollision);

    ArcadeMovement = CreateDefaultSubobject<UFloatingPawnMovement>(TEXT("ArcadeMovement"));
    ArcadeMovement->UpdatedComponent = CollisionRoot;
    ArcadeMovement->MaxSpeed = ArcadeTopSpeed;
    ArcadeMovement->Acceleration = 900.0f;
    ArcadeMovement->Deceleration = 1200.0f;

    CameraBoom = CreateDefaultSubobject<USpringArmComponent>(TEXT("VehicleCameraBoom"));
    CameraBoom->SetupAttachment(CollisionRoot);
    CameraBoom->TargetArmLength = 650.0f;
    CameraBoom->SetRelativeLocation(FVector(0.0f, 0.0f, 180.0f));
    CameraBoom->bUsePawnControlRotation = true;
    CameraBoom->bEnableCameraLag = true;
    CameraBoom->CameraLagSpeed = 8.0f;

    VehicleCamera = CreateDefaultSubobject<UCameraComponent>(TEXT("VehicleCamera"));
    VehicleCamera->SetupAttachment(CameraBoom, USpringArmComponent::SocketName);
    VehicleCamera->bUsePawnControlRotation = false;

    AutoPossessPlayer = EAutoReceiveInput::Disabled;
}

void AOmegaArcadeVehiclePawn::BeginPlay()
{
    Super::BeginPlay();
    SteeringPivotBaseRotations.Reset();
    for (const TObjectPtr<UStaticMeshComponent>& Pivot : SteeringWheelPivots)
        SteeringPivotBaseRotations.Add(IsValid(Pivot) ? Pivot->GetRelativeRotation() : FRotator::ZeroRotator);
}

void AOmegaArcadeVehiclePawn::Tick(float DeltaSeconds)
{
    Super::Tick(DeltaSeconds);

    if (!Controller)
    {
        ThrottleInput = 0.0f;
        SteeringInput = 0.0f;
        return;
    }

    if (!FMath::IsNearlyZero(ThrottleInput))
    {
        AddMovementInput(GetActorForwardVector(), ThrottleInput);
    }

    const float SpeedScale = bBrakePressed ? 0.35f : 1.0f;
    if (!FMath::IsNearlyZero(SteeringInput))
    {
        const float Direction = FMath::IsNearlyZero(ThrottleInput) ? 1.0f : FMath::Sign(ThrottleInput);
        AddActorLocalRotation(FRotator(0.0f, SteeringInput * SteeringDegreesPerSecond * SpeedScale * Direction * DeltaSeconds, 0.0f));
    }

    ArcadeMovement->MaxSpeed = bBrakePressed ? BrakingSpeed : ArcadeTopSpeed;

    const float SignedForwardSpeed = FVector::DotProduct(GetVelocity(), GetActorForwardVector());
    const float WheelDegrees = FMath::RadiansToDegrees(SignedForwardSpeed * DeltaSeconds / FMath::Max(1.0f, WheelRadiusCm));
    const FQuat WheelDelta(WheelSpinAxis.GetSafeNormal(), FMath::DegreesToRadians(WheelDegrees));
    for (const TObjectPtr<UStaticMeshComponent>& Wheel : WheelComponents)
        if (IsValid(Wheel)) Wheel->AddLocalRotation(WheelDelta);

    for (int32 Index = 0; Index < SteeringWheelPivots.Num(); ++Index)
    {
        if (!IsValid(SteeringWheelPivots[Index])) continue;
        const FRotator Base = SteeringPivotBaseRotations.IsValidIndex(Index) ? SteeringPivotBaseRotations[Index] : FRotator::ZeroRotator;
        SteeringWheelPivots[Index]->SetRelativeRotation(Base + FRotator(0.0f, SteeringInput * MaxWheelSteerDegrees, 0.0f));
    }

    for (const TObjectPtr<UStaticMeshComponent>& Track : TrackComponents)
        if (IsValid(Track) && !FMath::IsNearlyZero(TrackScrollRate))
            Track->AddLocalRotation(FRotator(0.0f, 0.0f, SignedForwardSpeed * TrackScrollRate * DeltaSeconds));

    const FQuat RotorDelta(RotorSpinAxis.GetSafeNormal(), FMath::DegreesToRadians(RotorDegreesPerSecond * DeltaSeconds));
    for (const TObjectPtr<UStaticMeshComponent>& Rotor : RotorComponents)
        if (IsValid(Rotor)) Rotor->AddLocalRotation(RotorDelta);

    if (IsValid(TurretYawPivot) && !FMath::IsNearlyZero(TurretInput))
        TurretYawPivot->AddLocalRotation(FRotator(0.0f, TurretInput * TurretDegreesPerSecond * DeltaSeconds, 0.0f));
    if (IsValid(BarrelPitchPivot) && !FMath::IsNearlyZero(BarrelInput))
        BarrelPitchPivot->AddLocalRotation(FRotator(BarrelInput * BarrelDegreesPerSecond * DeltaSeconds, 0.0f, 0.0f));
}

void AOmegaArcadeVehiclePawn::SetupPlayerInputComponent(UInputComponent* PlayerInputComponent)
{
    Super::SetupPlayerInputComponent(PlayerInputComponent);
    if (!PlayerInputComponent) return;

    PlayerInputComponent->BindAxis(TEXT("VehicleThrottle"), this, &AOmegaArcadeVehiclePawn::HandleThrottleAxis);
    PlayerInputComponent->BindAxis(TEXT("VehicleSteer"), this, &AOmegaArcadeVehiclePawn::HandleSteeringAxis);
    PlayerInputComponent->BindAction(TEXT("VehicleExit"), IE_Pressed, this, &AOmegaArcadeVehiclePawn::TouchExitVehicle);
}

bool AOmegaArcadeVehiclePawn::CanEnterVehicle() const
{
    return !OccupantCharacter && !Controller;
}

bool AOmegaArcadeVehiclePawn::EnterVehicle(ACharacter* Character)
{
    if (!IsValid(Character) || !CanEnterVehicle()) return false;

    AController* CharacterController = Character->GetController();
    if (!CharacterController) return false;

    OccupantCharacter = Character;
    Character->SetActorHiddenInGame(true);
    Character->SetActorEnableCollision(false);
    CharacterController->Possess(this);

    if (Controller != CharacterController)
    {
        Character->SetActorHiddenInGame(false);
        Character->SetActorEnableCollision(true);
        OccupantCharacter = nullptr;
        return false;
    }

    ThrottleInput = 0.0f;
    SteeringInput = 0.0f;
    bBrakePressed = false;
    return true;
}

bool AOmegaArcadeVehiclePawn::ExitVehicle()
{
    if (!IsValid(OccupantCharacter) || !Controller) return false;

    ACharacter* Character = OccupantCharacter;
    AController* DriverController = Controller;
    const FVector Right = GetActorRightVector();
    const FVector Forward = GetActorForwardVector();
    const FVector ExitCandidates[] =
    {
        GetActorLocation() - Right * ExitDistance - Forward * 90.0f,
        GetActorLocation() + Right * ExitDistance - Forward * 90.0f
    };

    Character->SetActorHiddenInGame(false);
    Character->SetActorEnableCollision(true);

    bool bPlaced = false;
    for (const FVector& Candidate : ExitCandidates)
    {
        if (Character->TeleportTo(Candidate, GetActorRotation(), false, false))
        {
            bPlaced = true;
            break;
        }
    }

    if (!bPlaced)
    {
        Character->SetActorHiddenInGame(true);
        Character->SetActorEnableCollision(false);
        return false;
    }

    DriverController->Possess(Character);
    if (Controller == DriverController) return false;

    OccupantCharacter = nullptr;
    ThrottleInput = 0.0f;
    SteeringInput = 0.0f;
    bBrakePressed = false;
    return true;
}

void AOmegaArcadeVehiclePawn::TouchDrive(float Value)
{
    ThrottleInput = FMath::Clamp(Value, -1.0f, 1.0f);
}

void AOmegaArcadeVehiclePawn::TouchSteer(float Value)
{
    SteeringInput = FMath::Clamp(Value, -1.0f, 1.0f);
}

void AOmegaArcadeVehiclePawn::TouchBrake(bool bPressed)
{
    bBrakePressed = bPressed;
    if (bPressed) ThrottleInput = 0.0f;
}

void AOmegaArcadeVehiclePawn::TouchTurretRotate(float Value)
{
    TurretInput = FMath::Clamp(Value, -1.0f, 1.0f);
}

void AOmegaArcadeVehiclePawn::TouchBarrelElevate(float Value)
{
    BarrelInput = FMath::Clamp(Value, -1.0f, 1.0f);
}

void AOmegaArcadeVehiclePawn::TouchExitVehicle()
{
    ExitVehicle();
}

void AOmegaArcadeVehiclePawn::HandleThrottleAxis(float Value)
{
    TouchDrive(Value);
}

void AOmegaArcadeVehiclePawn::HandleSteeringAxis(float Value)
{
    TouchSteer(Value);
}
