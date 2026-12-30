#include "OmegaMobileHUDWidget.h"
#include "OmegaAirVehiclePawn.h"
#include "OmegaArcadeVehiclePawn.h"
#include "OmegaChaos4x4VehiclePawn.h"
#include "ProjectOmegaCharacter.h"
#include "OmegaTopDown2DPawn.h"
#include "OmegaHealthComponent.h"
#include "OmegaCombatComponent.h"
#include "OmegaSurvivalGameMode.h"
#include "OmegaSquadManager.h"
#include "OmegaSquadAIController.h"
#include "OmegaOperationZeroMissionDirector.h"
#include "EngineUtils.h"
#include "Blueprint/WidgetTree.h"
#include "Components/Button.h"
#include "Components/Border.h"
#include "Components/CanvasPanel.h"
#include "Components/CanvasPanelSlot.h"
#include "Components/ProgressBar.h"
#include "Components/TextBlock.h"
#include "Engine/World.h"
#include "Input/Events.h"
#include "Input/Reply.h"

void UOmegaMobileHUDWidget::NativeConstruct()
{
    Super::NativeConstruct();
    if (!WidgetTree) return;
    UCanvasPanel* Root = WidgetTree->ConstructWidget<UCanvasPanel>(UCanvasPanel::StaticClass(), TEXT("OmegaTouchRoot"));
    WidgetTree->RootWidget = Root;

    AimReticleText = WidgetTree->ConstructWidget<UTextBlock>(UTextBlock::StaticClass(), TEXT("AimReticleText"));
    AimReticleText->SetText(FText::FromString(TEXT("+")));
    AimReticleText->SetColorAndOpacity(FSlateColor(FLinearColor(1.0f, 1.0f, 1.0f, 0.95f)));
    AimReticleText->SetShadowColorAndOpacity(FLinearColor(0.0f, 0.0f, 0.0f, 0.9f));
    AimReticleText->SetJustification(ETextJustify::Center);
    FSlateFontInfo ReticleFont = AimReticleText->GetFont();
    ReticleFont.Size = 26;
    AimReticleText->SetFont(ReticleFont);
    UCanvasPanelSlot* ReticleSlot = Root->AddChildToCanvas(AimReticleText);
    ReticleSlot->SetAnchors(FAnchors(0.5f, 0.5f));
    ReticleSlot->SetAlignment(FVector2D(0.5f, 0.5f));
    ReticleSlot->SetPosition(FVector2D::ZeroVector);
    ReticleSlot->SetSize(FVector2D(36.0f, 36.0f));
    AimReticleText->SetVisibility(ESlateVisibility::Collapsed);

    WaveText = AddStatusText(TEXT("WaveText"), FText::FromString(TEXT("WAVE 1")), FVector2D(24.0f, 20.0f));
    EnemyText = AddStatusText(TEXT("EnemyText"), FText::FromString(TEXT("ENEMIES 0")), FVector2D(24.0f, 54.0f));
    EliminationsText = AddStatusText(TEXT("EliminationsText"), FText::FromString(TEXT("ELIMINATIONS 0")), FVector2D(24.0f, 222.0f));
    BestWaveText = AddStatusText(TEXT("BestWaveText"), FText::FromString(TEXT("BEST WAVE 0")), FVector2D(24.0f, 256.0f));
    HealthText = AddStatusText(TEXT("HealthText"), FText::FromString(TEXT("HEALTH 100 / 100")), FVector2D(24.0f, 88.0f));
    CriticalHealthText = AddStatusText(TEXT("CriticalHealthText"), FText::FromString(TEXT("CRITICAL HEALTH")), FVector2D(24.0f, 188.0f));
    if (CriticalHealthText) CriticalHealthText->SetVisibility(ESlateVisibility::Collapsed);
    AmmoText = AddStatusText(TEXT("AmmoText"), FText::FromString(TEXT("AMMO 30 / 120")), FVector2D(24.0f, 156.0f));
    SquadText = AddStatusText(TEXT("SquadText"), FText::FromString(TEXT("SQUAD 0 | WEDGE")), FVector2D(24.0f, 290.0f));
    SquadDetailText = AddStatusText(TEXT("SquadDetailText"), FText::FromString(TEXT("READY 0 | DOWNED 0")), FVector2D(24.0f, 390.0f));
    if (SquadDetailText)
    {
        if (UCanvasPanelSlot* DetailSlot = Cast<UCanvasPanelSlot>(SquadDetailText->Slot))
        {
            DetailSlot->SetAnchors(FAnchors(0.5f, 0.0f));
            DetailSlot->SetAlignment(FVector2D(0.5f, 0.0f));
            DetailSlot->SetPosition(FVector2D(0.0f, 72.0f));
            DetailSlot->SetSize(FVector2D(320.0f, 112.0f));
        }
        FSlateFontInfo DetailFont = SquadDetailText->GetFont();
        DetailFont.Size = 12;
        SquadDetailText->SetFont(DetailFont);
        SquadDetailText->SetAutoWrapText(true);
    }
    SpecialistText = AddStatusText(TEXT("SpecialistText"), FText::FromString(TEXT("SPECIALISTS READY")), FVector2D(24.0f, 324.0f));
    OperationZeroMissionText = AddStatusText(TEXT("OperationZeroMissionText"), FText::FromString(TEXT("OPERATION ZERO | OBJECTIVES 0/5")), FVector2D(24.0f, 426.0f));
    AirVehicleText = AddStatusText(TEXT("AirVehicleText"), FText::FromString(TEXT("AIRCRAFT HUD")), FVector2D(24.0f, 360.0f));
    if (AirVehicleText) AirVehicleText->SetVisibility(ESlateVisibility::Collapsed);
    HealthBar = WidgetTree->ConstructWidget<UProgressBar>(UProgressBar::StaticClass(), TEXT("HealthBar"));
    UCanvasPanelSlot* HealthSlot = Root->AddChildToCanvas(HealthBar);
    HealthSlot->SetAnchors(FAnchors(0.0f, 0.0f));
    HealthSlot->SetPosition(FVector2D(24.0f, 122.0f));
    HealthSlot->SetSize(FVector2D(220.0f, 14.0f));

    // Visual virtual joystick. HitTestInvisible keeps all touch routing in this HUD.
    MovementStickBase = WidgetTree->ConstructWidget<UBorder>(UBorder::StaticClass(), TEXT("MovementStickBase"));
    MovementStickBase->SetBrushColor(FLinearColor(0.02f, 0.08f, 0.07f, 0.48f));
    MovementStickBase->SetVisibility(ESlateVisibility::Collapsed);
    UCanvasPanelSlot* StickBaseSlot = Root->AddChildToCanvas(MovementStickBase);
    StickBaseSlot->SetAnchors(FAnchors(0.0f, 0.0f));
    StickBaseSlot->SetSize(FVector2D(140.0f, 140.0f));
    StickBaseSlot->SetPosition(FVector2D(34.0f, 0.0f));

    MovementStickKnob = WidgetTree->ConstructWidget<UBorder>(UBorder::StaticClass(), TEXT("MovementStickKnob"));
    MovementStickKnob->SetBrushColor(FLinearColor(0.18f, 0.72f, 0.48f, 0.88f));
    MovementStickKnob->SetVisibility(ESlateVisibility::Collapsed);
    UCanvasPanelSlot* StickKnobSlot = Root->AddChildToCanvas(MovementStickKnob);
    StickKnobSlot->SetAnchors(FAnchors(0.0f, 0.0f));
    StickKnobSlot->SetSize(FVector2D(52.0f, 52.0f));
    StickKnobSlot->SetPosition(FVector2D(78.0f, 44.0f));

    UButton* Fire = AddActionButton(TEXT("FireButton"), FText::FromString(TEXT("FIRE")), FVector2D(-24.0f, 24.0f));
    UButton* Reload = AddActionButton(TEXT("ReloadButton"), FText::FromString(TEXT("RELOAD")), FVector2D(-124.0f, 24.0f));
    UButton* JumpButton = AddActionButton(TEXT("JumpButton"), FText::FromString(TEXT("JUMP")), FVector2D(-24.0f, 102.0f));
    UButton* CrouchButton = AddActionButton(TEXT("CrouchButton"), FText::FromString(TEXT("CROUCH")), FVector2D(-124.0f, 102.0f));
    UButton* CameraButton = AddActionButton(TEXT("CameraButton"), FText::FromString(TEXT("CAM")), FVector2D(-224.0f, 24.0f));
    UButton* SprintButton = AddActionButton(TEXT("SprintButton"), FText::FromString(TEXT("SPRINT")), FVector2D(-324.0f, 336.0f));
    UButton* FollowButton = AddActionButton(TEXT("FollowButton"), FText::FromString(TEXT("FOLLOW")), FVector2D(-24.0f, 180.0f));
    UButton* HoldButton = AddActionButton(TEXT("HoldButton"), FText::FromString(TEXT("HOLD")), FVector2D(-124.0f, 180.0f));
    UButton* RegroupButton = AddActionButton(TEXT("RegroupButton"), FText::FromString(TEXT("REGROUP")), FVector2D(-224.0f, 102.0f));
    UButton* AimButton = AddActionButton(TEXT("AimButton"), FText::FromString(TEXT("AIM")), FVector2D(-224.0f, 180.0f));
    UButton* InteractButton = AddActionButton(TEXT("InteractButton"), FText::FromString(TEXT("USE")), FVector2D(-24.0f, 180.0f));
    UButton* VehicleButton = AddActionButton(TEXT("VehicleButton"), FText::FromString(TEXT("VEHICLE")), FVector2D(-124.0f, 180.0f));
    UButton* DriveForwardButton = AddActionButton(TEXT("DriveForwardButton"), FText::FromString(TEXT("DRIVE +")), FVector2D(-424.0f, 24.0f));
    UButton* DriveReverseButton = AddActionButton(TEXT("DriveReverseButton"), FText::FromString(TEXT("DRIVE -")), FVector2D(-424.0f, 102.0f));
    UButton* SteerLeftButton = AddActionButton(TEXT("SteerLeftButton"), FText::FromString(TEXT("LEFT")), FVector2D(-524.0f, 24.0f));
    UButton* SteerRightButton = AddActionButton(TEXT("SteerRightButton"), FText::FromString(TEXT("RIGHT")), FVector2D(-524.0f, 102.0f));
    UButton* VehicleBrakeButton = AddActionButton(TEXT("VehicleBrakeButton"), FText::FromString(TEXT("BRAKE")), FVector2D(-424.0f, 180.0f));
    UButton* VehicleHandbrakeButton = AddActionButton(TEXT("VehicleHandbrakeButton"), FText::FromString(TEXT("HANDBRAKE")), FVector2D(-524.0f, 180.0f));
    GroundVehicleButtons = { DriveForwardButton, DriveReverseButton, SteerLeftButton, SteerRightButton, VehicleBrakeButton, VehicleHandbrakeButton };
    for (UButton* Control : GroundVehicleButtons) if (Control) Control->SetVisibility(ESlateVisibility::Collapsed);
    UButton* AirThrottleUpButton = AddActionButton(TEXT("AirThrottleUpButton"), FText::FromString(TEXT("THROTTLE +")), FVector2D(-424.0f, 24.0f));
    UButton* AirThrottleDownButton = AddActionButton(TEXT("AirThrottleDownButton"), FText::FromString(TEXT("THROTTLE -")), FVector2D(-424.0f, 102.0f));
    UButton* AirYawLeftButton = AddActionButton(TEXT("AirYawLeftButton"), FText::FromString(TEXT("YAW LEFT")), FVector2D(-524.0f, 24.0f));
    UButton* AirYawRightButton = AddActionButton(TEXT("AirYawRightButton"), FText::FromString(TEXT("YAW RIGHT")), FVector2D(-524.0f, 102.0f));
    UButton* AirPitchUpButton = AddActionButton(TEXT("AirPitchUpButton"), FText::FromString(TEXT("PITCH UP")), FVector2D(-424.0f, 180.0f));
    UButton* AirPitchDownButton = AddActionButton(TEXT("AirPitchDownButton"), FText::FromString(TEXT("PITCH DOWN")), FVector2D(-424.0f, 258.0f));
    UButton* AirBrakeButton = AddActionButton(TEXT("AirBrakeButton"), FText::FromString(TEXT("AIR BRAKE")), FVector2D(-524.0f, 180.0f));
    AirVehicleControlButtons = { AirThrottleUpButton, AirThrottleDownButton, AirYawLeftButton, AirYawRightButton, AirPitchUpButton, AirPitchDownButton, AirBrakeButton };
    for (UButton* Control : AirVehicleControlButtons) if (Control) Control->SetVisibility(ESlateVisibility::Collapsed);
    UButton* FormationButton = AddActionButton(TEXT("FormationButton"), FText::FromString(TEXT("FORM")), FVector2D(-24.0f, 258.0f));
    UButton* CoverButton = AddActionButton(TEXT("CoverButton"), FText::FromString(TEXT("COVER")), FVector2D(-124.0f, 258.0f));
    UButton* MoveButton = AddActionButton(TEXT("MoveButton"), FText::FromString(TEXT("MOVE")), FVector2D(-224.0f, 258.0f));
    UButton* RoleButton = AddActionButton(TEXT("RoleButton"), FText::FromString(TEXT("ROLE")), FVector2D(-24.0f, 336.0f));
    UButton* MedicButton = AddActionButton(TEXT("MedicButton"), FText::FromString(TEXT("MEDIC")), FVector2D(-124.0f, 414.0f));
    UButton* SupplyButton = AddActionButton(TEXT("SupplyButton"), FText::FromString(TEXT("SUPPLY")), FVector2D(-24.0f, 414.0f));
    UButton* OverwatchButton = AddActionButton(TEXT("OverwatchButton"), FText::FromString(TEXT("OVERWATCH")), FVector2D(-124.0f, 492.0f));
    UButton* TeamMenuButton = AddActionButton(TEXT("TeamMenuButton"), FText::FromString(TEXT("TEAM")), FVector2D(-24.0f, 258.0f));
    ReviveButton = AddActionButton(TEXT("ReviveButton"), FText::FromString(TEXT("REVIVE")), FVector2D(-224.0f, -112.0f));
    if (ReviveButton)
    {
        if (UCanvasPanelSlot* ReviveSlot = Cast<UCanvasPanelSlot>(ReviveButton->Slot))
        {
            ReviveSlot->SetAnchors(FAnchors(1.0f, 1.0f));
            ReviveSlot->SetAlignment(FVector2D(1.0f, 1.0f));
        }
        ReviveButton->SetVisibility(ESlateVisibility::Collapsed);
    }
    SquadCommandButtons = { FollowButton, HoldButton, RegroupButton, FormationButton, CoverButton, MoveButton, RoleButton, MedicButton, SupplyButton, OverwatchButton };
    for (int32 Index = 0; Index < SquadCommandButtons.Num(); ++Index)
    {
        UButton* SquadButton = SquadCommandButtons[Index];
        if (!SquadButton) continue;
        SquadButton->SetVisibility(ESlateVisibility::Collapsed);
        if (UCanvasPanelSlot* SquadSlot = Cast<UCanvasPanelSlot>(SquadButton->Slot))
        {
            const int32 Column = Index % 3;
            const int32 Row = Index / 3;
            SquadSlot->SetAnchors(FAnchors(1.0f, 1.0f));
            SquadSlot->SetAlignment(FVector2D(1.0f, 1.0f));
            SquadSlot->SetPosition(FVector2D(-24.0f - Column * 100.0f, -24.0f - Row * 72.0f));
        }
    }
    AltitudeHoldButton = AddActionButton(TEXT("AltitudeHoldButton"), FText::FromString(TEXT("ALT HOLD")), FVector2D(-324.0f, 24.0f));
    ReturnHomeButton = AddActionButton(TEXT("ReturnHomeButton"), FText::FromString(TEXT("RETURN")), FVector2D(-324.0f, 102.0f));
    AircraftGearButton = AddActionButton(TEXT("AircraftGearButton"), FText::FromString(TEXT("GEAR")), FVector2D(-324.0f, 180.0f));
    AircraftDoorButton = AddActionButton(TEXT("AircraftDoorButton"), FText::FromString(TEXT("DOOR")), FVector2D(-324.0f, 258.0f));

    if (Fire)
    {
        Fire->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressFire);
        Fire->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseFire);
    }
    if (AimButton)
    {
        AimButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressAim);
        AimButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseAim);
    }
    if (InteractButton) InteractButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressInteract);
    if (VehicleButton) VehicleButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressVehicle);
    if (DriveForwardButton) { DriveForwardButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressVehicleAccelerate); DriveForwardButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseVehicleAccelerate); }
    if (DriveReverseButton) { DriveReverseButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressVehicleReverse); DriveReverseButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseVehicleReverse); }
    if (SteerLeftButton) { SteerLeftButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressVehicleSteerLeft); SteerLeftButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseVehicleSteering); }
    if (SteerRightButton) { SteerRightButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressVehicleSteerRight); SteerRightButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseVehicleSteering); }
    if (VehicleBrakeButton) { VehicleBrakeButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressVehicleBrake); VehicleBrakeButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseVehicleBrake); }
    if (VehicleHandbrakeButton) { VehicleHandbrakeButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressVehicleHandbrake); VehicleHandbrakeButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseVehicleHandbrake); }
    if (AirThrottleUpButton) { AirThrottleUpButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressAirThrottleUp); AirThrottleUpButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseAirThrottle); }
    if (AirThrottleDownButton) { AirThrottleDownButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressAirThrottleDown); AirThrottleDownButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseAirThrottle); }
    if (AirYawLeftButton) { AirYawLeftButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressAirYawLeft); AirYawLeftButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseAirYaw); }
    if (AirYawRightButton) { AirYawRightButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressAirYawRight); AirYawRightButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseAirYaw); }
    if (AirPitchUpButton) { AirPitchUpButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressAirPitchUp); AirPitchUpButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseAirPitch); }
    if (AirPitchDownButton) { AirPitchDownButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressAirPitchDown); AirPitchDownButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseAirPitch); }
    if (AirBrakeButton) { AirBrakeButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressAirBrake); AirBrakeButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseAirBrake); }
    if (Reload) Reload->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressReload);
    if (JumpButton) JumpButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressJump);
    if (SprintButton) { SprintButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressSprint); SprintButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseSprint); }
    if (CrouchButton) CrouchButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressCrouch);
    if (CameraButton) CameraButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressCamera);
    if (FollowButton) FollowButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressFollow);
    if (HoldButton) HoldButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressHold);
    if (RegroupButton) RegroupButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressRegroup);
    if (FormationButton) FormationButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressFormation);
    if (CoverButton) CoverButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressCover);
    if (MoveButton) MoveButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressMove);
    if (RoleButton) RoleButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressRole);
    if (MedicButton) MedicButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressMedic);
    if (SupplyButton) SupplyButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressSupply);
    if (OverwatchButton) OverwatchButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressOverwatch);
    if (TeamMenuButton) TeamMenuButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::ToggleSquadMenu);
    if (ReviveButton) ReviveButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressRevive);
    if (AltitudeHoldButton) AltitudeHoldButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::ToggleAltitudeHold);
    if (ReturnHomeButton) ReturnHomeButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::ToggleReturnHome);
    if (AircraftGearButton) AircraftGearButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::ToggleLandingGear);
    if (AircraftDoorButton) AircraftDoorButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::ToggleAirDoor);
    UpdateSquadStatus();

    if (AOmegaSurvivalGameMode* Mode = GetWorld() ? GetWorld()->GetAuthGameMode<AOmegaSurvivalGameMode>() : nullptr)
    {
        if (WaveText) WaveText->SetVisibility(ESlateVisibility::Visible);
        if (EnemyText) EnemyText->SetVisibility(ESlateVisibility::Visible);
        Mode->OnSurvivalStateChanged.AddUniqueDynamic(this, &UOmegaMobileHUDWidget::HandleSurvivalStateChanged);
        Mode->OnSurvivalEliminationsChanged.AddUniqueDynamic(this, &UOmegaMobileHUDWidget::HandleSurvivalEliminationsChanged);
        HandleSurvivalStateChanged(Mode->GetCurrentWave(), Mode->GetAliveEnemyCount());
        if (BestWaveText) BestWaveText->SetText(FText::FromString(FString::Printf(TEXT("BEST WAVE %d"), Mode->GetBestWave())));
        HandleSurvivalEliminationsChanged(Mode->GetSurvivalEliminations());
    }
    else
    {
        if (WaveText) WaveText->SetVisibility(ESlateVisibility::Collapsed);
        if (EnemyText) EnemyText->SetVisibility(ESlateVisibility::Collapsed);
        if (EliminationsText) EliminationsText->SetVisibility(ESlateVisibility::Collapsed);
        if (BestWaveText) BestWaveText->SetVisibility(ESlateVisibility::Collapsed);
    }
    TryBindPlayerHealth();
    TryBindPlayerCombat();
}

