#include "ProjectOmegaCharacter.h"
#include "OmegaCombatComponent.h"

#include "Camera/CameraComponent.h"
#include "GameFramework/CharacterMovementComponent.h"
#include "GameFramework/SpringArmComponent.h"
#include "Components/InputComponent.h"
#include "GameFramework/Controller.h"

AProjectOmegaCharacter::AProjectOmegaCharacter()
{
    PrimaryActorTick.bCanEverTick = false;

    bUseControllerRotationPitch = false;
    bUseControllerRotationYaw = true;
    bUseControllerRotationRoll = false;

    GetCharacterMovement()->bOrientRotationToMovement = true;
    GetCharacterMovement()->RotationRate = FRotator(0.0f, 540.0f, 0.0f);
    GetCharacterMovement()->MaxWalkSpeed = 420.0f;

    CombatComponent = CreateDefaultSubobject<UOmegaCombatComponent>(TEXT("CombatComponent"));

    ThirdPersonArm = CreateDefaultSubobject<USpringArmComponent>(TEXT("ThirdPersonArm"));
    ThirdPersonArm->SetupAttachment(RootComponent);
    ThirdPersonArm->TargetArmLength = ThirdPersonDistance;
    ThirdPersonArm->bUsePawnControlRotation = true;
    ThirdPersonArm->bEnableCameraLag = true;
    ThirdPersonArm->CameraLagSpeed = 12.0f;
    ThirdPersonArm->SocketOffset = FVector(0.0f, 55.0f, 65.0f);

    ThirdPersonCamera = CreateDefaultSubobject<UCameraComponent>(TEXT("ThirdPersonCamera"));
    ThirdPersonCamera->SetupAttachment(ThirdPersonArm, USpringArmComponent::SocketName);
    ThirdPersonCamera->bUsePawnControlRotation = false;

    FirstPersonCamera = CreateDefaultSubobject<UCameraComponent>(TEXT("FirstPersonCamera"));
    FirstPersonCamera->SetupAttachment(GetCapsuleComponent());
    FirstPersonCamera->SetRelativeLocation(FVector(8.0f, 0.0f, FirstPersonEyeHeight));
    FirstPersonCamera->bUsePawnControlRotation = true;

    ApplyCameraMode();
}

void AProjectOmegaCharacter::BeginPlay()
{
    Super::BeginPlay();
    ApplyCameraMode();
}

void AProjectOmegaCharacter::SetupPlayerInputComponent(UInputComponent* PlayerInputComponent)
{
    Super::SetupPlayerInputComponent(PlayerInputComponent);
    check(PlayerInputComponent);

    PlayerInputComponent->BindAxis("MoveForward", this, &AProjectOmegaCharacter::MoveForward);
    PlayerInputComponent->BindAxis("MoveRight", this, &AProjectOmegaCharacter::MoveRight);
    PlayerInputComponent->BindAxis("Turn", this, &AProjectOmegaCharacter::Turn);
    PlayerInputComponent->BindAxis("LookUp", this, &AProjectOmegaCharacter::LookUp);
    PlayerInputComponent->BindAction("ToggleCamera", IE_Pressed, this, &AProjectOmegaCharacter::ToggleCameraPerspective);
    if (CombatComponent)
    {
        PlayerInputComponent->BindAction("Fire", IE_Pressed, CombatComponent, &UOmegaCombatComponent::Fire);
        PlayerInputComponent->BindAction("Reload", IE_Pressed, CombatComponent, &UOmegaCombatComponent::Reload);
    }
}

void AProjectOmegaCharacter::MoveForward(float Value)
{
    if (!Controller || FMath::IsNearlyZero(Value)) return;
    const FRotator YawRotation(0.0f, Controller->GetControlRotation().Yaw, 0.0f);
    AddMovementInput(FRotationMatrix(YawRotation).GetUnitAxis(EAxis::X), Value);
}

void AProjectOmegaCharacter::MoveRight(float Value)
{
    if (!Controller || FMath::IsNearlyZero(Value)) return;
    const FRotator YawRotation(0.0f, Controller->GetControlRotation().Yaw, 0.0f);
    AddMovementInput(FRotationMatrix(YawRotation).GetUnitAxis(EAxis::Y), Value);
}

void AProjectOmegaCharacter::Turn(float Value)
{
    AddControllerYawInput(Value);
}

void AProjectOmegaCharacter::LookUp(float Value)
{
    AddControllerPitchInput(Value);
}

void AProjectOmegaCharacter::ToggleCameraPerspective()
{
    bFirstPerson = !bFirstPerson;
    ApplyCameraMode();
}

void AProjectOmegaCharacter::ApplyCameraMode()
{
    if (ThirdPersonCamera) ThirdPersonCamera->SetActive(!bFirstPerson);
    if (FirstPersonCamera) FirstPersonCamera->SetActive(bFirstPerson);
}
