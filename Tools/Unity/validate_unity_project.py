#!/usr/bin/env python3
"""License-free structural readiness checks for the PROJECT OMEGA Unity project."""
from pathlib import Path
import json
import re
import sys

ROOT = Path(__file__).resolve().parents[2]
PROJECT = ROOT / "Unity" / "ProjectOmegaUnity"
errors = []
notes = []

def require_file(relative):
    path = PROJECT / relative
    if not path.is_file():
        errors.append(f"Missing required file: {relative}")
    return path

version_file = require_file("ProjectSettings/ProjectVersion.txt")
manifest_file = require_file("Packages/manifest.json")
scene_factory = require_file("Assets/Editor/OmegaSceneFactory.cs")
asset_bootstrap = require_file("Assets/Editor/OmegaAssetBootstrap.cs")
diagnostics = require_file("Assets/Editor/OmegaProjectDiagnostics.cs")
anim_builder = require_file("Assets/Editor/OmegaAnimationControllerBuilder.cs")
rig_setup = require_file("Assets/Editor/OmegaCharacterRigSetup.cs")
character_pipeline = require_file("Assets/Editor/OmegaCharacterAssetPipeline.cs")

required_scripts = [
    "Assets/Scripts/SoldierHealth.cs",
    "Assets/Scripts/SoldierFieldMedic.cs",
    "Assets/Scripts/OmegaAnimationDriver.cs",
    "Assets/Scripts/OmegaLobbyCharacterPresentation.cs",
    "Assets/Scripts/OmegaAnimationEventBridge.cs",
    "Assets/Scripts/OmegaWeaponMount.cs",
    "Assets/Scripts/OmegaWeaponFeedback.cs",
    "Assets/Scripts/TeamMember.cs",
    "Assets/Scripts/WeaponController.cs",
    "Assets/Scripts/EnemyAI.cs",
    "Assets/Scripts/PlayerMovement.cs",
    "Assets/Scripts/MissionWaveSpawner.cs",
    "Assets/Scripts/WorldSpawnPoint.cs",
    "Assets/Scripts/VehicleController.cs",
    "Assets/Scripts/HelicopterFlightController.cs",
    "Assets/Scripts/WorldWeatherController.cs",
    "Assets/Scripts/DayNightCycle.cs",
    "Assets/Scripts/SoldierDamageZone.cs",
    "Assets/Scripts/SoldierInjuryEffects.cs",
    "Assets/Scripts/SoldierCoverController.cs",
    "Assets/Scripts/SoldierBleedout.cs",
    "Assets/Scripts/SoldierReviveInteractor.cs",
    "Assets/Scripts/VehicleSeatInteractor.cs",
    "Assets/Scripts/VehicleSeat.cs",
    "Assets/Scripts/VehicleSeatControlRouter.cs",
    "Assets/Scripts/VehicleSeatStatusUI.cs",
    "Assets/Scripts/VehicleControlsVisibility.cs",
    "Assets/Scripts/FlightMobileInput.cs",
    "Assets/Scripts/VehicleCombatInput.cs",
    "Assets/Scripts/VehicleMobileInput.cs",
    "Assets/Scripts/MissionDirector.cs",
    "Assets/Scripts/MissionEnemySquadEliminationObjective.cs",
    "Assets/Scripts/OmegaRadioVoiceController.cs",
    "Assets/Scripts/OmegaRadioEventBridge.cs",
    "Assets/Scripts/OmegaRadioSubtitleUI.cs",
    "Assets/Scripts/OmegaGraphicsSettings.cs",
    "Assets/Scripts/OmegaAdaptivePerformance.cs",
    "Assets/Scripts/EnemySquadAwareness.cs",
    "Assets/Scripts/AircraftFlightController.cs",
    "Assets/Scripts/ThirdPersonAimCamera.cs",
    "Assets/Scripts/MobileCombatInput.cs",
    "Assets/Scripts/MobileVirtualJoystick.cs",
    "Assets/Scripts/SquadTacticalMember.cs",
    "Assets/Scripts/SquadOrderController.cs",
]
for relative in required_scripts:
    require_file(relative)

if version_file.is_file():
    version_text = version_file.read_text(encoding="utf-8")
    match = re.search(r"^m_EditorVersion:\s*(\S+)", version_text, re.M)
    if not match:
        errors.append("Could not read m_EditorVersion from ProjectVersion.txt")
    elif not match.group(1).startswith("6000."):
        errors.append(f"Expected Unity 6 editor version, found {match.group(1)}")
    else:
        print(f"Unity editor target: {match.group(1)}")

if manifest_file.is_file():
    try:
        manifest = json.loads(manifest_file.read_text(encoding="utf-8"))
        dependencies = manifest.get("dependencies", {})
        if dependencies.get("com.unity.cloud.gltfast") != "6.21.0":
            errors.append("glTFast dependency must remain pinned to 6.21.0")
        if "com.unity.ugui" not in dependencies:
            errors.append("Unity UI package com.unity.ugui is missing")
        print(f"Package manifest valid ({len(dependencies)} dependencies)")
    except (json.JSONDecodeError, OSError) as exc:
        errors.append(f"Invalid package manifest: {exc}")

script_files = list((PROJECT / "Assets" / "Scripts").glob("*.cs"))
editor_files = list((PROJECT / "Assets" / "Editor").glob("*.cs"))
if len(script_files) < 50:
    errors.append(f"Expected at least 50 gameplay scripts, found {len(script_files)}")
if len(editor_files) < 5:
    errors.append(f"Expected at least 5 editor automation scripts, found {len(editor_files)}")
print(f"Source inventory: {len(script_files)} gameplay C# files, {len(editor_files)} editor C# files")

required_source_assets = [
    "battle-tank.glb",
    "cargo-truck-6x6.glb",
    "attack-helicopter.glb",
    "jet-fighter.glb",
    "infantry-soldier.glb",
    "combat-engineer.glb",
    "Content/Audio/Voice/Omega Commander Arabic Clean.wav",
    "Content/Audio/Voice/Omega Commander Turkish Clean.wav",
]
for relative in required_source_assets:
    if not (ROOT / relative).is_file():
        errors.append(f"Required mission source asset is missing: {relative}")

