#include "OmegaChaos4x4VehiclePawn.h"

#include "OmegaChaos4x4Wheel.h"
#include "OmegaVehiclePassengerSeatComponent.h"
#include "Camera/CameraComponent.h"
#include "Components/InputComponent.h"
#include "Components/SceneComponent.h"
#include "GameFramework/Character.h"
#include "GameFramework/CharacterMovementComponent.h"
#include "GameFramework/Controller.h"
#include "GameFramework/SpringArmComponent.h"
#include "Engine/SkeletalMesh.h"
#include "ChaosWheeledVehicleMovementComponent.h"

AOmegaChaos4x4VehiclePawn::AOmegaChaos4x4VehiclePawn()
{
    PrimaryActorTick.bCanEverTick = false;
    AutoPossessPlayer = EAutoReceiveInput::Disabled;

    CameraBoom = CreateDefaultSubobject<USpringArmComponent>(TEXT("VehicleCameraBoom"));
    CameraBoom->SetupAttachment(GetMesh());
    CameraBoom->TargetArmLength = 650.0f;
    CameraBoom->SetRelativeLocation(FVector(0.0f, 0.0f, 145.0f));
    CameraBoom->bUsePawnControlRotation = true;
    CameraBoom->bEnableCameraLag = true;
    CameraBoom->CameraLagSpeed = 7.0f;

    VehicleCamera = CreateDefaultSubobject<UCameraComponent>(TEXT("VehicleCamera"));
    VehicleCamera->SetupAttachment(CameraBoom, USpringArmComponent::SocketName);
    VehicleCamera->bUsePawnControlRotation = false;

    DriverSeatPoint = CreateDefaultSubobject<USceneComponent>(TEXT("DriverSeatPoint"));
    DriverSeatPoint->SetupAttachment(GetMesh());
    DriverSeatPoint->SetRelativeLocation(FVector(18.0f, -32.0f, 42.0f));

    PassengerSeats = CreateDefaultSubobject<UOmegaVehiclePassengerSeatComponent>(TEXT("PassengerSeats"));

    if (UChaosWheeledVehicleMovementComponent* Movement =
        Cast<UChaosWheeledVehicleMovementComponent>(GetVehicleMovementComponent()))
    {
        Movement->WheelSetups.SetNum(4);
        Movement->WheelSetups[0].WheelClass = UOmegaChaos4x4FrontWheel::StaticClass();
        Movement->WheelSetups[0].BoneName = FrontLeftWheelBone;
        Movement->WheelSetups[1].WheelClass = UOmegaChaos4x4FrontWheel::StaticClass();
        Movement->WheelSetups[1].BoneName = FrontRightWheelBone;
        Movement->WheelSetups[2].WheelClass = UOmegaChaos4x4RearWheel::StaticClass();
        Movement->WheelSetups[2].BoneName = RearLeftWheelBone;
        Movement->WheelSetups[3].WheelClass = UOmegaChaos4x4RearWheel::StaticClass();
        Movement->WheelSetups[3].BoneName = RearRightWheelBone;
        // Initial heavy utility 4x4 baseline. Final values must be tuned against the imported rig and test track.
        Movement->Mass = 3600.0f;
        Movement->EngineSetup.MaxTorque = 650.0f;
        Movement->EngineSetup.MaxRPM = 3600.0f;
        Movement->EngineSetup.EngineIdleRPM = 750.0f;
        Movement->EngineSetup.EngineBrakeEffect = 0.18f;
        Movement->EngineSetup.EngineRevUpMOI = 5.0f;
        Movement->EngineSetup.EngineRevDownRate = 600.0f;

        Movement->TransmissionSetup.ForwardGearRatios = { 4.70f, 2.65f, 1.80f, 1.30f, 1.00f, 0.78f };
        Movement->TransmissionSetup.ReverseGearRatios = { 4.20f };
        Movement->TransmissionSetup.FinalRatio = 4.10f;
        Movement->TransmissionSetup.GearChangeTime = 0.35f;
        Movement->TransmissionSetup.TransmissionEfficiency = 0.94f;
        Movement->TransmissionSetup.ChangeUpRPM = 3200.0f;
        Movement->TransmissionSetup.ChangeDownRPM = 1100.0f;
        Movement->TransmissionSetup.bUseAutomaticGears = true;
        Movement->TransmissionSetup.bUseAutoReverse = false;

        Movement->DifferentialSetup.DifferentialType = EVehicleDifferential::AllWheelDrive;
        Movement->DifferentialSetup.FrontRearSplit = 0.50f;
        Movement->SteeringSetup.SteeringType = ESteeringType::Ackermann;
        Movement->SetUseAutomaticGears(true);
        Movement->SetTargetGear(1, true);
        Movement->SetDifferentialFrontRearSplit(0.50f);
        Movement->bReverseAsBrake = false;
        Movement->bEnableCenterOfMassOverride = true;
        Movement->CenterOfMassOverride = FVector(0.0f, 0.0f, -28.0f);
        Movement->ChassisWidth = 205.0f;
        Movement->ChassisHeight = 185.0f;
    }
}

