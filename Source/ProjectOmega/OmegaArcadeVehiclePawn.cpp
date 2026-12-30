#include "OmegaArcadeVehiclePawn.h"

#include "Camera/CameraComponent.h"
#include "Components/AudioComponent.h"
#include "Components/BoxComponent.h"
#include "Components/InputComponent.h"
#include "Components/StaticMeshComponent.h"
#include "Engine/StaticMesh.h"
#include "GameFramework/Character.h"
#include "GameFramework/CharacterMovementComponent.h"
#include "GameFramework/Controller.h"
#include "GameFramework/FloatingPawnMovement.h"
#include "GameFramework/SpringArmComponent.h"
#include "Components/SceneComponent.h"
#include "Components/CapsuleComponent.h"
#include "AIController.h"
#include "Sound/SoundBase.h"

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

    EngineAudio = CreateDefaultSubobject<UAudioComponent>(TEXT("VehicleEngineAudio"));
    EngineAudio->SetupAttachment(CollisionRoot);
    EngineAudio->bAutoActivate = false;
    EngineAudio->bIsUISound = false;

    // Default passenger anchors are inherited by every ground-vehicle Blueprint.
    // Their transforms can be adjusted per vehicle Blueprint to match its cabin/cargo bed.
    const TCHAR* SeatNames[] =
    {
        TEXT("PassengerSeat_RearLeft"),
        TEXT("PassengerSeat_RearRight"),
        TEXT("PassengerSeat_CargoLeft"),
        TEXT("PassengerSeat_CargoRight")
    };
    const FVector SeatLocations[] =
    {
        FVector(-35.0f, -38.0f, 42.0f),
        FVector(-35.0f,  38.0f, 42.0f),
        FVector(-105.0f, -38.0f, 42.0f),
        FVector(-105.0f,  38.0f, 42.0f)
    };
    for (int32 Index = 0; Index < UE_ARRAY_COUNT(SeatNames); ++Index)
    {
        USceneComponent* Seat = CreateDefaultSubobject<USceneComponent>(SeatNames[Index]);
        Seat->SetupAttachment(CollisionRoot);
        Seat->SetRelativeLocation(SeatLocations[Index]);
        PassengerSeatPoints.Add(Seat);
    }


    DriverSeatPoint = CreateDefaultSubobject<USceneComponent>(TEXT("DriverSeatPoint"));
    DriverSeatPoint->SetupAttachment(CollisionRoot);
    DriverSeatPoint->SetRelativeLocation(FVector(72.0f, 0.0f, 48.0f));

    const TCHAR* EntryNames[] = { TEXT("EntryPoint_Left"), TEXT("EntryPoint_Right") };
    const FVector EntryLocations[] = { FVector(15.0f, -112.0f, 0.0f), FVector(15.0f, 112.0f, 0.0f) };
    const TCHAR* ExitNames[] = { TEXT("ExitPoint_Left"), TEXT("ExitPoint_Right"), TEXT("ExitPoint_Rear") };
    const FVector ExitLocations[] = { FVector(0.0f, -165.0f, 5.0f), FVector(0.0f, 165.0f, 5.0f), FVector(-205.0f, 0.0f, 5.0f) };
    for (int32 Index = 0; Index < UE_ARRAY_COUNT(EntryNames); ++Index)
    {
        USceneComponent* Point = CreateDefaultSubobject<USceneComponent>(EntryNames[Index]);
        Point->SetupAttachment(CollisionRoot);
        Point->SetRelativeLocation(EntryLocations[Index]);
        EntryPoints.Add(Point);
    }
    for (int32 Index = 0; Index < UE_ARRAY_COUNT(ExitNames); ++Index)
    {
        USceneComponent* Point = CreateDefaultSubobject<USceneComponent>(ExitNames[Index]);
        Point->SetupAttachment(CollisionRoot);
        Point->SetRelativeLocation(ExitLocations[Index]);
        ExitPoints.Add(Point);
    }

    const TCHAR* DoorNames[] = { TEXT("DoorPivot_Left"), TEXT("DoorPivot_Right") };
    const FVector DoorLocations[] = { FVector(38.0f, -90.0f, 35.0f), FVector(38.0f, 90.0f, 35.0f) };
    for (int32 Index = 0; Index < UE_ARRAY_COUNT(DoorNames); ++Index)
    {
        USceneComponent* Pivot = CreateDefaultSubobject<USceneComponent>(DoorNames[Index]);
        Pivot->SetupAttachment(CollisionRoot);
        Pivot->SetRelativeLocation(DoorLocations[Index]);
        DoorPivots.Add(Pivot);
    }

    RearRampPivot = CreateDefaultSubobject<USceneComponent>(TEXT("RearRampPivot"));
    RearRampPivot->SetupAttachment(CollisionRoot);
    RearRampPivot->SetRelativeLocation(FVector(-175.0f, 0.0f, 42.0f));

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

