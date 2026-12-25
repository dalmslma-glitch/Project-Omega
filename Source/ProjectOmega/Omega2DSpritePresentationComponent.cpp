#include "Omega2DSpritePresentationComponent.h"

#include "Components/SceneComponent.h"
#include "Components/StaticMeshComponent.h"
#include "Engine/StaticMesh.h"
#include "Engine/Texture2D.h"
#include "Materials/MaterialInstanceDynamic.h"
#include "Materials/MaterialInterface.h"

UOmega2DSpritePresentationComponent::UOmega2DSpritePresentationComponent()
{
    PrimaryComponentTick.bCanEverTick = true;
    PrimaryComponentTick.bStartWithTickEnabled = true;
    SpritePlaneMesh = TSoftObjectPtr<UStaticMesh>(FSoftObjectPath(TEXT("/Engine/BasicShapes/Plane.Plane")));
}

void UOmega2DSpritePresentationComponent::BeginPlay()
{
    Super::BeginPlay();

    AActor* Owner = GetOwner();
    if (!Owner)
    {
        SetComponentTickEnabled(false);
        return;
    }

    AnimationState = Owner->FindComponentByClass<UOmega2DAnimationStateComponent>();
    UStaticMesh* Plane = SpritePlaneMesh.LoadSynchronous();
    UMaterialInterface* Material = SpriteMaterial.LoadSynchronous();
    USceneComponent* Root = Owner->GetRootComponent();

    if (!AnimationState || !Plane || !Material || !Root)
    {
        UE_LOG(LogTemp, Warning, TEXT("Omega 2D sprite presenter on %s is not configured: animation state, plane mesh, root and sprite material are required."), *Owner->GetName());
        SetComponentTickEnabled(false);
        return;
    }

    SpriteMeshComponent = NewObject<UStaticMeshComponent>(Owner, TEXT("OmegaTopDownSpriteVisual"));
    if (!SpriteMeshComponent)
    {
        SetComponentTickEnabled(false);
        return;
    }

    SpriteMeshComponent->SetMobility(EComponentMobility::Movable);
    SpriteMeshComponent->SetStaticMesh(Plane);
    SpriteMeshComponent->SetCollisionEnabled(ECollisionEnabled::NoCollision);
    SpriteMeshComponent->SetGenerateOverlapEvents(false);
    SpriteMeshComponent->SetCastShadow(false);
    SpriteMeshComponent->SetReceivesDecals(false);
    SpriteMeshComponent->SetupAttachment(Root);
    SpriteMeshComponent->SetRelativeLocation(FVector(0.0f, 0.0f, PlaneHeightOffset));
    SpriteMeshComponent->SetRelativeScale3D(FVector(SpriteSize.X / 100.0f, SpriteSize.Y / 100.0f, 1.0f));
    SpriteMeshComponent->RegisterComponent();

    DynamicMaterial = UMaterialInstanceDynamic::Create(Material, this);
    if (!DynamicMaterial)
    {
        SpriteMeshComponent->SetVisibility(false);
        SetComponentTickEnabled(false);
        return;
    }

    SpriteMeshComponent->SetMaterial(0, DynamicMaterial);
    RefreshSprite();
}

void UOmega2DSpritePresentationComponent::TickComponent(float DeltaTime, ELevelTick TickType, FActorComponentTickFunction* ThisTickFunction)
{
    Super::TickComponent(DeltaTime, TickType, ThisTickFunction);

    // Poll the presentation-neutral state so movement/aim/combat transitions select a new sequence.
    RefreshSprite();

    if (!bHasActiveSequence || !AnimationState)
    {
        return;
    }

    const FOmega2DSpriteSequence* Sequence = FindSequence(ActiveState, ActiveFacing);
    if (!Sequence || Sequence->Frames.Num() < 2)
    {
        return;
    }

    const float FrameDuration = 1.0f / FMath::Max(1.0f, Sequence->FramesPerSecond);
    FrameAccumulator += DeltaTime;

    while (FrameAccumulator >= FrameDuration)
    {
        FrameAccumulator -= FrameDuration;
        if (ActiveFrame + 1 < Sequence->Frames.Num())
        {
            ++ActiveFrame;
        }
        else if (Sequence->bLoop)
        {
            ActiveFrame = 0;
        }
        else
        {
            ActiveFrame = Sequence->Frames.Num() - 1;
            FrameAccumulator = 0.0f;
            break;
        }
        ApplyCurrentFrame();
    }
}

void UOmega2DSpritePresentationComponent::EndPlay(const EEndPlayReason::Type EndPlayReason)
{
    if (SpriteMeshComponent)
    {
        SpriteMeshComponent->DestroyComponent();
        SpriteMeshComponent = nullptr;
    }
    DynamicMaterial = nullptr;
    Super::EndPlay(EndPlayReason);
}

const FOmega2DSpriteSequence* UOmega2DSpritePresentationComponent::FindSequence(EOmega2DAnimationState State, EOmega2DFacing Facing) const
{
    for (const FOmega2DSpriteSequence& Sequence : Sequences)
    {
        if (Sequence.State == State && Sequence.Facing == Facing && !Sequence.Frames.IsEmpty())
        {
            return &Sequence;
        }
    }
    return nullptr;
}

bool UOmega2DSpritePresentationComponent::ApplySequence(const FOmega2DSpriteSequence* Sequence, bool bResetFrame)
{
    if (!Sequence || Sequence->Frames.IsEmpty() || !DynamicMaterial || !SpriteMeshComponent)
    {
        bHasActiveSequence = false;
        if (SpriteMeshComponent) SpriteMeshComponent->SetVisibility(false);
        return false;
    }

    if (bResetFrame)
    {
        ActiveFrame = 0;
        FrameAccumulator = 0.0f;
    }

    ActiveState = Sequence->State;
    ActiveFacing = Sequence->Facing;
    bHasActiveSequence = true;
    SpriteMeshComponent->SetVisibility(true);
    ApplyCurrentFrame();
    return true;
}

void UOmega2DSpritePresentationComponent::ApplyCurrentFrame()
{
    const FOmega2DSpriteSequence* Sequence = FindSequence(ActiveState, ActiveFacing);
    if (!Sequence || !Sequence->Frames.IsValidIndex(ActiveFrame) || !DynamicMaterial)
    {
        return;
    }

    UTexture2D* Texture = Sequence->Frames[ActiveFrame].LoadSynchronous();
    if (Texture)
    {
        DynamicMaterial->SetTextureParameterValue(TextureParameterName, Texture);
    }
}

void UOmega2DSpritePresentationComponent::RefreshSprite()
{
    if (!AnimationState)
    {
        return;
    }

    const EOmega2DAnimationState NewState = AnimationState->GetAnimationState();
    const EOmega2DFacing NewFacing = AnimationState->GetFacingDirection();
    if (NewState == ActiveState && NewFacing == ActiveFacing && bHasActiveSequence)
    {
        return;
    }

    const FOmega2DSpriteSequence* Sequence = FindSequence(NewState, NewFacing);
    if (!Sequence)
    {
        // A state-specific sequence is mandatory; never silently show a mismatched facing.
        bHasActiveSequence = false;
        if (SpriteMeshComponent) SpriteMeshComponent->SetVisibility(false);
        ActiveState = NewState;
        ActiveFacing = NewFacing;
        return;
    }

    ApplySequence(Sequence, true);
}