void UOmegaMobileHUDWidget::NativeDestruct()
{
    // Do not leave automatic fire running if the HUD is removed while the button is held.
    if (AProjectOmegaCharacter* Player = GetOmegaCharacter())
    {
        Player->TouchStopFire();
        Player->TouchAim(false);
        Player->TouchSprint(false);
    }
    if (AOmegaTopDown2DPawn* Pawn = GetTopDownPawn()) Pawn->StopTopDownFire();
    if (UOmegaHealthComponent* Health = BoundHealthComponent.Get())
    {
        Health->OnHealthChanged.RemoveDynamic(this, &UOmegaMobileHUDWidget::HandleHealthChanged);
    }
    if (UOmegaCombatComponent* Combat = BoundCombatComponent.Get())
    {
        Combat->OnAmmoChanged.RemoveDynamic(this, &UOmegaMobileHUDWidget::HandleAmmoChanged);
    }
    if (AOmegaSurvivalGameMode* Mode = GetWorld() ? GetWorld()->GetAuthGameMode<AOmegaSurvivalGameMode>() : nullptr)
    {
        Mode->OnSurvivalStateChanged.RemoveDynamic(this, &UOmegaMobileHUDWidget::HandleSurvivalStateChanged);
        Mode->OnSurvivalEliminationsChanged.RemoveDynamic(this, &UOmegaMobileHUDWidget::HandleSurvivalEliminationsChanged);
    }
    BoundHealthComponent.Reset();
    BoundCombatComponent.Reset();
    Super::NativeDestruct();
}