void AOmegaArcadeVehiclePawn::ApplyVehicleLayoutPreset()
{
    if (!IsValid(CollisionRoot) || !IsValid(DriverSeatPoint)) return;

    FVector DriverLocation(72.0f, -40.0f, 48.0f);
    FVector SeatLocations[4] = {
        FVector(-35.0f, -38.0f, 42.0f), FVector(-35.0f, 38.0f, 42.0f),
        FVector(-105.0f, -38.0f, 42.0f), FVector(-105.0f, 38.0f, 42.0f)
    };
    FVector EntryLocations[2] = { FVector(15.0f, -112.0f, 0.0f), FVector(15.0f, 112.0f, 0.0f) };
    FVector ExitLocations[3] = { FVector(0.0f, -165.0f, 5.0f), FVector(0.0f, 165.0f, 5.0f), FVector(-205.0f, 0.0f, 5.0f) };
    FVector DoorLocations[2] = { FVector(38.0f, -90.0f, 35.0f), FVector(38.0f, 90.0f, 35.0f) };
    FVector RampLocation(-175.0f, 0.0f, 42.0f);
    FVector CollisionExtent(180.0f, 95.0f, 65.0f);
    float PresetDoorAngle = 78.0f;
    float PresetRampAngle = 58.0f;

    switch (VehicleLayout)
    {
    case EOmegaGroundVehicleLayout::CargoTruck:
        CollisionExtent = FVector(310.0f, 125.0f, 135.0f);
        DriverLocation = FVector(105.0f, -48.0f, 92.0f);
        SeatLocations[0] = FVector(-55.0f, -48.0f, 102.0f);
        SeatLocations[1] = FVector(-55.0f, 48.0f, 102.0f);
        SeatLocations[2] = FVector(-145.0f, -48.0f, 102.0f);
        SeatLocations[3] = FVector(-145.0f, 48.0f, 102.0f);
        EntryLocations[0] = FVector(65.0f, -135.0f, 0.0f);
        EntryLocations[1] = FVector(65.0f, 135.0f, 0.0f);
        ExitLocations[0] = FVector(65.0f, -175.0f, 5.0f);
        ExitLocations[1] = FVector(65.0f, 175.0f, 5.0f);
        ExitLocations[2] = FVector(-330.0f, 0.0f, 5.0f);
        DoorLocations[0] = FVector(75.0f, -108.0f, 65.0f);
        DoorLocations[1] = FVector(75.0f, 108.0f, 65.0f);
        RampLocation = FVector(-285.0f, 0.0f, 105.0f);
        PresetDoorAngle = 88.0f;
        PresetRampAngle = 62.0f;
        break;

    case EOmegaGroundVehicleLayout::ArmoredPersonnelCarrier:
        CollisionExtent = FVector(270.0f, 145.0f, 120.0f);
        DriverLocation = FVector(145.0f, -58.0f, 72.0f);
        SeatLocations[0] = FVector(-35.0f, -65.0f, 75.0f);
        SeatLocations[1] = FVector(-35.0f, 65.0f, 75.0f);
        SeatLocations[2] = FVector(-125.0f, -65.0f, 75.0f);
        SeatLocations[3] = FVector(-125.0f, 65.0f, 75.0f);
        EntryLocations[0] = FVector(95.0f, -160.0f, 0.0f);
        EntryLocations[1] = FVector(95.0f, 160.0f, 0.0f);
        ExitLocations[0] = FVector(40.0f, -195.0f, 5.0f);
        ExitLocations[1] = FVector(40.0f, 195.0f, 5.0f);
        ExitLocations[2] = FVector(-300.0f, 0.0f, 5.0f);
        DoorLocations[0] = FVector(85.0f, -135.0f, 62.0f);
        DoorLocations[1] = FVector(85.0f, 135.0f, 62.0f);
        RampLocation = FVector(-245.0f, 0.0f, 95.0f);
        PresetDoorAngle = 95.0f;
        PresetRampAngle = 68.0f;
        break;

    case EOmegaGroundVehicleLayout::MainBattleTank:
        CollisionExtent = FVector(355.0f, 175.0f, 125.0f);
        DriverLocation = FVector(-95.0f, -58.0f, 78.0f);
        SeatLocations[0] = FVector(45.0f, 48.0f, 82.0f);
        SeatLocations[1] = FVector(45.0f, -48.0f, 82.0f);
        SeatLocations[2] = FVector(-155.0f, 55.0f, 75.0f);
        SeatLocations[3] = FVector(-155.0f, -55.0f, 75.0f);
        EntryLocations[0] = FVector(-30.0f, -205.0f, 0.0f);
        EntryLocations[1] = FVector(-30.0f, 205.0f, 0.0f);
        ExitLocations[0] = FVector(0.0f, -225.0f, 5.0f);
        ExitLocations[1] = FVector(0.0f, 225.0f, 5.0f);
        ExitLocations[2] = FVector(-380.0f, 0.0f, 5.0f);
        DoorLocations[0] = FVector(0.0f, -150.0f, 92.0f);
        DoorLocations[1] = FVector(0.0f, 150.0f, 92.0f);
        RampLocation = FVector(-320.0f, 0.0f, 70.0f);
        PresetDoorAngle = 0.0f;
        PresetRampAngle = 0.0f;
        break;

    case EOmegaGroundVehicleLayout::Utility4x4:
    default:
        break;
    }

    CollisionRoot->SetBoxExtent(CollisionExtent);
    DriverSeatPoint->SetRelativeLocation(DriverLocation);
    for (int32 Index = 0; Index < PassengerSeatPoints.Num() && Index < UE_ARRAY_COUNT(SeatLocations); ++Index)
        if (IsValid(PassengerSeatPoints[Index])) PassengerSeatPoints[Index]->SetRelativeLocation(SeatLocations[Index]);
    for (int32 Index = 0; Index < EntryPoints.Num() && Index < UE_ARRAY_COUNT(EntryLocations); ++Index)
        if (IsValid(EntryPoints[Index])) EntryPoints[Index]->SetRelativeLocation(EntryLocations[Index]);
    for (int32 Index = 0; Index < ExitPoints.Num() && Index < UE_ARRAY_COUNT(ExitLocations); ++Index)
        if (IsValid(ExitPoints[Index])) ExitPoints[Index]->SetRelativeLocation(ExitLocations[Index]);
    for (int32 Index = 0; Index < DoorPivots.Num() && Index < UE_ARRAY_COUNT(DoorLocations); ++Index)
        if (IsValid(DoorPivots[Index])) DoorPivots[Index]->SetRelativeLocation(DoorLocations[Index]);
    if (IsValid(RearRampPivot)) RearRampPivot->SetRelativeLocation(RampLocation);

    DoorOpenAngle = PresetDoorAngle;
    RearRampOpenAngle = PresetRampAngle;
    DoorPivotBaseRotations.Reset();
    for (const TObjectPtr<USceneComponent>& Pivot : DoorPivots)
        DoorPivotBaseRotations.Add(IsValid(Pivot) ? Pivot->GetRelativeRotation() : FRotator::ZeroRotator);
    RearRampBaseRotation = IsValid(RearRampPivot) ? RearRampPivot->GetRelativeRotation() : FRotator::ZeroRotator;
}

