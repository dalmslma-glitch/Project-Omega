#pragma once

#include "CoreMinimal.h"
#include "Components/ActorComponent.h"
#include "Omega2DAnimationStateComponent.h"
#include "Omega2DSpritePresentationComponent.generated.h"

class UMaterialInstanceDynamic;
class UMaterialInterface;
class UStaticMesh;
class UStaticMeshComponent;
class UTexture2D;

USTRUCT(BlueprintType)
struct FOmega2DSpriteSequence
{
    GENERATED_BODY()

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D Sprite")
    EOmega2DAnimationState State = EOmega2DAnimationState::Idle;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D Sprite")
    EOmega2DFacing Facing = EOmega2DFacing::South;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D Sprite")
    TArray<TSoftObjectPtr<UTexture2D>> Frames;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D Sprite", meta=(ClampMin="1.0", ClampMax="60.0"))
    float FramesPerSecond = 10.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D Sprite")
    bool bLoop = true;
};

/**
 * Engine-only top-down sprite presenter. It displays authored texture frames on
 * an XY plane and reads gameplay state/facing from UOmega2DAnimationStateComponent.
 * The supplied material must be translucent/masked and expose SpriteTexture.
 */
UCLASS(ClassGroup=(Omega), BlueprintType, Blueprintable, meta=(BlueprintSpawnableComponent))
class PROJECTOMEGA_API UOmega2DSpritePresentationComponent : public UActorComponent
{
    GENERATED_BODY()

public:
    UOmega2DSpritePresentationComponent();

    virtual void BeginPlay() override;
    virtual void TickComponent(float DeltaTime, ELevelTick TickType, FActorComponentTickFunction* ThisTickFunction) override;
    virtual void EndPlay(const EEndPlayReason::Type EndPlayReason) override;

    UFUNCTION(BlueprintCallable, Category="Omega|2D Sprite")
    void RefreshSprite();

protected:
    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D Sprite")
    TSoftObjectPtr<UStaticMesh> SpritePlaneMesh;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D Sprite")
    TSoftObjectPtr<UMaterialInterface> SpriteMaterial;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D Sprite")
    FName TextureParameterName = TEXT("SpriteTexture");

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D Sprite")
    TArray<FOmega2DSpriteSequence> Sequences;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D Sprite", meta=(ClampMin="0.0"))
    float PlaneHeightOffset = 8.0f;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category="Omega|2D Sprite")
    FVector2D SpriteSize = FVector2D(120.0f, 120.0f);

private:
    const FOmega2DSpriteSequence* FindSequence(EOmega2DAnimationState State, EOmega2DFacing Facing) const;
    bool ApplySequence(const FOmega2DSpriteSequence* Sequence, bool bResetFrame);
    void ApplyCurrentFrame();

    UPROPERTY(Transient)
    TObjectPtr<UStaticMeshComponent> SpriteMeshComponent;

    UPROPERTY(Transient)
    TObjectPtr<UMaterialInstanceDynamic> DynamicMaterial;

    UPROPERTY(Transient)
    TObjectPtr<UOmega2DAnimationStateComponent> AnimationState;

    EOmega2DAnimationState ActiveState = EOmega2DAnimationState::Idle;
    EOmega2DFacing ActiveFacing = EOmega2DFacing::South;
    int32 ActiveFrame = INDEX_NONE;
    float FrameAccumulator = 0.0f;
    bool bHasActiveSequence = false;
};