FReply UOmegaMobileHUDWidget::NativeOnTouchStarted(const FGeometry& InGeometry, const FPointerEvent& InGestureEvent)
{
    const FVector2D ScreenPosition = InGestureEvent.GetScreenSpacePosition();
    const FVector2D LocalPosition = InGeometry.AbsoluteToLocal(ScreenPosition);
    const FVector2D LocalSize = InGeometry.GetLocalSize();

    if (bAwaitingMoveDestination)
    {
        if (TryIssueMoveToTouchPoint(ScreenPosition))
        {
            bAwaitingMoveDestination = false;
            UpdateSquadStatus();
        }
        return FReply::Handled();
    }

    // Dedicated top-down controls: left pointer moves, right pointer aims.
    if (GetTopDownPawn())
    {
        const int32 Pointer = InGestureEvent.GetPointerIndex();
        if (LocalPosition.X < LocalSize.X * 0.42f && TopDownMovePointerIndex == INDEX_NONE)
        {
            TopDownMovePointerIndex = Pointer;
            TopDownMoveOrigin = LocalPosition;
            GetTopDownPawn()->TouchMoveTopDown(0.0f, 0.0f);
            return FReply::Handled();
        }
        if (LocalPosition.X >= LocalSize.X * 0.42f && TopDownAimPointerIndex == INDEX_NONE)
        {
            TopDownAimPointerIndex = Pointer;
            TopDownAimOrigin = LocalPosition;
            return FReply::Handled();
        }
    }

    // 3D third-person controls: reserve the left side for the movement stick.
    // The right-side pointer remains dedicated to camera look.
    if (GetOmegaCharacter() && LocalPosition.X < LocalSize.X * 0.42f && TopDownMovePointerIndex == INDEX_NONE)
    {
        TopDownMovePointerIndex = InGestureEvent.GetPointerIndex();
        TopDownMoveOrigin = LocalPosition;
        PlayerMoveTouchPosition = LocalPosition;
        PlayerMoveInput = FVector2D::ZeroVector;
        if (MovementStickBase)
        {
            MovementStickBase->SetVisibility(ESlateVisibility::HitTestInvisible);
            if (UCanvasPanelSlot* Slot = Cast<UCanvasPanelSlot>(MovementStickBase->Slot))
                Slot->SetPosition(LocalPosition - FVector2D(70.0f, 70.0f));
        }
        if (MovementStickKnob)
        {
            MovementStickKnob->SetVisibility(ESlateVisibility::HitTestInvisible);
            if (UCanvasPanelSlot* Slot = Cast<UCanvasPanelSlot>(MovementStickKnob->Slot))
                Slot->SetPosition(LocalPosition - FVector2D(26.0f, 26.0f));
        }
        return FReply::Handled();
    }

    if (LookTouchPointerIndex == INDEX_NONE && LocalPosition.X >= LocalSize.X * 0.42f)
    {
        LookTouchPointerIndex = InGestureEvent.GetPointerIndex();
        LastLookTouchPosition = ScreenPosition;
        return FReply::Handled();
    }

    return Super::NativeOnTouchStarted(InGeometry, InGestureEvent);
}

