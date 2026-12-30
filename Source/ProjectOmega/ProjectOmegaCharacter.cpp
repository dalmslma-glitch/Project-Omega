#include "ProjectOmegaCharacter.h"

#include "OmegaCombatComponent.h"
#include "OmegaCitadelStation.h"
#include "OmegaArcadeVehiclePawn.h"
#include "OmegaChaos4x4VehiclePawn.h"
#include "OmegaAirVehiclePawn.h"
#include "OmegaHealthComponent.h"
#include "OmegaWeaponVisualComponent.h"
#include "OmegaSquadAIController.h"
#include "OmegaSquadManager.h"
#include "OmegaSurvivalGameMode.h"

#include "Camera/CameraComponent.h"
#include "Engine/SkeletalMesh.h"
#include "Animation/AnimInstance.h"
#include "Animation/AnimSequence.h"
#include "Components/InputComponent.h"
#include "GameFramework/CharacterMovementComponent.h"
#include "GameFramework/Controller.h"
#include "GameFramework/SpringArmComponent.h"
#include "Kismet/GameplayStatics.h"

AProjectOmegaCharacter::AProjectOmegaCharacter()
{
    PrimaryActorTick.bCanEverTick = true;
    PrimaryActorTick.bStartWithTickEnabled = false;

    bUseControllerRotationPitch = false;
    // In third-person exploration the soldier faces movement direction; while aiming,
    // TouchAim switches yaw control to the camera so the weapon can track the view.
    bUseControllerRotationYaw = false;
    bUseControllerRotationRoll = false;

    GetCharacterMovement()->bOrientRotationToMovement = true;
    GetCharacterMovement()->RotationRate = FRotator(0.0f, 540.0f, 0.0f);
    GetCharacterMovement()->MaxWalkSpeed = WalkSpeed;

    CombatComponent = CreateDefaultSubobject<UOmegaCombatComponent>(TEXT("CombatComponent"));
    HealthComponent = CreateDefaultSubobject<UOmegaHealthComponent>(TEXT("HealthComponent"));
    WeaponVisualComponent = CreateDefaultSubobject<UOmegaWeaponVisualComponent>(TEXT("WeaponVisualComponent"));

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

    PlayerSoldierMeshAsset = TSoftObjectPtr<USkeletalMesh>(
        FSoftObjectPath(TEXT("/Game/Characters/Soldier/Infantry/SK_InfantrySoldier.SK_InfantrySoldier")));
}

