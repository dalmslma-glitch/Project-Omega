# PROJECT OMEGA — Operation Zero Unreal Editor 5.6 Execution Runbook

## Current verified state

The repository source preflights pass. The 35 city OBJ sources and 14 combat-prop OBJ sources exist, and the editor scripts are present. This does **not** mean Unreal has imported them or created a map. No `.uasset`, `.umap`, compiled Editor target, NavMesh build, or Android package is claimed by these checks.

## Required environment

- Unreal Engine **5.6** installed on a Windows or Linux workstation capable of building the project.
- Open the repository's `ProjectOmega.uproject` with UE 5.6.
- Enable/verify **Python Editor Script Plugin** and **Editor Scripting Utilities**. The project descriptor enables both.
- Verify the OBJ/Interchange importer is available in this UE installation. The city importer explicitly requires Interchange/OBJ support.
- Keep a backup or source-control checkpoint before editor asset operations.

## Exact execution order

### 1. Generate project files and compile the Editor target

Use the UE 5.6 toolchain for the host platform to generate project files and build the `ProjectOmegaEditor` target in Development Editor configuration. Resolve all compiler errors before continuing.

The Operation Zero greybox generator requires these compiled reflected classes:
- `OmegaOperationZeroMissionDirector`
- `OmegaMissionObjectiveActor`
- `OmegaTrainingTargetActor`

The actor population stage additionally requires:
- `OmegaEnemyCharacter`
- `OmegaSquadCharacter`
- `OmegaArcadeVehiclePawn`
- `OmegaAirVehiclePawn`

Do not proceed if any class fails to load in the Editor.

### 2. Import city meshes

In Unreal Editor, open the Python console and execute the repository script:

```python
exec(compile(open(r"<PROJECT_ROOT>/Tools/Unreal/ImportOmegaProceduralCityMeshes.py", encoding="utf-8").read(), "ImportOmegaProceduralCityMeshes.py", "exec"))
```

Replace `<PROJECT_ROOT>` with the absolute path to the checked-out repository. Confirm the log reports **35/35** expected assets and no missing paths. The eight corrected building meshes are imported as separate suffixed assets; originals are not intentionally overwritten.

### 3. Import combat-prop meshes

```python
exec(compile(open(r"<PROJECT_ROOT>/Tools/Unreal/ImportOmegaCombatProps.py", encoding="utf-8").read(), "ImportOmegaCombatProps.py", "exec"))
```

Confirm all 14 assets are present under `/Game/Combat/Props`. These are blockout/visual prototype meshes, not final production weapon or vehicle art.

### 4. Create Operation Zero greybox map — one-time destructive boundary

Before running, confirm that `/Game/Worlds/OperationZero/L_OperationZero_Training` does **not** already exist. The generator deliberately refuses to overwrite an existing map.

```python
exec(compile(open(r"<PROJECT_ROOT>/Tools/Unreal/GenerateOperationZeroTrainingGreybox.py", encoding="utf-8").read(), "GenerateOperationZeroTrainingGreybox.py", "exec"))
```

Confirm the Editor reports that the map was saved. The result is a fictional 1.4 km greybox made from Engine BasicShapes, with six POI markers, five mission objectives, three training targets, route strips, simple stepped terrain masses, a PlayerStart and NavMesh bounds. It is not final terrain art.

If the script fails after creating the map, **do not rerun the generator**. Preserve the partially created map, inspect the Output Log, and repair it with a targeted migration/fix script.

### 5. Replace selected greybox buildings

```python
exec(compile(open(r"<PROJECT_ROOT>/Tools/Unreal/IntegrateOperationZeroCorrectedBuildings.py", encoding="utf-8").read(), "IntegrateOperationZeroCorrectedBuildings.py", "exec"))
```

Confirm six corrected building actors are placed and the level is saved. This script checks all six mesh dependencies before modifying level actors and removes only its named greybox/generated building actors.

### 6. Add gameplay prototypes

```python
exec(compile(open(r"<PROJECT_ROOT>/Tools/Unreal/PopulateOperationZeroGameplayActors.py", encoding="utf-8").read(), "PopulateOperationZeroGameplayActors.py", "exec"))
```

Confirm the log reports one armored transport, one Shahin-themed UAV, four enemy pawns and three squad pawns. The script is designed to replace only its own labeled prototype actors on rerun.

## Required Editor verification after generation

1. Save all assets and the map; close and reopen the map to verify persistence.
2. Inspect all six building placements for scale, floor contact, doorway clearance, overlap, collision and vehicle access.
3. Build the NavMesh and inspect coverage around the camp, range, vehicle pad, rescue outpost and routes. Confirm enemy/squad pawns are on navigable ground and possess the intended controllers.
4. Inspect APC/UAV mesh scale, pivot, orientation, collision and component assignment. The visual blockout does not prove functional driving or flight.
5. Play In Editor: verify PlayerStart, camera, objective overlap, three-target gate, mission progression, save/load, squad behavior and vehicle enter/exit.
6. Only after desktop Editor tests pass, profile Android memory, GPU, thermal behavior, touch controls, loading and offline save/resume.

## Recovery and safety

- Never run the greybox generator a second time against an existing map; it intentionally refuses.
- City and combat import tasks use `replace_existing=False`. If an asset path already exists, inspect it in the Content Browser rather than deleting or overwriting it.
- Building integration and gameplay population are separate post-map stages and can be rerun after reviewing the map.
- Keep the original OBJ/MTL source files and corrected-suffix variants under source control.
- Record the UE version, build target, import counts, map save result, NavMesh result and PIE test result separately.

## Acceptance record

The current repository checks prove only source/configuration readiness. Mark each runtime gate complete only after the corresponding Unreal Editor or Android result is captured. Do not describe Operation Zero as a playable Android mission until a packaged build has been installed and tested on a device.
