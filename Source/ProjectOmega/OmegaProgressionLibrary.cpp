#include "OmegaProgressionLibrary.h"
#include "OmegaSaveGame.h"
#include "OmegaSaveGameLibrary.h"
#include "Engine/Engine.h"
#include "Engine/World.h"
#include "GameFramework/Pawn.h"

namespace
{
    UOmegaSaveGame* LoadProgress(int32 UserIndex) { return UOmegaSaveGameLibrary::LoadCampaignProgress(UserIndex); }
    bool CommitProgress(UOmegaSaveGame* SaveData, int32 UserIndex)
    {
        if (!SaveData) return false;
        SaveData->SaveSchemaVersion = 6;
        return UOmegaSaveGameLibrary::SaveCampaignProgress(SaveData, UserIndex);
    }
    void SetNameInArray(TArray<FName>& Values, FName Value, bool bEnabled)
    {
        if (Value.IsNone()) return;
        if (bEnabled) Values.AddUnique(Value); else Values.Remove(Value);
    }
    bool IsVehicleUnlocked(const FOmegaVehicleDefinition& Vehicle, const UOmegaSaveGame& SaveData)
    {
        return Vehicle.bUnlockedByDefault || SaveData.UnlockedVehicleIds.Contains(Vehicle.VehicleId);
    }
    bool IsMissionUnlocked(const FOmegaMissionDefinition& Mission, const UOmegaSaveGame& SaveData)
    {
        if (!Mission.bUnlockedByDefault && !SaveData.UnlockedMissionIds.Contains(Mission.MissionId)) return false;
        for (const FName RequiredId : Mission.RequiredCompletedMissionIds)
            if (!SaveData.CompletedMissionIds.Contains(RequiredId)) return false;
        return true;
    }
}
bool UOmegaProgressionLibrary::SetMissionUnlocked(FName Id, bool bUnlocked, int32 UserIndex)
{
    if (Id.IsNone()) return false;
    UOmegaSaveGame* S=LoadProgress(UserIndex); if (!S) return false;
    SetNameInArray(S->UnlockedMissionIds,Id,bUnlocked); return CommitProgress(S,UserIndex);
}
bool UOmegaProgressionLibrary::SetVehicleUnlocked(FName Id, bool bUnlocked, int32 UserIndex)
{
    if (Id.IsNone()) return false;
    UOmegaSaveGame* S=LoadProgress(UserIndex); if (!S) return false;
    SetNameInArray(S->UnlockedVehicleIds,Id,bUnlocked);
    if (!bUnlocked && S->SelectedVehicleId == Id) S->SelectedVehicleId = NAME_None;
    return CommitProgress(S,UserIndex);
}
bool UOmegaProgressionLibrary::SetMissionChoice(FName Id, int32 Choice, int32 UserIndex)
{
    if (Id.IsNone()) return false;
    UOmegaSaveGame* S=LoadProgress(UserIndex); if (!S) return false;
    S->MissionChoiceValues.Add(Id,Choice); return CommitProgress(S,UserIndex);
}
bool UOmegaProgressionLibrary::SetEquippedCosmetic(FName Slot, FName Cosmetic, int32 UserIndex)
{
    if (Slot.IsNone()) return false;
    UOmegaSaveGame* S=LoadProgress(UserIndex); if (!S) return false;
    if (Cosmetic.IsNone()) S->EquippedCosmeticIds.Remove(Slot); else S->EquippedCosmeticIds.Add(Slot,Cosmetic);
    return CommitProgress(S,UserIndex);
}
bool UOmegaProgressionLibrary::SetWorldPresentation(FName Weather, float Hours, int32 UserIndex)
{
    if (Weather.IsNone()) return false;
    UOmegaSaveGame* S=LoadProgress(UserIndex); if (!S) return false;
    S->SelectedWeatherPreset=Weather; S->SelectedTimeOfDayHours=FMath::Clamp(Hours,0.0f,23.99f);
    return CommitProgress(S,UserIndex);
}
bool UOmegaProgressionLibrary::SetLastVisitedHubStation(FName Id, int32 UserIndex)
{
    if (Id.IsNone()) return false;
    UOmegaSaveGame* S=LoadProgress(UserIndex); if (!S) return false;
    S->LastVisitedHubStation=Id; return CommitProgress(S,UserIndex);
}
bool UOmegaProgressionLibrary::SetPhotoModeUnlocked(bool bUnlocked, int32 UserIndex)
{
    UOmegaSaveGame* S=LoadProgress(UserIndex); if (!S) return false;
    S->bPhotoModeUnlocked=bUnlocked; return CommitProgress(S,UserIndex);
}

