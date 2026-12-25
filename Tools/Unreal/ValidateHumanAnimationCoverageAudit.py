#!/usr/bin/env python3
"""Static guard for the Unreal human animation inventory audit."""
from pathlib import Path

path = Path("Tools/Unreal/AuditHumanCharacterAssets.py")
importer_path = Path("Tools/Unreal/ImportHumanSquadAssets.py")
importer = importer_path.read_text(encoding="utf-8")
source = path.read_text(encoding="utf-8")
required = (
    "AnimSequence",
    "get_play_length",
    "clip_coverage",
    "missing_locomotion_clips",
    "single_skeleton_group",
    "animation_blueprint_configured",
    "OmegaHumanAnimationAudit.json",
    "does not create an Animation Blueprint",
)
missing = [token for token in required if token not in source]
if missing:
    raise SystemExit("FAIL: human animation audit missing: " + ", ".join(missing))
importer_required = ("embedded_sequence_count", "compatible_sequence_count", "player_skeleton_path", "AnimSequence")
missing_importer = [token for token in importer_required if token not in importer]
if missing_importer:
    raise SystemExit("FAIL: infantry importer does not verify embedded clips: " + ", ".join(missing_importer))
print("PASS: human animation audit inventories clips, skeleton groups, and locomotion coverage.")
print("PASS: infantry importer checks embedded AnimSequence compatibility with the player Skeleton.")
print("NOTE: this is a static source check, not an Unreal import or animation playback test.")