def csharp_delimiter_issues(source):
    """Check C# (), [] and {} nesting while ignoring comments and quoted literals."""
    pairs = {")": "(", "]": "[", "}": "{"}
    stack = []
    state = "code"
    i = 0
    underflow = None

    while i < len(source):
        char = source[i]
        nxt = source[i + 1] if i + 1 < len(source) else ""

        if state == "code":
            if char == "/" and nxt == "/":
                state = "line_comment"
                i += 2
                continue
            if char == "/" and nxt == "*":
                state = "block_comment"
                i += 2
                continue
            if char == "@" and nxt == '"':
                state = "verbatim_string"
                i += 2
                continue
            if char == '"':
                state = "string"
                i += 1
                continue
            if char == "'":
                state = "char"
                i += 1
                continue
            if char in "([{":
                stack.append((char, i))
            elif char in ")]}":
                if not stack:
                    underflow = (char, i)
                    break
                opening, opening_index = stack.pop()
                if opening != pairs[char]:
                    underflow = (char, i, opening, opening_index)
                    break
        elif state == "line_comment":
            if char == "\n":
                state = "code"
        elif state == "block_comment":
            if char == "*" and nxt == "/":
                state = "code"
                i += 2
                continue
        elif state == "string":
            if char == "\\":
                i += 2
                continue
            if char == '"':
                state = "code"
        elif state == "verbatim_string":
            if char == '"' and nxt == '"':
                i += 2
                continue
            if char == '"':
                state = "code"
        elif state == "char":
            if char == "\\":
                i += 2
                continue
            if char == "'":
                state = "code"
        i += 1

    unterminated = state in ("block_comment", "string", "verbatim_string", "char")
    return stack, underflow, unterminated


def csharp_preprocessor_issues(source):
    """Verify #if/#endif and #region/#endregion directive nesting."""
    stack = []
    issues = []
    for line_number, line in enumerate(source.splitlines(), start=1):
        match = re.match(r"^\s*#\s*(if|endif|region|endregion)\b", line)
        if not match:
            continue
        directive = match.group(1)
        if directive in ("if", "region"):
            stack.append((directive, line_number))
        else:
            expected = "if" if directive == "endif" else "region"
            if not stack or stack[-1][0] != expected:
                issues.append(f"unmatched #{directive} at line {line_number}")
            else:
                stack.pop()

    for directive, line_number in stack:
        closing = "endif" if directive == "if" else "endregion"
        issues.append(f"unclosed #{directive} at line {line_number} (missing #{closing})")
    return issues


for source_path in script_files + editor_files:
    try:
        source_text = source_path.read_text(encoding="utf-8")
        delimiter_stack, delimiter_error, unterminated = csharp_delimiter_issues(source_text)
        relative_path = source_path.relative_to(PROJECT)
        if delimiter_error is not None:
            errors.append(
                f"C# delimiter mismatch in {relative_path}: {delimiter_error}"
            )
        if delimiter_stack:
            errors.append(
                f"C# delimiters left open in {relative_path}: {delimiter_stack[-3:]}"
            )
        if unterminated:
            errors.append(f"Unterminated C# string or block comment in {relative_path}")

        for issue in csharp_preprocessor_issues(source_text):
            errors.append(f"C# preprocessor structure issue in {relative_path}: {issue}")
    except OSError as exc:
        errors.append(f"Could not read C# source {source_path}: {exc}")

squad_tactics = PROJECT / "Assets" / "Scripts" / "SquadTacticalMember.cs"
if squad_tactics.is_file():
    source = squad_tactics.read_text(encoding="utf-8")
    if "weapon.FireAt(targetPoint)" not in source:
        errors.append("Squad attack orders must fire toward the selected target with WeaponController.FireAt")
    for token in ("NavMesh.SamplePosition", "navAgent.CalculatePath", "NavMeshPathStatus.PathComplete"):
        if token not in source:
            errors.append(f"Squad navigation must validate a complete NavMesh path: {token}")
    for token in ("SoldierCoverController", "coverController.SeekCover(attackTarget)", "coverController.LeaveCover()"):
        if token not in source:
            errors.append(f"Squad attack cover integration is missing: {token}")
    for token in ("IssueAttack(Transform target, Vector3 localApproachOffset)", "attackTarget.TransformPoint(attackApproachOffset)"):
        if token not in source:
            errors.append(f"Squad coordinated attack approach is missing: {token}")
    for token in ("Vector3 fallbackDestination = destination",
                  "fallbackDestination.y = transform.position.y",
                  "fallbackMoveSpeed * injurySpeedMultiplier * Time.deltaTime",
                  "private CharacterController characterController",
                  "characterController.Move(movementDelta)"):
        if token not in source:
            errors.append(f"Squad ground-level fallback movement is missing: {token}")
    for token in ("soldierHealth.IsDead || soldierHealth.IsDowned", "coverController.LeaveCover()", "IsOperational()"):
        if token not in source:
            errors.append(f"Incapacitated squad member handling is missing: {token}")

wave_spawner = PROJECT / "Assets" / "Scripts" / "MissionWaveSpawner.cs"
if wave_spawner.is_file():
    source = wave_spawner.read_text(encoding="utf-8")
    for token in ("minimumPlayerSpawnDistance = 18f",
                  "rejectSpawnPointsNearPlayers = true",
                  "IsSpawnPositionSafe(point.transform.position)",
                  "IsSpawnPositionSafe(position)",
                  "fallback location is inside the player exclusion radius",
                  "offset.sqrMagnitude < minimumDistanceSquared",
                  "found no safe enemy spawn point"):
        if token not in source:
            errors.append(f"Enemy wave spawn safety is missing: {token}")

enemy_ai = PROJECT / "Assets" / "Scripts" / "EnemyAI.cs"
if enemy_ai.is_file():
    source = enemy_ai.read_text(encoding="utf-8")
    for token in ("FindSoldierHealth(target)", "FindSoldierHealth(candidate.transform)", "health.IsDead || health.IsDowned",
                  "injurySpeedMultiplier", "characterController.Move(movement)", "SetSquadApproachOffset",
                  "closingToFlank", "approachPosition", "target.right * squadApproachOffset.x",
                  "ownHealth.IsDead || ownHealth.IsDowned",
                  "ownHealth.onDamaged.AddListener(HandleSelfDamaged)",
                  "ownHealth.onDamaged.RemoveListener(HandleSelfDamaged)",
                  "coverController.SeekCover(target)", "coverHoldUntilTime",
                  "if (!coverController.IsAtCover) return",
                  "characterController.Move(movement)"):
        if token not in source:
            errors.append(f"Enemy AI nested health/dead/downed target validation is missing: {token}")

