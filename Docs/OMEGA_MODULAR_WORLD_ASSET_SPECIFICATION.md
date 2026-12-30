# PROJECT OMEGA — Modular World Asset Specification

**Status:** Production specification. No new mesh, material, texture, or Unreal asset is claimed by this document.

## Shared technical contract

- Engine: Unreal Engine 5.6; target: Android ARM64.
- Units: centimetres in Unreal; consistent forward axis and documented pivot.
- Geometry: clean topology, no hidden internal faces, sensible material slots, collision proxy and at least two useful LODs before release.
- Materials: PBR Base Color, Normal, Roughness and physically appropriate Metallic. Do not bake directional lighting into albedo.
- Textures: 1K–2K ordinary mobile assets; 4K reserved for hero assets after memory review. Use mipmaps and Android-appropriate compression.
- Every source asset must carry creator, source URL, license, attribution and modification record.
- Every asset must have a preview screenshot from Unreal and a validation record before it is marked imported or approved.

## Modular building grid

Use a documented 400 cm base structural bay as a starting convention, with 200 cm half-bay modules. Validate the grid against doors, stairs, corridors, vehicles and local architectural references before final production.

### Military kit
- M_Barracks_Bay, M_Command_Bay, M_Guardhouse, M_Watchtower
- M_Hangar_Bay, M_MotorPool_Bay, M_Checkpoint_Barrier
- M_PerimeterWall_Straight, M_PerimeterWall_Corner, M_Gate
- Props: sandbags, barriers, floodlights, antennas, crates, pallets, generator, fuel drums

### Residential kit
- R_GroundFloor_Bay, R_UpperFloor_Bay, R_Roof_Parapet
- R_StairCore, R_Balcony, R_CourtyardWall, R_EntryDoor, R_WindowSet
- Variants: plaster, stone, concrete, brick, repaired and damaged states

### Commercial kit
- C_Shopfront, C_RollerShutter, C_Awning, C_SignFrame
- C_MarketStall, C_DisplayWindow, C_ServiceCounter
- Props: shelves, refrigerator, produce crates, chairs, tables, workshop tools

### Industrial and transport kit
- I_WarehouseBay, I_FactoryBay, I_LoadingDock, I_RollupDoor
- I_Container20ft, I_Container40ft, I_Fence, I_PipeRack
- T_BusShelter, T_TerminalModule, T_HangarDoor, T_ApronLight

## Interior and gameplay rules

- Mission-critical buildings require an authored interior or a clearly blocked non-enterable state.
- Doors need tested pivots, collision and interaction states.
- Stairs and ramps must pass player capsule and AI navigation tests.
- Windows must not accidentally create walkable or shoot-through collision unless intended.
- Destructible variants must preserve mission navigation and save-state consistency.
- Use occlusion and room-level streaming for dense interiors.

## Environment kits

- Mountain: limestone cliffs, scree, boulders, talus, gravel tracks, sparse shrubs.
- Desert: sand sheets, rocky outcrops, dry washes, scrub and dust decals.
- Rural: soil fields, orchard rows, irrigation channels, stone walls and farm structures.
- Forest: tree families, undergrowth, fallen logs, leaf litter and forest tracks.
- Urban: curb, asphalt, sidewalk, drains, streetlights, poles, utility boxes and debris.
- Coastal/industrial: seawall, dock, warehouse, cranes, containers and waterline props.

## Production naming

Use `SM_` for static meshes, `SK_` for skeletal meshes, `M_` for master materials, `MI_` for material instances, `T_` for textures, `NS_` for Niagara systems, `BP_` for Blueprints and `DA_` for data assets. Keep source files outside `Content/` until license and import checks pass.

## Validation checklist

- Scale and pivot verified in Unreal.
- Material channels and texture compression visually checked.
- Collision and navigation tested.
- LODs reviewed at target distances.
- Android GPU, memory and thermal cost measured.
- License and attribution retained.
- Asset preview and evidence recorded.
