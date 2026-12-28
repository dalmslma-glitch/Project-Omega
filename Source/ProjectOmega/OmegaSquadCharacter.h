#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Character.h"
#include "OmegaSquadAnimationProfile.h"
#include "OmegaSquadCharacter.generated.h"

UENUM(BlueprintType)
enum class EOmegaSquadRole : uint8
{
    Rifleman UMETA(DisplayName="Rifleman"),
    Medic UMETA(DisplayName="Medic"),
    Sniper UMETA(DisplayName="Sniper"),
    Support UMETA(DisplayName="Support")
};

class UOmegaCharacterAppearanceComponent;
class UOmegaHealthComponent;
class UOmegaCharacterAppearanceProfile;

UCLASS()
class PROJECTOMEGA_API AOmegaSquadCharacter : public ACharacter
{
    GENERATED_BODY()

public:
    AOmegaSquadCharacter();

protected:
    virtual void PostInitializeComponents() override;
    virtual void BeginPlay() override;

public:

    UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Squad")
    FText SquadCallsign = FText::FromString(TEXT("Omega Soldier"));

    UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Squad")
    FName SquadRole = TEXT("Rifleman");

    UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Squad|Role")
    EOmegaSquadRole SquadRoleType = EOmegaSquadRole::Rifleman;

    UPROPERTY(EditInstanceOnly, BlueprintReadWrite, Category="Omega|Squad", meta=(ClampMin="0"))
    int32 FormationSlotIndex = 0;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Appearance")
    TObjectPtr<UOmegaCharacterAppearanceProfile> DefaultAppearanceProfile = nullptr;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Animation")
    TObjectPtr<UOmegaSquadAnimationProfile> DefaultSquadAnimationProfile = nullptr;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Animation|Movement", meta=(ClampMin="100.0"))
    float SquadWalkSpeed = 390.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Animation|Movement", meta=(ClampMin="100.0"))
    float SquadRunSpeed = 620.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Animation|Movement", meta=(ClampMin="80.0"))
    float SquadCrouchSpeed = 180.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Animation|Movement", meta=(ClampMin="40.0"))
    float SquadProneSpeed = 85.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Squad|Avoidance")
    bool bEnableSquadRVOAvoidance = true;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Squad|Avoidance", meta=(ClampMin="100.0"))
    float SquadAvoidanceRadius = 420.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|Squad|Avoidance", meta=(ClampMin="0.0", ClampMax="1.0"))
    float SquadAvoidanceWeight = 0.8f;

    UPROPERTY(VisibleInstanceOnly, BlueprintReadOnly, Category="Omega|Animation|Movement")
    bool bSquadCrouchMode = false;

    UPROPERTY(VisibleInstanceOnly, BlueprintReadOnly, Category="Omega|Animation|Movement")
    bool bSquadProneMode = false;

    UPROPERTY(VisibleInstanceOnly, BlueprintReadOnly, Category="Omega|Animation|Movement")
    bool bSquadRunMode = false;

    UPROPERTY(VisibleInstanceOnly, BlueprintReadOnly, Category="Omega|Animation|Sniper")
    bool bSquadSniperAiming = false;

    UPROPERTY(VisibleInstanceOnly, BlueprintReadOnly, Category="Omega|Animation|Sniper")
    bool bSquadSniperFiring = false;

    UPROPERTY(VisibleInstanceOnly, BlueprintReadOnly, Category="Omega|Animation|Sniper")
    bool bSquadSniperReloading = false;

    UPROPERTY(VisibleInstanceOnly, BlueprintReadOnly, Category="Omega|Animation|Weapon")
    bool bSquadWeaponAiming = false;

    UPROPERTY(VisibleInstanceOnly, BlueprintReadOnly, Category="Omega|Animation|Weapon")
    bool bSquadWeaponFiring = false;

    UPROPERTY(VisibleInstanceOnly, BlueprintReadOnly, Category="Omega|Animation|Weapon")
    bool bSquadWeaponReloading = false;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Health")
    TObjectPtr<UOmegaHealthComponent> HealthComponent = nullptr;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Appearance")
    TObjectPtr<UOmegaCharacterAppearanceComponent> AppearanceComponent = nullptr;

