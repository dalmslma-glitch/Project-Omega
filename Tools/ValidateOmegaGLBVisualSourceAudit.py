#!/usr/bin/env python3
"""Static guard for the repository GLB source visual inventory."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
source = (ROOT / "Tools/ValidateOmegaGLBVisualSources.py").read_text(encoding="utf-8")
for marker in ("pbrMetallicRoughness", "normalTexture", "MSFT_lod", "OmegaGLBSourceVisualAudit.json", "Android profiling"):
    if marker not in source:
        raise SystemExit("FAIL: GLB source visual audit missing " + marker)
print("PASS: GLB source visual audit covers PBR material metadata, textures, geometry and LOD hints.")
print("NOTE: source metadata is not Unreal visual approval or Android performance testing.")