void AOmegaChaos4x4VehiclePawn::BeginPlay()
{
    Super::BeginPlay();

    if (!VehicleSkeletalMesh.IsNull())
    {
        if (USkeletalMesh* ImportedMesh = VehicleSkeletalMesh.LoadSynchronous())
        {
            GetMesh()->SetSkeletalMesh(ImportedMesh);
            const FName RequiredWheelBones[] = { FrontLeftWheelBone, FrontRightWheelBone, RearLeftWheelBone, RearRightWheelBone };
            for (const FName BoneName : RequiredWheelBones)
            {
                if (GetMesh()->GetBoneIndex(BoneName) == INDEX_NONE)
                {
                    UE_LOG(LogTemp, Error, TEXT("PROJECT OMEGA: 4x4 rig is missing required wheel bone: %s"), *BoneName.ToString());
                }
            }
            if (VehicleAnimationClass)
            {
                GetMesh()->SetAnimationMode(EAnimationMode::AnimationBlueprint);
                GetMesh()->SetAnimInstanceClass(VehicleAnimationClass);
            }
            else
            {
                UE_LOG(LogTemp, Warning, TEXT("PROJECT OMEGA: Assign a Chaos Wheel Controller Animation Blueprint to animate wheel visuals."));
            }
        }
        else
        {
            UE_LOG(LogTemp, Error, TEXT("PROJECT OMEGA: 4x4 skeletal mesh could not be loaded; Chaos vehicle is not ready."));
        }
    }
    else
    {
        UE_LOG(LogTemp, Warning, TEXT("PROJECT OMEGA: Assign a skeletal 4x4 mesh with four wheel bones and a Physics Asset."));
    }
}

void AOmegaChaos4x4VehiclePawn::SetupPlayerInputComponent(UInputComponent* PlayerInputComponent)
{
    Super::SetupPlayerInputComponent(PlayerInputComponent);
    if (!PlayerInputComponent) return;

    PlayerInputComponent->BindAxis(TEXT("VehicleThrottle"), this, &AOmegaChaos4x4VehiclePawn::HandleThrottleAxis);
    PlayerInputComponent->BindAxis(TEXT("VehicleSteer"), this, &AOmegaChaos4x4VehiclePawn::HandleSteeringAxis);
    PlayerInputComponent->BindAxis(TEXT("VehicleBrake"), this, &AOmegaChaos4x4VehiclePawn::HandleBrakeAxis);
    PlayerInputComponent->BindAction(TEXT("VehicleExit"), IE_Pressed, this, &AOmegaChaos4x4VehiclePawn::TouchExitVehicle);
}

bool AOmegaChaos4x4VehiclePawn::CanEnterVehicle() const
{
    return !IsValid(OccupantCharacter) && !Controller;
}

