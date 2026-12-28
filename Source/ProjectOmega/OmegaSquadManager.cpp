#include "OmegaSquadManager.h"

#include "EngineUtils.h"
#include "GameFramework/PlayerController.h"
#include "OmegaSquadCharacter.h"
#include "ProjectOmegaCharacter.h"
#include "OmegaHealthComponent.h"
#include "OmegaCombatComponent.h"
#include "OmegaAirVehiclePawn.h"
#include "OmegaArcadeVehiclePawn.h"
#include "TimerManager.h"

AOmegaSquadManager::AOmegaSquadManager()
{
    PrimaryActorTick.bCanEverTick = false;
}

void AOmegaSquadManager::BeginPlay()
{
    Super::BeginPlay();
    ResolveLeader();

    if (bDiscoverPlacedSoldiersOnBeginPlay)
    {
        // Let placed characters finish AutoPossessAI before collecting their controllers.
        GetWorldTimerManager().SetTimer(StartupRefreshTimer, this,
            &AOmegaSquadManager::RefreshSquad, 0.25f, false);
    }
}

void AOmegaSquadManager::ResolveLeader()
{
    if (IsValid(SquadLeader) || !GetWorld())
    {
        return;
    }

    if (APlayerController* PlayerController = GetWorld()->GetFirstPlayerController())
    {
        SquadLeader = PlayerController->GetPawn();
    }
}

void AOmegaSquadManager::RefreshSquad()
{
    if (!GetWorld())
    {
        return;
    }

    ResolveLeader();
    RegisteredControllers.Reset();

    TArray<TPair<FName, AOmegaSquadCharacter*>> Soldiers;
    for (TActorIterator<AOmegaSquadCharacter> It(GetWorld()); It; ++It)
    {
        AOmegaSquadCharacter* Soldier = *It;
        if (IsValid(Soldier) && Soldier != SquadLeader)
        {
            Soldiers.Emplace(Soldier->GetFName(), Soldier);
        }
    }

    Soldiers.Sort([](const TPair<FName, AOmegaSquadCharacter*>& A, const TPair<FName, AOmegaSquadCharacter*>& B)
    {
        return A.Key.LexicalLess(B.Key);
    });

    for (const TPair<FName, AOmegaSquadCharacter*>& Entry : Soldiers)
    {
        RegisterSoldier(Entry.Value);
    }
    AssignDefaultSquadRoles();
}

bool AOmegaSquadManager::RegisterSoldier(AOmegaSquadCharacter* Soldier)
{
    if (!IsValid(Soldier) || !IsValid(SquadLeader) || Soldier == SquadLeader)
    {
        return false;
    }

    AOmegaSquadAIController* Controller = Cast<AOmegaSquadAIController>(Soldier->GetController());
    if (!IsValid(Controller))
    {
        return false;
    }

    if (RegisteredControllers.Contains(Controller))
    {
        ApplyCurrentCommand(Controller);
        return true;
    }

    const int32 NewSlotIndex = RegisteredControllers.Num();
    RegisteredControllers.Add(Controller);
    Soldier->FormationSlotIndex = NewSlotIndex;
    Controller->SetFormationSlotIndex(NewSlotIndex);
    ApplyCurrentCommand(Controller);
    return true;
}

void AOmegaSquadManager::UnregisterSoldier(AOmegaSquadCharacter* Soldier)
{
    if (!IsValid(Soldier))
    {
        return;
    }

    AOmegaSquadAIController* Controller = Cast<AOmegaSquadAIController>(Soldier->GetController());
    if (!IsValid(Controller))
    {
        return;
    }

    Controller->LeaveCover();
    Controller->StopMovement();
    RegisteredControllers.Remove(Controller);

    for (int32 Index = 0; Index < RegisteredControllers.Num(); ++Index)
    {
        AOmegaSquadAIController* RemainingController = RegisteredControllers[Index];
        if (IsValid(RemainingController))
        {
            if (AOmegaSquadCharacter* RemainingSoldier = Cast<AOmegaSquadCharacter>(RemainingController->GetPawn()))
            {
                RemainingSoldier->FormationSlotIndex = Index;
            }
            RemainingController->SetFormationSlotIndex(Index);
        }
    }
}