FReply UOmegaMobileHUDWidget::NativeOnTouchMoved(const FGeometry& InGeometry, const FPointerEvent& InGestureEvent)
{
    const FVector2D LocalPosition = InGeometry.AbsoluteToLocal(InGestureEvent.GetScreenSpacePosition());
    const int32 Pointer = InGestureEvent.GetPointerIndex();

    if (AProjectOmegaCharacter* Player = GetOmegaCharacter())
    {
        if (Pointer == TopDownMovePointerIndex)
        {
            FVector2D Input = (LocalPosition - TopDownMoveOrigin) / FMath::Max(TopDownJoystickRadius, 1.0f);
            Input = Input.GetClampedToMaxSize(1.0f);
            const float InputMagnitude = Input.Size();
            const float DeadZone = FMath::Clamp(TouchMoveDeadZone, 0.0f, 0.5f);
            if (InputMagnitude <= DeadZone)
            {
                PlayerMoveInput = FVector2D::ZeroVector;
            }
            else
            {
                const float RemappedMagnitude = FMath::Clamp((InputMagnitude - DeadZone) / FMath::Max(1.0f - DeadZone, KINDA_SMALL_NUMBER), 0.0f, 1.0f);
                PlayerMoveInput = FVector2D(-Input.Y, Input.X).GetSafeNormal() * RemappedMagnitude;
            }
            PlayerMoveTouchPosition = TopDownMoveOrigin + Input * TopDownJoystickRadius;
            if (MovementStickKnob)
            {
                if (UCanvasPanelSlot* Slot = Cast<UCanvasPanelSlot>(MovementStickKnob->Slot))
                    Slot->SetPosition(PlayerMoveTouchPosition - FVector2D(26.0f, 26.0f));
            }
            Player->TouchSprint(Input.SizeSquared() >= 0.64f);
            return FReply::Handled();
        }
    }

    if (AOmegaTopDown2DPawn* Pawn = GetTopDownPawn())
    {
        if (Pointer == TopDownMovePointerIndex)
        {
            FVector2D Input = (LocalPosition - TopDownMoveOrigin) / FMath::Max(TopDownJoystickRadius, 1.0f);
            Input = Input.GetClampedToMaxSize(1.0f);
            Pawn->TouchMoveTopDown(-Input.Y, Input.X);
            return FReply::Handled();
        }
        if (Pointer == TopDownAimPointerIndex)
        {
            const FVector2D Aim = (LocalPosition - TopDownAimOrigin).GetSafeNormal();
            if (!Aim.IsNearlyZero()) Pawn->SetTopDownAimDirection(Aim);
            return FReply::Handled();
        }
    }

    if (LookTouchPointerIndex != INDEX_NONE && Pointer == LookTouchPointerIndex)
    {
        const FVector2D CurrentPosition = InGestureEvent.GetScreenSpacePosition();
        const FVector2D Delta = CurrentPosition - LastLookTouchPosition;
        LastLookTouchPosition = CurrentPosition;

        if (AProjectOmegaCharacter* Player = GetOmegaCharacter())
        {
            Player->TouchLook(Delta.X * TouchLookSensitivity, -Delta.Y * TouchLookSensitivity);
        }
        else if (AOmegaAirVehiclePawn* Aircraft = GetAirVehicle())
        {
            Aircraft->SetRemoteCameraInput(Delta.X * TouchLookSensitivity, -Delta.Y * TouchLookSensitivity);
        }
        return FReply::Handled();
    }

    return Super::NativeOnTouchMoved(InGeometry, InGestureEvent);
}

FReply UOmegaMobileHUDWidget::NativeOnTouchEnded(const FGeometry& InGeometry, const FPointerEvent& InGestureEvent)
{
    const int32 Pointer = InGestureEvent.GetPointerIndex();
    if (Pointer == TopDownMovePointerIndex)
    {
        TopDownMovePointerIndex = INDEX_NONE;
        TopDownMoveOrigin = FVector2D::ZeroVector;
        PlayerMoveInput = FVector2D::ZeroVector;
        PlayerMoveTouchPosition = FVector2D::ZeroVector;
        if (MovementStickBase) MovementStickBase->SetVisibility(ESlateVisibility::Collapsed);
        if (MovementStickKnob) MovementStickKnob->SetVisibility(ESlateVisibility::Collapsed);
        if (AProjectOmegaCharacter* Player = GetOmegaCharacter()) Player->TouchSprint(false);
        if (AOmegaTopDown2DPawn* Pawn = GetTopDownPawn()) Pawn->TouchMoveTopDown(0.0f, 0.0f);
        return FReply::Handled();
    }
    if (Pointer == TopDownAimPointerIndex)
    {
        TopDownAimPointerIndex = INDEX_NONE;
        TopDownAimOrigin = FVector2D::ZeroVector;
        return FReply::Handled();
    }
    if (LookTouchPointerIndex != INDEX_NONE && Pointer == LookTouchPointerIndex)
    {
        LookTouchPointerIndex = INDEX_NONE;
        LastLookTouchPosition = FVector2D::ZeroVector;
        return FReply::Handled();
    }
    return Super::NativeOnTouchEnded(InGeometry, InGestureEvent);
}