soldier_cover = PROJECT / "Assets" / "Scripts" / "SoldierCoverController.cs"
if soldier_cover.is_file():
    source = soldier_cover.read_text(encoding="utf-8")
    for token in ("private float fallbackMoveSpeed = 3f", "SetMovementSpeedMultiplier",
                  "fallbackMoveSpeed * movementSpeedMultiplier * Time.deltaTime",
                  "private CharacterController characterController",
                  "characterController.Move(movementDelta)"):
        if token not in source:
            errors.append(f"Cover movement injury integration is missing: {token}")

wave_spawner = PROJECT / "Assets" / "Scripts" / "MissionWaveSpawner.cs"
if wave_spawner.is_file():
    source = wave_spawner.read_text(encoding="utf-8")
    for token in ("PruneDestroyedEnemies()", "enemyWaveIndices.Remove(enemy)", "CompleteCurrentWave()"):
        if token not in source:
            errors.append(f"Mission wave despawn recovery is missing: {token}")

squad_orders = PROJECT / "Assets" / "Scripts" / "SquadOrderController.cs"
if squad_orders.is_file():
    source = squad_orders.read_text(encoding="utf-8")
    if "health.IsDead || health.IsDowned" not in source:
        errors.append("Nearest-enemy squad orders must skip dead and downed targets")
    for token in ("attackFlankSpacing", "GetTactics(member).IssueAttack(target, approachOffset)"):
        if token not in source:
            errors.append(f"Squad controller does not assign coordinated attack lanes: {token}")
    if "IsOperationalMember(member)" not in source:
        errors.append("Squad orders must exclude dead and downed members")

medic = PROJECT / "Assets" / "Scripts" / "SoldierFieldMedic.cs"
if medic.is_file():
    source = medic.read_text(encoding="utf-8")
    revive_at = source.find("if (!target.Revive(reviveHealth)) return false;")
    consume_at = source.find("if (!ConsumeCharge()) return false;", revive_at)
    if revive_at < 0 or consume_at < 0 or consume_at < revive_at:
        errors.append("Field medic must consume a charge only after a successful revive")
    if "if (!CanProvideAid()" not in source or "ownerHealth.IsDowned" not in source:
        errors.append("Field medic must be unable to treat while dead or downed")

if anim_builder.is_file():
    source = anim_builder.read_text(encoding="utf-8")
    for token in ("Downed", "Revive", "Move_get_up_from_the_ground", "AddOneShot(machine, \"Fire\"", "AddOneShot(machine, \"Reload\"", "iKPass = true", "procedural weapon recoil is driven by firing events", "procedural bolt feedback", "AnimatorState lobbyIdleState = machine.AddState(\"Lobby Idle\"", "enterLobbyIdle.AddCondition(AnimatorConditionMode.If, 0f, \"LobbyIdle\")", "leaveLobbyIdle.AddCondition(AnimatorConditionMode.IfNot, 0f, \"LobbyIdle\")"):

        if token not in source:
            errors.append(f"Animator builder is missing required clip or fallback marker: {token}")
    if "foreach (string token in tokens)" not in source or "if (match != null) return match;" not in source:
        errors.append("Animator clip lookup must honor specific-name priority before broad fallback tokens")

bridge = PROJECT / "Assets" / "Scripts" / "OmegaAnimationEventBridge.cs"
if bridge.is_file():
    source = bridge.read_text(encoding="utf-8")
    for token in ("GetComponentInChildren<SoldierHealth>(true)", "playerMovement.IsCrouching", "aimCamera.IsAiming", "onDamaged.AddListener",
                  "onDowned.AddListener", "onRevived.AddListener", "onDeath.AddListener",
                  "PlayFire()", "PlayReload()", "PlayJump()", "weaponFeedback.PlayFire()", "weaponFeedback.PlayReload()"):
        if token not in source:
            errors.append(f"Animation event bridge hierarchy/event wiring is missing: {token}")

animation_driver = PROJECT / "Assets" / "Scripts" / "OmegaAnimationDriver.cs"
if animation_driver.is_file():
    source = animation_driver.read_text(encoding="utf-8")
    for token in ("characterController.velocity", "PlayDeath()", "PlayRevive()", "private bool lobbyIdle;", "ResetTriggerIfPresent(jumpTrigger)", "ResetTriggerIfPresent(fireTrigger)", "ResetTriggerIfPresent(reloadTrigger)", "if (!downed) TriggerIfPresent(fireTrigger)", "public void PlayRevive()", "ResetTriggerIfPresent(deathTrigger)", "ResetTriggerIfPresent(reviveTrigger)", "TriggerIfPresent(deathTrigger)", "ResetTriggerIfPresent(hitTrigger)"):
        if token not in source:
            errors.append(f"Animation driver movement/death/revive/lobby support is missing: {token}")

squad_tactics = PROJECT / "Assets" / "Scripts" / "SquadTacticalMember.cs"
if squad_tactics.is_file():
    source = squad_tactics.read_text(encoding="utf-8")
    if "private SoldierHealth soldierHealth;" not in source:
        errors.append("Squad tactical member must cache SoldierHealth for downed/dead behavior")

injury_namespace = PROJECT / "Assets" / "Scripts" / "SoldierInjuryEffects.cs"
if injury_namespace.is_file() and "using ProjectOmega;" not in injury_namespace.read_text(encoding="utf-8"):
    errors.append("Soldier injury effects must import ProjectOmega for EnemyAI references")

squad_objective_namespace = PROJECT / "Assets" / "Scripts" / "MissionEnemySquadEliminationObjective.cs"
if squad_objective_namespace.is_file() and "using ProjectOmega;" not in squad_objective_namespace.read_text(encoding="utf-8"):
    errors.append("Squad elimination objective must import ProjectOmega for MissionDirector references")

radio_voice = PROJECT / "Assets" / "Scripts" / "OmegaRadioVoiceController.cs"
if radio_voice.is_file():
    source = radio_voice.read_text(encoding="utf-8")
    for token in ("VoiceLanguage.Arabic", "VoiceLanguage.Turkish", "VoiceLanguage.English",
                  "PlayCue(RadioCue cue)", "onSubtitleChanged", "PlayNeedMedic() => PlayCue(RadioCue.NeedMedic, true)", "PlayRevive() => PlayCue(RadioCue.Revive, true)"):
        if token not in source:
            errors.append(f"Localized radio voice framework is missing: {token}")

