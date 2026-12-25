#!/usr/bin/env python3
"""Inspect repository GLB sources for PBR material data, embedded textures and LOD hints.
This is a source-file inventory only; Unreal import and visual quality still require editor/device QA.
"""
import json
import struct
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
REPORT = ROOT / "Saved" / "OmegaGLBSourceVisualAudit.json"
GLB_MAGIC = b"glTF"
JSON_CHUNK = 0x4E4F534A
BIN_CHUNK = 0x004E4942


def read_glb(path):
    data = path.read_bytes()
    if len(data) < 20 or data[:4] != GLB_MAGIC:
        raise ValueError("invalid GLB magic/header")
    version, declared = struct.unpack_from("<II", data, 4)
    if version != 2 or declared != len(data):
        raise ValueError("unsupported GLB version or declared length mismatch")
    offset = 12
    document = None
    binary = b""
    while offset + 8 <= len(data):
        size, kind = struct.unpack_from("<II", data, offset)
        offset += 8
        chunk = data[offset:offset + size]
        if len(chunk) != size:
            raise ValueError("truncated GLB chunk")
        if kind == JSON_CHUNK:
            document = json.loads(chunk.decode("utf-8").rstrip(" \t\r\n\0"))
        elif kind == BIN_CHUNK:
            binary = chunk
        offset += size
    if document is None:
        raise ValueError("missing JSON chunk")
    return document, binary


def image_dimensions(blob):
    if blob.startswith(b"\x89PNG\r\n\x1a\n") and len(blob) >= 24:
        return struct.unpack_from(">II", blob, 16)
    if blob.startswith(b"\xff\xd8"):
        i = 2
        while i + 4 <= len(blob):
            if blob[i] != 0xFF:
                i += 1
                continue
            while i < len(blob) and blob[i] == 0xFF:
                i += 1
            if i >= len(blob):
                break
            marker = blob[i]
            i += 1
            if marker in (0xD8, 0xD9) or 0xD0 <= marker <= 0xD7:
                continue
            if i + 2 > len(blob):
                break
            length = struct.unpack_from(">H", blob, i)[0]
            if length < 2 or i + length > len(blob):
                break
            if marker in (0xC0, 0xC1, 0xC2, 0xC3, 0xC5, 0xC6, 0xC7, 0xC9, 0xCA, 0xCB, 0xCD, 0xCE, 0xCF):
                height, width = struct.unpack_from(">HH", blob, i + 3)
                return width, height
            i += length
    return None


def extract_image(document, binary, image):
    if "bufferView" in image:
        view = document.get("bufferViews", [])[image["bufferView"]]
        start = view.get("byteOffset", 0)
        end = start + view["byteLength"]
        return binary[start:end]
    if "uri" in image and image["uri"].startswith("data:") and "," in image["uri"]:
        import base64
        header, payload = image["uri"].split(",", 1)
        return base64.b64decode(payload) if ";base64" in header else payload.encode()
    return b""


def inspect(path):
    doc, binary = read_glb(path)
    materials = doc.get("materials", [])
    material_rows = []
    for material in materials:
        pbr = material.get("pbrMetallicRoughness")
        material_rows.append({
            "name": material.get("name", "Unnamed"),
            "has_pbr_metallic_roughness": isinstance(pbr, dict),
            "base_color_texture": bool((pbr or {}).get("baseColorTexture")),
            "metallic_roughness_texture": bool((pbr or {}).get("metallicRoughnessTexture")),
            "normal_texture": bool(material.get("normalTexture")),
            "occlusion_texture": bool(material.get("occlusionTexture")),
            "emissive_texture": bool(material.get("emissiveTexture"))
        })
    texture_rows = []
    for image in doc.get("images", []):
        raw = extract_image(doc, binary, image)
        dims = image_dimensions(raw)
        texture_rows.append({
            "name": image.get("name", "Unnamed"),
            "mime_type": image.get("mimeType"),
            "embedded_bytes": len(raw),
            "dimensions": list(dims) if dims else None
        })
    mesh_count = len(doc.get("meshes", []))
    primitive_count = sum(len(mesh.get("primitives", [])) for mesh in doc.get("meshes", []))
    has_lod_extension = any(
        "MSFT_lod" in (node.get("extensions") or {})
        for node in doc.get("nodes", [])
    )
    return {
        "file": path.name,
        "bytes": path.stat().st_size,
        "mesh_count": mesh_count,
        "primitive_count": primitive_count,
        "node_count": len(doc.get("nodes", [])),
        "skin_count": len(doc.get("skins", [])),
        "animation_names": [a.get("name", "Unnamed") for a in doc.get("animations", [])],
        "has_msft_lod_extension": has_lod_extension,
        "materials": material_rows,
        "textures": texture_rows,
        "materials_missing_pbr_block": sum(not m["has_pbr_metallic_roughness"] for m in material_rows),
        "textures_without_detected_dimensions": sum(t["dimensions"] is None for t in texture_rows)
    }


def main():
    files = sorted(ROOT.glob("*.glb"))
    results, failures = [], []
    for path in files:
        try:
            results.append(inspect(path))
            print("PASS source parsed:", path.name)
        except Exception as exc:
            failures.append({"file": path.name, "error": str(exc)})
            print("FAIL source:", path.name, "-", exc)
    REPORT.parent.mkdir(parents=True, exist_ok=True)
    report = {
        "report_type": "glb_source_visual_inventory",
        "source_file_count": len(files),
        "parsed_count": len(results),
        "failed_count": len(failures),
        "files": results,
        "failures": failures,
        "limitations": [
            "GLB PBR fields do not prove Unreal material graph wiring or visual realism",
            "absence of MSFT_lod does not rule out Unreal-generated LODs",
            "texture dimensions are detected only for supported embedded PNG/JPEG images",
            "this source inventory does not perform Unreal import, rendering, Android profiling or APK packaging"
        ]
    }
    REPORT.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    print("GLB source inventory:", len(results), "parsed;", len(failures), "failed")
    print("Report:", REPORT)
    if failures:
        raise SystemExit(1)


if __name__ == "__main__":
    main()
