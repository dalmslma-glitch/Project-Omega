#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Pawn.h"
#include "OmegaTopDown2DPawn.generated.h"

class USphereComponent;
class UFloatingPawnMovement;
class UOmega2DAnimationStateComponent;
class UOmega2DTopDownCameraComponent;
class UOmega2DSpritePresentationComponent;
class UOmegaCombatComponent;
class UOmegaHealthComponent;

/**
 * Isolated playable-pawn foundation for the realistic 2D direct top-down mode.
 * Uses the world XY plane and intentionally does not replace AProjectOmegaCharacter.
 */
UCLASS()
class PROJECTOMEGA_API AOmegaTopDown2DPawn : public APawn
{
    GENERATED_BODY()

public:
    AOmegaTopDown2DPawn();

    virtual void BeginPlay() override;
    virtual void Tick(float DeltaSeconds) override;
    virtual void SetupPlayerInputComponent(UInputComponent* PlayerInputComponent) override;
    virtual void PawnClientRestart() override;

    UFUNCTION(BlueprintCallable, Category="Omega|2D|Movement")
    void TouchMoveTopDown(float Forward, float Right);

    UFUNCTION(BlueprintCallable, Category="Omega|2D|Aim")
    void SetTopDownAimDirection(FVector2D Direction);

    UFUNCTION(BlueprintCallable, Category="Omega|2D|Camera")
    bool ActivateTopDownCamera();
    UFUNCTION(BlueprintCallable, Category="Omega|2D|Combat") void StartTopDownFire();
    UFUNCTION(BlueprintCallable, Category="Omega|2D|Combat") void StopTopDownFire();
    UFUNCTION(BlueprintCallable, Category="Omega|2D|Combat") void ReloadTopDownWeapon();
    UFUNCTION(BlueprintCallable, Category="Omega|2D|Combat") void SetTopDownAiming(bool bAiming);
    UFUNCTION(BlueprintPure, Category="Omega|2D|Combat") UOmegaCombatComponent* GetTopDownCombat() const { return CombatComponent; }
    UFUNCTION(BlueprintPure, Category="Omega|2D|Health") UOmegaHealthComponent* GetTopDownHealth() const { return HealthComponent; }

    UFUNCTION(BlueprintPure, Category="Omega|2D")
    UOmega2DAnimationStateComponent* Get2DAnimationState() const { return AnimationState; }

protected:
    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|2D")
    TObjectPtr<USphereComponent> CollisionRoot;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|2D")
    TObjectPtr<UFloatingPawnMovement> MovementComponent;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|2D")
    TObjectPtr<UOmega2DAnimationStateComponent> AnimationState;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|2D")
    TObjectPtr<UOmega2DTopDownCameraComponent> TopDownCamera;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|2D|Presentation")
    TObjectPtr<UOmega2DSpritePresentationComponent> SpritePresentation;
    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|2D|Combat") TObjectPtr<UOmegaCombatComponent> CombatComponent;
    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|2D|Health") TObjectPtr<UOmegaHealthComponent> HealthComponent;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D|Movement", meta=(ClampMin="1.0"))
    float TopDownMaxSpeed = 520.0f;

private:
    void MoveForward(float Value);
    void MoveRight(float Value);
    UFUNCTION() void HandleTopDownAmmoChanged(int32 MagazineAmmo, int32 ReserveAmmo, bool bReloading);

    FVector2D LastMoveInput = FVector2D::ZeroVector;
    bool bHasAimDirection = false;
};