squad_awareness = PROJECT / "Assets" / "Scripts" / "EnemySquadAwareness.cs"
if squad_awareness.is_file():
    source = squad_awareness.read_text(encoding="utf-8")
    for token in ("onTargetSpotted.AddListener", "member.SetTarget(target)",
                  "alertRadius", "isSharing || reporter == null", "FindObjectsOfType<EnemyAI>()", "HandleTargetSpotted(observer)",
                  "AssignApproachOffsets()", "membersByTeam", "team.teamId",
                  "teamMembers.Sort((left, right) => left.GetInstanceID().CompareTo(right.GetInstanceID()))",
                  "sideOffset = (i - (memberCount - 1) * 0.5f) * 4f",
                  "onReinforcementRequested", "onEnemySpawned.AddListener(RegisterReinforcement)",
                  "reinforcementSpawner.StartWaveOne()", "reinforcementsRequested",
                  "RegisterReinforcement(GameObject enemyRoot)", "reinforcementSpawner.StartWaveOne()"):
        if token not in source:
            errors.append(f"Enemy squad coordination is missing: {token}")

squad_orders = PROJECT / "Assets" / "Scripts" / "SquadOrderController.cs"
if squad_orders.is_file() and "if (squadLeader != null && squadMembers != null && squadMembers.Length > 0)" not in squad_orders.read_text(encoding="utf-8"):
    errors.append("Squad command controller must initialize configured members into follow formation")

injury_effects = PROJECT / "Assets" / "Scripts" / "SoldierInjuryEffects.cs"
if injury_effects.is_file():
    source = injury_effects.read_text(encoding="utf-8")
    for token in ("ApplyZoneDamage(SoldierDamageZone.BodyZone zone",
                  "SetInjuryFireRateMultiplier", "SetInjurySpeedMultiplier",
                  "ResolveLinkedSystems()", "enemyAI.SetInjurySpeedMultiplier",
                  "coverController.SetMovementSpeedMultiplier",
                  "health.onRevived.AddListener(ResetInjuries)"):
        if token not in source:
            errors.append(f"Soldier injury effects integration is missing: {token}")

damage_zones = PROJECT / "Assets" / "Scripts" / "SoldierDamageZone.cs"
if damage_zones.is_file():
    source = damage_zones.read_text(encoding="utf-8")
    for token in ("BodyZone { Head, Torso, Arm, Leg }",
                  "injuryEffects.ApplyZoneDamage(bodyZone, applied)",
                  "public SoldierHealth Health => health"):
        if token not in source:
            errors.append(f"Soldier body damage zone support is missing: {token}")

weapon_damage = PROJECT / "Assets" / "Scripts" / "WeaponController.cs"
if weapon_damage.is_file():
    source = weapon_damage.read_text(encoding="utf-8")
    for token in ("QueryTriggerInteraction.Collide",
                  "FindMatchingZoneBehindBodyHit", "SetInjuryFireRateMultiplier"):
        if token not in source:
            errors.append(f"Weapon hitbox / injury integration is missing: {token}")

helicopter = PROJECT / "Assets" / "Scripts" / "HelicopterFlightController.cs"
if helicopter.is_file():
    source = helicopter.read_text(encoding="utf-8")
    for token in ("BeginEmergencyDescent()", "RunEmergencyDescent()",
                  "IsEmergencyDescent", "IsSafelyLanded", "IsGrounded",
                  "groundLevelTorque * (autoLevelStrength + 5f)"):
        if token not in source:
            errors.append(f"Helicopter emergency landing is missing: {token}")

fixed_wing = PROJECT / "Assets" / "Scripts" / "AircraftFlightController.cs"
if fixed_wing.is_file():
    source = fixed_wing.read_text(encoding="utf-8")
    for token in ("BeginEmergencyGlide()", "RunEmergencyGlide()",
                  "IsEmergencyGlide", "IsSafelyLanded", "IsGroundContact",
                  "body.AddTorque(groundLevelTorque * 5f, ForceMode.Acceleration)"):
        if token not in source:
            errors.append(f"Fixed-wing emergency glide is missing: {token}")

vehicle_seat = PROJECT / "Assets" / "Scripts" / "VehicleSeat.cs"
if vehicle_seat.is_file():
    source = vehicle_seat.read_text(encoding="utf-8")
    for token in ("helicopterController.BeginEmergencyDescent()",
                  "aircraftController.BeginEmergencyGlide()",
                  "helicopterController.IsEmergencyDescent",
                  "aircraftController.IsEmergencyGlide",
                  "public bool CanExit"):
        if token not in source:
            errors.append(f"Vehicle seat emergency egress safety is missing: {token}")

vehicle_visibility = PROJECT / "Assets" / "Scripts" / "VehicleControlsVisibility.cs"
if vehicle_visibility.is_file():
    source = vehicle_visibility.read_text(encoding="utf-8")
    for token in ("seatInteractor.IsInsideVehicle", "controlRoot.SetActive(shouldBeVisible)"):
        if token not in source:
            errors.append(f"Vehicle-only control visibility is missing: {token}")

vehicle_status = PROJECT / "Assets" / "Scripts" / "VehicleSeatStatusUI.cs"
if vehicle_status.is_file():
    source = vehicle_status.read_text(encoding="utf-8")
    for token in ("IsEmergencyLandingInProgress",
                  "هبوط اضطراري جارٍ", "seat.SpeedKph", "SetVisible(true)"):
        if token not in source:
            errors.append(f"Vehicle status and emergency warning UI is missing: {token}")

vehicle_router = PROJECT / "Assets" / "Scripts" / "VehicleSeatControlRouter.cs"
if vehicle_router.is_file():
    source = vehicle_router.read_text(encoding="utf-8")
    for token in ("ActiveSeat?.MobileInput", "ActiveSeat?.FlightInput",
                  "ActiveSeat?.CombatInput", "HoldAscend()", "FireSecondary()"):
        if token not in source:
            errors.append(f"Active vehicle mobile-control routing is missing: {token}")

vehicle_interactor = PROJECT / "Assets" / "Scripts" / "VehicleSeatInteractor.cs"
if vehicle_interactor.is_file():
    source = vehicle_interactor.read_text(encoding="utf-8")
    for token in ("playerAimCamera.enabled = false", "playerAimCamera.enabled = originalAimCameraEnabled", "originalPlayerCameraEnabled = playerCamera != null && playerCamera.enabled",
                  "playerCamera.enabled = originalPlayerCameraEnabled",
                  "currentSeat.CanExit", "public bool CanExitCurrentVehicle",
                  "IsExitPositionClear(seat, exitPosition, exitRotation)",
                  "Physics.OverlapCapsule(", "QueryTriggerInteraction.Ignore",
                  "belongsToVehicle", "Vehicle exit blocked: waiting for a clear position."):
        if token not in source:
            errors.append(f"Vehicle camera handoff is missing: {token}")