void AOmegaSquadManager::ApplyCurrentCommand(AOmegaSquadAIController* Controller)
{
    if (!IsValid(Controller) || !IsValid(SquadLeader))
    {
        return;
    }

    Controller->SetSquadLeader(SquadLeader, true);
    Controller->SetSquadFormation(InitialFormation);
    Controller->SetFormationSpacing(SquadLateralSpacing, SquadDepthSpacing, SquadLineSpacing);
    Controller->SetSquadOrder(InitialOrder, SquadLeader);
}

void AOmegaSquadManager::SetFormationForSquad(EOmegaSquadFormation NewFormation)
{
    InitialFormation = NewFormation;

    for (int32 Index = RegisteredControllers.Num() - 1; Index >= 0; --Index)
    {
        AOmegaSquadAIController* Controller = RegisteredControllers[Index];
        if (!IsValid(Controller))
        {
            RegisteredControllers.RemoveAt(Index);
            continue;
        }
        Controller->SetSquadFormation(NewFormation);
    }
}

void AOmegaSquadManager::SetFormationSpacingForSquad(float LateralSpacing, float DepthSpacing, float LineSpacing)
{
    SquadLateralSpacing = FMath::Max(50.0f, LateralSpacing);
    SquadDepthSpacing = FMath::Max(100.0f, DepthSpacing);
    SquadLineSpacing = FMath::Max(50.0f, LineSpacing);

    for (int32 Index = RegisteredControllers.Num() - 1; Index >= 0; --Index)
    {
        AOmegaSquadAIController* Controller = RegisteredControllers[Index];
        if (!IsValid(Controller))
        {
            RegisteredControllers.RemoveAt(Index);
            continue;
        }
        Controller->SetFormationSpacing(SquadLateralSpacing, SquadDepthSpacing, SquadLineSpacing);
    }
}

void AOmegaSquadManager::SetOrderForSquad(EOmegaSquadOrder NewOrder)
{
    InitialOrder = NewOrder;
    ResolveLeader();

    for (int32 Index = RegisteredControllers.Num() - 1; Index >= 0; --Index)
    {
        AOmegaSquadAIController* Controller = RegisteredControllers[Index];
        if (!IsValid(Controller))
        {
            RegisteredControllers.RemoveAt(Index);
            continue;
        }
        Controller->SetSquadOrder(NewOrder, SquadLeader);
    }
}

int32 AOmegaSquadManager::AssignRoleToNextSoldier(EOmegaSquadRole NewRole)
{
    TArray<AOmegaSquadAIController*> ActiveControllers;
    for (AOmegaSquadAIController* Controller : RegisteredControllers)
    {
        if (IsValid(Controller) && IsValid(Controller->GetPawn())) ActiveControllers.Add(Controller);
    }
    if (ActiveControllers.IsEmpty()) return INDEX_NONE;

    NextRoleAssignmentIndex = NextRoleAssignmentIndex % ActiveControllers.Num();
    const int32 AssignedIndex = NextRoleAssignmentIndex;
    if (AOmegaSquadCharacter* Soldier = Cast<AOmegaSquadCharacter>(ActiveControllers[AssignedIndex]->GetPawn()))
    {
        Soldier->SetSquadRole(NewRole);
        ++NextRoleAssignmentIndex;
        return AssignedIndex;
    }
    return INDEX_NONE;
}

void AOmegaSquadManager::AssignDefaultSquadRoles()
{
    NextRoleAssignmentIndex = 0;
    for (int32 Index = 0; Index < RegisteredControllers.Num(); ++Index)
    {
        AOmegaSquadAIController* Controller = RegisteredControllers[Index];
        AOmegaSquadCharacter* Soldier = IsValid(Controller) ? Cast<AOmegaSquadCharacter>(Controller->GetPawn()) : nullptr;
        if (!IsValid(Soldier)) continue;
        const EOmegaSquadRole Role = Index == 0 ? EOmegaSquadRole::Medic
            : Index == 1 ? EOmegaSquadRole::Sniper
            : Index == 2 ? EOmegaSquadRole::Support : EOmegaSquadRole::Rifleman;
        Soldier->SetSquadRole(Role);
    }
}

