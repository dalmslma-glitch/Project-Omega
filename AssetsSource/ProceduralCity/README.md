# PROJECT OMEGA — Procedural City Source Meshes

This folder contains 35 editable Wavefront OBJ source meshes and matching MTL material definitions across building shells, street props, modular architecture, interiors and military furnishings. These are polygon mesh source assets, not screenshots or planning diagrams.

## Included meshes
- `Residential_ThreeStorey.obj` — three-storey residential block with facade details, window/glazing elements, balconies and stair/floor geometry.
- `MarketShopfront.obj` — two-level shopfront mass with large glazed frontage, sign/canopy and service entrance.
- `IndustrialWarehouse.obj` — large industrial shed with loading bay, clerestory glazing and structural members.
- `MilitaryCheckpoint.obj` — fortified gatehouse, barrier elements and sandbag positions.

## Coordinate and material convention
- OBJ coordinates are centimetres, Z up; origin at ground-level centre.
- MTL files define neutral placeholder material slots. They are not final PBR textures or calibrated material instances.
- Geometry is procedural and fictional. It is not based on real buildings, licensed GIS or satellite imagery.

## Import
Run `Tools/Unreal/ImportOmegaProceduralCityMeshes.py` inside Unreal Editor 5.6 after enabling Python Editor Script Plugin and the available Interchange OBJ importer. The script routes all 35 OBJ files into four Content Browser folders: `/Game/Worlds/ModularCity/Buildings` (8), `/Game/Worlds/ModularCity/Props` (5), `/Game/Worlds/ModularCity/Architecture` (8), and `/Game/Worlds/ModularCity/Interiors` (14). It checks every expected Static Mesh asset path after import.

If OBJ import is unavailable in the selected editor installation, enable the Interchange OBJ importer/plugin or import the OBJ files through the editor's supported mesh import workflow. Inspect material assignments, normals, collision, pivots and scale after import.

## Validation boundary
`Tools/World/ValidateOmegaProceduralCityMeshes.py` checks the OBJ/MTL source syntax and face indices without Unreal. It does not prove successful Unreal import, collision generation, lighting quality, walkable interiors, runtime performance, or Android packaging. The current meshes are a first modular architecture batch and need visual review and production art refinement.

## Second architectural batch
- `Clinic_TwoStorey.obj` — two-level clinic with reception glazing, stair core, rooftop HVAC masses and entrance canopy.
- `Public_School_Block.obj` — three-level school block with repeated classroom glazing, entry steps and stair tower.
- `Apartment_FourStorey.obj` — four-level residential block with repeated window bays and balconies.
- `Vehicle_Service_Garage.obj` — three-bay vehicle maintenance building with service openings, inspection-pit placeholders and overhead crane beam.

The Unreal importer and static OBJ validator now include all eight building types. These remain procedural source meshes with placeholder materials; interiors are represented only where explicit geometry is present, and full gameplay interaction still requires Unreal-side collision, lighting and mission setup.


## Street infrastructure and road-prop batch
- `Streetlight_Modular.obj` — pole, outreach arm, luminaire and concrete footing.
- `TrafficSignal_Modular.obj` — signal post, housing and three coloured lens placeholders.
- `JerseyBarrier_Modular.obj` — modular concrete traffic/military barrier with reflective strip.
- `SidewalkCurb_Module.obj` — repeatable curb, sidewalk slab and road-edge strip module.
- `StreetBollard_Modular.obj` — metal pedestrian/vehicle-control bollard with reflective band and footing.

These five additional OBJ/MTL pairs are source geometry using centimetres and Z-up coordinates. They are deliberately modular grey/neutral placeholders, not final textured assets. The importer now places props in `/Game/Worlds/ModularCity/Props`; building imports remain in the Buildings folder.


## Modular architectural components batch
- `Doorway_Assembly_Modular.obj` — framed doorway assembly with door leaf, glazing and handle placeholders.
- `Window_Assembly_Modular.obj` — framed two-panel window assembly with central mullion.
- `Exterior_Staircase_Modular.obj` — stepped exterior stair run with side handrails.
- `SecurityFence_Module.obj` — repeatable metal security fence bay with posts and concrete footing.
- `BalconyRailing_Module.obj` — modular metal balcony guardrail with posts and top rail.

