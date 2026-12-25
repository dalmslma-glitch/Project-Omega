#pragma once
#include "CoreMinimal.h"
#include "Kismet/BlueprintFunctionLibrary.h"
#include "OmegaMissionCatalog.h"
#include "OmegaContentCatalogs.h"

#include "OmegaProgressionLibrary.generated.h"

class APawn;

UCLASS()
class PROJECTOMEGA_API UOmegaProgressionLibrary : public UBlueprintFunctionLibrary
{
    GENERATED_BODY()
public:
    UFUNCTION(BlueprintCallable, Category = "Omega|Progression")
    static bool SetMissionUnlocked(FName MissionId, bool bUnlocked, int32 UserIndex = 0);
    UFUNCTION(BlueprintCallable, Category = "Omega|Progression")
    static bool SetVehicleUnlocked(FName VehicleId, bool bUnlocked, int32 UserIndex = 0);
    UFUNCTION(BlueprintCallable, Category = "Omega|Garage")
    static TArray<FOmegaGarageEntry> GetGarageEntries(UOmegaVehicleCatalog* Catalog, int32 UserIndex = 0);
    UFUNCTION(BlueprintCallable, Category = "Omega|Garage", meta = (WorldContext = "WorldContextObject"))
    static APawn* SpawnSelectedVehicle(const UObject* WorldContextObject, UOmegaVehicleCatalog* Catalog, const FTransform& SpawnTransform, int32 UserIndex = 0);
    UFUNCTION(BlueprintCallable, Category = "Omega|Garage")
    static bool SelectVehicle(FName VehicleId, UOmegaVehicleCatalog* Catalog, int32 UserIndex = 0);
    UFUNCTION(BlueprintCallable, Category = "Omega|Progression")
    static bool SetMissionChoice(FName MissionId, int32 ChoiceValue, int32 UserIndex = 0);
    UFUNCTION(BlueprintCallable, Category = "Omega|Customization")
    static bool SetEquippedCosmetic(FName SlotId, FName CosmeticId, int32 UserIndex = 0);
    UFUNCTION(BlueprintCallable, Category = "Omega|World")
    static bool SetWorldPresentation(FName WeatherPresetId, float TimeOfDayHours, int32 UserIndex = 0);
    UFUNCTION(BlueprintCallable, Category = "Omega|Hub")
    static bool SetLastVisitedHubStation(FName StationId, int32 UserIndex = 0);
    UFUNCTION(BlueprintCallable, Category = "Omega|PhotoMode")
    static bool SetPhotoModeUnlocked(bool bUnlocked, int32 UserIndex = 0);
    UFUNCTION(BlueprintCallable, Category = "Omega|Missions")
    static TArray<FOmegaMissionBoardEntry> GetMissionBoardEntries(UOmegaMissionCatalog* Catalog, int32 UserIndex = 0);
    UFUNCTION(BlueprintCallable, Category = "Omega|Missions")
    static bool CompleteMission(FName MissionId, UOmegaMissionCatalog* Catalog, int32 UserIndex = 0);
};
