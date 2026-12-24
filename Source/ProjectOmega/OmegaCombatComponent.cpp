#include "OmegaCombatComponent.h"
#include "OmegaHealthComponent.h"

#include "Camera/CameraComponent.h"
#include "Engine/World.h"
#include "GameFramework/Actor.h"
#include "GameFramework/Pawn.h"
#include "Kismet/GameplayStatics.h"
#include "TimerManager.h"

UOmegaCombatComponent::UOmegaCombatComponent()
{
    PrimaryComponentTick.bCanEverTick = false;
}

void UOmegaCombatComponent::EndPlay(const EEndPlayReason::Type EndPlayReason)
{
    if (GetWorld())
    {
        GetWorld()->GetTimerManager().ClearTimer(FireTimer);
        GetWorld()->GetTimerManager().ClearTimer(ReloadTimer);
    }
    Super::EndPlay(EndPlayReason);
}

void UOmegaCombatComponent::BeginPlay()
{
    Super::BeginPlay();
    AmmoInMagazine = MagazineCapacity;
    ReserveAmmo = FMath::Clamp(InitialReserveAmmo, 0, MaximumReserveAmmo);
    OnAmmoChanged.Broadcast(AmmoInMagazine, ReserveAmmo, bIsReloading);
}

int32 UOmegaCombatComponent::AddReserveAmmo(int32 Amount)
{
    if (Amount <= 0 || ReserveAmmo >= MaximumReserveAmmo) return 0;

    const int32 AddedAmmo = FMath::Min(Amount, MaximumReserveAmmo - ReserveAmmo);
    ReserveAmmo += AddedAmmo;
    OnAmmoChanged.Broadcast(AmmoInMagazine, ReserveAmmo, bIsReloading);
    return AddedAmmo;
}

void UOmegaCombatComponent::StartFiring()
{
    if (!GetWorld()) return;
    StopFiring();
    Fire();
    GetWorld()->GetTimerManager().SetTimer(
        FireTimer, this, &UOmegaCombatComponent::Fire, FMath::Max(0.01f, FireInterval), true);
}

void UOmegaCombatComponent::StopFiring()
{
    if (GetWorld()) GetWorld()->GetTimerManager().ClearTimer(FireTimer);
}

void UOmegaCombatComponent::Fire()
{
    APawn* OwnerPawn = Cast<APawn>(GetOwner());
    const UOmegaHealthComponent* Health = GetOwner() ? GetOwner()->FindComponentByClass<UOmegaHealthComponent>() : nullptr;
    if (!OwnerPawn || !OwnerPawn->IsPlayerControlled() || (Health && Health->IsDead()) || bIsReloading || AmmoInMagazine <= 0)
    {
        if (AmmoInMagazine <= 0 && !bIsReloading) Reload();
        return;
    }

    const float Now = GetWorld() ? GetWorld()->GetTimeSeconds() : 0.0f;
    if (Now - LastFireTime < FireInterval) return;
    LastFireTime = Now;
    --AmmoInMagazine;
    OnAmmoChanged.Broadcast(AmmoInMagazine, ReserveAmmo, bIsReloading);

    // Trace from the active player view so the impact follows the screen reticle
    // in both first-person and over-the-shoulder camera modes.
    FVector ViewLocation;
    FRotator ViewRotation;
    if (AController* OwnerController = OwnerPawn->GetController())
    {
        OwnerController->GetPlayerViewPoint(ViewLocation, ViewRotation);
    }
    else
    {
        OwnerPawn->GetActorEyesViewPoint(ViewLocation, ViewRotation);
    }

    FHitResult Hit;
    FCollisionQueryParams Params(SCENE_QUERY_STAT(OmegaWeaponTrace), true, OwnerPawn);
    Params.AddIgnoredActor(GetOwner());
    const FVector End = ViewLocation + ViewRotation.Vector() * FMath::Max(100.0f, Range);
    if (GetWorld()->LineTraceSingleByChannel(Hit, ViewLocation, End, ECC_Visibility, Params) && Hit.GetActor())
    {
        UGameplayStatics::ApplyPointDamage(
            Hit.GetActor(), Damage, ViewRotation.Vector(), Hit,
            OwnerPawn->GetController(), GetOwner(), nullptr);
    }
}

void UOmegaCombatComponent::Reload()
{
    if (bIsReloading || AmmoInMagazine >= MagazineCapacity || ReserveAmmo <= 0 || !GetWorld()) return;
    bIsReloading = true;
    OnAmmoChanged.Broadcast(AmmoInMagazine, ReserveAmmo, bIsReloading);
    GetWorld()->GetTimerManager().SetTimer(ReloadTimer, this, &UOmegaCombatComponent::FinishReload, ReloadDuration, false);
}

void UOmegaCombatComponent::FinishReload()
{
    const int32 Needed = MagazineCapacity - AmmoInMagazine;
    const int32 Transfer = FMath::Min(Needed, ReserveAmmo);
    AmmoInMagazine += Transfer;
    ReserveAmmo -= Transfer;
    bIsReloading = false;
    OnAmmoChanged.Broadcast(AmmoInMagazine, ReserveAmmo, bIsReloading);
}
