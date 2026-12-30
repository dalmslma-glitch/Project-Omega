#include "OmegaCombatComponent.h"
#include "OmegaHealthComponent.h"

#include "Engine/World.h"
#include "GameFramework/Actor.h"
#include "GameFramework/Controller.h"
#include "GameFramework/Pawn.h"
#include "Kismet/GameplayStatics.h"
#include "Sound/SoundBase.h"
#include "TimerManager.h"

UOmegaCombatComponent::UOmegaCombatComponent()
{
    PrimaryComponentTick.bCanEverTick = false;

    FOmegaWeaponSlotDefinition Rifle;
    Rifle.WeaponId = TEXT("omega_rifle");
    Rifle.DisplayName = FText::FromString(TEXT("Omega Assault Rifle"));
    Rifle.MagazineCapacity = 30;
    Rifle.InitialReserveAmmo = 150;
    Rifle.MaximumReserveAmmo = 360;
    Rifle.Damage = 24.0f;
    Rifle.Range = 12000.0f;
    Rifle.FireInterval = 0.12f;
    Rifle.ReloadDuration = 1.8f;
    WeaponSlots.Add(Rifle);

    FOmegaWeaponSlotDefinition Sidearm;
    Sidearm.WeaponId = TEXT("omega_sidearm");
    Sidearm.DisplayName = FText::FromString(TEXT("Omega Sidearm"));
    Sidearm.MagazineCapacity = 12;
    Sidearm.InitialReserveAmmo = 48;
    Sidearm.MaximumReserveAmmo = 120;
    Sidearm.Damage = 18.0f;
    Sidearm.Range = 7000.0f;
    Sidearm.FireInterval = 0.28f;
    Sidearm.ReloadDuration = 1.35f;
    WeaponSlots.Add(Sidearm);

    FOmegaWeaponSlotDefinition Precision;
    Precision.WeaponId = TEXT("omega_precision");
    Precision.DisplayName = FText::FromString(TEXT("Omega Precision Rifle"));
    Precision.MagazineCapacity = 5;
    Precision.InitialReserveAmmo = 25;
    Precision.MaximumReserveAmmo = 60;
    Precision.Damage = 85.0f;
    Precision.Range = 20000.0f;
    Precision.FireInterval = 0.9f;
    Precision.ReloadDuration = 2.2f;
    WeaponSlots.Add(Precision);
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

    MagazineAmmoByWeapon.Reset();
    ReserveAmmoByWeapon.Reset();
    for (const FOmegaWeaponSlotDefinition& Weapon : WeaponSlots)
    {
        MagazineAmmoByWeapon.Add(FMath::Max(1, Weapon.MagazineCapacity));
        ReserveAmmoByWeapon.Add(FMath::Clamp(Weapon.InitialReserveAmmo, 0, FMath::Max(0, Weapon.MaximumReserveAmmo)));
    }

    ActiveWeaponIndex = FMath::Clamp(ActiveWeaponIndex, 0, FMath::Max(0, WeaponSlots.Num() - 1));
    BroadcastWeaponState();
}

const FOmegaWeaponSlotDefinition* UOmegaCombatComponent::GetActiveWeaponDefinition() const
{
    return WeaponSlots.IsValidIndex(ActiveWeaponIndex) ? &WeaponSlots[ActiveWeaponIndex] : nullptr;
}

FName UOmegaCombatComponent::GetActiveWeaponId() const
{
    const FOmegaWeaponSlotDefinition* Weapon = GetActiveWeaponDefinition();
    return Weapon ? Weapon->WeaponId : NAME_None;
}

FText UOmegaCombatComponent::GetActiveWeaponDisplayName() const
{
    const FOmegaWeaponSlotDefinition* Weapon = GetActiveWeaponDefinition();
    return Weapon ? Weapon->DisplayName : FText::GetEmpty();
}

int32 UOmegaCombatComponent::GetAmmoInMagazine() const
{
    return MagazineAmmoByWeapon.IsValidIndex(ActiveWeaponIndex) ? MagazineAmmoByWeapon[ActiveWeaponIndex] : 0;
}

int32 UOmegaCombatComponent::GetReserveAmmo() const
{
    return ReserveAmmoByWeapon.IsValidIndex(ActiveWeaponIndex) ? ReserveAmmoByWeapon[ActiveWeaponIndex] : 0;
}