radio_voice = PROJECT / "Assets" / "Scripts" / "OmegaRadioVoiceController.cs"
if radio_voice.is_file():
    source = radio_voice.read_text(encoding="utf-8")
    for token in ("CommanderReady", "PlayCommanderReady()", "SetArabic()", "SetTurkish()", "SetEnglish()"):
        if token not in source:
            errors.append(f"Localized commander radio cue support is missing: {token}")

radio_subtitles = PROJECT / "Assets" / "Scripts" / "OmegaRadioSubtitleUI.cs"
if radio_subtitles.is_file():
    source = radio_subtitles.read_text(encoding="utf-8")
    for token in ("onSubtitleChanged.AddListener(ShowSubtitle)",
                  "onSubtitleChanged.RemoveListener(ShowSubtitle)",
                  "HideAfterDelay()", "panel.alpha = 0f"):
        if token not in source:
            errors.append(f"Localized radio subtitle UI is missing: {token}")

radio_event_bridge = PROJECT / "Assets" / "Scripts" / "OmegaRadioEventBridge.cs"
if radio_event_bridge.is_file() and "radio.PlayCommanderReady();" not in radio_event_bridge.read_text(encoding="utf-8"):
    errors.append("Mission start must play the authored commander readiness dialogue cue")

radio_bridge = PROJECT / "Assets" / "Scripts" / "OmegaRadioEventBridge.cs"
if radio_bridge.is_file():
    source = radio_bridge.read_text(encoding="utf-8")
    for token in ("onDowned.AddListener(radio.PlayNeedMedic)",
                  "onRevived.AddListener(radio.PlayRevive)",
                  "OnMissionCompleted.AddListener(radio.PlayMissionComplete)",
                  "enemySquadAwareness.onSquadAlerted.AddListener(OnEnemySquadAlerted)",
                  "FindObjectOfType<EnemySquadAwareness>()",
                  "radio.PlayEnemySpotted()", "hasStarted", "SubscribeListeners()",
                  "OnProgressChanged.AddListener(OnMissionProgressChanged)",
                  "OnMissionProgressChanged(int completed, int required)",
                  "radio.PlayObjectiveUpdated()", "completed < required",
                  "reinforcementSpawner.onWaveStarted.AddListener(OnReinforcementWaveStarted)",
                  "FindObjectOfType<MissionWaveSpawner>()", "radio.PlayReinforcementsRequested();"):
        if token not in source:
            errors.append(f"Localized radio event wiring is missing: {token}")

day_night = PROJECT / "Assets" / "Scripts" / "DayNightCycle.cs"
if day_night.is_file():
    source = day_night.read_text(encoding="utf-8")
    for token in ("new Keyframe(0.25f, 0.02f)", "new Keyframe(0.35f, 0.55f)",
                  "new Keyframe(0.5f, 1f)", "new Keyframe(0.65f, 0.55f)",
                  "new Keyframe(0.75f, 0.02f)"):
        if token not in source:
            errors.append(f"Day/night sunlight curve is missing: {token}")

weather_controller = PROJECT / "Assets" / "Scripts" / "WorldWeatherController.cs"
if weather_controller.is_file():
    source = weather_controller.read_text(encoding="utf-8")
    if "controlSunLighting" not in source:
        errors.append("Weather must allow DayNightCycle to own sun intensity without competing writes")
    for token in ("targetFogDensity", "RenderSettings.fogDensity", "severeFogDensity"):
        if token not in source:
            errors.append(f"Weather fog blending is missing: {token}")

mission_wave_spawner = PROJECT / "Assets" / "Scripts" / "MissionWaveSpawner.cs"
if mission_wave_spawner.is_file():
    source = mission_wave_spawner.read_text(encoding="utf-8")
    for token in ("UnityEvent<GameObject> onEnemySpawned", "onEnemySpawned?.Invoke(enemy)",
                  "StartWaveOne()", "AreAllWavesCompleted"):
        if token not in source:
            errors.append(f"Reinforcement wave spawn event is missing: {token}")

squad_elimination = PROJECT / "Assets" / "Scripts" / "MissionEnemySquadEliminationObjective.cs"
if squad_elimination.is_file():
    source = squad_elimination.read_text(encoding="utf-8")
    for token in ("SubscribeTargets()", "target.onDeath.AddListener(HandleTargetDeath)",
                  "if (!target.IsDead) return", "missionDirector.CompleteObjective(objectiveId)",
                  "RegisterTarget(SoldierHealth target)", "onAllWavesCompleted.AddListener(EvaluateCompletion)",
                  "reinforcementSpawner.AreAllWavesCompleted", "RegisterSpawnedEnemy",
                  "reinforcementSpawner.onEnemySpawned.AddListener(RegisterSpawnedEnemy)",
                  "reinforcementSpawner.StartWaveOne()"):
        if token not in source:
            errors.append(f"Full hostile fireteam elimination objective is missing: {token}")

asset_bootstrap = PROJECT / "Assets" / "Editor" / "OmegaAssetBootstrap.cs"
if asset_bootstrap.is_file():
    source = asset_bootstrap.read_text(encoding="utf-8")
    for token in ("requiredGameplayModels", "AssetDatabase.LoadAssetAtPath<GameObject>(assetPath)",
                  "unavailableGameplayModels", "jet-fighter.glb", "battle-tank.glb"):
        if token not in source:
            errors.append(f"Unity gameplay model import diagnostics are missing: {token}")

scene_factory = PROJECT / "Assets" / "Editor" / "OmegaSceneFactory.cs"
adaptive_performance = PROJECT / "Assets" / "Scripts" / "OmegaAdaptivePerformance.cs"
if adaptive_performance.is_file():
    source = adaptive_performance.read_text(encoding="utf-8")
    for token in ("RuntimeInitializeOnLoadMethod", "DontDestroyOnLoad",
                  "Time.unscaledDeltaTime", "WindowSeconds", "lowWindows >= 2",
                  "highWindows >= 4", "OmegaGraphicsSettings.IsAutoMode",
                  "SceneManager.GetActiveScene", "ApplyAdaptiveGraphicsPreset"):
        if token not in source:
            errors.append(f"Adaptive performance monitor is missing: {token}")

