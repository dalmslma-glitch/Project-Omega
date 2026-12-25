# PROJECT OMEGA — Unreal PBR Material Remediation Guide

This guide translates GLB source warnings into review actions for Unreal Engine 5.6. It is not an automatic material converter and does not alter GLB files.

## Principles
- A material name is a hint, not proof of intended optical behavior.
- Armored dark glass may correctly remain Opaque. Do not make every Glass slot translucent.
- A zero GLB emissive factor does not prove a lamp is broken. Unreal may drive emissive dynamically when the lamp is switched on.
- High metallic on a glazing/lens slot is a review item, not an automatic failure.
- Preserve authored BaseColor and Normal textures unless visual inspection demonstrates a problem.

## Per-asset actions
| Asset group | Slots to inspect | Unreal review |
|---|---|---|
| APC, cargo truck, MRAP | Glass_Armor, Lamp, Lamp_Red, Lamp_Amber | Keep armored glass opaque initially; inspect tint/reflections. Separate lamp lens from housing where possible; add emissive state parameters for active lights. |
| Attack helicopter | Glass, Lens | Review dielectric response and cockpit visibility; test reflections from inside and outside. |
| Executive, tandem-rotor, utility helicopters | Glass | Inspect window tint and reflections; retain opaque tint if visibility through glass is not required. |
| Battle tank | Lamp, Lamp_Red | Confirm whether these are colored lenses or active lights; use gameplay-controlled emissive only when required. |
| Quadcopter | Lens | Review camera lens highlights; do not make it emissive unless it represents an active indicator. |
| Military pilot | Flight_Olive | False-positive name heuristic: Flight contains the substring light; treat this finding as a naming collision, not a lamp defect. |

## Unreal Editor workflow
1. Import the GLB using the existing Interchange pipeline.
2. Open the imported Static Mesh or Skeletal Mesh and inspect each material slot against the GLB primitive assignment report.
3. Create or assign dedicated parent materials/material instances for glazing, lamp lenses, metal housings, fabric and leather. Do not overwrite unrelated shared slots.
4. Start with Opaque for armored glass and ordinary windows. Use Translucent only when actual see-through geometry is needed and the mobile overdraw cost is acceptable.
5. For ordinary glass optics, review a dielectric response rather than blindly retaining a high metallic factor. Tune roughness and tint against reference lighting.
6. For lamps, keep the lens geometry Opaque where appropriate. Expose an Emissive Color/Intensity parameter and drive it from vehicle light state. Emissive alone does not illuminate nearby surfaces; use a small, limited light component only where necessary.
7. Review LODs to ensure material assignments remain correct and avoid excess translucent surfaces.
8. Test daylight, night, interior/exterior views, grazing reflections, and Android device performance.

## Release gate
Do not mark material remediation complete until imported Unreal assets have been visually inspected and the Android build has passed GPU overdraw, thermal, and real-device checks. Source-level JSON findings alone cannot pass this gate.
