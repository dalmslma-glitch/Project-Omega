#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "OmegaCoverAnchor.generated.h"

class UArrowComponent;
class USceneComponent;

UCLASS()
class PROJECTOMEGA_API AOmegaCoverAnchor : public AActor
{
    GENERATED_BODY()

public:
    AOmegaCoverAnchor();

    UFUNCTION(BlueprintPure, Category="Omega|Cover")
    bool IsCoverAvailable() const;

    UFUNCTION(BlueprintCallable, Category="Omega|Cover")
    bool TryReserve(AActor* Requester);

    UFUNCTION(BlueprintCallable, Category="Omega|Cover")
    void ReleaseReservation(AActor* Requester);

    UFUNCTION(BlueprintPure, Category="Omega|Cover")
    FRotator GetCoverFacingRotation() const;

    UFUNCTION(BlueprintPure, Category="Omega|Cover")
    bool ShouldCrouchAtCover() const { return bCrouchAtCover; }

protected:
    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Cover")
    TObjectPtr<USceneComponent> SceneRoot;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Omega|Cover")
    TObjectPtr<UArrowComponent> CoverFacing;

    UPROPERTY(EditInstanceOnly, BlueprintReadOnly, Category="Omega|Cover")
    bool bCrouchAtCover = true;

private:
    UPROPERTY()
    TObjectPtr<AActor> ReservedBy;
};
