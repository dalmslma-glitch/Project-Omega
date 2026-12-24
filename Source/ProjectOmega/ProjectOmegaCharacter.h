#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Character.h"
#include "ProjectOmegaCharacter.generated.h"

class UCameraComponent;
class UOmegaCombatComponent;\nclass UOmegaHealthComponent;
class USpringArmComponent;

UCLASS()
class PROJECTOMEGA_API AProjectOmegaCharacter : public ACharacter
{
    GENERATED_BODY()

public:
    AProjectOmegaCharacter();

    UFUNCTION(BlueprintCallable, Category = "Camera")
    void ToggleCameraPerspective();

    UFUNCTION(BlueprintPure, Category = "Camera")
    bool IsFirstPerson() const { return bFirstPerson; }

protected:
    virtual void BeginPlay() override;
    virtual void SetupPlayerInputComponent(UInputComponent* PlayerInputComponent) override;

    void MoveForward(float Value);
    void MoveRight(float Value);
    void Turn(float Value);
    void LookUp(float Value);
    void ApplyCameraMode();\n\n    UFUNCTION()\n    void HandleHealthDepleted();\n    void IssueSquadOrder(uint8 OrderValue);

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Combat")
    TObjectPtr<UOmegaCombatComponent> CombatComponent;\n\n    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Health")\n    TObjectPtr<UOmegaHealthComponent> HealthComponent;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Camera")
    TObjectPtr<USpringArmComponent> ThirdPersonArm;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Camera")
    TObjectPtr<UCameraComponent> ThirdPersonCamera;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Camera")
    TObjectPtr<UCameraComponent> FirstPersonCamera;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Camera", meta = (ClampMin = "100.0", ClampMax = "600.0"))
    float ThirdPersonDistance = 320.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Camera", meta = (ClampMin = "0.0", ClampMax = "100.0"))
    float FirstPersonEyeHeight = 64.0f;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Camera")
    bool bFirstPerson = false;
};