void UOmegaCombatComponent::BroadcastWeaponState()
{
    OnWeaponChanged.Broadcast(ActiveWeaponIndex, GetActiveWeaponId(), GetActiveWeaponDisplayName());
    OnAmmoChanged.Broadcast(GetAmmoInMagazine(), GetReserveAmmo(), bIsReloading);
}

bool UOmegaCombatComponent::SwitchWeapon(int32 WeaponIndex)
{
    if (!WeaponSlots.IsValidIndex(WeaponIndex) || WeaponIndex == ActiveWeaponIndex)
    {
        return false;
    }

    StopFiring();
    if (GetWorld())
    {
        GetWorld()->GetTimerManager().ClearTimer(ReloadTimer);
    }
    bIsReloading = false;
    ActiveWeaponIndex = WeaponIndex;
    LastFireTime = -1000.0f;
    if (const FOmegaWeaponSlotDefinition* NewWeapon = GetActiveWeaponDefinition(); NewWeapon && NewWeapon->EquipSound)
    {
        if (const AActor* OwnerActor = GetOwner())
        {
            UGameplayStatics::PlaySoundAtLocation(this, NewWeapon->EquipSound, OwnerActor->GetActorLocation());
        }
    }
    BroadcastWeaponState();
    return true;
}

void UOmegaCombatComponent::NextWeapon()
{
    if (WeaponSlots.Num() > 1)
    {
        SwitchWeapon((ActiveWeaponIndex + 1) % WeaponSlots.Num());
    }
}

void UOmegaCombatComponent::PreviousWeapon()
{
    if (WeaponSlots.Num() > 1)
    {
        SwitchWeapon((ActiveWeaponIndex - 1 + WeaponSlots.Num()) % WeaponSlots.Num());
    }
}

int32 UOmegaCombatComponent::AddReserveAmmo(int32 Amount)
{
    const FOmegaWeaponSlotDefinition* Weapon = GetActiveWeaponDefinition();
    if (!Weapon || !ReserveAmmoByWeapon.IsValidIndex(ActiveWeaponIndex) || Amount <= 0)
    {
        return 0;
    }

    int32& Reserve = ReserveAmmoByWeapon[ActiveWeaponIndex];
    const int32 AddedAmmo = FMath::Min(Amount, FMath::Max(0, Weapon->MaximumReserveAmmo - Reserve));
    Reserve += AddedAmmo;
    OnAmmoChanged.Broadcast(GetAmmoInMagazine(), Reserve, bIsReloading);
    return AddedAmmo;
}

void UOmegaCombatComponent::SetFiringDirectionOverride(FVector Direction)
{
    FiringDirectionOverride = Direction.GetSafeNormal();
    bHasFiringDirectionOverride = !FiringDirectionOverride.IsNearlyZero();
}

void UOmegaCombatComponent::StartFiring()
{
    const FOmegaWeaponSlotDefinition* Weapon = GetActiveWeaponDefinition();
    if (!GetWorld() || !Weapon) return;

    StopFiring();
    Fire();
    GetWorld()->GetTimerManager().SetTimer(
        FireTimer, this, &UOmegaCombatComponent::Fire, FMath::Max(0.01f, Weapon->FireInterval), true);
}

void UOmegaCombatComponent::StopFiring()
{
    if (GetWorld()) GetWorld()->GetTimerManager().ClearTimer(FireTimer);
}