EOmegaSquadRole AOmegaSquadManager::GetSoldierRoleAt(int32 SoldierIndex) const
{
    for (const AOmegaSquadAIController* Controller : RegisteredControllers)
    {
        if (IsValid(Controller) && Controller->GetFormationSlotIndex() == SoldierIndex)
        {
            if (const AOmegaSquadCharacter* Soldier = Cast<AOmegaSquadCharacter>(Controller->GetPawn())) return Soldier->GetSquadRole();
        }
    }
    return EOmegaSquadRole::Rifleman;
}


int32 AOmegaSquadManager::BoardSquadIntoAircraft(AOmegaAirVehiclePawn* Aircraft)
{
    if(!IsValid(Aircraft))return 0;
    int32 Boarded=0;
    for(AOmegaSquadAIController* Controller:RegisteredControllers)
    {
        AOmegaSquadCharacter* Soldier=IsValid(Controller)?Cast<AOmegaSquadCharacter>(Controller->GetPawn()):nullptr;
        if(IsValid(Soldier)&&Aircraft->BoardPassenger(Soldier))
        {
            Controller->StopMovement();
            ++Boarded;
        }
    }
    return Boarded;
}
int32 AOmegaSquadManager::DisembarkSquadFromAircraft(AOmegaAirVehiclePawn* Aircraft)
{
    return IsValid(Aircraft)?Aircraft->DisembarkAllPassengers():0;
}


int32 AOmegaSquadManager::BoardSquadIntoGroundVehicle(AOmegaArcadeVehiclePawn* Vehicle)
{
    if (!IsValid(Vehicle)) return 0;
    int32 Boarded = 0;
    for (AOmegaSquadAIController* Controller : RegisteredControllers)
    {
        AOmegaSquadCharacter* Soldier = IsValid(Controller)
            ? Cast<AOmegaSquadCharacter>(Controller->GetPawn()) : nullptr;
        if (IsValid(Soldier) && Vehicle->BoardPassenger(Soldier))
        {
            Controller->StopMovement();
            ++Boarded;
        }
    }
    return Boarded;
}

int32 AOmegaSquadManager::DisembarkSquadFromGroundVehicle(AOmegaArcadeVehiclePawn* Vehicle)
{
    return IsValid(Vehicle) ? Vehicle->DisembarkAllPassengers() : 0;
}

int32 AOmegaSquadManager::MoveSquadToLocation(FVector Destination)
{
    if (!Destination.IsFinite()) return 0;

    const FRotator LeaderRotation = IsValid(SquadLeader)
        ? FRotator(0.0f, SquadLeader->GetActorRotation().Yaw, 0.0f)
        : FRotator::ZeroRotator;
    int32 CommandedSoldiers = 0;
    for (int32 Index = RegisteredControllers.Num() - 1; Index >= 0; --Index)
    {
        AOmegaSquadAIController* Controller = RegisteredControllers[Index];
        if (!IsValid(Controller) || !IsValid(Controller->GetPawn()))
        {
            RegisteredControllers.RemoveAt(Index);
            continue;
        }

        const int32 Row = (Index / 2) + 1;
        const float Side = (Index % 2 == 0) ? -1.0f : 1.0f;
        const FVector SlotOffset(-220.0f * Row, Side * 150.0f * Row, 0.0f);
        const FVector SlotDestination = Destination + LeaderRotation.RotateVector(SlotOffset);
        Controller->SetSquadMoveDestination(SlotDestination);
        ++CommandedSoldiers;
    }
    return CommandedSoldiers;
}