bool AOmegaChaos4x4VehiclePawn::EnterVehicle(ACharacter* Character)
{
    if (!IsValid(Character) || !CanEnterVehicle() || !IsValid(DriverSeatPoint)) return false;
    AController* CharacterController = Character->GetController();
    UCharacterMovementComponent* CharacterMovement = Character->GetCharacterMovement();
    if (!CharacterController || !IsValid(CharacterMovement)) return false;

    CharacterMovement->StopMovementImmediately();
    CharacterMovement->DisableMovement();
    Character->AttachToComponent(DriverSeatPoint, FAttachmentTransformRules::SnapToTargetNotIncludingScale);
    Character->SetActorHiddenInGame(true);
    Character->SetActorEnableCollision(false);
    OccupantCharacter = Character;
    CharacterController->Possess(this);

    if (Controller != CharacterController)
    {
        Character->DetachFromActor(FDetachmentTransformRules::KeepWorldTransform);
        Character->SetActorHiddenInGame(false);
        Character->SetActorEnableCollision(true);
        CharacterMovement->SetMovementMode(MOVE_Walking);
        OccupantCharacter = nullptr;
        return false;
    }
    return true;
}

bool AOmegaChaos4x4VehiclePawn::ExitVehicle()
{
    if (!IsValid(OccupantCharacter) || !Controller) return false;

    ACharacter* Character = OccupantCharacter;
    AController* DriverController = Controller;
    Character->DetachFromActor(FDetachmentTransformRules::KeepWorldTransform);
    Character->SetActorHiddenInGame(false);
    Character->SetActorEnableCollision(true);

    const FVector Right = GetActorRightVector();
    const FVector Candidates[] = {
        GetActorLocation() + Right * 260.0f,
        GetActorLocation() - Right * 260.0f,
        GetActorLocation() - GetActorForwardVector() * 320.0f
    };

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

    if (UCharacterMovementComponent* CharacterMovement = Character->GetCharacterMovement())
        CharacterMovement->SetMovementMode(MOVE_Walking);

    OccupantCharacter = nullptr;
    TouchDrive(0.0f);
    TouchSteer(0.0f);
    TouchBrake(false);
    TouchHandbrake(false);
    return true;
}

void AOmegaChaos4x4VehiclePawn::TouchDrive(float Value)
{
    UChaosWheeledVehicleMovementComponent* Movement =
        Cast<UChaosWheeledVehicleMovementComponent>(GetVehicleMovementComponent());
    if (!Movement) return;

    const float Clamped = FMath::Clamp(Value, -1.0f, 1.0f);
    if (Clamped < -KINDA_SMALL_NUMBER)
    {
        Movement->SetTargetGear(-1, true);
        Movement->SetThrottleInput(-Clamped);
    }
    else
    {
        Movement->SetTargetGear(1, true);
        Movement->SetThrottleInput(Clamped);
    }
}

void AOmegaChaos4x4VehiclePawn::TouchSteer(float Value)
{
    if (UChaosWheeledVehicleMovementComponent* Movement =
        Cast<UChaosWheeledVehicleMovementComponent>(GetVehicleMovementComponent()))
        Movement->SetSteeringInput(FMath::Clamp(Value, -1.0f, 1.0f));
}

void AOmegaChaos4x4VehiclePawn::TouchBrake(bool bPressed)
{
    if (UChaosWheeledVehicleMovementComponent* Movement =
        Cast<UChaosWheeledVehicleMovementComponent>(GetVehicleMovementComponent()))
        Movement->SetBrakeInput(bPressed ? 1.0f : 0.0f);
}

void AOmegaChaos4x4VehiclePawn::TouchHandbrake(bool bPressed)
{
    if (UChaosWheeledVehicleMovementComponent* Movement =
        Cast<UChaosWheeledVehicleMovementComponent>(GetVehicleMovementComponent()))
        Movement->SetHandbrakeInput(bPressed);
}

float AOmegaChaos4x4VehiclePawn::GetVehicleSpeedKmh() const
{
    const UChaosWheeledVehicleMovementComponent* Movement =
        Cast<UChaosWheeledVehicleMovementComponent>(GetVehicleMovementComponent());
    return Movement ? FMath::Abs(Movement->GetForwardSpeed()) * 0.036f : 0.0f;
}

void AOmegaChaos4x4VehiclePawn::HandleThrottleAxis(float Value) { TouchDrive(Value); }
void AOmegaChaos4x4VehiclePawn::HandleSteeringAxis(float Value) { TouchSteer(Value); }
void AOmegaChaos4x4VehiclePawn::HandleBrakeAxis(float Value) { TouchBrake(Value > 0.1f); }