void UOmegaMobileHUDWidget::NativeTick(const FGeometry& MyGeometry, float InDeltaTime)
{
    Super::NativeTick(MyGeometry, InDeltaTime);
    TryBindPlayerHealth();
    TryBindPlayerCombat();
    if (AimReticleText)
    {
        const AProjectOmegaCharacter* Player = GetOmegaCharacter();
        AimReticleText->SetVisibility(Player && Player->IsTouchAiming()
            ? ESlateVisibility::HitTestInvisible : ESlateVisibility::Collapsed);
    }
    // Reapply joystick input every frame so the soldier keeps moving while
    // the player's thumb is held still inside the virtual stick radius.
    if (AProjectOmegaCharacter* Player = GetOmegaCharacter())
    {
        if (TopDownMovePointerIndex != INDEX_NONE) Player->TouchMove(PlayerMoveInput.X, PlayerMoveInput.Y);
    }
    SquadStatusRefreshTimer += InDeltaTime;
    UpdateAirVehicleStatus();
    if (SquadStatusRefreshTimer >= 0.5f)
    {
        SquadStatusRefreshTimer = 0.0f;
        if (!bAwaitingMoveDestination) UpdateSquadStatus();
        UpdateOperationZeroMissionStatus();
        if (ReviveButton)
        {
            const AOmegaSquadManager* Manager = GetSquadManager();
            ReviveButton->SetVisibility(Manager && (GetOmegaCharacter() && Manager->HasDownedSoldierWithinRangeFrom(GetOmegaCharacter()->GetActorLocation(), 300.0f))
                ? ESlateVisibility::Visible : ESlateVisibility::Collapsed);
        }
    }
}

UTextBlock* UOmegaMobileHUDWidget::AddStatusText(const FName& WidgetName, const FText& InitialText, const FVector2D& Position)
{
    UCanvasPanel* Root = WidgetTree ? Cast<UCanvasPanel>(WidgetTree->RootWidget) : nullptr;
    if (!Root) return nullptr;
    UTextBlock* Text = WidgetTree->ConstructWidget<UTextBlock>(UTextBlock::StaticClass(), WidgetName);
    Text->SetText(InitialText);
    Text->SetColorAndOpacity(FSlateColor(FLinearColor::White));
    Text->SetShadowColorAndOpacity(FLinearColor(0.0f, 0.0f, 0.0f, 0.85f));
    UCanvasPanelSlot* Slot = Root->AddChildToCanvas(Text);
    Slot->SetAnchors(FAnchors(0.0f, 0.0f));
    Slot->SetPosition(Position);
    Slot->SetSize(FVector2D(250.0f, 30.0f));
    return Text;
}

UButton* UOmegaMobileHUDWidget::AddActionButton(const FName& WidgetName, const FText& Label, const FVector2D& Offset)
{
    if (!WidgetTree || !WidgetTree->RootWidget) return nullptr;
    UCanvasPanel* Root = Cast<UCanvasPanel>(WidgetTree->RootWidget);
    if (!Root) return nullptr;
    UButton* Button = WidgetTree->ConstructWidget<UButton>(UButton::StaticClass(), WidgetName);
    UTextBlock* Text = WidgetTree->ConstructWidget<UTextBlock>(UTextBlock::StaticClass());
    Text->SetText(Label);
    Text->SetColorAndOpacity(FSlateColor(FLinearColor::White));
    Text->SetJustification(ETextJustify::Center);
    Button->SetContent(Text);
    Button->SetBackgroundColor(FLinearColor(0.015f, 0.09f, 0.075f, 0.82f));
    UCanvasPanelSlot* Slot = Root->AddChildToCanvas(Button);
    Slot->SetAnchors(FAnchors(1.0f, 0.0f));
    Slot->SetAlignment(FVector2D(1.0f, 0.0f));
    Slot->SetPosition(Offset);
    Slot->SetSize(FVector2D(88.0f, 64.0f));
    return Button;
}

AProjectOmegaCharacter* UOmegaMobileHUDWidget::GetOmegaCharacter() const
{
    return Cast<AProjectOmegaCharacter>(GetOwningPlayerPawn());
}

AOmegaTopDown2DPawn* UOmegaMobileHUDWidget::GetTopDownPawn() const
{
    return Cast<AOmegaTopDown2DPawn>(GetOwningPlayerPawn());
}

AOmegaAirVehiclePawn* UOmegaMobileHUDWidget::GetAirVehicle() const
{
    return Cast<AOmegaAirVehiclePawn>(GetOwningPlayerPawn());
}

void UOmegaMobileHUDWidget::UpdateAirVehicleStatus()
{
    AOmegaAirVehiclePawn* Aircraft = GetAirVehicle();
    const bool bInGroundVehicle = Cast<AOmegaArcadeVehiclePawn>(GetOwningPlayerPawn()) != nullptr;
    for (UButton* Control : GroundVehicleButtons) if (Control) Control->SetVisibility(bInGroundVehicle ? ESlateVisibility::Visible : ESlateVisibility::Collapsed);
    for (UButton* Control : AirVehicleControlButtons) if (Control) Control->SetVisibility(Aircraft ? ESlateVisibility::Visible : ESlateVisibility::Collapsed);
    if (!AirVehicleText) return;
    const ESlateVisibility AirVisibility = Aircraft ? ESlateVisibility::Visible : ESlateVisibility::Collapsed;
    AirVehicleText->SetVisibility(AirVisibility);
    if (AltitudeHoldButton) AltitudeHoldButton->SetVisibility(AirVisibility);
    if (ReturnHomeButton) ReturnHomeButton->SetVisibility(AirVisibility);
    if (AircraftGearButton) AircraftGearButton->SetVisibility(AirVisibility);
    if (AircraftDoorButton) AircraftDoorButton->SetVisibility(AirVisibility);
    if (!Aircraft) return;
    AirVehicleText->SetText(FText::FromString(FString::Printf(TEXT("BATTERY %.0f%%  SIGNAL %.0f%%  ALT %.0f  %s%s"),
        Aircraft->GetBatteryPercent(), Aircraft->GetSignalPercent(), Aircraft->GetActorLocation().Z / 100.0f,
        Aircraft->IsAltitudeHoldEnabled() ? TEXT("ALT HOLD ") : TEXT(""),
        Aircraft->IsReturningHome() ? TEXT("RETURNING") : TEXT(""))));
}

void UOmegaMobileHUDWidget::TryBindPlayerHealth()
{
    AProjectOmegaCharacter* Player = GetOmegaCharacter();
    AOmegaTopDown2DPawn* TopDownPawn = GetTopDownPawn();
    UOmegaHealthComponent* Health = Player ? Player->FindComponentByClass<UOmegaHealthComponent>()
        : (TopDownPawn ? TopDownPawn->GetTopDownHealth() : nullptr);
    if (Health && BoundHealthComponent.Get() != Health)
    {
        if (UOmegaHealthComponent* PreviousHealth = BoundHealthComponent.Get())
        {
            PreviousHealth->OnHealthChanged.RemoveDynamic(this, &UOmegaMobileHUDWidget::HandleHealthChanged);
        }
        BoundHealthComponent = Health;
        Health->OnHealthChanged.AddUniqueDynamic(this, &UOmegaMobileHUDWidget::HandleHealthChanged);
        HandleHealthChanged(Health->GetHealth(), Health->GetMaxHealth());
    }
}

void UOmegaMobileHUDWidget::TryBindPlayerCombat()
{
    AProjectOmegaCharacter* Player = GetOmegaCharacter();
    AOmegaTopDown2DPawn* TopDownPawn = GetTopDownPawn();
    UOmegaCombatComponent* Combat = Player ? Player->FindComponentByClass<UOmegaCombatComponent>()
        : (TopDownPawn ? TopDownPawn->GetTopDownCombat() : nullptr);
    if (Combat && BoundCombatComponent.Get() != Combat)
    {
        if (UOmegaCombatComponent* PreviousCombat = BoundCombatComponent.Get())
        {
            PreviousCombat->OnAmmoChanged.RemoveDynamic(this, &UOmegaMobileHUDWidget::HandleAmmoChanged);
        }
        BoundCombatComponent = Combat;
        Combat->OnAmmoChanged.AddUniqueDynamic(this, &UOmegaMobileHUDWidget::HandleAmmoChanged);
        HandleAmmoChanged(Combat->GetAmmoInMagazine(), Combat->GetReserveAmmo(), Combat->IsReloading());
    }
}