void AOmegaArcadeVehiclePawn::BeginPlay()
{
    Super::BeginPlay();
    if (EngineAudio && EngineLoopSound)
    {
        EngineAudio->SetSound(EngineLoopSound);
        EngineAudio->SetVolumeMultiplier(0.0f);
        EngineAudio->SetPitchMultiplier(EngineMinPitch);
        EngineAudio->Play();
    }
    if (VehicleVisual && !VehicleMeshAsset.IsNull())
    {
        if (UStaticMesh* ImportedMesh = VehicleMeshAsset.LoadSynchronous())
        {
            VehicleVisual->SetStaticMesh(ImportedMesh);
            UE_LOG(LogTemp, Log, TEXT("PROJECT OMEGA: Ground vehicle mesh assigned: %s"), *ImportedMesh->GetName());
        }
        else
        {
            UE_LOG(LogTemp, Warning, TEXT("PROJECT OMEGA: Configured ground vehicle mesh could not be loaded."));
        }
    }
    SteeringPivotBaseRotations.Reset();
    for (const TObjectPtr<UStaticMeshComponent>& Pivot : SteeringWheelPivots)
        SteeringPivotBaseRotations.Add(IsValid(Pivot) ? Pivot->GetRelativeRotation() : FRotator::ZeroRotator);
    PassengerOccupants.SetNum(PassengerSeatPoints.Num());
    DoorPivotBaseRotations.Reset();
    for (const TObjectPtr<USceneComponent>& Pivot : DoorPivots)
        DoorPivotBaseRotations.Add(IsValid(Pivot) ? Pivot->GetRelativeRotation() : FRotator::ZeroRotator);
    RearRampBaseRotation = IsValid(RearRampPivot) ? RearRampPivot->GetRelativeRotation() : FRotator::ZeroRotator;
}