int32 AOmegaSquadManager::MoveSquadToNearestCover(float SearchRadius)
{
    int32 CommandedSoldiers = 0;
    for (int32 Index = RegisteredControllers.Num() - 1; Index >= 0; --Index)
    {
        AOmegaSquadAIController* Controller = RegisteredControllers[Index];
        if (!IsValid(Controller))
        {
            RegisteredControllers.RemoveAt(Index);
            continue;
        }
        if (Controller->MoveToNearestCover(SearchRadius))
        {
            ++CommandedSoldiers;
        }
    }
    return CommandedSoldiers;
}

int32 AOmegaSquadManager::GetRegisteredSoldierCount() const
{
    int32 Count = 0;
    for (const AOmegaSquadAIController* Controller : RegisteredControllers)
    {
        if (IsValid(Controller))
        {
            ++Count;
        }
    }
    return Count;
}


bool AOmegaSquadManager::ReviveNearestDownedSoldier(float MaxDistance, float ReviveHealth)
{
    ResolveLeader();
    return IsValid(SquadLeader)
        && ReviveNearestDownedSoldierFrom(SquadLeader->GetActorLocation(), MaxDistance, ReviveHealth);
}

bool AOmegaSquadManager::ReviveNearestDownedSoldierFrom(const FVector& SearchCenter, float MaxDistance, float ReviveHealth)
{
    if (!GetWorld() || MaxDistance <= 0.0f || ReviveHealth <= 0.0f) return false;

    AOmegaSquadCharacter* NearestDownedSoldier = nullptr;
    float BestDistanceSquared = FMath::Square(MaxDistance);
    for (AOmegaSquadAIController* Controller : RegisteredControllers)
    {
        AOmegaSquadCharacter* Soldier = IsValid(Controller)
            ? Cast<AOmegaSquadCharacter>(Controller->GetPawn()) : nullptr;
        if (!IsValid(Soldier) || !Soldier->HealthComponent || !Soldier->HealthComponent->IsDead()) continue;

        const float DistanceSquared = FVector::DistSquared(SearchCenter, Soldier->GetActorLocation());
        if (DistanceSquared <= BestDistanceSquared)
        {
            BestDistanceSquared = DistanceSquared;
            NearestDownedSoldier = Soldier;
        }
    }
    return IsValid(NearestDownedSoldier) && NearestDownedSoldier->HealthComponent->Revive(ReviveHealth);
}

bool AOmegaSquadManager::TryMedicHealPlayer()
{
    UWorld* World = GetWorld();
    AProjectOmegaCharacter* Player = Cast<AProjectOmegaCharacter>(SquadLeader);
    if (!World || !IsValid(Player)) return false;

    bool bHasMedic = false;
    for (const AOmegaSquadAIController* Controller : RegisteredControllers)
    {
        const AOmegaSquadCharacter* Soldier = IsValid(Controller)
            ? Cast<AOmegaSquadCharacter>(Controller->GetPawn()) : nullptr;
        if (IsValid(Soldier) && Soldier->GetSquadRole() == EOmegaSquadRole::Medic)
        {
            bHasMedic = true;
            break;
        }
    }
    if (!bHasMedic || World->GetTimeSeconds() - LastMedicHealTime < 20.0f) return false;

    UOmegaHealthComponent* Health = Player->FindComponentByClass<UOmegaHealthComponent>();
    if (!IsValid(Health) || Health->IsDead() || Health->GetHealth() >= Health->GetMaxHealth()) return false;

    Health->RestoreHealth(30.0f);
    LastMedicHealTime = World->GetTimeSeconds();
    return true;
}