TArray<FOmegaGarageEntry> UOmegaProgressionLibrary::GetGarageEntries(UOmegaVehicleCatalog* Catalog, int32 UserIndex)
{
    TArray<FOmegaGarageEntry> Entries;
    if (!Catalog) return Entries;

    UOmegaSaveGame* SaveData = LoadProgress(UserIndex);
    if (!SaveData) return Entries;

    Entries.Reserve(Catalog->Vehicles.Num());
    for (const FOmegaVehicleDefinition& Vehicle : Catalog->Vehicles)
    {
        if (Vehicle.VehicleId.IsNone()) continue;

        FOmegaGarageEntry Entry;
        Entry.Vehicle = Vehicle;
        Entry.bIsUnlocked = IsVehicleUnlocked(Vehicle, *SaveData);
        Entry.bIsSelected = SaveData->SelectedVehicleId == Vehicle.VehicleId;
        Entry.bHasVehicleVisual = !Vehicle.VehicleMesh.IsNull() || !Vehicle.VehicleRigMesh.IsNull();
        Entry.bHasPlayablePawnClass = !Vehicle.VehiclePawnClass.IsNull();
        Entries.Add(MoveTemp(Entry));
    }
    return Entries;
}


APawn* UOmegaProgressionLibrary::SpawnSelectedVehicle(const UObject* WorldContextObject, UOmegaVehicleCatalog* Catalog, const FTransform& SpawnTransform, int32 UserIndex)
{
    if (!IsValid(WorldContextObject) || !Catalog) return nullptr;

    UWorld* World = GEngine ? GEngine->GetWorldFromContextObject(WorldContextObject, EGetWorldErrorMode::ReturnNull) : nullptr;
    if (!World) return nullptr;

    UOmegaSaveGame* SaveData = LoadProgress(UserIndex);
    if (!SaveData || SaveData->SelectedVehicleId.IsNone()) return nullptr;

    const FOmegaVehicleDefinition* Vehicle = Catalog->Vehicles.FindByPredicate(
        [SaveData](const FOmegaVehicleDefinition& Candidate) { return Candidate.VehicleId == SaveData->SelectedVehicleId; });
    if (!Vehicle || !IsVehicleUnlocked(*Vehicle, *SaveData) || Vehicle->VehiclePawnClass.IsNull()) return nullptr;

    UClass* VehicleClass = Vehicle->VehiclePawnClass.LoadSynchronous();
    if (!VehicleClass || !VehicleClass->IsChildOf(APawn::StaticClass())) return nullptr;

    FActorSpawnParameters SpawnParams;
    SpawnParams.SpawnCollisionHandlingOverride = ESpawnActorCollisionHandlingMethod::AdjustIfPossibleButDontSpawnIfColliding;
    return World->SpawnActor<APawn>(VehicleClass, SpawnTransform, SpawnParams);
}

bool UOmegaProgressionLibrary::SelectVehicle(FName VehicleId, UOmegaVehicleCatalog* Catalog, int32 UserIndex)
{
    if (VehicleId.IsNone() || !Catalog) return false;

    const FOmegaVehicleDefinition* Vehicle = Catalog->Vehicles.FindByPredicate(
        [VehicleId](const FOmegaVehicleDefinition& Candidate) { return Candidate.VehicleId == VehicleId; });
    if (!Vehicle) return false;

    UOmegaSaveGame* SaveData = LoadProgress(UserIndex);
    if (!SaveData || !IsVehicleUnlocked(*Vehicle, *SaveData)) return false;

    SaveData->SelectedVehicleId = VehicleId;
    return CommitProgress(SaveData, UserIndex);
}

TArray<FOmegaMissionBoardEntry> UOmegaProgressionLibrary::GetMissionBoardEntries(UOmegaMissionCatalog* Catalog, int32 UserIndex)
{
    TArray<FOmegaMissionBoardEntry> Out;
    if (!Catalog) return Out;
    UOmegaSaveGame* S=LoadProgress(UserIndex); if (!S) return Out;
    Out.Reserve(Catalog->Missions.Num());
    for (const FOmegaMissionDefinition& M : Catalog->Missions)
    {
        if (M.MissionId.IsNone()) continue;
        FOmegaMissionBoardEntry E; E.Mission=M;
        E.bIsUnlocked=IsMissionUnlocked(M,*S);
        E.bIsCompleted=S->CompletedMissionIds.Contains(M.MissionId);
        Out.Add(MoveTemp(E));
    }
    return Out;
}
bool UOmegaProgressionLibrary::CompleteMission(FName Id, UOmegaMissionCatalog* Catalog, int32 UserIndex)
{
    if (Id.IsNone() || !Catalog) return false;
    const FOmegaMissionDefinition* M=Catalog->Missions.FindByPredicate([Id](const FOmegaMissionDefinition& Candidate){return Candidate.MissionId==Id;});
    if (!M) return false;
    UOmegaSaveGame* S=LoadProgress(UserIndex);
    if (!S || !IsMissionUnlocked(*M,*S)) return false;
    if (S->CompletedMissionIds.Contains(Id)) return true;
    S->CompletedMissionIds.Add(Id);
    ++S->CompletedMissions;
    for (const FName UnlockId : M->MissionIdsToUnlockOnCompletion) SetNameInArray(S->UnlockedMissionIds,UnlockId,true);
    return CommitProgress(S,UserIndex);
}
