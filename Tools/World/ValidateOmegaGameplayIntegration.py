"""Validate source-level gameplay integration references for PROJECT OMEGA."""
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
MANIFEST = ROOT / "Config" / "OmegaGameplayIntegrationManifest.json"


def validate():
    errors = []
    if not MANIFEST.is_file():
        raise SystemExit("Missing gameplay integration manifest")
    data = json.loads(MANIFEST.read_text(encoding="utf-8"))
    for system in data.get("systems", []):
        for relative in system.get("source", []):
            if not (ROOT / relative).is_file():
                errors.append("missing system source: " + relative)
    for binding in data.get("asset_bindings", []):
        if not (ROOT / binding["source"]).is_file():
            errors.append("missing asset source: " + binding["source"])
    generator = ROOT / "Tools" / "Unreal" / "GenerateOperationZeroTrainingGreybox.py"
    population = ROOT / "Tools" / "Unreal" / "PopulateOperationZeroGameplayActors.py"
    if not generator.is_file():
        errors.append("missing Operation Zero generator")
    if not population.is_file():
        errors.append("missing Operation Zero actor population script")
    project_file = ROOT / "ProjectOmega.uproject"
    if not project_file.is_file():
        errors.append("missing ProjectOmega.uproject")
    else:
        project = json.loads(project_file.read_text(encoding="utf-8"))
        enabled_plugins = {
            plugin.get("Name") for plugin in project.get("Plugins", [])
            if plugin.get("Enabled") is True
        }
        for required_plugin in ("PythonScriptPlugin", "EditorScriptingUtilities"):
            if required_plugin not in enabled_plugins:
                errors.append("required editor plugin is not enabled: " + required_plugin)

    generator_text = generator.read_text(encoding="utf-8") if generator.is_file() else ""
    # The Unreal Python API loads reflected C++ classes by their script paths;
    # validate those actual paths rather than expecting C++ class identifiers
    # to appear as bare tokens in the generator.
    required_generator_tokens = (
        "/Script/ProjectOmega.OmegaOperationZeroMissionDirector",
        "/Script/ProjectOmega.OmegaMissionObjectiveActor",
        "/Script/ProjectOmega.OmegaTrainingTargetActor",
        "OZ_COMPLETE_INFANTRY_RANGE",
        "target_positions = [[350, 465, 1.2], [420, 465, 1.2], [490, 465, 1.2]]",
        "save_current_level",
    )
    for token in required_generator_tokens:
        if token not in generator_text:
            errors.append("Operation Zero generator missing required setup: " + token)

    target_header = ROOT / "Source" / "ProjectOmega" / "OmegaTrainingTargetActor.h"
    target_source = ROOT / "Source" / "ProjectOmega" / "OmegaTrainingTargetActor.cpp"
    if not target_header.is_file() or not target_source.is_file():
        errors.append("missing damageable Operation Zero training target source")
    elif "TakeDamage" not in target_source.read_text(encoding="utf-8"):
        errors.append("training target does not implement TakeDamage")

    director_header = ROOT / "Source" / "ProjectOmega" / "OmegaOperationZeroMissionDirector.h"
    director_source = ROOT / "Source" / "ProjectOmega" / "OmegaOperationZeroMissionDirector.cpp"
    if not director_header.is_file() or not director_source.is_file():
        errors.append("missing Operation Zero mission director C++ source")
    else:
        director_text = director_source.read_text(encoding="utf-8")
        objective_ids = (
            "OZ_REACH_COMMAND_CAMP",
            "OZ_COMPLETE_INFANTRY_RANGE",
            "OZ_REACH_VEHICLE_PAD",
            "OZ_RESCUE_OUTPOST",
            "OZ_REACH_EXTRACTION",
        )
        sequence_start = director_text.find("ObjectiveSequence = {")
        sequence_end = director_text.find("};", sequence_start)
        sequence_block = director_text[sequence_start:sequence_end] if sequence_start >= 0 and sequence_end >= 0 else ""
        positions = [sequence_block.find('TEXT("' + objective_id + '")') for objective_id in objective_ids]
        if any(position < 0 for position in positions) or positions != sorted(positions):
            errors.append("mission director objective sequence is missing IDs or out of campaign order")
        generator_specs_start = generator_text.find("objective_specs = [")
        generator_specs_end = generator_text.find("\n    ]", generator_specs_start)
        specs_block = generator_text[generator_specs_start:generator_specs_end] if generator_specs_start >= 0 and generator_specs_end >= 0 else ""
        spec_positions = [specs_block.find('"' + objective_id + '"') for objective_id in objective_ids]
        if any(position < 0 for position in spec_positions) or spec_positions != sorted(spec_positions):
            errors.append("Unreal level generator objective actors do not match director sequence")
        if '("OZ_COMPLETE_INFANTRY_RANGE", "INFANTRY RANGE", poi_positions["POI_INFANTRY_RANGE"], False)' not in specs_block:
            errors.append("infantry range must be completed by training targets, not simple overlap")
        for required in ("OZ_REACH_COMMAND_CAMP", "OZ_REACH_VEHICLE_PAD", "OZ_RESCUE_OUTPOST", "OZ_REACH_EXTRACTION"):
            if required in specs_block and required not in generator_text:
                errors.append("missing generated overlap objective: " + required)
        if "target_positions = [[350, 465, 1.2], [420, 465, 1.2], [490, 465, 1.2]]" not in generator_text:
            errors.append("three aligned training targets are not configured")
        if "director.set_editor_property(\"training_targets_required\", 3)" not in generator_text:
            errors.append("mission director must require three training targets")

    combat_source = ROOT / "Source" / "ProjectOmega" / "OmegaCombatComponent.cpp"
    objective_source = ROOT / "Source" / "ProjectOmega" / "OmegaMissionObjectiveActor.cpp"
    save_source = ROOT / "Source" / "ProjectOmega" / "OmegaSaveGameLibrary.cpp"
    if not combat_source.is_file():
        errors.append("missing player combat source for training target damage")
    else:
        combat_text = combat_source.read_text(encoding="utf-8")
        if "UGameplayStatics::ApplyPointDamage(" not in combat_text or "OwnerPawn->GetController()" not in combat_text:
            errors.append("player weapon trace does not pass controller instigator to point damage")
    if objective_source.is_file():
        objective_text = objective_source.read_text(encoding="utf-8")
        for required in ("AProjectOmegaCharacter::StaticClass()", "CanAcceptObjective(ObjectiveId)", "CompleteObjective(OtherActor)"):
            if required not in objective_text:
                errors.append("mission objective overlap gate missing: " + required)
    else:
        errors.append("missing mission objective overlap source")
    if save_source.is_file():
        save_text = save_source.read_text(encoding="utf-8")
        for required in ("OmegaCampaign_Backup", "OmegaCampaign", "SaveGameToSlot", "LoadGameFromSlot", "CreateSaveGameObject"):
            if required not in save_text:
                errors.append("campaign save/load recovery path missing: " + required)
    else:
        errors.append("missing campaign save/load implementation")
    if director_source.is_file():
        director_text = director_source.read_text(encoding="utf-8")
        for required in ("LoadSavedProgress();", "RefreshObjectiveBindings();", "SaveProgress();", "LoadCampaignProgress(LocalUserIndex)", "SaveCampaignProgress(SaveData, LocalUserIndex)"):
            if required not in director_text:
                errors.append("Operation Zero progress persistence/binding missing: " + required)
    if target_source.is_file():
        target_text = target_source.read_text(encoding="utf-8")
        for required in ("EventInstigator->GetPawn()", "CanAcceptTrainingTargetDamage()", "NotifyTrainingTargetDestroyed(PlayerCharacter)", "Destroy();"):
            if required not in target_text:
                errors.append("training target damage/mission gate missing: " + required)

    hud_source = ROOT / "Source" / "ProjectOmega" / "OmegaMobileHUDWidget.cpp"
    if not hud_source.is_file():
        errors.append("missing mobile HUD source")
    else:
        hud_text = hud_source.read_text(encoding="utf-8")
        hud_objective_labels = (
            "توجه إلى معسكر القيادة",
            "أكمل تدريب ميدان الرماية",
            "توجه إلى ساحة المركبات",
            "أنقذ الفريق في النقطة المتقدمة",
            "توجه إلى نقطة الإخلاء",
            "الأهداف %d/%d",
        )
        for label in hud_objective_labels:
            if label not in hud_text:
                errors.append("Arabic Operation Zero HUD label missing: " + label)

    # Verify the Android HUD is reachable from the configured default game mode,
    # not merely present as an unreferenced widget class.
    engine_config = ROOT / "Config" / "DefaultEngine.ini"
    game_mode_source = ROOT / "Source" / "ProjectOmega" / "ProjectOmegaGameMode.cpp"
    controller_source = ROOT / "Source" / "ProjectOmega" / "OmegaMobilePlayerController.cpp"
    if not engine_config.is_file():
        errors.append("missing default engine map/game-mode configuration")
    elif "GlobalDefaultGameMode=/Script/ProjectOmega.ProjectOmegaGameMode" not in engine_config.read_text(encoding="utf-8"):
        errors.append("configured default game mode does not select ProjectOmegaGameMode")
    if not game_mode_source.is_file():
        errors.append("missing Project Omega game-mode source")
    else:
        game_mode_text = game_mode_source.read_text(encoding="utf-8")
        for required in ("DefaultPawnClass = AProjectOmegaCharacter::StaticClass()", "PlayerControllerClass = AOmegaMobilePlayerController::StaticClass()"):
            if required not in game_mode_text:
                errors.append("default game mode player/HUD controller wiring missing: " + required)
    if not controller_source.is_file():
        errors.append("missing Android mobile player controller source")
    else:
        controller_text = controller_source.read_text(encoding="utf-8")
        for required in ("#if PLATFORM_ANDROID", "bEnableTouchEvents = true", "CreateWidget<UOmegaMobileHUDWidget>", "MobileHUDWidget->AddToViewport(100)"):
            if required not in controller_text:
                errors.append("Android mobile HUD creation/viewport wiring missing: " + required)
    if hud_source.is_file():
        for required in ("UpdateOperationZeroMissionStatus();", "Director->GetCurrentObjectiveId()", "Director->GetTrainingTargetsDestroyed()", "ESlateVisibility::Collapsed"):
            if required not in hud_text:
                errors.append("mobile HUD objective/progress refresh missing: " + required)

    # Audit the actual Android touch-input route from the HUD into the 3D character.
    character_source = ROOT / "Source" / "ProjectOmega" / "ProjectOmegaCharacter.cpp"
    if character_source.is_file():
        character_text = character_source.read_text(encoding="utf-8")
        for required in (
            "void AProjectOmegaCharacter::TouchMove(",
            "void AProjectOmegaCharacter::TouchSprint(",
            "void AProjectOmegaCharacter::TouchLook(",
            "void AProjectOmegaCharacter::TouchAim(",
            "void AProjectOmegaCharacter::ToggleCameraPerspective()",
            "void AProjectOmegaCharacter::ApplyCameraMode()",
            "bUseControllerRotationYaw = bAiming",
            "Movement->bOrientRotationToMovement = !bAiming",
        ):
            if required not in character_text:
                errors.append("3D character touch movement/aim/camera implementation missing: " + required)
    else:
        errors.append("missing 3D player character implementation")

    if hud_source.is_file():
        for required in (
            "NativeOnTouchStarted(",
            "NativeOnTouchMoved(",
            "NativeOnTouchEnded(",
            "Player->TouchMove(PlayerMoveInput.X, PlayerMoveInput.Y)",
            "Player->TouchLook(Delta.X * TouchLookSensitivity",
            "Player->TouchSprint(false)",
            "Fire->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressFire)",
            "Fire->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseFire)",
            "AimButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressAim)",
            "AimButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseAim)",
        ):
            if required not in hud_text:
                errors.append("Android HUD touch control route missing: " + required)

    if controller_source.is_file():
        controller_text = controller_source.read_text(encoding="utf-8")
        if "FInputModeGameAndUI InputMode;" not in controller_text or "SetInputMode(InputMode);" not in controller_text:
            errors.append("Android controller must keep gameplay and touch UI input enabled together")

    # Check that the visible mobile action buttons are actually bound to player actions.
    if hud_source.is_file():
        for required in (
            "Reload->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressReload)",
            "JumpButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressJump)",
            "SprintButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressSprint)",
            "SprintButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseSprint)",
            "CrouchButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressCrouch)",
            "CameraButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressCamera)",
        ):
            if required not in hud_text:
                errors.append("mobile action button is not wired to its player action: " + required)

    if character_source.is_file():
        for required in (
            "void AProjectOmegaCharacter::TouchJump()",
            "Jump();",
            "void AProjectOmegaCharacter::TouchCrouch()",
            "if (bTouchCrouched) Crouch();",
            "else UnCrouch();",
            "GetCharacterMovement()->MaxWalkSpeed = bTouchSprinting ? SprintSpeed : WalkSpeed;",
            "if (CombatComponent) CombatComponent->Reload();",
        ):
            if required not in character_text:
                errors.append("3D character mobile action implementation missing: " + required)

    # Audit the end-to-end weapon -> damage -> health -> HUD/weapon-visual chain.
    combat_source = ROOT / "Source" / "ProjectOmega" / "OmegaCombatComponent.cpp"
    health_source = ROOT / "Source" / "ProjectOmega" / "OmegaHealthComponent.cpp"
    weapon_visual_source = ROOT / "Source" / "ProjectOmega" / "OmegaWeaponVisualComponent.cpp"
    if combat_source.is_file():
        combat_text = combat_source.read_text(encoding="utf-8")
        for required in (
            "void UOmegaCombatComponent::StartFiring()",
            "void UOmegaCombatComponent::StopFiring()",
            "void UOmegaCombatComponent::Fire()",
            "GetWorld()->GetTimerManager().SetTimer(",
            "GetWorld()->GetTimerManager().ClearTimer(FireTimer)",
            "MagazineAmmoByWeapon[ActiveWeaponIndex] <= 0",
            "OnAmmoChanged.Broadcast(GetAmmoInMagazine(), GetReserveAmmo(), bIsReloading)",
            "LineTraceSingleByChannel(Hit, ViewLocation, End, ECC_Visibility, Params)",
            "UGameplayStatics::ApplyPointDamage(",
            "OwnerPawn->GetController(), GetOwner(), nullptr",
            "void UOmegaCombatComponent::FinishReload()",
            "ReserveAmmoByWeapon[ActiveWeaponIndex] -= Transfer;",
        ):
            if required not in combat_text:
                errors.append("weapon firing/ammo/damage implementation missing: " + required)
    else:
        errors.append("missing weapon combat component implementation")

    if health_source.is_file():
        health_text = health_source.read_text(encoding="utf-8")
        for required in (
            "Owner->OnTakeAnyDamage.AddUniqueDynamic(this, &UOmegaHealthComponent::HandleOwnerDamage)",
            "CurrentHealth = FMath::Clamp(CurrentHealth - Damage, 0.0f, MaxHealth)",
            "OnHealthChanged.Broadcast(CurrentHealth, MaxHealth)",
            "bDead = true;",
            "OnHealthDepleted.Broadcast()",
            "bool UOmegaHealthComponent::Revive(float Amount)",
            "OnRevived.Broadcast()",
        ):
            if required not in health_text:
                errors.append("damage-to-health/death/revive chain missing: " + required)
    else:
        errors.append("missing health component implementation")

    if hud_source.is_file():
        for required in (
            "Combat->OnAmmoChanged.AddUniqueDynamic(this, &UOmegaMobileHUDWidget::HandleAmmoChanged)",
            "HandleAmmoChanged(Combat->GetAmmoInMagazine(), Combat->GetReserveAmmo(), Combat->IsReloading())",
            'FString::Printf(TEXT("AMMO %d / %d%s")',
        ):
            if required not in hud_text:
                errors.append("HUD ammunition display is not bound to combat state: " + required)

    if weapon_visual_source.is_file():
        visual_text = weapon_visual_source.read_text(encoding="utf-8")
        for required in (
            "Combat->OnWeaponChanged.AddUniqueDynamic(this, &UOmegaWeaponVisualComponent::HandleWeaponChanged)",
            "Combat->GetActiveWeaponId()",
            "WeaponVisualComponent->SetStaticMesh(Mesh)",
            "WeaponVisualComponent->SetVisibility(Mesh != nullptr, true)",
        ):
            if required not in visual_text:
                errors.append("equipped weapon visual binding missing: " + required)
    else:
        errors.append("missing weapon visual component implementation")

    # Audit enemy perception/combat, squad command/role support, and wave lifecycle.
    enemy_ai_path = ROOT / "Source" / "ProjectOmega" / "OmegaEnemyAIController.cpp"
    enemy_path = ROOT / "Source" / "ProjectOmega" / "OmegaEnemyCharacter.cpp"
    squad_ai_path = ROOT / "Source" / "ProjectOmega" / "OmegaSquadAIController.cpp"
    squad_character_path = ROOT / "Source" / "ProjectOmega" / "OmegaSquadCharacter.cpp"
    squad_manager_path = ROOT / "Source" / "ProjectOmega" / "OmegaSquadManager.cpp"
    survival_path = ROOT / "Source" / "ProjectOmega" / "OmegaSurvivalGameMode.cpp"

    source_checks = (
        (enemy_ai_path, (
            "Perception->OnTargetPerceptionUpdated.AddUniqueDynamic(",
            "Stimulus.WasSuccessfullySensed()",
            "SetState(EOmegaEnemyAIState::Engage)",
            "SetState(EOmegaEnemyAIState::Investigate)",
            "MoveToActor(CurrentTarget, AttackRange * 0.75f, true)",
            "LineTraceSingleByChannel(",
            "UGameplayStatics::ApplyDamage(",
            "AttackCooldown = AttackInterval;",
        ), "enemy perception/patrol/investigation/attack"),
        (enemy_path, (
            "AutoPossessAI = EAutoPossessAI::PlacedInWorldOrSpawned",
            "AIControllerClass = AOmegaEnemyAIController::StaticClass()",
            "OnTakeAnyDamage.AddUniqueDynamic(this, &AOmegaEnemyCharacter::HandleAnyDamage)",
            "bEliminatedByPlayer = InstigatedBy && InstigatedBy->IsPlayerController()",
            "bEliminated = true;",
            "SetLifeSpan(2.0f);",
        ), "enemy health/elimination"),
        (squad_ai_path, (
            "void AOmegaSquadAIController::SetSquadOrder(",
            "void AOmegaSquadAIController::SetSquadFormation(",
            "MoveToBestSniperOverwatchPosition(",
            "UpdateSniperSupport(DeltaSeconds)",
            "UpdateAutomaticCombatCover(DeltaSeconds)",
            "UpdateMedicSupport(DeltaSeconds)",
            "MoveToNearestCover(",
            "SetSquadMoveDestination(",
        ), "squad orders/formation/cover/role support"),
        (squad_character_path, (
            "HealthComponent->OnHealthDepleted.AddUniqueDynamic",
            "HealthComponent->OnRevived.AddUniqueDynamic",
            "HandleSquadHealthDepleted()",
            "HandleSquadRevived()",
            "SetSquadRole(EOmegaSquadRole",
            "SetSquadProneMode(",
        ), "squad health/role/movement"),
        (squad_manager_path, (
            "void AOmegaSquadManager::RefreshSquad()",
            "RegisterSoldier(",
            "AssignDefaultSquadRoles()",
            "SetOrderForSquad(",
            "SetFormationForSquad(",
            "BoardSquadIntoAircraft(",
            "BoardSquadIntoGroundVehicle(",
            "MoveSquadToLocation(",
        ), "squad registration/commands/transport"),
        (survival_path, (
            "void AOmegaSurvivalGameMode::SpawnWave()",
            "GetRandomReachablePointInRadius(",
            "SpawnActor<AOmegaEnemyCharacter>(",
            "Enemy->OnDestroyed.AddDynamic(this, &AOmegaSurvivalGameMode::HandleEnemyDestroyed)",
            "DestroyedEnemy->IsEliminated()",
            "DestroyedEnemy->WasEliminatedByPlayer()",
            "void AOmegaSurvivalGameMode::StartNextWave()",
        ), "survival wave spawn/elimination lifecycle"),
    )
    for source_path, required_tokens, label in source_checks:
        if not source_path.is_file():
            errors.append("missing " + label + " source")
            continue
        source_text = source_path.read_text(encoding="utf-8")
        for required in required_tokens:
            if required not in source_text:
                errors.append(label + " implementation missing: " + required)

    # Audit ground/air vehicle possession, mobile driving/flight controls and squad transport.
    ground_vehicle_path = ROOT / "Source" / "ProjectOmega" / "OmegaArcadeVehiclePawn.cpp"
    air_vehicle_path = ROOT / "Source" / "ProjectOmega" / "OmegaAirVehiclePawn.cpp"
    vehicle_hud_path = hud_source
    vehicle_checks = (
        (ground_vehicle_path, (
            "void AOmegaArcadeVehiclePawn::SetupPlayerInputComponent(",
            'BindAxis(TEXT("VehicleThrottle")',
            'BindAxis(TEXT("VehicleSteer")',
            "bool AOmegaArcadeVehiclePawn::EnterVehicle(ACharacter* Character)",
            "CharacterController->Possess(this)",
            "bool AOmegaArcadeVehiclePawn::ExitVehicle()",
            "DriverController->Possess(Character)",
            "void AOmegaArcadeVehiclePawn::TouchDrive(float Value)",
            "void AOmegaArcadeVehiclePawn::TouchSteer(float Value)",
            "bool AOmegaArcadeVehiclePawn::BoardPassenger(ACharacter* Character)",
            "int32 AOmegaArcadeVehiclePawn::DisembarkAllPassengers()",
            "Capsule->SetCollisionEnabled(ECollisionEnabled::QueryAndPhysics)",
        ), "ground vehicle driving/entry/exit/passenger"),
        (air_vehicle_path, (
            "void AOmegaAirVehiclePawn::SetupPlayerInputComponent(",
            'BindAxis(TEXT("AirThrottle")',
            'BindAxis(TEXT("AirYaw")',
            'BindAxis(TEXT("AirPitch")',
            'BindAxis(TEXT("AirRoll")',
            "bool AOmegaAirVehiclePawn::EnterVehicle(ACharacter* Character)",
            "CharacterController->Possess(this)",
            "bool AOmegaAirVehiclePawn::ExitVehicle()",
            "DriverController->Possess(Character)",
            "void AOmegaAirVehiclePawn::TouchThrottle(float V)",
            "void AOmegaAirVehiclePawn::TouchPitch(float V)",
            "void AOmegaAirVehiclePawn::TouchRoll(float V)",
            "bool AOmegaAirVehiclePawn::BoardPassenger(AOmegaSquadCharacter* Soldier)",
            "int32 AOmegaAirVehiclePawn::DisembarkAllPassengers()",
            "Movement->SetMovementMode(MOVE_Walking)",
        ), "air vehicle flight/entry/exit/passenger"),
    )
    for source_path, required_tokens, label in vehicle_checks:
        if not source_path.is_file():
            errors.append("missing " + label + " source")
            continue
        source_text = source_path.read_text(encoding="utf-8")
        for required in required_tokens:
            if required not in source_text:
                errors.append(label + " implementation missing: " + required)

    if vehicle_hud_path.is_file():
        for required in (
            "VehicleButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressVehicle)",
            "DriveForwardButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressVehicleAccelerate)",
            "DriveForwardButton->OnReleased.AddDynamic(this, &UOmegaMobileHUDWidget::ReleaseVehicleAccelerate)",
            "SteerLeftButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressVehicleSteerLeft)",
            "VehicleBrakeButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressVehicleBrake)",
            "AirThrottleUpButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressAirThrottleUp)",
            "AirYawLeftButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressAirYawLeft)",
            "AirPitchUpButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressAirPitchUp)",
            "AirBrakeButton->OnPressed.AddDynamic(this, &UOmegaMobileHUDWidget::PressAirBrake)",
            "if (AProjectOmegaCharacter* Player = GetOmegaCharacter()) Player->TouchEnterVehicle();",
            "Aircraft->ExitVehicle();",
            "Vehicle->ExitVehicle();",
        ):
            if required not in hud_text:
                errors.append("mobile vehicle HUD route missing: " + required)

    status = data.get("status", "")
    if not status.endswith("_NOT_RUNTIME_VERIFIED"):
        errors.append("unsafe status: source integration must remain explicitly not runtime verified")
    if errors:
        raise SystemExit("\n".join(errors))
    print("PASS: gameplay integration manifest, system source references, asset bindings and Operation Zero scripts")
    print("NOTE: source audit only; Unreal compile, map generation and runtime remain unverified")


if __name__ == "__main__":
    validate()
