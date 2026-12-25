#include "OmegaMenuStageDirector.h"

#include "Camera/CameraComponent.h"
#include "Components/SceneComponent.h"
#include "Engine/World.h"
#include "GameFramework/PlayerController.h"
#include "Kismet/GameplayStatics.h"
#include "Misc/PackageName.h"

AOmegaMenuStageDirector::AOmegaMenuStageDirector()
{
    PrimaryActorTick.bCanEverTick = true;

    SceneRoot = CreateDefaultSubobject<USceneComponent>(TEXT("SceneRoot"));
    SetRootComponent(SceneRoot);

    MenuCamera = CreateDefaultSubobject<UCameraComponent>(TEXT("MenuCamera"));
    MenuCamera->SetupAttachment(SceneRoot);
    MenuCamera->FieldOfView = 55.0f;
}

void AOmegaMenuStageDirector::BeginPlay()
{
    Super::BeginPlay();

    ApplyCameraAtAlpha(0.0f);

    if (APlayerController* PlayerController = UGameplayStatics::GetPlayerController(this, 0))
    {
        PlayerController->SetViewTargetWithBlend(this, CameraBlendSeconds);
    }

    if (IntroDuration <= KINDA_SMALL_NUMBER)
    {
        SkipIntro();
    }
}

void AOmegaMenuStageDirector::Tick(float DeltaSeconds)
{
    Super::Tick(DeltaSeconds);

    if (HelicopterRotor && RotorDegreesPerSecond > 0.0f)
    {
        HelicopterRotor->AddLocalRotation(FRotator(0.0f, RotorDegreesPerSecond * DeltaSeconds, 0.0f));
    }

    if (!bIntroFinished)
    {
        IntroElapsed = FMath::Min(IntroElapsed + DeltaSeconds, IntroDuration);
        const float LinearAlpha = IntroDuration > KINDA_SMALL_NUMBER ? IntroElapsed / IntroDuration : 1.0f;
        const float SmoothAlpha = FMath::SmoothStep(0.0f, 1.0f, LinearAlpha);
        ApplyCameraAtAlpha(SmoothAlpha);

        if (LinearAlpha >= 1.0f)
        {
            bIntroFinished = true;
        }
    }
}

void AOmegaMenuStageDirector::ApplyCameraAtAlpha(float Alpha)
{
    if (!MenuCamera)
    {
        return;
    }

    const float SafeAlpha = FMath::Clamp(Alpha, 0.0f, 1.0f);
    MenuCamera->SetRelativeLocation(FMath::Lerp(CameraStartOffset, CameraEndOffset, SafeAlpha));
    MenuCamera->SetRelativeRotation(CameraLocalRotation);
}

void AOmegaMenuStageDirector::SkipIntro()
{
    IntroElapsed = IntroDuration;
    bIntroFinished = true;
    ApplyCameraAtAlpha(1.0f);
}

void AOmegaMenuStageDirector::StartCampaign()
{
    const FString MapPath = CampaignMap.ToString();
    if (CampaignMap.IsNone() || !FPackageName::DoesPackageExist(MapPath))
    {
        UE_LOG(LogTemp, Warning, TEXT("PROJECT OMEGA: Campaign map is not configured or does not exist: '%s'"), *MapPath);
        NotifyCampaignMapUnavailable();
        return;
    }

    UGameplayStatics::OpenLevel(this, CampaignMap);
}