void AProjectOmegaCharacter::BeginPlay()
{
    Super::BeginPlay();
    ApplyCameraMode();

    if (GetMesh() && !PlayerSoldierMeshAsset.IsNull())
    {
        USkeletalMesh* ImportedSoldierMesh = PlayerSoldierMeshAsset.LoadSynchronous();
        if (ImportedSoldierMesh)
        {
            GetMesh()->SetSkeletalMesh(ImportedSoldierMesh);
            UE_LOG(LogTemp, Log, TEXT("PROJECT OMEGA: Imported infantry soldier mesh assigned to player character."));
            if (PlayerAnimationBlueprintClass)
            {
                GetMesh()->SetAnimInstanceClass(PlayerAnimationBlueprintClass);
            }
            else
            {
                InitializeFallbackAnimationDriver();
                if (!bFallbackAnimationDriverActive)
                {
                    UE_LOG(LogTemp, Warning, TEXT("PROJECT OMEGA: Soldier mesh is assigned, but no Animation Blueprint or verified fallback clips are configured."));
                }
            }
        }
        else
        {
            UE_LOG(LogTemp, Warning, TEXT("PROJECT OMEGA: Infantry mesh asset was not found at the configured path. Import the GLB first or set PlayerSoldierMeshAsset in the character Blueprint."));
        }
    }

    if (ThirdPersonCamera) ThirdPersonCamera->SetFieldOfView(BaseFieldOfView);
    if (FirstPersonCamera) FirstPersonCamera->SetFieldOfView(BaseFieldOfView);

    if (HealthComponent)
    {
        HealthComponent->OnHealthDepleted.AddUniqueDynamic(this, &AProjectOmegaCharacter::HandleHealthDepleted);
    }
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
    PlayerInputComponent->BindAction("SquadFollow", IE_Pressed, this, &AProjectOmegaCharacter::TouchSquadOrder, uint8(0));
    PlayerInputComponent->BindAction("SquadHold", IE_Pressed, this, &AProjectOmegaCharacter::TouchSquadOrder, uint8(1));
    PlayerInputComponent->BindAction("SquadRegroup", IE_Pressed, this, &AProjectOmegaCharacter::TouchSquadOrder, uint8(2));
    PlayerInputComponent->BindAction("Interact", IE_Pressed, this, &AProjectOmegaCharacter::TouchInteract);
    PlayerInputComponent->BindAction("EnterVehicle", IE_Pressed, this, &AProjectOmegaCharacter::TouchEnterVehicle);
    PlayerInputComponent->BindAction("ReviveSquad", IE_Pressed, this, &AProjectOmegaCharacter::TouchReviveNearbySquadMember);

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

void AProjectOmegaCharacter::TouchMove(float Forward, float Right)
{
    MoveForward(FMath::Clamp(Forward, -1.0f, 1.0f));
    MoveRight(FMath::Clamp(Right, -1.0f, 1.0f));
}

void AProjectOmegaCharacter::TouchSprint(bool bSprinting)
{
    bTouchSprinting = bSprinting;
    if (GetCharacterMovement())
    {
        GetCharacterMovement()->MaxWalkSpeed = bTouchSprinting ? SprintSpeed : WalkSpeed;
    }
}

void AProjectOmegaCharacter::TouchLook(float YawDelta, float PitchDelta)
{
    Turn(YawDelta);
    LookUp(PitchDelta);
}

void AProjectOmegaCharacter::TouchFire()
{
    bTouchFiring = true;
    if (CombatComponent) CombatComponent->StartFiring();
}

void AProjectOmegaCharacter::TouchStopFire()
{
    bTouchFiring = false;
    if (CombatComponent) CombatComponent->StopFiring();
}

void AProjectOmegaCharacter::TouchAim(bool bAiming)
{
    bTouchAiming = bAiming;

    // PUBG-style rotation policy: free movement turns toward travel direction;
    // aiming locks the soldier's yaw to the controller/camera direction.
    bUseControllerRotationYaw = bAiming;
    if (UCharacterMovementComponent* Movement = GetCharacterMovement())
    {
        Movement->bOrientRotationToMovement = !bAiming;
    }

    SetActorTickEnabled(true);
}

void AProjectOmegaCharacter::Tick(float DeltaSeconds)
{
    Super::Tick(DeltaSeconds);

    if (bFallbackAnimationDriverActive) UpdateFallbackAnimation();

    const float TargetFOV = bTouchAiming
        ? FMath::Clamp(AimFieldOfView, 40.0f, 85.0f)
        : FMath::Clamp(BaseFieldOfView, 60.0f, 110.0f);
    bool bTransitioning = false;

    if (ThirdPersonCamera)
    {
        const float CurrentFOV = ThirdPersonCamera->FieldOfView;
        const float NewFOV = FMath::FInterpTo(CurrentFOV, TargetFOV, DeltaSeconds, AimTransitionSpeed);
        ThirdPersonCamera->SetFieldOfView(NewFOV);
        bTransitioning |= !FMath::IsNearlyEqual(NewFOV, TargetFOV, 0.1f);
    }
    if (FirstPersonCamera)
    {
        const float CurrentFOV = FirstPersonCamera->FieldOfView;
        const float NewFOV = FMath::FInterpTo(CurrentFOV, TargetFOV, DeltaSeconds, AimTransitionSpeed);
        FirstPersonCamera->SetFieldOfView(NewFOV);
        bTransitioning |= !FMath::IsNearlyEqual(NewFOV, TargetFOV, 0.1f);
    }

    if (!bTransitioning && !bFallbackAnimationDriverActive)
    {
        SetActorTickEnabled(false);
    }
}


UAnimSequence* AProjectOmegaCharacter::ValidateFallbackAnimation(UAnimSequence* Animation, const TCHAR* ClipName) const
{
    if (!Animation) return nullptr;

    const USkeletalMesh* PlayerMesh = GetMesh() ? GetMesh()->GetSkeletalMeshAsset() : nullptr;
    const USkeleton* PlayerSkeleton = PlayerMesh ? PlayerMesh->GetSkeleton() : nullptr;
    const USkeleton* AnimationSkeleton = Animation->GetSkeleton();

    if (!PlayerSkeleton || !AnimationSkeleton || PlayerSkeleton != AnimationSkeleton)
    {
        UE_LOG(LogTemp, Error,
            TEXT("PROJECT OMEGA: Rejected fallback %s clip '%s' because its Skeleton does not match the player mesh."),
            ClipName, *Animation->GetName());
        return nullptr;
    }

    return Animation;
}

void AProjectOmegaCharacter::InitializeFallbackAnimationDriver()
{
    if (!GetMesh()) return;
    CachedIdleAnimation = ValidateFallbackAnimation(FallbackIdleAnimation.LoadSynchronous(), TEXT("Idle"));
    CachedWalkAnimation = ValidateFallbackAnimation(FallbackWalkAnimation.LoadSynchronous(), TEXT("Walk"));
    CachedRunAnimation = ValidateFallbackAnimation(FallbackRunAnimation.LoadSynchronous(), TEXT("Run"));
    CachedJumpAnimation = ValidateFallbackAnimation(FallbackJumpAnimation.LoadSynchronous(), TEXT("Jump"));
    CachedCrouchIdleAnimation = ValidateFallbackAnimation(FallbackCrouchIdleAnimation.LoadSynchronous(), TEXT("CrouchIdle"));
    CachedCrouchWalkAnimation = ValidateFallbackAnimation(FallbackCrouchWalkAnimation.LoadSynchronous(), TEXT("CrouchWalk"));
    CachedAimAnimation = ValidateFallbackAnimation(FallbackAimAnimation.LoadSynchronous(), TEXT("Aim"));
    CachedFireAnimation = ValidateFallbackAnimation(FallbackFireAnimation.LoadSynchronous(), TEXT("Fire"));
    CachedReloadAnimation = ValidateFallbackAnimation(FallbackReloadAnimation.LoadSynchronous(), TEXT("Reload"));
    bFallbackAnimationDriverActive = CachedIdleAnimation || CachedWalkAnimation || CachedRunAnimation ||
        CachedJumpAnimation || CachedCrouchIdleAnimation || CachedCrouchWalkAnimation ||
        CachedAimAnimation || CachedFireAnimation || CachedReloadAnimation;
    if (bFallbackAnimationDriverActive)
    {
        GetMesh()->SetAnimationMode(EAnimationMode::AnimationSingleNode);
        SetActorTickEnabled(true);
        UpdateFallbackAnimation();
        UE_LOG(LogTemp, Log, TEXT("PROJECT OMEGA: Configured single-node fallback soldier animation driver."));
    }
}

UAnimSequence* AProjectOmegaCharacter::SelectFallbackAnimation() const
{
    const UCharacterMovementComponent* Movement = GetCharacterMovement();
    const float HorizontalSpeed = GetVelocity().Size2D();
    const bool bMoving = HorizontalSpeed > 3.0f;
    if (CombatComponent && CombatComponent->IsReloading() && CachedReloadAnimation) return CachedReloadAnimation;
    if (bTouchFiring && CachedFireAnimation) return CachedFireAnimation;
    if (Movement && Movement->IsFalling() && CachedJumpAnimation) return CachedJumpAnimation;
    if (bIsCrouched)
    {
        if (bMoving && CachedCrouchWalkAnimation) return CachedCrouchWalkAnimation;
        if (CachedCrouchIdleAnimation) return CachedCrouchIdleAnimation;
    }
    if (bMoving && bTouchSprinting && CachedRunAnimation) return CachedRunAnimation;
    if (bMoving && CachedWalkAnimation) return CachedWalkAnimation;
    if (bTouchAiming && CachedAimAnimation) return CachedAimAnimation;
    return CachedIdleAnimation;
}

void AProjectOmegaCharacter::UpdateFallbackAnimation()
{
    if (!GetMesh() || !bFallbackAnimationDriverActive) return;
    UAnimSequence* DesiredAnimation = SelectFallbackAnimation();
    if (!DesiredAnimation || ActiveFallbackAnimation.Get() == DesiredAnimation) return;
    const bool bLooping = DesiredAnimation != CachedJumpAnimation && DesiredAnimation != CachedReloadAnimation;
    GetMesh()->PlayAnimation(DesiredAnimation, bLooping);
    ActiveFallbackAnimation = DesiredAnimation;
}

void AProjectOmegaCharacter::TouchReload()
{
    if (CombatComponent) CombatComponent->Reload();
}

void AProjectOmegaCharacter::TouchJump()
{
    Jump();
}

void AProjectOmegaCharacter::TouchCrouch()
{
    bTouchCrouched = !bTouchCrouched;
    if (bTouchCrouched) Crouch();
    else UnCrouch();
}

bool AProjectOmegaCharacter::TouchInteract()
{
    AController* PlayerController = GetController();
    UWorld* World = GetWorld();
    if (!PlayerController || !World)
    {
        return false;
    }

    FVector ViewLocation;
    FRotator ViewRotation;
    PlayerController->GetPlayerViewPoint(ViewLocation, ViewRotation);

    const FVector TraceEnd = ViewLocation + ViewRotation.Vector() * InteractionTraceDistance;
    FHitResult Hit;
    FCollisionQueryParams QueryParams(SCENE_QUERY_STAT(OmegaCitadelInteract), false, this);
    QueryParams.AddIgnoredActor(this);

    if (!World->LineTraceSingleByChannel(Hit, ViewLocation, TraceEnd, ECC_Visibility, QueryParams))
    {
        return false;
    }

    AOmegaCitadelStation* Station = Cast<AOmegaCitadelStation>(Hit.GetActor());
    return Station && Station->Interact(this);
}


bool AProjectOmegaCharacter::TouchEnterVehicle()
{
    AController* PlayerController = GetController();
    UWorld* World = GetWorld();
    if (!PlayerController || !World) return false;

    FVector ViewLocation;
    FRotator ViewRotation;
    PlayerController->GetPlayerViewPoint(ViewLocation, ViewRotation);

    const FVector TraceEnd = ViewLocation + ViewRotation.Vector() * 500.0f;
    FHitResult Hit;
    FCollisionQueryParams QueryParams(SCENE_QUERY_STAT(OmegaVehicleEnter), false, this);
    QueryParams.AddIgnoredActor(this);

    if (!World->LineTraceSingleByChannel(Hit, ViewLocation, TraceEnd, ECC_Visibility, QueryParams))
    {
        return false;
    }

    if (AOmegaAirVehiclePawn* Aircraft = Cast<AOmegaAirVehiclePawn>(Hit.GetActor()))
    {
        return Aircraft->EnterVehicle(this);
    }
    if (AOmegaChaos4x4VehiclePawn* ChaosVehicle = Cast<AOmegaChaos4x4VehiclePawn>(Hit.GetActor()))
    {
        return ChaosVehicle->EnterVehicle(this);
    }
    AOmegaArcadeVehiclePawn* Vehicle = Cast<AOmegaArcadeVehiclePawn>(Hit.GetActor());
    return Vehicle && Vehicle->EnterVehicle(this);
}

void AProjectOmegaCharacter::TouchSquadOrder(uint8 OrderValue)
{
    if (!GetWorld()) return;

    TArray<AActor*> Controllers;
    UGameplayStatics::GetAllActorsOfClass(GetWorld(), AOmegaSquadAIController::StaticClass(), Controllers);
    const EOmegaSquadOrder Order = OrderValue == 1 ? EOmegaSquadOrder::HoldPosition
        : (OrderValue == 2 ? EOmegaSquadOrder::Regroup : EOmegaSquadOrder::Follow);

    for (AActor* Actor : Controllers)
    {
        if (AOmegaSquadAIController* SquadController = Cast<AOmegaSquadAIController>(Actor))
        {
            SquadController->SetSquadOrder(Order, this);
        }
    }
}

void AProjectOmegaCharacter::HandleHealthDepleted()
{
    GetCharacterMovement()->DisableMovement();
    if (AOmegaSurvivalGameMode* SurvivalMode = GetWorld() ? GetWorld()->GetAuthGameMode<AOmegaSurvivalGameMode>() : nullptr)
    {
        SurvivalMode->HandlePlayerEliminated(this);
    }
}

void AProjectOmegaCharacter::ApplyCameraMode()
{
    if (ThirdPersonCamera)
    {
        ThirdPersonCamera->SetActive(!bFirstPerson);
    }
    if (FirstPersonCamera)
    {
        FirstPersonCamera->SetActive(bFirstPerson);
    }
}

bool AProjectOmegaCharacter::TouchReviveNearbySquadMember()
{
    if (!GetWorld()) return false;

    TArray<AActor*> SquadManagers;
    UGameplayStatics::GetAllActorsOfClass(GetWorld(), AOmegaSquadManager::StaticClass(), SquadManagers);
    for (AActor* Actor : SquadManagers)
    {
        AOmegaSquadManager* SquadManager = Cast<AOmegaSquadManager>(Actor);
        if (IsValid(SquadManager) && SquadManager->ReviveNearestDownedSoldierFrom(GetActorLocation(), 300.0f, 50.0f))
        {
            return true;
        }
    }
    return false;
}
