#pragma once

#include "CoreMinimal.h"
#include "Components/ActorComponent.h"
#include "OmegaCombatComponent.generated.h"

DECLARE_DYNAMIC_MULTICAST_DELEGATE_ThreeParams(FOmegaAmmoChangedSignature, int32, MagazineAmmo, int32, ReserveAmmo, bool, bReloading);

UCLASS(ClassGroup=(Omega), meta=(BlueprintSpawnableComponent))
class PROJECTOMEGA_API UOmegaCombatComponent : public UActorComponent
{
    GENERATED_BODY()

public:
    UOmegaCombatComponent();

    UPROPERTY(BlueprintAssignable, Category="Combat")
    FOmegaAmmoChangedSignature OnAmmoChanged;

    UFUNCTION(BlueprintCallable, Category="Combat")
    void Fire();

    UFUNCTION(BlueprintCallable, Category="Combat")
    void StartFiring();

    UFUNCTION(BlueprintCallable, Category="Combat")
    void StopFiring();

    UFUNCTION(BlueprintCallable, Category="Combat")
    void Reload();

    UFUNCTION(BlueprintCallable, Category="Combat|Ammo")
    int32 AddReserveAmmo(int32 Amount);

    UFUNCTION(BlueprintPure, Category="Combat")
    int32 GetAmmoInMagazine() const { return AmmoInMagazine; }

    UFUNCTION(BlueprintPure, Category="Combat")
    int32 GetReserveAmmo() const { return ReserveAmmo; }

    UFUNCTION(BlueprintPure, Category="Combat")
    bool IsReloading() const { return bIsReloading; }

protected:
    virtual void BeginPlay() override;
    virtual void EndPlay(const EEndPlayReason::Type EndPlayReason) override;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat", meta=(ClampMin="1"))
    int32 MagazineCapacity = 30;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat", meta=(ClampMin="0"))
    int32 InitialReserveAmmo = 120;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat", meta=(ClampMin="0"))
    int32 MaximumReserveAmmo = 360;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat", meta=(ClampMin="0.01"))
    float Damage = 24.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat", meta=(ClampMin="100.0"))
    float Range = 12000.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat", meta=(ClampMin="0.01"))
    float FireInterval = 0.12f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Combat", meta=(ClampMin="0.1"))
    float ReloadDuration = 1.8f;

private:
    void FinishReload();

    int32 AmmoInMagazine = 0;
    int32 ReserveAmmo = 0;
    bool bIsReloading = false;
    float LastFireTime = -1000.0f;
    FTimerHandle ReloadTimer;
    FTimerHandle FireTimer;
};