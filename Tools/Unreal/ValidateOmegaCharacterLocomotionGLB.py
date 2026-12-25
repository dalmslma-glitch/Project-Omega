#!/usr/bin/env python3
"""Validate embedded locomotion clip names in all committed human GLB sources."""
import json
import struct
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
CHARACTERS = (
    "infantry-soldier.glb",
    "desert-soldier.glb",
    "field-officer.glb",
    "jungle-scout.glb",
    "combat-engineer.glb",
    "combat-medic.glb",
    "navy-sailor.glb",
    "paratrooper.glb",
    "radio-operator.glb",
    "winter-soldier.glb",
    "tank-crewman.glb",
    "military-pilot.glb",
)
REQUIRED_CLIPS = {"Idle", "Walk", "Run"}
JSON_CHUNK = 0x4E4F534A


def read_glb_json(path):
    data = path.read_bytes()
    if len(data) < 20:
        raise ValueError("file is too small to be a GLB")
    magic, version, declared_length = struct.unpack_from("<III", data, 0)
    if magic != 0x46546C67 or version != 2 or declared_length != len(data):
        raise ValueError("invalid GLB 2.0 header or declared length")
    offset = 12
    while offset + 8 <= declared_length:
        chunk_length, chunk_type = struct.unpack_from("<II", data, offset)
        offset += 8
        end = offset + chunk_length
        if end > declared_length:
            raise ValueError("chunk extends beyond declared GLB length")
        chunk = data[offset:end]
        offset = end
        if chunk_type == JSON_CHUNK:
            return json.loads(chunk.decode("utf-8").rstrip(" \\t\\r\\n\\0"))
    raise ValueError("JSON chunk is missing")


def main():
    failures = []
    for filename in CHARACTERS:
        path = ROOT / filename
        if not path.is_file():
            failures.append(f"{filename}: source file missing")
            continue
        try:
            gltf = read_glb_json(path)
            animations = gltf.get("animations", [])
            by_name = {item.get("name"): item for item in animations if item.get("name")}
            missing = sorted(REQUIRED_CLIPS - set(by_name))
            malformed = [
                name for name in sorted(REQUIRED_CLIPS & set(by_name))
                if not by_name[name].get("channels") or not by_name[name].get("samplers")
            ]
            if missing or malformed:
                details = []
                if missing:
                    details.append("missing clips=" + ",".join(missing))
                if malformed:
                    details.append("clips without channels/samplers=" + ",".join(malformed))
                failures.append(f"{filename}: " + "; ".join(details))
                continue
            print(f"PASS {filename}: Idle, Walk, Run ({len(animations)} total clips)")
        except Exception as exc:
            failures.append(f"{filename}: {exc}")
    if failures:
        raise SystemExit("FAIL: character locomotion source validation\\n- " + "\\n- ".join(failures))
    print("PASS: all 12 human GLB sources contain usable Idle, Walk, and Run animation channels.")
    print("NOTE: source GLB validation does not prove Unreal Interchange import, Skeleton compatibility, or in-game playback.")


if __name__ == "__main__":
    main()