if scene_factory.is_file():
    source = scene_factory.read_text(encoding="utf-8")
    for token in ("AddComponent<DayNightCycle>()", "AddComponent<WorldWeatherController>()",
                  "weather.controlSunLighting = false",
                  'GameObject.Find("OMEGA - Directional Sun")',
                  "rainObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f)",
                  "snowObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f)",
                  "snowMain.gravityModifier = 0.35f", "AddComponent<OmegaRadioVoiceController>()",
                  "AddComponent<OmegaRadioEventBridge>()", "OmegaAssetBootstrap.PrepareAssets()",
                  "ConfigureCommanderReadyVoice(radioVoice)", "CreateRadioSubtitleUI(canvas, radioVoice)",
                  "Omega Commander Arabic Clean.wav", "Omega Commander Turkish Clean.wav",
                  "battle-tank.glb", "cargo-truck-6x6.glb", "attack-helicopter.glb", "jet-fighter.glb",
                  "SetArabic(); radioVoice.PlayCommanderReady()",
                  "SetTurkish(); radioVoice.PlayCommanderReady()",
                  "SetEnglish(); radioVoice.PlayCommanderReady()", "AddComponent<SoldierInjuryEffects>()",
                  "AddSoldierDamageHitboxes(player, true)", "AddSoldierDamageHitboxes(barq, false)",
                  "AddSoldierDamageHitboxes(hostile, true)",
                  "OMEGA 6x6 Support Truck", "truckTeam.teamId = 1",
                  "tankTeam.teamId = 1", "aircraftTeam.teamId = 1",
                  "AddComponent<VehicleSeatInteractor>()",
                  "vehicleRouter.AccelerateDown", "vehicleRouter.BrakeDown",
                  "CreateTankVehicle(\"OMEGA Main Battle Tank\", \"battle-tank.glb\"",
                  "CreateAirVehicle(\"OMEGA Attack Helicopter\", \"attack-helicopter.glb\"",
                  "CreateAirVehicle(\"OMEGA Jet Fighter\", \"jet-fighter.glb\"",
                  "CreateMissionTouchControls(canvas, mobileInput, pivot, player.transform, seatInteractor, seatControlRouter)",
                  "CreateVehicleSeatStatusUI(canvas, seatInteractor)", "VehicleSeatStatusUI",
                  "Vehicle Control Overlay", "AddComponent<VehicleControlsVisibility>()",
                  "CreateVehicleHoldButton(canvas, vehicleControlRoot.transform", "vehicleControlRoot.SetActive(false)",
                  "vehicleRouter.HoldAscend", "vehicleRouter.FireSecondary",
                  "CreateHostileRifleman(\"Hostile Squad - Bravo\"",
                  "CreateHostileRifleman(\"Hostile Squad - Charlie\"",
                  "hostileBravo.GetComponent<SoldierHealth>()",
                  "hostileCharlie.GetComponent<SoldierHealth>()",
                  "missionRoot.AddComponent<MissionEnemySquadEliminationObjective>()",
                  "eliminate_hostile_fireteam",
                  "missionRoot.AddComponent<EnemySquadAwareness>()",
                  "lines.arraySize = 8", "SetRadioVoiceLine(lines, 1, OmegaRadioVoiceController.RadioCue.EnemySpotted",
                  "RadioCue.ReinforcementsRequested", "CreateEnemySpawnPoint(",
                  "EnsureHostileReinforcementPrefab(", "AddComponent<MissionWaveSpawner>()",
                  "CreateEnemySpawnPoint(", "Enemy Reinforcement West", "Enemy Reinforcement East",
                  "waveData.FindProperty(\"waves\")",
                  "firstWave.FindPropertyRelative(\"enemyCount\").intValue = 2",
                  "enemyPrefabs.GetArrayElementAtIndex(1).objectReferenceValue",
                  "squadElimination.SetReinforcementSpawner(reinforcementSpawner)",
                  "waveData.FindProperty(\"waves\")", "enemyAwareness.SetReinforcementSpawner(reinforcementSpawner)",
                  "awarenessData.FindProperty(\"reinforcementSpawner\").objectReferenceValue = reinforcementSpawner",
                  "eliminationData.FindProperty(\"reinforcementSpawner\").objectReferenceValue = reinforcementSpawner",
                  "squadElimination.SetReinforcementSpawner(reinforcementSpawner)",
                  "SetRadioVoiceLine(lines, 6, OmegaRadioVoiceController.RadioCue.MissionComplete",
                  "coverBlock.AddComponent<CoverPoint>()", "standPoint.localPosition",
                  "new Vector3(2.4f, 2.2f, 1.1f)",
                  "new Vector3((i % 2 == 0) ? -7f : 7f, 1.1f, z)",
                  "AddSoldierDamageHitboxes(player, true)", "barq.transform.position = new Vector3(-1.5f, 0f, -36.5f)",
                  "barq.AddComponent<CharacterController>()",
                  'hostile.AddComponent<CharacterController>()',

                  "البرق - Squad Companion", "AddComponent<SquadTacticalMember>()", "AddComponent<EnemySquadAwareness>()",
                  "squadOrders.OrderAttackNearestEnemy", "squadOrders.OrderFollow",
                  "AddComponent<SoldierBleedout>()", "AddComponent<SoldierReviveInteractor>()",
                  "input.RevivePressed", "input.CancelRevive",
                  "weather.SetWeather(WorldWeatherController.WeatherType.Storm",
                  "dayNight.SetTime(21f)"):
        if token not in source:
            errors.append(f"Mission scene feature wiring is missing: {token}")

weapon_mount = PROJECT / "Assets" / "Scripts" / "OmegaWeaponMount.cs"
if weapon_mount.is_file():
    source = weapon_mount.read_text(encoding="utf-8")
    for token in ("HumanBodyBones.RightHand", "GetBoneTransform(rightHandBone)",
                  "weaponRoot.SetParent(hand, false)", "SetIKPosition(AvatarIKGoal.LeftHand",
                  "LeftHandGrip", "leftHandGrip = FindGripMarker(weaponRoot", "RightHandGrip", "gripLocalRotation", "FindGripMarker(weaponRoot", "OmegaWeaponFeedback",
                  "Transform[] matches = System.Array.FindAll(children", "ambiguous weapon grip marker", "animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, 0f)", "animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, 0f)"):

        if token not in source:
            errors.append(f"Humanoid weapon hand mounting / optional support-hand IK is missing: {token}")