These are modular OBJ/MTL source meshes in centimetres, Z-up. They are blockout production geometry and require Unreal-side inspection, proper pivots, collision, UVs and final PBR materials. The importer places them in `/Game/Worlds/ModularCity/Architecture`.


## Building shell and interior fittings batch
- `Roof_Parapet_Module.obj` — flat roof slab with raised perimeter parapet and rooftop service plate placeholder.
- `Wall_Panel_Modular.obj` — modular wall panel with framed glazed opening placeholder.
- `Structural_Column_Modular.obj` — reinforced structural column with base and capital plates.
- `Interior_Door_Assembly.obj` — interior door leaf, frame and handle placeholders.
- `Ceiling_Light_Fixture.obj` — compact ceiling-mounted light housing and diffuser.

These are OBJ/MTL blockout meshes in centimetres, Z-up. They are source geometry, not finished architectural art: verify pivots, UVs, normals, collision, material instances and fit tolerances in Unreal before use.


## Interior furnishing and fixtures batch
- `Kitchen_Counter_Module.obj` — base cabinet run with countertop and simple hob placeholders.
- `Kitchen_Sink_Unit.obj` — sink cabinet, countertop, basin and tap placeholders.
- `Office_Desk_Modular.obj` — desk top, four legs and modesty panel.
- `Dining_Table_Set.obj` — table with four support legs and side seat-block placeholders.
- `Storage_Cabinet_Modular.obj` — tall storage cabinet with doors and handles.
- `Bathroom_Fixture_Set.obj` — simplified basin, vanity and bath/shower fixture blockout.

These are source blockout meshes, not finished furniture: no UV unwrap, detailed hardware, plumbing functionality, collision validation or final PBR textures are implied. Import destination: `/Game/Worlds/ModularCity/Interiors`.


## Military interior furnishings batch
- `Barracks_Bunk_Bed.obj`: two-level barracks bunk blockout.
- `Military_Locker_Unit.obj`: tall metal locker with simple door and handles.
- `Field_Equipment_Crate.obj`: reusable field storage crate with reinforcement bands.
- `Command_Radio_Console.obj`: generic communications console with screen and controls (non-functional visual blockout).
- `Workshop_Bench.obj`: reinforced maintenance workbench.
- `Server_Rack_Unit.obj`: equipment rack with simplified front rails and display.

These are low-detail source blockouts with placeholder materials, not final textured or functional props. Import destination remains `/Game/Worlds/ModularCity/Interiors`.

## Urban greybox placement pass

After the 35 meshes are imported, `Tools/Unreal/GenerateOmegaUrbanGreybox.py` builds the fictional test level and places 64 imported building meshes across four district styles. It also places imported street infrastructure: 80 streetlights, 36 traffic signals, 16 bollards around selected POIs, 6 checkpoint barriers and 28 modular security-fence panels arranged as a perimeter with a central 6.6 m vehicle opening. These are deterministic blockout placements, not final traffic engineering or a finished city. The generator refuses to proceed if required building or street-prop assets are missing, and refuses to overwrite an existing level.

The generator does not yet assemble doorway/window/fence modules onto building facades or populate interiors with furniture. Those meshes are imported source assets awaiting a separate modular assembly and interior placement pass. All placements still require Unreal visual review, collision/NavMesh inspection, lighting review and Android performance testing.

## Interior showcase assembly pass

Run `Tools/Unreal/GenerateOmegaInteriorShowcase.py` inside Unreal Editor 5.6 after importing the 35 source meshes. It creates a separate, non-overwriting level at `/Game/Worlds/ModularCity/Interiors/L_OmegaInteriorShowcase`, with a 24 m × 18 m single-storey room shell, three open functional bays (barracks, command centre and shared services), collision-enabled blockout walls, a NavMesh bounds volume, and placements for all 14 interior source meshes. The showcase is deliberately separate from `L_OmegaUrbanGreybox` so it can be inspected without changing the city generator. Furniture scale, pivot/orientation, door clearance, room circulation, lighting and collision must be visually checked in Unreal; this is an assembly blockout, not a finished furnished building or a playable interior. Run `python3 Tools/World/ValidateOmegaInteriorShowcase.py` for source-level checks only.