void AOmegaArcadeVehiclePawn::Tick(float DeltaSeconds)
{
    Super::Tick(DeltaSeconds);

    if (EngineAudio && EngineLoopSound)
    {
        const float SpeedRatio = FMath::Clamp(GetVelocity().Size() / FMath::Max(1.0f, ArcadeTopSpeed), 0.0f, 1.0f);
        const float Load = Controller ? FMath::Max(0.12f, SpeedRatio) : 0.0f;
        EngineAudio->SetVolumeMultiplier(EngineMaxVolume * Load);
        EngineAudio->SetPitchMultiplier(FMath::Lerp(EngineMinPitch, EngineMaxPitch, SpeedRatio));
    }

    for (int32 Index = 0; Index < DoorPivots.Num(); ++Index)
    {
        if (!IsValid(DoorPivots[Index])) continue;
        const FRotator Base = DoorPivotBaseRotations.IsValidIndex(Index) ? DoorPivotBaseRotations[Index] : FRotator::ZeroRotator;
        const float SideSign = Index == 0 ? -1.0f : 1.0f;
        const FRotator Target = Base + FRotator(0.0f, bDoorsOpen ? SideSign * DoorOpenAngle : 0.0f, 0.0f);
        DoorPivots[Index]->SetRelativeRotation(FMath::RInterpTo(DoorPivots[Index]->GetRelativeRotation(), Target, DeltaSeconds, AccessAnimationSpeed));
    }
    if (IsValid(RearRampPivot))
    {
        const FRotator Target = RearRampBaseRotation + FRotator(bRearRampOpen ? -RearRampOpenAngle : 0.0f, 0.0f, 0.0f);
        RearRampPivot->SetRelativeRotation(FMath::RInterpTo(RearRampPivot->GetRelativeRotation(), Target, DeltaSeconds, AccessAnimationSpeed));
    }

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
    if (!IsValid(Character) || !CanEnterVehicle() || !IsValid(DriverSeatPoint)) return false;

    AController* CharacterController = Character->GetController();
    UCharacterMovementComponent* Movement = Character->GetCharacterMovement();
    if (!CharacterController || !IsValid(Movement)) return false;

    Character->AttachToComponent(DriverSeatPoint, FAttachmentTransformRules::SnapToTargetNotIncludingScale);
    Movement->StopMovementImmediately();
    Movement->DisableMovement();
    Character->SetActorHiddenInGame(true);
    Character->SetActorEnableCollision(false);
    OccupantCharacter = Character;
    CharacterController->Possess(this);

    if (Controller != CharacterController)
    {
        Character->DetachFromActor(FDetachmentTransformRules::KeepWorldTransform);
        Character->SetActorHiddenInGame(false);
        Character->SetActorEnableCollision(true);
        Movement->SetMovementMode(MOVE_Walking);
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
    Character->DetachFromActor(FDetachmentTransformRules::KeepWorldTransform);
    Character->SetActorHiddenInGame(false);
    Character->SetActorEnableCollision(true);

    TArray<FVector> ExitCandidates;
    for (const TObjectPtr<USceneComponent>& ExitPoint : ExitPoints)
        if (IsValid(ExitPoint)) ExitCandidates.Add(ExitPoint->GetComponentLocation());

    if (ExitCandidates.IsEmpty())
    {
        const FVector Right = GetActorRightVector();
        ExitCandidates.Add(GetActorLocation() - Right * ExitDistance);
        ExitCandidates.Add(GetActorLocation() + Right * ExitDistance);
    }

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
        Character->AttachToComponent(DriverSeatPoint, FAttachmentTransformRules::SnapToTargetNotIncludingScale);
        Character->SetActorHiddenInGame(true);
        Character->SetActorEnableCollision(false);
        return false;
    }

    DriverController->Possess(Character);
    if (Controller == DriverController)
    {
        Character->AttachToComponent(DriverSeatPoint, FAttachmentTransformRules::SnapToTargetNotIncludingScale);
        Character->SetActorHiddenInGame(true);
        Character->SetActorEnableCollision(false);
        return false;
    }

    if (UCharacterMovementComponent* Movement = Character->GetCharacterMovement())
        Movement->SetMovementMode(MOVE_Walking);

    OccupantCharacter = nullptr;
    ThrottleInput = 0.0f;
    SteeringInput = 0.0f;
    bBrakePressed = false;
    return true;
}