weapon_feedback = PROJECT / "Assets" / "Scripts" / "OmegaWeaponFeedback.cs"
if weapon_feedback.is_file():
    source = weapon_feedback.read_text(encoding="utf-8")
    for token in ("PlayFire()", "PlayReload()", "recoilLocalOffset", "FindMarker(transform", "boltLocalOffset"):
        if token not in source:
            errors.append(f"Procedural weapon recoil/reload feedback is missing: {token}")

if rig_setup.is_file():
    source = rig_setup.read_text(encoding="utf-8")
    for token in ("ModelImporterAnimationType.Human", "ModelImporterAvatarSetup.CreateFromThisModel", "PrepareSelectedSoldier", "animator.GetComponent<OmegaWeaponMount>()", "animator.gameObject", "ThirdPersonAimCamera>()"):

        if token not in source:
            errors.append(f"Humanoid rig setup workflow is missing: {token}")

if character_pipeline.is_file():
    source = character_pipeline.read_text(encoding="utf-8")
    for token in ("SaqrCandidates", "BarqCandidates", "PrepareHumanoidAnimationPack", "ModelImporterAvatarSetup.CreateFromThisModel", "ModelImporterClipAnimation[] clipSettings", "clip.loopTime = shouldLoop", "clip.loopPose = shouldLoop",
                  "two distinct character models", "Saqr_Character.prefab", "Barq_Character.prefab",
                  "AvatarBuilder.BuildHumanAvatar", "TryBuildHumanDescription", "HumanBone",
                  "required.Distinct().Count() != required.Length", "suffixMatches.Length == 1",
                  "ambiguous bone alias", "IsValidHumanoidHierarchy", "IsDescendantOf(spine, hips)",
                  "IsDescendantOf(leftHand, leftLowerArm)", "IsDescendantOf(rightFoot, rightLowerLeg)",
                  "ambiguous exact bone alias", "Missing required bones:"):
        if token not in source:
            errors.append(f"Character asset pipeline is missing Humanoid retarget/prefab support: {token}")
    for token in ("animator.runtimeAnimatorController = controller", "animator.avatar == null || !animator.isHuman", "animator.applyRootMotion = false", "PrefabUtility.SaveAsPrefabAsset(instance, path)", 'bridgeData.FindProperty("animationDriver")'):
        if token not in source:
            errors.append(f"Character prefab generation is missing runtime Animator validation/wiring: {token}")

if asset_bootstrap.is_file():
    source = asset_bootstrap.read_text(encoding="utf-8")
    for token in ("ForceSynchronousImport", "Animations", "Models"):
        if token not in source:
            errors.append(f"Asset bootstrap is missing expected import behavior: {token}")

if scene_factory.is_file():
    source = scene_factory.read_text(encoding="utf-8")
    for scene in ("Intro", "MainMenu", "Lobby", "Mission_01"):
        if scene not in source:
            errors.append(f"Scene factory does not declare expected scene: {scene}")
    if "greybox hero placeholder" not in source or "Player - Saqr character rig" not in source:
        errors.append("Scene must retain explicit greybox fallback labels until final character prefabs exist")
    for token in ("Saqr_Character.prefab", "Barq_Character.prefab", "OmegaWeaponMount", "RightHandGrip", "LeftHandGrip", "visual.transform.SetParent(player.transform, false)"):
        if token not in source:
            errors.append(f"Scene factory character prefab / weapon rig integration is missing: {token}")
    for token in ("heroAnimator.applyRootMotion = false", "OmegaLobbyCharacterPresentation", "GetComponentInChildren<Animator>(true)"):
        if token not in source:
            errors.append(f"Lobby hero Animator presentation setup is missing: {token}")

scene_files = list(PROJECT.rglob("*.unity"))
if not scene_files:
    notes.append("No serialized .unity scenes are committed yet; editor bootstrap must generate them.")
else:
    print(f"Serialized scenes present: {len(scene_files)}")

glb_sources = list(ROOT.glob("*.glb")) + list((ROOT / "AssetsSource").rglob("*.glb"))
fbx_sources = list((ROOT / "AssetsSource").rglob("*.fbx"))
print(f"Source 3D assets: {len(glb_sources)} GLB, {len(fbx_sources)} FBX")

# Verify that the source files selected by the Saqr/Barq pipeline actually
# exist in the repository and are copied into the Unity import folders.
hero_glb_candidates = (
    "field-officer.glb",
    "desert-soldier.glb",
    "infantry-soldier.glb",
    "combat-engineer.glb",
)
missing_hero_models = [name for name in hero_glb_candidates if not (ROOT / name).is_file()]
if missing_hero_models:
    errors.append("Missing Saqr/Barq GLB source candidates: " + ", ".join(missing_hero_models))
else:
    print("Saqr/Barq source candidates present: " + ", ".join(hero_glb_candidates))

main_character_source = ROOT / "AssetsSource" / "HumanSquad" / "Military_Male_01 (1).glb"
if not main_character_source.is_file():
    errors.append("Missing alternate Humanoid source: AssetsSource/HumanSquad/Military_Male_01 (1).glb")

required_animation_sources = (
    "Move_get_up_from_the_ground.fbx",
    "Run_jog_forwards.fbx",
    "Walk_forwards.fbx",
)
animation_source_folder = ROOT / "AssetsSource" / "HumanSquad" / "Animations"
missing_animation_sources = [
    name for name in required_animation_sources
    if not (animation_source_folder / name).is_file()
]
if missing_animation_sources:
    errors.append("Missing required animation source FBX files: " + ", ".join(missing_animation_sources))
else:
    print("Core animation FBX sources present: " + ", ".join(required_animation_sources))

if asset_bootstrap.is_file():
    bootstrap_source = asset_bootstrap.read_text(encoding="utf-8")
    for token in (
        'CopyFiles(modelSource, ModelDestination, "*.glb")',
        'CopyNamedFile(characterSource,',
        '"Military_Male_01 (1).glb"',
        'CopyFiles(animationSource, AnimationDestination, "*.fbx")',
    ):
        if token not in bootstrap_source:
            errors.append(f"Asset bootstrap does not stage required character/animation sources: {token}")