void UOmegaMobileHUDWidget::HandleAmmoChanged(int32 MagazineAmmo, int32 ReserveAmmo, bool bReloading)
{
    if (!AmmoText) return;
    const FString ReloadLabel = bReloading ? TEXT("  RELOADING") : TEXT("");
    AmmoText->SetText(FText::FromString(FString::Printf(TEXT("AMMO %d / %d%s"), MagazineAmmo, ReserveAmmo, *ReloadLabel)));
}

void UOmegaMobileHUDWidget::HandleSurvivalStateChanged(int32 CurrentWave, int32 AliveEnemies)
{
    if (WaveText) WaveText->SetText(FText::FromString(FString::Printf(TEXT("WAVE %d"), CurrentWave)));
    if (EnemyText) EnemyText->SetText(FText::FromString(FString::Printf(TEXT("ENEMIES %d"), AliveEnemies)));
    if (BestWaveText)
    {
        const AOmegaSurvivalGameMode* Mode = GetWorld() ? GetWorld()->GetAuthGameMode<AOmegaSurvivalGameMode>() : nullptr;
        if (Mode) BestWaveText->SetText(FText::FromString(FString::Printf(TEXT("BEST WAVE %d"), Mode->GetBestWave())));
    }
}

void UOmegaMobileHUDWidget::HandleSurvivalEliminationsChanged(int32 TotalEliminations)
{
    if (EliminationsText) EliminationsText->SetText(FText::FromString(FString::Printf(TEXT("ELIMINATIONS %d"), TotalEliminations)));
}

void UOmegaMobileHUDWidget::HandleHealthChanged(float CurrentHealth, float MaxHealth)
{
    if (HealthText) HealthText->SetText(FText::FromString(FString::Printf(TEXT("HEALTH %.0f / %.0f"), CurrentHealth, MaxHealth)));
    const float HealthRatio = MaxHealth > 0.0f ? FMath::Clamp(CurrentHealth / MaxHealth, 0.0f, 1.0f) : 0.0f;
    if (HealthBar)
    {
        HealthBar->SetPercent(HealthRatio);
        HealthBar->SetFillColorAndOpacity(HealthRatio <= 0.25f ? FLinearColor(0.85f, 0.05f, 0.03f, 1.0f)
            : (HealthRatio <= 0.5f ? FLinearColor(0.95f, 0.55f, 0.05f, 1.0f) : FLinearColor(0.05f, 0.75f, 0.25f, 1.0f)));
    }
    if (CriticalHealthText) CriticalHealthText->SetVisibility(HealthRatio > 0.0f && HealthRatio <= 0.25f
        ? ESlateVisibility::Visible : ESlateVisibility::Collapsed);
}

void UOmegaMobileHUDWidget::PressFire()
{
    if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchFire();
    else if (AOmegaTopDown2DPawn* P = GetTopDownPawn()) P->StartTopDownFire();
}
void UOmegaMobileHUDWidget::ReleaseFire()
{
    if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchStopFire();
    else if (AOmegaTopDown2DPawn* P = GetTopDownPawn()) P->StopTopDownFire();
}
void UOmegaMobileHUDWidget::PressAim()
{
    if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchAim(true);
    else if (AOmegaTopDown2DPawn* P = GetTopDownPawn()) P->SetTopDownAiming(true);
}
void UOmegaMobileHUDWidget::ReleaseAim()
{
    if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchAim(false);
    else if (AOmegaTopDown2DPawn* P = GetTopDownPawn()) P->SetTopDownAiming(false);
}
void UOmegaMobileHUDWidget::PressReload()
{
    if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchReload();
    else if (AOmegaTopDown2DPawn* P = GetTopDownPawn()) P->ReloadTopDownWeapon();
}
void UOmegaMobileHUDWidget::PressJump() { if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchJump(); }
void UOmegaMobileHUDWidget::PressSprint() { if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchSprint(true); }
void UOmegaMobileHUDWidget::ReleaseSprint() { if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchSprint(false); }
void UOmegaMobileHUDWidget::PressCrouch() { if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchCrouch(); }
void UOmegaMobileHUDWidget::PressCamera() { if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->ToggleCameraPerspective(); }
void UOmegaMobileHUDWidget::PressFollow()
{
    if (AOmegaSquadManager* Manager = GetSquadManager()) Manager->SetOrderForSquad(EOmegaSquadOrder::Follow);
    else if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchSquadOrder(0);
    UpdateSquadStatus();
}
void UOmegaMobileHUDWidget::PressHold()
{
    if (AOmegaSquadManager* Manager = GetSquadManager()) Manager->SetOrderForSquad(EOmegaSquadOrder::HoldPosition);
    else if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchSquadOrder(1);
    UpdateSquadStatus();
}
void UOmegaMobileHUDWidget::PressRegroup()
{
    if (AOmegaSquadManager* Manager = GetSquadManager()) Manager->SetOrderForSquad(EOmegaSquadOrder::Regroup);
    else if (AProjectOmegaCharacter* P = GetOmegaCharacter()) P->TouchSquadOrder(2);
    UpdateSquadStatus();
}

AOmegaSquadManager* UOmegaMobileHUDWidget::GetSquadManager() const
{
    if (!GetWorld()) return nullptr;
    for (TActorIterator<AOmegaSquadManager> It(GetWorld()); It; ++It)
    {
        if (IsValid(*It)) return *It;
    }
    return nullptr;
}

void UOmegaMobileHUDWidget::UpdateSquadStatus()
{
    if (!SquadText) return;
    if (AOmegaSquadManager* Manager = GetSquadManager())
    {
        const TCHAR* FormationLabel = TEXT("WEDGE");
        switch (Manager->GetCurrentFormation())
        {
        case EOmegaSquadFormation::Column: FormationLabel = TEXT("COLUMN"); break;
        case EOmegaSquadFormation::Line: FormationLabel = TEXT("LINE"); break;
        case EOmegaSquadFormation::EchelonLeft: FormationLabel = TEXT("ECHELON L"); break;
        case EOmegaSquadFormation::EchelonRight: FormationLabel = TEXT("ECHELON R"); break;
        case EOmegaSquadFormation::Wedge:
        default: break;
        }
        SquadText->SetText(FText::FromString(FString::Printf(TEXT("SQUAD %d | %s"), Manager->GetRegisteredSoldierCount(), FormationLabel)));
        if (SquadDetailText) SquadDetailText->SetText(FText::FromString(Manager->GetSquadStatusSummary()));
    }
    else
    {
        SquadText->SetText(FText::FromString(TEXT("SQUAD | MANAGER NOT PLACED")));
        if (SquadDetailText) SquadDetailText->SetText(FText::FromString(TEXT("SQUAD STATUS UNAVAILABLE")));
    }
}