void AOmegaArcadeVehiclePawn::SetDoorsOpen(bool bOpen)
{
    bDoorsOpen = bOpen;
}

void AOmegaArcadeVehiclePawn::SetRearRampOpen(bool bOpen)
{
    bRearRampOpen = bOpen;
}


bool AOmegaArcadeVehiclePawn::BoardPassenger(ACharacter* Character)
{
    if (!IsValid(Character) || Character == OccupantCharacter || PassengerSeatPoints.IsEmpty())
    {
        return false;
    }

    // Reject distant characters and characters already attached to another vehicle/seat.
    if (FVector::DistSquared(Character->GetActorLocation(), GetActorLocation()) > FMath::Square(1800.0f)
        || Character->GetAttachParentActor() != nullptr)
    {
        return false;
    }

    for (const TObjectPtr<ACharacter>& Existing : PassengerOccupants)
    {
        if (Existing == Character) return false;
    }

    UCharacterMovementComponent* CharacterMovement = Character->GetCharacterMovement();
    if (!IsValid(CharacterMovement)) return false;

    if (PassengerOccupants.Num() != PassengerSeatPoints.Num())
    {
        PassengerOccupants.SetNum(PassengerSeatPoints.Num());
    }

    for (int32 Index = 0; Index < PassengerSeatPoints.Num(); ++Index)
    {
        USceneComponent* Seat = PassengerSeatPoints[Index];
        if (!IsValid(Seat)) continue;
        if (PassengerOccupants[Index] != nullptr && IsValid(PassengerOccupants[Index])) continue;

        if (AAIController* AIController = Cast<AAIController>(Character->GetController()))
        {
            AIController->StopMovement();
        }

        CharacterMovement->StopMovementImmediately();
        CharacterMovement->DisableMovement();
        Character->SetActorEnableCollision(false);
        if (UCapsuleComponent* Capsule = Character->GetCapsuleComponent())
        {
            Capsule->SetCollisionEnabled(ECollisionEnabled::NoCollision);
        }

        if (!Character->AttachToComponent(Seat, FAttachmentTransformRules::SnapToTargetNotIncludingScale))
        {
            Character->SetActorEnableCollision(true);
            if (UCapsuleComponent* Capsule = Character->GetCapsuleComponent())
            {
                Capsule->SetCollisionEnabled(ECollisionEnabled::QueryAndPhysics);
            }
            CharacterMovement->SetMovementMode(MOVE_Walking);
            continue;
        }

        PassengerOccupants[Index] = Character;
        return true;
    }
    return false;
}