aircraft_flight = PROJECT / "Assets" / "Scripts" / "AircraftFlightController.cs"
if aircraft_flight.is_file():
    source = aircraft_flight.read_text(encoding="utf-8")
    for token in ("afterburnerAcceleration", "afterburnerMaximumSpeed",
                  "afterburnerFuelCapacity", "afterburnerRechargePerSecond",
                  "SetAfterburner(bool held)", "IsAfterburnerActive",
                  "afterburnerFuel - Time.fixedDeltaTime",
                  "Mathf.Max(maximumSpeed, afterburnerMaximumSpeed)"):
        if token not in source:
            errors.append(f"Jet afterburner system is missing: {token}")

flight_input = PROJECT / "Assets" / "Scripts" / "FlightMobileInput.cs"
if flight_input.is_file():
    source = flight_input.read_text(encoding="utf-8")
    for token in ("HoldAfterburner()", "ReleaseAfterburner()",
                  "fixedWing.SetAfterburner(afterburnerHeld)",
                  "afterburnerHeld = false"):
        if token not in source:
            errors.append(f"Mobile jet afterburner input is missing: {token}")

if scene_factory.is_file():
    source = scene_factory.read_text(encoding="utf-8")
    for token in ('modelFile == "jet-fighter.glb"',
                  'FindProperty("afterburnerMaximumSpeed").floatValue = 235f',
                  'FindProperty("afterburnerFuelCapacity").floatValue = 16f',
                  'FindProperty("maximumSpeed").floatValue = 185f'):
        if token not in source:
            errors.append(f"Dedicated jet flight tuning is missing: {token}")

vehicle_router = PROJECT / "Assets" / "Scripts" / "VehicleSeatControlRouter.cs"
if vehicle_router.is_file():
    source = vehicle_router.read_text(encoding="utf-8")
    for token in ("HoldAfterburner()", "ReleaseAfterburner()",
                  "ActiveSeat?.FlightInput?.HoldAfterburner()",
                  "ActiveSeat?.FlightInput?.ReleaseAfterburner()"):
        if token not in source:
            errors.append(f"Vehicle router jet afterburner controls are missing: {token}")

if scene_factory.is_file():
    source = scene_factory.read_text(encoding="utf-8")
    for token in ('"حارق لاحق"', "vehicleRouter.HoldAfterburner",
                  "vehicleRouter.ReleaseAfterburner"):
        if token not in source:
            errors.append(f"Jet mobile afterburner button is missing: {token}")

vehicle_seat = PROJECT / "Assets" / "Scripts" / "VehicleSeat.cs"
if vehicle_seat.is_file():
    source = vehicle_seat.read_text(encoding="utf-8")
    for token in ("AltitudeMeters", "AfterburnerFuel01", "IsAfterburnerActive",
                  "aircraftController.AfterburnerFuel01"):
        if token not in source:
            errors.append(f"Vehicle seat jet telemetry is missing: {token}")

seat_ui = PROJECT / "Assets" / "Scripts" / "VehicleSeatStatusUI.cs"
if seat_ui.is_file():
    source = seat_ui.read_text(encoding="utf-8")
    for token in ("المقاتلة النفاثة", "ارتفاع {1:0} م", "وقود الحارق",
                  "seat.IsAfterburnerActive", "seat.AfterburnerFuel01"):
        if token not in source:
            errors.append(f"Jet flight HUD telemetry is missing: {token}")

graphics_settings = PROJECT / "Assets" / "Scripts" / "OmegaGraphicsSettings.cs"
if graphics_settings.is_file():
    source = graphics_settings.read_text(encoding="utf-8")
    for token in ("RuntimeInitializeOnLoadMethod", "ApplySavedGraphicsBeforeScene",
                  "ResolutionScalingMode.FixedDPI", "resolutionScalingFixedDPIFactor",
                  "QualitySettings.lodBias", "QualitySettings.shadowDistance",
                  "QualitySettings.antiAliasing", "Application.targetFrameRate",
                  "GraphicsNames", "FrameRates", "PlayerPrefs.SetInt",
                  "AutoDetectAndApply", "SystemInfo.systemMemorySize",
                  "SystemInfo.processorCount", "SystemInfo.graphicsMemorySize",
                  "ApplyAdaptiveGraphicsPreset", "IsAutoMode",
                  "TextureKey", "ViewKey", "ShadowKey", "FoliageKey",
                  "masterTextureLimit", "detailObjectDistance",
                  "detailObjectDensity", "treeDistance", "treeBillboardDistance",
                  "Camera.allCameras", "OnSceneLoaded", "SceneManager.sceneLoaded",
                  "NextTextureQuality", "PreviousTextureQuality",
                  "NextViewDistance", "PreviousViewDistance",
                  "NextShadowDetail", "PreviousShadowDetail",
                  "NextFoliageDensity", "PreviousFoliageDensity"):
        if token not in source:
            errors.append(f"Mobile graphics preset system is missing: {token}")
    for fps in ("30, 40, 60, 90, 120",):
        if fps not in source:
            errors.append("Mobile frame-rate choices must include 30/40/60/90/120 FPS")

if scene_factory.is_file():
    source = scene_factory.read_text(encoding="utf-8")
    for token in ("جودة الرسوم ودقة التصيير", "معدل الإطارات",
                  "graphicsSettings.PreviousGraphicsPreset", "graphicsSettings.NextGraphicsPreset",
                  "graphicsSettings.PreviousFrameRate", "graphicsSettings.NextFrameRate",
                  'AddComponent<OmegaGraphicsSettings>()', 'FindProperty("graphicsValueText")',
                  'FindProperty("frameRateValueText")',
                  "ضبط الرسوم تلقائياً حسب الجهاز", "graphicsSettings.AutoDetectAndApply",
                  "Advanced Graphics Settings Panel", "إعدادات الرسوم المتقدمة",
                  "graphicsSettings.NextTextureQuality", "graphicsSettings.NextViewDistance",
                  "graphicsSettings.NextShadowDetail", "graphicsSettings.NextFoliageDensity"):
        if token not in source:
            errors.append(f"Graphics settings menu wiring is missing: {token}")

if errors:
    print("\nSTRUCTURAL CHECK FAILED:")
    for item in errors:
        print(f" - {item}")
    sys.exit(1)

print("\nSTRUCTURAL CHECK PASSED.")
for item in notes:
    print(f"NOTE: {item}")
print("This check does not replace Unity Editor import, C# compilation, gameplay testing, or Android device QA.")
