#include "OmegaWeaponVisualComponent.h"

#include "OmegaCombatComponent.h"
#include "Components/StaticMeshComponent.h"
#include "Components/SkeletalMeshComponent.h"
#include "Engine/StaticMesh.h"
#include "GameFramework/Actor.h"

UOmegaWeaponVisualComponent::UOmegaWeaponVisualComponent()
{
    PrimaryComponentTick.bCanEverTick = false;

    FOmegaWeaponVisualBinding Assault;
    Assault.WeaponId = TEXT("omega_rifle");
    Assault.Mesh = TSoftObjectPtr<UStaticMesh>(FSoftObjectPath(TEXT("/Game/Combat/Props/Omega_Assault_Rifle_GameProp.Omega_Assault_Rifle_GameProp")));
    WeaponVisuals.Add(Assault);

    FOmegaWeaponVisualBinding Sidearm;
    Sidearm.WeaponId = TEXT("omega_sidearm");
    Sidearm.Mesh = TSoftObjectPtr<UStaticMesh>(FSoftObjectPath(TEXT("/Game/Combat/Props/Omega_Sidearm_GameProp.Omega_Sidearm_GameProp")));
    WeaponVisuals.Add(Sidearm);

    FOmegaWeaponVisualBinding Precision;
    Precision.WeaponId = TEXT("omega_precision");
    Precision.Mesh = TSoftObjectPtr<UStaticMesh>(FSoftObjectPath(TEXT("/Game/Combat/Props/Omega_Marksman_Rifle_GameProp.Omega_Marksman_Rifle_GameProp")));
    WeaponVisuals.Add(Precision);
}

void UOmegaWeaponVisualComponent::BeginPlay()
{
    Super::BeginPlay();

    AActor* Owner = GetOwner();
    if (!Owner) return;

    USkeletalMeshComponent* CharacterMesh = Owner->FindComponentByClass<USkeletalMeshComponent>();
    if (!CharacterMesh)
    {
        UE_LOG(LogTemp, Warning, TEXT("OMEGA Weapon Visual: owner has no skeletal mesh component."));
        return;
    }

    WeaponVisualComponent = NewObject<UStaticMeshComponent>(Owner, TEXT("OmegaEquippedWeaponVisual"));
    if (!WeaponVisualComponent) return;
    WeaponVisualComponent->SetCollisionEnabled(ECollisionEnabled::NoCollision);
    WeaponVisualComponent->SetGenerateOverlapEvents(false);
    WeaponVisualComponent->SetCastShadow(true);
    WeaponVisualComponent->RegisterComponent();

    const FName AttachSocket = CharacterMesh->DoesSocketExist(WeaponSocketName) ? WeaponSocketName : NAME_None;
    WeaponVisualComponent->AttachToComponent(CharacterMesh, FAttachmentTransformRules::SnapToTargetNotIncludingScale, AttachSocket);
    WeaponVisualComponent->SetRelativeLocation(WeaponRelativeLocation);
    WeaponVisualComponent->SetRelativeRotation(WeaponRelativeRotation);

    if (UOmegaCombatComponent* Combat = Owner->FindComponentByClass<UOmegaCombatComponent>())
    {
        Combat->OnWeaponChanged.AddUniqueDynamic(this, &UOmegaWeaponVisualComponent::HandleWeaponChanged);
        RefreshWeapon(Combat->GetActiveWeaponId());
    }
}

void UOmegaWeaponVisualComponent::EndPlay(const EEndPlayReason::Type EndPlayReason)
{
    if (AActor* Owner = GetOwner())
    {
        if (UOmegaCombatComponent* Combat = Owner->FindComponentByClass<UOmegaCombatComponent>())
        {
            Combat->OnWeaponChanged.RemoveDynamic(this, &UOmegaWeaponVisualComponent::HandleWeaponChanged);
        }
    }
    Super::EndPlay(EndPlayReason);
}

void UOmegaWeaponVisualComponent::HandleWeaponChanged(int32, FName WeaponId, FText)
{
    RefreshWeapon(WeaponId);
}

void UOmegaWeaponVisualComponent::RefreshWeapon(FName WeaponId)
{
    if (!WeaponVisualComponent) return;

    for (const FOmegaWeaponVisualBinding& Binding : WeaponVisuals)
    {
        if (Binding.WeaponId != WeaponId) continue;
        UStaticMesh* Mesh = Binding.Mesh.LoadSynchronous();
        WeaponVisualComponent->SetStaticMesh(Mesh);
        WeaponVisualComponent->SetVisibility(Mesh != nullptr, true);
        if (!Mesh)
        {
            UE_LOG(LogTemp, Warning, TEXT("OMEGA Weapon Visual: mesh missing for slot %s. Import CombatProps first."), *WeaponId.ToString());
        }
        return;
    }

    WeaponVisualComponent->SetStaticMesh(nullptr);
    WeaponVisualComponent->SetVisibility(false, true);
}