    UFUNCTION(BlueprintCallable, Category="Omega|Appearance")
    bool ApplyAppearanceProfile(UOmegaCharacterAppearanceProfile* Profile);

    UFUNCTION(BlueprintCallable, Category="Omega|Appearance")
    bool ApplyDefaultAppearanceProfile();

    UFUNCTION(BlueprintCallable, Category="Omega|Animation")
    bool ApplySquadAnimationProfile(UOmegaSquadAnimationProfile* Profile);

    UFUNCTION(BlueprintCallable, Category="Omega|Animation")
    bool ApplyDefaultSquadAnimationProfile();

    UFUNCTION(BlueprintCallable, Category="Omega|Animation|Movement")
    void SetSquadRunMode(bool bShouldRun);

    UFUNCTION(BlueprintCallable, Category="Omega|Squad|Avoidance")
    void SetSquadAvoidanceEnabled(bool bEnabled);

    UFUNCTION(BlueprintCallable, Category="Omega|Squad|Role")
    void SetSquadRole(EOmegaSquadRole NewRole);

    UFUNCTION(BlueprintPure, Category="Omega|Squad|Role")
    EOmegaSquadRole GetSquadRole() const { return SquadRoleType; }

    UFUNCTION(BlueprintPure, Category="Omega|Squad|Role")
    float GetRoleFormationDepthScale() const;

    UFUNCTION(BlueprintPure, Category="Omega|Squad|Role")
    float GetRoleFormationLateralScale() const;

    UFUNCTION(BlueprintPure, Category="Omega|Squad|Role")
    float GetRoleMoveSpeedScale() const;

    UFUNCTION(BlueprintPure, Category="Omega|Animation|Movement")
    bool IsSquadRunMode() const { return bSquadRunMode; }

    UFUNCTION(BlueprintPure, Category="Omega|Animation|Movement")
    float GetSquadPlanarSpeed() const;

    UFUNCTION(BlueprintCallable, Category="Omega|Animation|Stance")
    bool SetSquadCrouchMode(bool bShouldCrouch);

    UFUNCTION(BlueprintPure, Category="Omega|Animation|Stance")
    bool IsSquadCrouchMode() const { return bSquadCrouchMode; }

    UFUNCTION(BlueprintCallable, Category="Omega|Animation|Stance")
    bool SetSquadProneMode(bool bShouldProne);

    UFUNCTION(BlueprintPure, Category="Omega|Animation|Stance")
    bool IsSquadProneMode() const { return bSquadProneMode; }

    UFUNCTION(BlueprintCallable, Category="Omega|Animation|Weapon")
    void SetSquadWeaponAiming(bool bAiming);

    UFUNCTION(BlueprintCallable, Category="Omega|Animation|Weapon")
    void SetSquadWeaponFiring(bool bFiring);

    UFUNCTION(BlueprintCallable, Category="Omega|Animation|Weapon")
    void SetSquadWeaponReloading(bool bReloading);

    UFUNCTION(BlueprintPure, Category="Omega|Animation|Weapon")
    bool IsSquadWeaponBusy() const { return bSquadWeaponReloading; }

    UFUNCTION(BlueprintCallable, Category="Omega|Animation|Sniper")
    void SetSquadSniperAiming(bool bAiming);

    UFUNCTION(BlueprintCallable, Category="Omega|Animation|Sniper")
    void SetSquadSniperFiring(bool bFiring);

    UFUNCTION(BlueprintCallable, Category="Omega|Animation|Sniper")
    void SetSquadSniperReloading(bool bReloading);

    UFUNCTION(BlueprintPure, Category="Omega|Squad")
    int32 GetFormationSlotIndex() const { return FMath::Max(0, FormationSlotIndex); }

private:
    UFUNCTION()
    void HandleSquadHealthDepleted();

    UFUNCTION()
    void HandleSquadRevived();

    float StandingCapsuleHalfHeight = 0.0f;
    FVector StandingMeshRelativeLocation = FVector::ZeroVector;
};
