#include "OmegaWorldPresentationActor.h"

#include "OmegaProgressionLibrary.h"
#include "OmegaSaveGame.h"
#include "OmegaSaveGameLibrary.h"

#include "Components/DirectionalLightComponent.h"
#include "Components/ExponentialHeightFogComponent.h"
#include "Components/SceneComponent.h"
#include "Components/SkyLightComponent.h"

AOmegaWorldPresentationActor::AOmegaWorldPresentationActor()
{
    PrimaryActorTick.bCanEverTick = true;
    PrimaryActorTick.bStartWithTickEnabled = false;

    SceneRoot = CreateDefaultSubobject<USceneComponent>(TEXT("SceneRoot"));
    SetRootComponent(SceneRoot);

    SunLight = CreateDefaultSubobject<UDirectionalLightComponent>(TEXT("SunLight"));
    SunLight->SetupAttachment(SceneRoot);
    SunLight->SetMobility(EComponentMobility::Movable);
    SunLight->bAtmosphereSunLight = true;

    SkyLight = CreateDefaultSubobject<USkyLightComponent>(TEXT("SkyLight"));
    SkyLight->SetupAttachment(SceneRoot);
    SkyLight->SetMobility(EComponentMobility::Movable);
    SkyLight->bRealTimeCapture = false;

    HeightFog = CreateDefaultSubobject<UExponentialHeightFogComponent>(TEXT("HeightFog"));
    HeightFog->SetupAttachment(SceneRoot);
    HeightFog->SetMobility(EComponentMobility::Movable);
}

void AOmegaWorldPresentationActor::BeginPlay()
{
    Super::BeginPlay();

    if (UOmegaSaveGame* SaveData = UOmegaSaveGameLibrary::LoadCampaignProgress(0))
    {
        TimeOfDayHours = FMath::Clamp(SaveData->SelectedTimeOfDayHours, 0.0f, 23.99f);
        if (!SaveData->SelectedWeatherPreset.IsNone())
        {
            WeatherPreset = SaveData->SelectedWeatherPreset;
        }
    }

    ApplyCurrentPresentation();
    SetActorTickEnabled(bAutomaticDayNightCycle);
}

void AOmegaWorldPresentationActor::Tick(float DeltaSeconds)
{
    Super::Tick(DeltaSeconds);

    if (!bAutomaticDayNightCycle || FullDayLengthMinutes <= KINDA_SMALL_NUMBER)
    {
        SetActorTickEnabled(false);
        return;
    }

    const float HoursPerSecond = 24.0f / (FullDayLengthMinutes * 60.0f);
    TimeOfDayHours = FMath::Fmod(TimeOfDayHours + DeltaSeconds * HoursPerSecond, 24.0f);
    ApplyCurrentPresentation();
}

void AOmegaWorldPresentationActor::SetTimeOfDayHours(float NewTimeOfDayHours)
{
    TimeOfDayHours = FMath::Fmod(FMath::Max(0.0f, NewTimeOfDayHours), 24.0f);
    ApplyCurrentPresentation();
}

void AOmegaWorldPresentationActor::SetWeatherPreset(FName NewWeatherPreset)
{
    if (NewWeatherPreset.IsNone())
    {
        return;
    }

    WeatherPreset = NewWeatherPreset;
    ApplyCurrentPresentation();
}

void AOmegaWorldPresentationActor::ApplyCurrentPresentation()
{
    const float SolarPhase = ((TimeOfDayHours - 6.0f) / 12.0f) * PI;
    const float SunElevation = FMath::Sin(SolarPhase);
    const float DayFactor = FMath::Clamp(SunElevation, 0.0f, 1.0f);
    const float SunPitch = -SunElevation * 75.0f;

    if (SunLight)
    {
        SunLight->SetWorldRotation(FRotator(SunPitch, -45.0f, 0.0f));
        SunLight->SetIntensity(FMath::Lerp(NightSunIntensity, DaySunIntensity, DayFactor));
    }

    if (SkyLight)
    {
        SkyLight->SetIntensity(FMath::Lerp(NightSkyIntensity, DaySkyIntensity, DayFactor));
    }

    if (HeightFog)
    {
        float FogDensity = 0.01f;
        float FogHeightFalloff = 0.2f;

        if (WeatherPreset == FName(TEXT("Fog")))
        {
            FogDensity = 0.055f;
            FogHeightFalloff = 0.12f;
        }
        else if (WeatherPreset == FName(TEXT("Mist")))
        {
            FogDensity = 0.028f;
            FogHeightFalloff = 0.16f;
        }
        else if (WeatherPreset == FName(TEXT("Dust")))
        {
            FogDensity = 0.045f;
            FogHeightFalloff = 0.28f;
        }

        HeightFog->SetFogDensity(FogDensity);
        HeightFog->SetFogHeightFalloff(FogHeightFalloff);
    }
}

bool AOmegaWorldPresentationActor::SaveCurrentPresentation(int32 UserIndex)
{
    return UOmegaProgressionLibrary::SetWorldPresentation(WeatherPreset, TimeOfDayHours, UserIndex);
}
