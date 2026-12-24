#include "OmegaCharacterAppearanceComponent.h"

#include "OmegaCharacterAppearanceProfile.h"
#include "Components/SkeletalMeshComponent.h"
#include "Components/StaticMeshComponent.h"
#include "GameFramework/Character.h"

UOmegaCharacterAppearanceComponent::UOmegaCharacterAppearanceComponent()
{
    PrimaryComponentTick.bCanEverTick = false;
}

void UOmegaCharacterAppearanceComponent::ClearModularAppearance()
{
    if (IsValid(HeadComponent))
    {
        HeadComponent->DestroyComponent();
        HeadComponent = nullptr;
    }

    for (UStaticMeshComponent* Part : GearComponents)
    {
        if (IsValid(Part))
        {
            Part->DestroyComponent();
        }
    }
    GearComponents.Reset();
}

bool UOmegaCharacterAppearanceComponent::ApplyAppearance(UOmegaCharacterAppearanceProfile* Profile)
{
    ACharacter* Character = Cast<ACharacter>(GetOwner());
    if (!IsValid(Character) || !IsValid(Profile) || !IsValid(Profile->BodyMesh))
    {
        return false;
    }

    USkeletalMeshComponent* Body = Character->GetMesh();
    if (!IsValid(Body))
    {
        return false;
    }

    ClearModularAppearance();

    Body->SetSkeletalMesh(Profile->BodyMesh);
    if (Profile->BodyAnimationClass)
    {
        Body->SetAnimInstanceClass(Profile->BodyAnimationClass);
    }

    for (int32 Index = 0; Index < Profile->BodyMaterials.Num(); ++Index)
    {
        if (Profile->BodyMaterials[Index])
        {
            Body->SetMaterial(Index, Profile->BodyMaterials[Index]);
        }
    }

    if (Profile->HeadMesh)
    {
        HeadComponent = NewObject<USkeletalMeshComponent>(Character, TEXT("OmegaModularHead"));
        if (HeadComponent)
        {
            HeadComponent->SetupAttachment(Body);
            HeadComponent->SetSkeletalMesh(Profile->HeadMesh);
            HeadComponent->SetLeaderPoseComponent(Body, true);
            HeadComponent->RegisterComponent();
            for (int32 Index = 0; Index < Profile->HeadMaterials.Num(); ++Index)
            {
                if (Profile->HeadMaterials[Index])
                {
                    HeadComponent->SetMaterial(Index, Profile->HeadMaterials[Index]);
                }
            }
        }
    }

    for (const FOmegaCharacterGearPart& Gear : Profile->GearParts)
    {
        if (!Gear.Mesh)
        {
            continue;
        }

        UStaticMeshComponent* Part = NewObject<UStaticMeshComponent>(Character);
        if (!Part)
        {
            continue;
        }

        Part->SetStaticMesh(Gear.Mesh);
        Part->SetupAttachment(Body, Gear.AttachSocket);
        Part->SetRelativeTransform(Gear.RelativeTransform);
        Part->RegisterComponent();
        GearComponents.Add(Part);
    }

    return true;
}
