# Appearance Profile Validation

Run `Tools/Unreal/AuditAppearanceProfiles.py` from Unreal Editor after importing character assets and creating `OmegaCharacterAppearanceProfile` Data Assets.

The script scans `/Game/Characters` and performs read-only structural checks:

- Required body mesh, skeleton, animation class, and material slots.
- Optional head mesh and whether its skeleton matches the body skeleton.
- Empty body/head material entries.
- Gear mesh and attachment socket assignments; socket existence is checked when the Unreal Python API exposes the lookup.

## Interpreting the report

- **STRUCTURE CHECKS PASS** means the profile passed the checks this script could inspect.
- **REVIEW** lists missing or suspicious assignments that need correction.
- A socket lookup or editor-property API unavailable in the current Unreal version is reported as unverified where possible; inspect those assets manually.

This tool does not import, modify, or save assets. It does not prove visual quality, facial deformation, animation retargeting, correct equipment placement, LOD behavior, or Android performance. Those require in-editor review and device testing.