void UOmegaCombatComponent::Fire()
{
    APawn* OwnerPawn = Cast<APawn>(GetOwner());
    const FOmegaWeaponSlotDefinition* Weapon = GetActiveWeaponDefinition();
    const UOmegaHealthComponent* Health = GetOwner() ? GetOwner()->FindComponentByClass<UOmegaHealthComponent>() : nullptr;
    if (!OwnerPawn || !Weapon || !MagazineAmmoByWeapon.IsValidIndex(ActiveWeaponIndex)
        || !OwnerPawn->IsPlayerControlled() || (Health && Health->IsDead()) || bIsReloading
        || MagazineAmmoByWeapon[ActiveWeaponIndex] <= 0)
    {
        if (Weapon && GetAmmoInMagazine() <= 0 && !bIsReloading)
        {
            if (Weapon->EmptyMagazineSound)
            {
                if (const AActor* OwnerActor = GetOwner())
                {
                    UGameplayStatics::PlaySoundAtLocation(this, Weapon->EmptyMagazineSound, OwnerActor->GetActorLocation());
                }
            }
            Reload();
        }
        return;
    }

    const float Now = GetWorld() ? GetWorld()->GetTimeSeconds() : 0.0f;
    if (Now - LastFireTime < Weapon->FireInterval) return;
    LastFireTime = Now;
    --MagazineAmmoByWeapon[ActiveWeaponIndex];
    OnAmmoChanged.Broadcast(GetAmmoInMagazine(), GetReserveAmmo(), bIsReloading);

    FVector ViewLocation;
    FVector ShotDirection;
    if (bHasFiringDirectionOverride)
    {
        // Top-down shots travel on the XY gameplay plane, not along the overhead camera's -Z view.
        ViewLocation = OwnerPawn->GetActorLocation() + FVector(0.0f, 0.0f, 45.0f);
        ShotDirection = FiringDirectionOverride;
    }
    else
    {
        FRotator ViewRotation;
        if (AController* OwnerController = OwnerPawn->GetController())
        {
            OwnerController->GetPlayerViewPoint(ViewLocation, ViewRotation);
        }
        else
        {
            OwnerPawn->GetActorEyesViewPoint(ViewLocation, ViewRotation);
        }
        ShotDirection = ViewRotation.Vector();
    }

    if (Weapon->FireSound)
    {
        UGameplayStatics::PlaySoundAtLocation(this, Weapon->FireSound, ViewLocation);
    }

    FHitResult Hit;
    FCollisionQueryParams Params(SCENE_QUERY_STAT(OmegaWeaponTrace), true, OwnerPawn);
    Params.AddIgnoredActor(GetOwner());
    const FVector End = ViewLocation + ShotDirection * FMath::Max(100.0f, Weapon->Range);
    if (GetWorld()->LineTraceSingleByChannel(Hit, ViewLocation, End, ECC_Visibility, Params) && Hit.GetActor())
    {
        UGameplayStatics::ApplyPointDamage(
            Hit.GetActor(), Weapon->Damage, ShotDirection, Hit,
            OwnerPawn->GetController(), GetOwner(), nullptr);
    }
}

void UOmegaCombatComponent::Reload()
{
    const FOmegaWeaponSlotDefinition* Weapon = GetActiveWeaponDefinition();
    if (!Weapon || bIsReloading || GetAmmoInMagazine() >= Weapon->MagazineCapacity
        || GetReserveAmmo() <= 0 || !GetWorld()) return;

    bIsReloading = true;
    if (Weapon->ReloadSound)
    {
        if (const AActor* OwnerActor = GetOwner())
        {
            UGameplayStatics::PlaySoundAtLocation(this, Weapon->ReloadSound, OwnerActor->GetActorLocation());
        }
    }
    OnAmmoChanged.Broadcast(GetAmmoInMagazine(), GetReserveAmmo(), bIsReloading);
    GetWorld()->GetTimerManager().SetTimer(
        ReloadTimer, this, &UOmegaCombatComponent::FinishReload, FMath::Max(0.1f, Weapon->ReloadDuration), false);
}

void UOmegaCombatComponent::FinishReload()
{
    const FOmegaWeaponSlotDefinition* Weapon = GetActiveWeaponDefinition();
    if (!Weapon || !MagazineAmmoByWeapon.IsValidIndex(ActiveWeaponIndex)
        || !ReserveAmmoByWeapon.IsValidIndex(ActiveWeaponIndex))
    {
        bIsReloading = false;
        return;
    }

    const int32 Needed = FMath::Max(0, Weapon->MagazineCapacity - MagazineAmmoByWeapon[ActiveWeaponIndex]);
    const int32 Transfer = FMath::Min(Needed, ReserveAmmoByWeapon[ActiveWeaponIndex]);
    MagazineAmmoByWeapon[ActiveWeaponIndex] += Transfer;
    ReserveAmmoByWeapon[ActiveWeaponIndex] -= Transfer;
    bIsReloading = false;
    OnAmmoChanged.Broadcast(GetAmmoInMagazine(), GetReserveAmmo(), bIsReloading);
}
