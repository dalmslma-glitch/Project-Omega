#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "OmegaMenuStageDirector.generated.h"

class UCameraComponent;
class USceneComponent;

/**
 * Runtime camera and staging controller for the authored main-menu level.
 * Place one instance in L_MainMenu and assign the scene references in the editor.
 */
UCLASS()
class PROJECTOMEGA_API AOmegaMenuStageDirector : public AActor
{
    GENERATED_BODY()

public:
    AOmegaMenuStageDirector();

    virtual void Tick(float DeltaSeconds) override;

    UFUNCTION(BlueprintCallable, Category = "Omega|Menu")
    void SkipIntro();

    UFUNCTION(BlueprintCallable, Category = "Omega|Menu")
    void StartCampaign();

protected:
    virtual void BeginPlay() override;

    UFUNCTION(BlueprintImplementableEvent, Category = "Omega|Menu")
    void NotifyCampaignMapUnavailable();

private:
    UPROPERTY(VisibleAnywhere, Category = "Menu Camera")
    TObjectPtr<USceneComponent> SceneRoot;

    UPROPERTY(VisibleAnywhere, Category = "Menu Camera")
    TObjectPtr<UCameraComponent> MenuCamera;

    UPROPERTY(EditInstanceOnly, BlueprintReadOnly, Category = "Stage", meta = (AllowPrivateAccess = "true"))
    TObjectPtr<AActor> CommanderActor;

    UPROPERTY(EditInstanceOnly, BlueprintReadOnly, Category = "Stage", meta = (AllowPrivateAccess = "true"))
    TArray<TObjectPtr<AActor>> SquadActors;

    UPROPERTY(EditInstanceOnly, BlueprintReadOnly, Category = "Stage", meta = (AllowPrivateAccess = "true"))
    TObjectPtr<AActor> HelicopterActor;

    UPROPERTY(EditInstanceOnly, BlueprintReadOnly, Category = "Stage", meta = (AllowPrivateAccess = "true"))
    TObjectPtr<AActor> TankActor;

    UPROPERTY(EditInstanceOnly, BlueprintReadOnly, Category = "Stage", meta = (AllowPrivateAccess = "true"))
    TObjectPtr<USceneComponent> HelicopterRotor;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Menu Camera", meta = (AllowPrivateAccess = "true", ClampMin = "1.0", ClampMax = "30.0"))
    FVector CameraStartOffset = FVector(-650.0f, 0.0f, 210.0f);

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Menu Camera", meta = (AllowPrivateAccess = "true"))
    FVector CameraEndOffset = FVector(-470.0f, 0.0f, 175.0f);

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Menu Camera", meta = (AllowPrivateAccess = "true"))
    FRotator CameraLocalRotation = FRotator(-8.0f, 0.0f, 0.0f);

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Menu Camera", meta = (AllowPrivateAccess = "true", ClampMin = "0.5", ClampMax = "30.0"))
    float IntroDuration = 7.0f;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Menu Camera", meta = (AllowPrivateAccess = "true", ClampMin = "0.0", ClampMax = "3.0"))
    float CameraBlendSeconds = 0.8f;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Stage Motion", meta = (AllowPrivateAccess = "true", ClampMin = "0.0", ClampMax = "1440.0"))
    float RotorDegreesPerSecond = 540.0f;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Campaign")
    FName CampaignMap = NAME_None;

    float IntroElapsed = 0.0f;
    bool bIntroFinished = false;

    void ApplyCameraAtAlpha(float Alpha);
};
