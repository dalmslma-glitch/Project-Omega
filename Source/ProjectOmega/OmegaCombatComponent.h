#pragma once

#include "CoreMinimal.h"
#include "Components/ActorComponent.h"
#include "OmegaCombatComponent.generated.h"

class USoundBase;

DECLARE_DYNAMIC_MULTICAST_DELEGATE_ThreeParams(FOmegaAmmoChangedSignature, int32, MagazineAmmo, int32, ReserveAmmo, bool, bReloading);
DECLARE_DYNAMIC_MULTICAST_DELEGATE_ThreeParams(FOmegaWeaponChangedSignature, int32, WeaponIndex, FName, WeaponId, FText, DisplayName);

/** Per-weapon gameplay tuning. Values are fictional game-balance settings. */
USTRUCT(BlueprintType)
struct PROJECTOMEGA_API FOmegaWeaponSlotDefinition
{
    GENERATED_BODY()

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat|Weapons")
    FName WeaponId = NAME_None;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat|Weapons")
    FText DisplayName;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat|Weapons", meta=(ClampMin="1"))
    int32 MagazineCapacity = 30;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat|Weapons", meta=(ClampMin="0"))
    int32 InitialReserveAmmo = 120;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat|Weapons", meta=(ClampMin="0"))
    int32 MaximumReserveAmmo = 360;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat|Weapons", meta=(ClampMin="0.01"))
    float Damage = 24.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat|Weapons", meta=(ClampMin="100.0"))
    float Range = 12000.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat|Weapons", meta=(ClampMin="0.01"))
    float FireInterval = 0.12f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat|Weapons", meta=(ClampMin="0.1"))
    float ReloadDuration = 1.8f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat|Weapons")
    TObjectPtr<USoundBase> FireSound = nullptr;\n\n    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat|Audio")\n    TObjectPtr<USoundBase> ReloadSound = nullptr;\n\n    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat|Audio")\n    TObjectPtr<USoundBase> EquipSound = nullptr;\n\n    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat|Audio")\n    TObjectPtr<USoundBase> EmptyMagazineSound = nullptr;
};

UCLASS(ClassGroup=(Omega), meta=(BlueprintSpawnableComponent))
class PROJECTOMEGA_API UOmegaCombatComponent : public UActorComponent
{
    GENERATED_BODY()

public:
    UOmegaCombatComponent();

    UPROPERTY(BlueprintAssignable, Category="Combat")
    FOmegaAmmoChangedSignature OnAmmoChanged;

    UPROPERTY(BlueprintAssignable, Category="Combat|Weapons")
    FOmegaWeaponChangedSignature OnWeaponChanged;

    UFUNCTION(BlueprintCallable, Category="Combat")
    void Fire();

    UFUNCTION(BlueprintCallable, Category="Combat")
    void StartFiring();

    UFUNCTION(BlueprintCallable, Category="Combat")
    void StopFiring();

    UFUNCTION(BlueprintCallable, Category="Combat")
    void Reload();
    UFUNCTION(BlueprintCallable, Category="Combat|Aim")
    void SetFiringDirectionOverride(FVector Direction);

    UFUNCTION(BlueprintCallable, Category="Combat|Weapons")
    bool SwitchWeapon(int32 WeaponIndex);

    UFUNCTION(BlueprintCallable, Category="Combat|Weapons")
    void NextWeapon();

    UFUNCTION(BlueprintCallable, Category="Combat|Weapons")
    void PreviousWeapon();

    UFUNCTION(BlueprintPure, Category="Combat|Weapons")
    int32 GetActiveWeaponIndex() const { return ActiveWeaponIndex; }

    UFUNCTION(BlueprintPure, Category="Combat|Weapons")
    int32 GetWeaponCount() const { return WeaponSlots.Num(); }

    UFUNCTION(BlueprintPure, Category="Combat|Weapons")
    FName GetActiveWeaponId() const;

    UFUNCTION(BlueprintPure, Category="Combat|Weapons")
    FText GetActiveWeaponDisplayName() const;

    UFUNCTION(BlueprintCallable, Category="Combat|Ammo")
    int32 AddReserveAmmo(int32 Amount);

    UFUNCTION(BlueprintPure, Category="Combat")
    int32 GetAmmoInMagazine() const;

    UFUNCTION(BlueprintPure, Category="Combat")
    int32 GetReserveAmmo() const;

    UFUNCTION(BlueprintPure, Category="Combat")
    bool IsReloading() const { return bIsReloading; }

protected:
    virtual void BeginPlay() override;
    virtual void EndPlay(const EEndPlayReason::Type EndPlayReason) override;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat|Weapons")
    TArray<FOmegaWeaponSlotDefinition> WeaponSlots;

private:
    void FinishReload();
    const FOmegaWeaponSlotDefinition* GetActiveWeaponDefinition() const;
    void BroadcastWeaponState();

    TArray<int32> MagazineAmmoByWeapon;
    TArray<int32> ReserveAmmoByWeapon;
    int32 ActiveWeaponIndex = 0;
    bool bIsReloading = false;
    FVector FiringDirectionOverride = FVector::ZeroVector;
    bool bHasFiringDirectionOverride = false;
    float LastFireTime = -1000.0f;
    FTimerHandle ReloadTimer;
    FTimerHandle FireTimer;
};