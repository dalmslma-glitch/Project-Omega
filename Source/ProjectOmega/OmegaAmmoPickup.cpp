#include "OmegaAmmoPickup.h"

#include "Components/SphereComponent.h"
#include "Components/StaticMeshComponent.h"
#include "Engine/StaticMesh.h"
#include "GameFramework/Pawn.h"
#include "OmegaCombatComponent.h"
#include "UObject/ConstructorHelpers.h"

AOmegaAmmoPickup::AOmegaAmmoPickup()
{
    PrimaryActorTick.bCanEverTick = false;

    PickupSphere = CreateDefaultSubobject<USphereComponent>(TEXT("PickupSphere"));
    SetRootComponent(PickupSphere);
    PickupSphere->InitSphereRadius(100.0f);
    PickupSphere->SetCollisionEnabled(ECollisionEnabled::QueryOnly);
    PickupSphere->SetCollisionObjectType(ECC_WorldDynamic);
    PickupSphere->SetCollisionResponseToAllChannels(ECR_Ignore);
    PickupSphere->SetCollisionResponseToChannel(ECC_Pawn, ECR_Overlap);
    PickupSphere->SetGenerateOverlapEvents(true);

    PickupVisual = CreateDefaultSubobject<UStaticMeshComponent>(TEXT("PickupVisual"));
    PickupVisual->SetupAttachment(PickupSphere);
    PickupVisual->SetCollisionEnabled(ECollisionEnabled::NoCollision);

    static ConstructorHelpers::FObjectFinder<UStaticMesh> DefaultSphere(TEXT("/Engine/BasicShapes/Sphere.Sphere"));
    if (DefaultSphere.Succeeded())
    {
        PickupVisual->SetStaticMesh(DefaultSphere.Object);
        PickupVisual->SetRelativeScale3D(FVector(0.45f));
    }
}

void AOmegaAmmoPickup::BeginPlay()
{
    Super::BeginPlay();
    PickupSphere->OnComponentBeginOverlap.AddDynamic(this, &AOmegaAmmoPickup::HandlePickupOverlap);
}

void AOmegaAmmoPickup::HandlePickupOverlap(UPrimitiveComponent*, AActor* OtherActor,
                                            UPrimitiveComponent*, int32, bool, const FHitResult&)
{
    APawn* Pawn = Cast<APawn>(OtherActor);
    if (!Pawn || !Pawn->IsPlayerControlled()) return;

    UOmegaCombatComponent* Combat = Pawn->FindComponentByClass<UOmegaCombatComponent>();
    if (!Combat) return;

    const int32 AddedAmmo = Combat->AddReserveAmmo(AmmoAmount);
    if (AddedAmmo > 0)
    {
        Destroy();
    }
}
