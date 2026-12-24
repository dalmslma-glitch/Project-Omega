#include "OmegaSquadManager.h"

#include "EngineUtils.h"
#include "GameFramework/PlayerController.h"
#include "OmegaSquadCharacter.h"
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

int32 AOmegaSquadManager::MoveSquadToLocation(FVector Destination)
{
    if (!Destination.IsFinite()) return 0;

    const FRotator LeaderRotation = IsValid(SquadLeader) ? SquadLeader->GetActorRotation() : FRotator::ZeroRotator;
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
        if (Controller->MoveToLocation(SlotDestination, 90.0f) != EPathFollowingRequestResult::Failed)
        {
            ++CommandedSoldiers;
        }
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
