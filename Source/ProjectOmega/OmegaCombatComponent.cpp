#include "OmegaCombatComponent.h"\n#include "OmegaHealthComponent.h"

#include "Camera/CameraComponent.h"
#include "GameFramework/Actor.h"
#include "GameFramework/Pawn.h"
#include "Kismet/GameplayStatics.h"
#include "Engine/World.h"
#include "TimerManager.h"

UOmegaCombatComponent::UOmegaCombatComponent()
{
    PrimaryComponentTick.bCanEverTick = false;
}

void UOmegaCombatComponent::BeginPlay()
{
    Super::BeginPlay();
    AmmoInMagazine = MagazineCapacity;
    ReserveAmmo = InitialReserveAmmo;
}

void UOmegaCombatComponent::Fire()
{
    APawn* OwnerPawn = Cast<APawn>(GetOwner());
    const UOmegaHealthComponent* Health = GetOwner() ? GetOwner()->FindComponentByClass<UOmegaHealthComponent>() : nullptr;\n    if (!OwnerPawn || !OwnerPawn->IsPlayerControlled() || (Health && Health->IsDead()) || bIsReloading || AmmoInMagazine <= 0)
    {
        if (AmmoInMagazine <= 0 && !bIsReloading) Reload();
        return;
    }

    const float Now = GetWorld() ? GetWorld()->GetTimeSeconds() : 0.0f;
    if (Now - LastFireTime < FireInterval) return;
    LastFireTime = Now;
    --AmmoInMagazine;

    FVector ViewLocation;
    FRotator ViewRotation;
    OwnerPawn->GetActorEyesViewPoint(ViewLocation, ViewRotation);

    FHitResult Hit;
    FCollisionQueryParams Params(SCENE_QUERY_STAT(OmegaWeaponTrace), true, OwnerPawn);
    const FVector End = ViewLocation + ViewRotation.Vector() * Range;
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
    GetWorld()->GetTimerManager().SetTimer(ReloadTimer, this, &UOmegaCombatComponent::FinishReload, ReloadDuration, false);
}

void UOmegaCombatComponent::FinishReload()
{
    const int32 Needed = MagazineCapacity - AmmoInMagazine;
    const int32 Transfer = FMath::Min(Needed, ReserveAmmo);
    AmmoInMagazine += Transfer;
    ReserveAmmo -= Transfer;
    bIsReloading = false;
}