int32 AOmegaArcadeVehiclePawn::DisembarkAllPassengers()
{
    int32 Disembarked = 0;
    const FVector Right = GetActorRightVector();
    const FVector Forward = GetActorForwardVector();

    for (int32 Index = 0; Index < PassengerOccupants.Num(); ++Index)
    {
        ACharacter* Character = PassengerOccupants[Index];
        if (!IsValid(Character))
        {
            PassengerOccupants[Index] = nullptr;
            continue;
        }

        USceneComponent* Seat = PassengerSeatPoints.IsValidIndex(Index) ? PassengerSeatPoints[Index] : nullptr;
        const FVector SeatLocation = IsValid(Seat) ? Seat->GetComponentLocation() : GetActorLocation();
        const FVector Candidates[] =
        {
            SeatLocation + Right * 180.0f,
            SeatLocation - Right * 180.0f,
            SeatLocation - Forward * 220.0f
        };

        Character->DetachFromActor(FDetachmentTransformRules::KeepWorldTransform);
        Character->SetActorEnableCollision(true);
        if (UCapsuleComponent* Capsule = Character->GetCapsuleComponent())
        {
            Capsule->SetCollisionEnabled(ECollisionEnabled::QueryAndPhysics);
        }

        bool bPlaced = false;
        for (const FVector& Candidate : Candidates)
        {
            if (Character->TeleportTo(Candidate, GetActorRotation(), false, false))
            {
                bPlaced = true;
                break;
            }
        }

        if (!bPlaced)
        {
            USceneComponent* AttachParent = IsValid(Seat) ? Seat : Cast<USceneComponent>(CollisionRoot.Get());
            if (IsValid(AttachParent))
            {
                Character->AttachToComponent(AttachParent, FAttachmentTransformRules::SnapToTargetNotIncludingScale);
            }
            Character->SetActorEnableCollision(false);
            if (UCapsuleComponent* Capsule = Character->GetCapsuleComponent())
            {
                Capsule->SetCollisionEnabled(ECollisionEnabled::NoCollision);
            }
            continue;
        }

        if (UCharacterMovementComponent* Movement = Character->GetCharacterMovement())
        {
            Movement->SetMovementMode(MOVE_Walking);
        }
        PassengerOccupants[Index] = nullptr;
        ++Disembarked;
    }
    return Disembarked;
}

int32 AOmegaArcadeVehiclePawn::GetPassengerCount() const
{
    int32 Count = 0;
    for (const TObjectPtr<ACharacter>& Passenger : PassengerOccupants)
    {
        if (IsValid(Passenger)) ++Count;
    }
    return Count;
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