void UOmegaMobileHUDWidget::UpdateOperationZeroMissionStatus()
{
    if (!OperationZeroMissionText || !GetWorld()) return;
    for (TActorIterator<AOmegaOperationZeroMissionDirector> It(GetWorld()); It; ++It)
    {
        const AOmegaOperationZeroMissionDirector* Director = *It;
        if (!IsValid(Director)) continue;

        const int32 Completed = Director->GetCompletedObjectiveCount();
        const int32 Total = Director->GetTotalObjectiveCount();
        const FName CurrentId = Director->GetCurrentObjectiveId();
        FString ObjectiveLabel;
        if (CurrentId == FName(TEXT("OZ_REACH_COMMAND_CAMP")))
        {
            ObjectiveLabel = TEXT("توجه إلى معسكر القيادة");
        }
        else if (CurrentId == FName(TEXT("OZ_COMPLETE_INFANTRY_RANGE")))
        {
            ObjectiveLabel = TEXT("أكمل تدريب ميدان الرماية");
        }
        else if (CurrentId == FName(TEXT("OZ_REACH_VEHICLE_PAD")))
        {
            ObjectiveLabel = TEXT("توجه إلى ساحة المركبات");
        }
        else if (CurrentId == FName(TEXT("OZ_RESCUE_OUTPOST")))
        {
            ObjectiveLabel = TEXT("أنقذ الفريق في النقطة المتقدمة");
        }
        else if (CurrentId == FName(TEXT("OZ_REACH_EXTRACTION")))
        {
            ObjectiveLabel = TEXT("توجه إلى نقطة الإخلاء");
        }

        FString Status;
        if (CurrentId.IsNone())
        {
            Status = FString::Printf(TEXT("العملية صفر | اكتملت المهمة (%d/%d)"), Completed, Total);
        }
        else if (CurrentId == FName(TEXT("OZ_COMPLETE_INFANTRY_RANGE")))
        {
            Status = FString::Printf(TEXT("العملية صفر | %s | الأهداف %d/%d"),
                *ObjectiveLabel, Director->GetTrainingTargetsDestroyed(), Director->GetTrainingTargetsRequired());
        }
        else
        {
            Status = FString::Printf(TEXT("العملية صفر | الهدف %d/%d | %s"),
                Completed + 1, Total, ObjectiveLabel.IsEmpty() ? *CurrentId.ToString() : *ObjectiveLabel);
        }
        OperationZeroMissionText->SetText(FText::FromString(Status));
        OperationZeroMissionText->SetVisibility(ESlateVisibility::HitTestInvisible);
        return;
    }
    OperationZeroMissionText->SetVisibility(ESlateVisibility::Collapsed);
}

void UOmegaMobileHUDWidget::PressFormation()
{
    AOmegaSquadManager* Manager = GetSquadManager();
    if (!Manager) return;
    const EOmegaSquadFormation Current = Manager->GetCurrentFormation();
    const EOmegaSquadFormation Next = Current == EOmegaSquadFormation::Wedge ? EOmegaSquadFormation::Column
        : Current == EOmegaSquadFormation::Column ? EOmegaSquadFormation::Line
        : Current == EOmegaSquadFormation::Line ? EOmegaSquadFormation::EchelonLeft
        : Current == EOmegaSquadFormation::EchelonLeft ? EOmegaSquadFormation::EchelonRight
        : EOmegaSquadFormation::Wedge;
    Manager->SetFormationForSquad(Next);
    UpdateSquadStatus();
}

void UOmegaMobileHUDWidget::PressCover()
{
    if (AOmegaSquadManager* Manager = GetSquadManager()) Manager->MoveSquadToNearestCover();
    UpdateSquadStatus();
}

void UOmegaMobileHUDWidget::PressMove()
{
    bAwaitingMoveDestination = true;
    if (SquadText) SquadText->SetText(FText::FromString(TEXT("TAP MAP TO MOVE SQUAD")));
}

void UOmegaMobileHUDWidget::PressAirThrottleUp()
{
    if (AOmegaAirVehiclePawn* Aircraft = GetAirVehicle()) Aircraft->TouchThrottle(1.0f);
}
void UOmegaMobileHUDWidget::PressAirThrottleDown()
{
    if (AOmegaAirVehiclePawn* Aircraft = GetAirVehicle()) Aircraft->TouchThrottle(-1.0f);
}
void UOmegaMobileHUDWidget::ReleaseAirThrottle()
{
    if (AOmegaAirVehiclePawn* Aircraft = GetAirVehicle()) Aircraft->TouchThrottle(0.0f);
}
void UOmegaMobileHUDWidget::PressAirYawLeft()
{
    if (AOmegaAirVehiclePawn* Aircraft = GetAirVehicle()) Aircraft->TouchYaw(-1.0f);
}
void UOmegaMobileHUDWidget::PressAirYawRight()
{
    if (AOmegaAirVehiclePawn* Aircraft = GetAirVehicle()) Aircraft->TouchYaw(1.0f);
}
void UOmegaMobileHUDWidget::ReleaseAirYaw()
{
    if (AOmegaAirVehiclePawn* Aircraft = GetAirVehicle()) Aircraft->TouchYaw(0.0f);
}
void UOmegaMobileHUDWidget::PressAirPitchUp()
{
    if (AOmegaAirVehiclePawn* Aircraft = GetAirVehicle()) Aircraft->TouchPitch(1.0f);
}
void UOmegaMobileHUDWidget::PressAirPitchDown()
{
    if (AOmegaAirVehiclePawn* Aircraft = GetAirVehicle()) Aircraft->TouchPitch(-1.0f);
}
void UOmegaMobileHUDWidget::ReleaseAirPitch()
{
    if (AOmegaAirVehiclePawn* Aircraft = GetAirVehicle()) Aircraft->TouchPitch(0.0f);
}
void UOmegaMobileHUDWidget::PressAirBrake()
{
    if (AOmegaAirVehiclePawn* Aircraft = GetAirVehicle()) Aircraft->TouchBrake(true);
}
void UOmegaMobileHUDWidget::ReleaseAirBrake()
{
    if (AOmegaAirVehiclePawn* Aircraft = GetAirVehicle()) Aircraft->TouchBrake(false);
}