bool AOmegaSquadManager::TrySupportResupplyPlayer()
{
    UWorld* World = GetWorld();
    AProjectOmegaCharacter* Player = Cast<AProjectOmegaCharacter>(SquadLeader);
    if (!World || !IsValid(Player)) return false;

    bool bHasSupport = false;
    for (const AOmegaSquadAIController* Controller : RegisteredControllers)
    {
        const AOmegaSquadCharacter* Soldier = IsValid(Controller)
            ? Cast<AOmegaSquadCharacter>(Controller->GetPawn()) : nullptr;
        if (IsValid(Soldier) && Soldier->GetSquadRole() == EOmegaSquadRole::Support)
        {
            bHasSupport = true;
            break;
        }
    }
    if (!bHasSupport || World->GetTimeSeconds() - LastSupportResupplyTime < 25.0f) return false;

    UOmegaCombatComponent* Combat = Player->FindComponentByClass<UOmegaCombatComponent>();
    if (!IsValid(Combat) || Combat->AddReserveAmmo(30) <= 0) return false;

    LastSupportResupplyTime = World->GetTimeSeconds();
    return true;
}


int32 AOmegaSquadManager::SendSnipersToOverwatch(float SearchRadius)
{
    int32 MovedCount = 0;
    for (int32 Index = RegisteredControllers.Num() - 1; Index >= 0; --Index)
    {
        AOmegaSquadAIController* Controller = RegisteredControllers[Index];
        if (!IsValid(Controller)) { RegisteredControllers.RemoveAt(Index); continue; }
        const AOmegaSquadCharacter* Soldier = Cast<AOmegaSquadCharacter>(Controller->GetPawn());
        if (IsValid(Soldier) && Soldier->GetSquadRole() == EOmegaSquadRole::Sniper
            && Controller->MoveToBestSniperOverwatchPosition(SearchRadius)) ++MovedCount;
    }
    return MovedCount;
}

bool AOmegaSquadManager::HasDownedSoldierWithinRange(float MaxDistance) const
{
    return IsValid(SquadLeader) && HasDownedSoldierWithinRangeFrom(SquadLeader->GetActorLocation(), MaxDistance);
}

bool AOmegaSquadManager::HasDownedSoldierWithinRangeFrom(const FVector& SearchCenter, float MaxDistance) const
{
    if (MaxDistance <= 0.0f) return false;
    const float MaxDistanceSquared = FMath::Square(MaxDistance);
    for (const AOmegaSquadAIController* Controller : RegisteredControllers)
    {
        const AOmegaSquadCharacter* Soldier = IsValid(Controller)
            ? Cast<AOmegaSquadCharacter>(Controller->GetPawn()) : nullptr;
        if (!IsValid(Soldier) || !Soldier->HealthComponent || !Soldier->HealthComponent->IsDead()) continue;
        if (FVector::DistSquared(SearchCenter, Soldier->GetActorLocation()) <= MaxDistanceSquared) return true;
    }
    return false;
}

FString AOmegaSquadManager::GetSquadStatusSummary() const
{
    FString Summary;
    int32 AliveCount = 0;
    int32 DownedCount = 0;
    for (const AOmegaSquadAIController* Controller : RegisteredControllers)
    {
        const AOmegaSquadCharacter* Soldier = IsValid(Controller)
            ? Cast<AOmegaSquadCharacter>(Controller->GetPawn()) : nullptr;
        if (!IsValid(Soldier)) continue;

        const UOmegaHealthComponent* Health = Soldier->HealthComponent;
        const bool bDowned = Health && Health->IsDead();
        if (bDowned) ++DownedCount;
        else ++AliveCount;

        const FString Callsign = Soldier->SquadCallsign.IsEmpty()
            ? Soldier->GetName() : Soldier->SquadCallsign.ToString();
        const float CurrentHealth = Health ? Health->GetHealth() : 0.0f;
        const float MaxHealth = Health ? Health->GetMaxHealth() : 0.0f;
        Summary += FString::Printf(TEXT("%s  %s  %d/%d\n"),
            *Callsign, bDowned ? TEXT("DOWNED") : TEXT("READY"),
            FMath::RoundToInt(CurrentHealth), FMath::RoundToInt(MaxHealth));
    }
    if (Summary.IsEmpty()) Summary = TEXT("NO SQUAD MEMBERS REGISTERED");
    return FString::Printf(TEXT("READY %d  |  DOWNED %d\n%s"), AliveCount, DownedCount, *Summary);
}
