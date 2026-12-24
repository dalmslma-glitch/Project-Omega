#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "OmegaCitadelStation.generated.h"

UENUM(BlueprintType)
enum class EOmegaCitadelStationType : uint8
{
    WarRoom,
    Garage,
    EquipmentRoom,
    TrainingYard,
    Helipad
};

DECLARE_DYNAMIC_MULTICAST_DELEGATE_TwoParams(FOmegaCitadelStationActivated, AActor*, InteractingActor, EOmegaCitadelStationType, StationType);

UCLASS(Blueprintable)
class USceneComponent;
class USphereComponent;

class PROJECTOMEGA_API AOmegaCitadelStation : public AActor
{
    GENERATED_BODY()

public:
    AOmegaCitadelStation();

    virtual void OnConstruction(const FTransform& Transform) override;

    /** Call from a mobile interaction button or a Blueprint interaction trace. */
    UFUNCTION(BlueprintCallable, Category = "Omega|Citadel")
    bool Interact(AActor* InteractingActor, int32 UserIndex = 0);

    UFUNCTION(BlueprintPure, Category = "Omega|Citadel")
    FName GetStationId() const { return StationId; }

    UPROPERTY(BlueprintAssignable, Category = "Omega|Citadel")
    FOmegaCitadelStationActivated OnStationActivated;

protected:
    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Omega|Citadel")
    TObjectPtr<USceneComponent> SceneRoot;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Omega|Citadel")
    TObjectPtr<USphereComponent> InteractionVolume;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Omega|Citadel", meta = (ClampMin = "50.0", ClampMax = "500.0"))
    float InteractionRadius = 180.0f;

    UPROPERTY(EditInstanceOnly, BlueprintReadOnly, Category = "Omega|Citadel")
    FName StationId = TEXT("WarRoom");

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Omega|Citadel")
    FText DisplayName;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Omega|Citadel")
    FText InteractionPrompt;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Omega|Citadel")
    EOmegaCitadelStationType StationType = EOmegaCitadelStationType::WarRoom;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Omega|Citadel")
    bool bRequireCharacterActor = true;
};