void UOmegaMobileHUDWidget::PressVehicleAccelerate()
{
    if (AOmegaChaos4x4VehiclePawn* Vehicle = Cast<AOmegaChaos4x4VehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchDrive(1.0f);
    else if (AOmegaArcadeVehiclePawn* Vehicle = Cast<AOmegaArcadeVehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchDrive(1.0f);
}
void UOmegaMobileHUDWidget::ReleaseVehicleAccelerate()
{
    if (AOmegaChaos4x4VehiclePawn* Vehicle = Cast<AOmegaChaos4x4VehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchDrive(0.0f);
    else if (AOmegaArcadeVehiclePawn* Vehicle = Cast<AOmegaArcadeVehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchDrive(0.0f);
}
void UOmegaMobileHUDWidget::PressVehicleReverse()
{
    if (AOmegaChaos4x4VehiclePawn* Vehicle = Cast<AOmegaChaos4x4VehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchDrive(-1.0f);
    else if (AOmegaArcadeVehiclePawn* Vehicle = Cast<AOmegaArcadeVehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchDrive(-1.0f);
}
void UOmegaMobileHUDWidget::ReleaseVehicleReverse()
{
    if (AOmegaChaos4x4VehiclePawn* Vehicle = Cast<AOmegaChaos4x4VehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchDrive(0.0f);
    else if (AOmegaArcadeVehiclePawn* Vehicle = Cast<AOmegaArcadeVehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchDrive(0.0f);
}
void UOmegaMobileHUDWidget::PressVehicleSteerLeft()
{
    if (AOmegaChaos4x4VehiclePawn* Vehicle = Cast<AOmegaChaos4x4VehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchSteer(-1.0f);
    else if (AOmegaArcadeVehiclePawn* Vehicle = Cast<AOmegaArcadeVehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchSteer(-1.0f);
}
void UOmegaMobileHUDWidget::PressVehicleSteerRight()
{
    if (AOmegaChaos4x4VehiclePawn* Vehicle = Cast<AOmegaChaos4x4VehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchSteer(1.0f);
    else if (AOmegaArcadeVehiclePawn* Vehicle = Cast<AOmegaArcadeVehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchSteer(1.0f);
}
void UOmegaMobileHUDWidget::ReleaseVehicleSteering()
{
    if (AOmegaChaos4x4VehiclePawn* Vehicle = Cast<AOmegaChaos4x4VehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchSteer(0.0f);
    else if (AOmegaArcadeVehiclePawn* Vehicle = Cast<AOmegaArcadeVehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchSteer(0.0f);
}
void UOmegaMobileHUDWidget::PressVehicleBrake()
{
    if (AOmegaChaos4x4VehiclePawn* Vehicle = Cast<AOmegaChaos4x4VehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchBrake(true);
    else if (AOmegaArcadeVehiclePawn* Vehicle = Cast<AOmegaArcadeVehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchBrake(true);
}
void UOmegaMobileHUDWidget::ReleaseVehicleBrake()
{
    if (AOmegaChaos4x4VehiclePawn* Vehicle = Cast<AOmegaChaos4x4VehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchBrake(false);
    else if (AOmegaArcadeVehiclePawn* Vehicle = Cast<AOmegaArcadeVehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchBrake(false);
}

void UOmegaMobileHUDWidget::PressVehicleHandbrake()
{
    if (AOmegaChaos4x4VehiclePawn* Vehicle = Cast<AOmegaChaos4x4VehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchHandbrake(true);
}
void UOmegaMobileHUDWidget::ReleaseVehicleHandbrake()
{
    if (AOmegaChaos4x4VehiclePawn* Vehicle = Cast<AOmegaChaos4x4VehiclePawn>(GetOwningPlayerPawn())) Vehicle->TouchHandbrake(false);
}

void UOmegaMobileHUDWidget::PressInteract()
{
    if (AProjectOmegaCharacter* Player = GetOmegaCharacter()) Player->TouchInteract();
}

void UOmegaMobileHUDWidget::PressVehicle()
{
    APawn* CurrentPawn = GetOwningPlayerPawn();
    if (AOmegaAirVehiclePawn* Aircraft = Cast<AOmegaAirVehiclePawn>(CurrentPawn))
    {
        Aircraft->ExitVehicle();
        return;
    }
    if (AOmegaChaos4x4VehiclePawn* Vehicle = Cast<AOmegaChaos4x4VehiclePawn>(CurrentPawn))
    {
        Vehicle->ExitVehicle();
        return;
    }
    if (AOmegaArcadeVehiclePawn* Vehicle = Cast<AOmegaArcadeVehiclePawn>(CurrentPawn))
    {
        Vehicle->ExitVehicle();
        return;
    }
    if (AProjectOmegaCharacter* Player = GetOmegaCharacter()) Player->TouchEnterVehicle();
}

void UOmegaMobileHUDWidget::PressRole()
{
    AOmegaSquadManager* Manager = GetSquadManager();
    if (!Manager) return;
    static const EOmegaSquadRole RoleCycle[] = {
        EOmegaSquadRole::Medic, EOmegaSquadRole::Sniper,
        EOmegaSquadRole::Support, EOmegaSquadRole::Rifleman
    };
    const EOmegaSquadRole Role = RoleCycle[RoleCycleIndex % UE_ARRAY_COUNT(RoleCycle)];
    const int32 SoldierIndex = Manager->AssignRoleToNextSoldier(Role);
    RoleCycleIndex = (RoleCycleIndex + 1) % UE_ARRAY_COUNT(RoleCycle);
    const TCHAR* RoleLabel = Role == EOmegaSquadRole::Medic ? TEXT("MEDIC")
        : Role == EOmegaSquadRole::Sniper ? TEXT("SNIPER")
        : Role == EOmegaSquadRole::Support ? TEXT("SUPPORT") : TEXT("RIFLEMAN");
    if (SquadText)
    {
        SquadText->SetText(SoldierIndex != INDEX_NONE
            ? FText::FromString(FString::Printf(TEXT("SLOT %d ASSIGNED: %s"), SoldierIndex + 1, RoleLabel))
            : FText::FromString(TEXT("NO SQUAD SOLDIERS")));
    }
}

bool UOmegaMobileHUDWidget::TryIssueMoveToTouchPoint(const FVector2D& ScreenPosition)
{
    APlayerController* PlayerController = GetOwningPlayer();
    AOmegaSquadManager* Manager = GetSquadManager();
    UWorld* World = GetWorld();
    if (!PlayerController || !Manager || !World) return false;

    FVector WorldOrigin;
    FVector WorldDirection;
    if (!PlayerController->DeprojectScreenPositionToWorld(ScreenPosition.X, ScreenPosition.Y, WorldOrigin, WorldDirection))
    {
        return false;
    }

    FHitResult Hit;
    const FVector TraceEnd = WorldOrigin + WorldDirection * 20000.0f;
    FCollisionQueryParams Params(SCENE_QUERY_STAT(OmegaSquadMovePoint), false, GetOwningPlayerPawn());
    if (!World->LineTraceSingleByChannel(Hit, WorldOrigin, TraceEnd, ECC_Visibility, Params))
    {
        return false;
    }

    const int32 MovedCount = Manager->MoveSquadToLocation(Hit.ImpactPoint);
    if (SquadText) SquadText->SetText(FText::FromString(FString::Printf(TEXT("MOVE ORDER: %d SOLDIERS"), MovedCount)));
    return true;
}


void UOmegaMobileHUDWidget::PressMedic()
{
    const bool bHealed = GetSquadManager() && GetSquadManager()->TryMedicHealPlayer();
    if (SpecialistText) SpecialistText->SetText(FText::FromString(bHealed
        ? TEXT("MEDIC: TREATMENT COMPLETE (UP TO 30)") : TEXT("MEDIC UNAVAILABLE: NEED MEDIC / INJURY / COOLDOWN")));
}

void UOmegaMobileHUDWidget::PressSupply()
{
    const bool bSupplied = GetSquadManager() && GetSquadManager()->TrySupportResupplyPlayer();
    if (SpecialistText) SpecialistText->SetText(FText::FromString(bSupplied
        ? TEXT("SUPPORT: RESUPPLIED (UP TO 30)") : TEXT("SUPPLY UNAVAILABLE: NEED SUPPORT / AMMO SPACE / COOLDOWN")));
}


void UOmegaMobileHUDWidget::ToggleSquadMenu()
{
    bSquadMenuOpen = !bSquadMenuOpen;
    const ESlateVisibility Visibility = bSquadMenuOpen ? ESlateVisibility::Visible : ESlateVisibility::Collapsed;
    for (UButton* SquadButton : SquadCommandButtons)
    {
        if (SquadButton) SquadButton->SetVisibility(Visibility);
    }
}

void UOmegaMobileHUDWidget::PressOverwatch()
{
    const int32 Count = GetSquadManager() ? GetSquadManager()->SendSnipersToOverwatch() : 0;
    if (SpecialistText) SpecialistText->SetText(FText::FromString(Count > 0
        ? FString::Printf(TEXT("SNIPERS MOVING TO OVERWATCH: %d"), Count)
        : TEXT("NO SNIPER / NO MARKED HIGH-GROUND POSITION")));
}

void UOmegaMobileHUDWidget::ToggleAltitudeHold()
{
    if (AOmegaAirVehiclePawn* Aircraft = GetAirVehicle()) Aircraft->SetAltitudeHoldEnabled(!Aircraft->IsAltitudeHoldEnabled());
    UpdateAirVehicleStatus();
}
void UOmegaMobileHUDWidget::ToggleReturnHome()
{
    if (AOmegaAirVehiclePawn* Aircraft = GetAirVehicle()) Aircraft->SetReturnToHomeEnabled(!Aircraft->IsReturningHome());
    UpdateAirVehicleStatus();
}
void UOmegaMobileHUDWidget::ToggleLandingGear()
{
    if (AOmegaAirVehiclePawn* Aircraft = GetAirVehicle()) { bHUDLandingGearDeployed = !bHUDLandingGearDeployed; Aircraft->SetLandingGearDeployed(bHUDLandingGearDeployed); }
}
void UOmegaMobileHUDWidget::ToggleAirDoor()
{
    if (AOmegaAirVehiclePawn* Aircraft = GetAirVehicle()) { bHUDAirDoorOpen = !bHUDAirDoorOpen; Aircraft->SetDoorOpen(bHUDAirDoorOpen); }
}

void UOmegaMobileHUDWidget::PressRevive()
{
    AProjectOmegaCharacter* Player = GetOmegaCharacter();
    const bool bRevived = Player && Player->TouchReviveNearbySquadMember();
    if (SpecialistText)
    {
        SpecialistText->SetText(FText::FromString(bRevived
            ? TEXT("SQUAD: SOLDIER REVIVED") : TEXT("REVIVE FAILED: MOVE CLOSER")));
    }
}
