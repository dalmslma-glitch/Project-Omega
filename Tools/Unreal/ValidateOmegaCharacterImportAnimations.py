#!/usr/bin/env python3
"""Static checks that Unreal importers require compatible Idle/Walk/Run clips."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
TOOLS = ROOT / "Tools" / "Unreal"


def require(source, marker, label):
    if marker not in source:
        raise SystemExit("FAIL: " + label + " missing marker: " + marker)


def main():
    squad = (TOOLS / "ImportOmegaSquadCharacters.py").read_text(encoding="utf-8")
    player = (TOOLS / "ImportHumanSquadAssets.py").read_text(encoding="utf-8")
    require(squad, 'REQUIRED_CLIPS = {"Idle", "Walk", "Run"}', "squad required locomotion set")
    require(squad, 'kind == "AnimSequence"', "squad AnimSequence inventory")
    require(squad, 'sequence.get_editor_property("skeleton")', "squad clip Skeleton inspection")
    require(squad, 'sequence_skeleton_path == mesh_skeleton_path', "squad exact Skeleton compatibility")
    require(squad, 'missing = sorted(REQUIRED_CLIPS - compatible)', "squad missing-clip gate")
    require(squad, "raise RuntimeError(\"One or more squad character GLBs failed import or locomotion validation.\")", "squad hard failure")
    require(player, 'required_locomotion = {"Idle", "Walk", "Run"}', "player required locomotion set")
    require(player, 'raise RuntimeError("Infantry GLB import is missing required Idle/Walk/Run AnimSequence assets.")', "player missing-clip hard failure")
    require(player, "compatible_sequence_names.add(asset.get_name())", "player named clip compatibility inventory")
    require(player, "missing_compatible = sorted(required_locomotion - compatible_sequence_names)", "player per-clip Skeleton gate")
    require(player, 'raise RuntimeError("Infantry locomotion clips are not all compatible with the player Skeleton.")', "player Skeleton compatibility hard failure")
    print("PASS: player and squad importers require Idle/Walk/Run AnimSequences and exact mesh-Skeleton compatibility.")
    print("NOTE: static validation does not execute Unreal Interchange or prove animation playback.")


if __name__ == "__main__":
    main()
