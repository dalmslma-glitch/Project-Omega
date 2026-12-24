#include "OmegaHealthPickup.h"

#include "Components/SphereComponent.h"
#include "Components/StaticMeshComponent.h"
#include "Engine/StaticMesh.h"
#include "GameFramework/Pawn.h"
#include "OmegaHealthComponent.h"
#include "UObject/ConstructorHelpers.h"

AOmegaHealthPickup::AOmegaHealthPickup()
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
        PickupVisual->SetRelativeScale3D(FVector(0.35f));
    }
}

void AOmegaHealthPickup::BeginPlay()
{
    Super::BeginPlay();
    PickupSphere->OnComponentBeginOverlap.AddDynamic(this, &AOmegaHealthPickup::HandlePickupOverlap);
}

void AOmegaHealthPickup::HandlePickupOverlap(UPrimitiveComponent*, AActor* OtherActor,
                                              UPrimitiveComponent*, int32, bool, const FHitResult&)
{
    APawn* Pawn = Cast<APawn>(OtherActor);
    if (!Pawn || !Pawn->IsPlayerControlled()) return;

    UOmegaHealthComponent* Health = Pawn->FindComponentByClass<UOmegaHealthComponent>();
    if (!Health || Health->IsDead()) return;

    const float PreviousHealth = Health->GetHealth();
    Health->RestoreHealth(HealAmount);
    if (Health->GetHealth() > PreviousHealth)
    {
        Destroy();
    }
}
