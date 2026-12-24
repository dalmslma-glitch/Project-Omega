#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "OmegaWorldPresentationActor.generated.h"

class UDirectionalLightComponent;
class UExponentialHeightFogComponent;
class USceneComponent;
class USkyLightComponent;

UCLASS()
class PROJECTOMEGA_API AOmegaWorldPresentationActor : public AActor
{
    GENERATED_BODY()

public:
    AOmegaWorldPresentationActor();

    UFUNCTION(BlueprintCallable, Category = "Omega|World")
    void SetTimeOfDayHours(float NewTimeOfDayHours);

    UFUNCTION(BlueprintCallable, Category = "Omega|World")
    void SetWeatherPreset(FName NewWeatherPreset);

    UFUNCTION(BlueprintCallable, Category = "Omega|World")
    void ApplyCurrentPresentation();

    UFUNCTION(BlueprintCallable, Category = "Omega|World")
    bool SaveCurrentPresentation(int32 UserIndex = 0);

    UFUNCTION(BlueprintPure, Category = "Omega|World")
    float GetTimeOfDayHours() const { return TimeOfDayHours; }

    UFUNCTION(BlueprintPure, Category = "Omega|World")
    FName GetWeatherPreset() const { return WeatherPreset; }

protected:
    virtual void BeginPlay() override;
    virtual void Tick(float DeltaSeconds) override;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Omega|World")
    TObjectPtr<USceneComponent> SceneRoot;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Omega|World")
    TObjectPtr<UDirectionalLightComponent> SunLight;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Omega|World")
    TObjectPtr<USkyLightComponent> SkyLight;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Omega|World")
    TObjectPtr<UExponentialHeightFogComponent> HeightFog;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Omega|World", meta = (ClampMin = "0.0", ClampMax = "23.99"))
    float TimeOfDayHours = 12.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Omega|World")
    FName WeatherPreset = TEXT("Clear");

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Omega|World")
    bool bAutomaticDayNightCycle = false;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Omega|World", meta = (ClampMin = "2.0", ClampMax = "240.0", EditCondition = "bAutomaticDayNightCycle"))
    float FullDayLengthMinutes = 24.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Omega|World", meta = (ClampMin = "0.0", ClampMax = "10.0"))
    float DaySunIntensity = 8.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Omega|World", meta = (ClampMin = "0.0", ClampMax = "2.0"))
    float NightSunIntensity = 0.05f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Omega|World", meta = (ClampMin = "0.0", ClampMax = "5.0"))
    float DaySkyIntensity = 1.0f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Omega|World", meta = (ClampMin = "0.0", ClampMax = "2.0"))
    float NightSkyIntensity = 0.15f;
};
