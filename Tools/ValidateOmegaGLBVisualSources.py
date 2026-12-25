#!/usr/bin/env python3
"""Inspect GLB source PBR factors, texture wiring, primitive assignments and review risks.

This is a source-data diagnostic only. It does not modify assets or prove Unreal rendering.
"""
import base64
import json
import re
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
    offset, document, binary = 12, None, b""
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
        views = document.get("bufferViews", [])
        index = image["bufferView"]
        if index >= len(views):
            raise ValueError("image references missing bufferView")
        view = views[index]
        start = view.get("byteOffset", 0)
        return binary[start:start + view["byteLength"]]
    uri = image.get("uri", "")
    if uri.startswith("data:") and "," in uri:
        header, payload = uri.split(",", 1)
        return base64.b64decode(payload) if ";base64" in header else payload.encode()
    return b""


def texture_info(document, info):
    if not isinstance(info, dict):
        return None
    index = info.get("index")
    textures = document.get("textures", [])
    if not isinstance(index, int) or index < 0 or index >= len(textures):
        return {"texture_index": index, "invalid_reference": True}
    texture = textures[index]
    source = texture.get("source")
    images = document.get("images", [])
    image_name = images[source].get("name", "Unnamed") if isinstance(source, int) and 0 <= source < len(images) else None
    sampler_index = texture.get("sampler")
    samplers = document.get("samplers", [])
    sampler = samplers[sampler_index] if isinstance(sampler_index, int) and 0 <= sampler_index < len(samplers) else None
    return {
        "texture_index": index,
        "image_index": source,
        "image_name": image_name,
        "tex_coord": info.get("texCoord", 0),
        "sampler": sampler
    }


def inspect(path):
    doc, binary = read_glb(path)
    images = []
    for image in doc.get("images", []):
        raw = extract_image(doc, binary, image)
        dims = image_dimensions(raw)
        images.append({
            "name": image.get("name", "Unnamed"),
            "mime_type": image.get("mimeType"),
            "embedded_bytes": len(raw),
            "dimensions": list(dims) if dims else None
        })

    materials = doc.get("materials", [])
    primitive_material_counts = {}
    unassigned_primitives = 0
    mesh_rows = []
    for mesh_index, mesh in enumerate(doc.get("meshes", [])):
        assignments = []
        for primitive_index, primitive in enumerate(mesh.get("primitives", [])):
            material_index = primitive.get("material")
            if material_index is None:
                unassigned_primitives += 1
            else:
                primitive_material_counts[material_index] = primitive_material_counts.get(material_index, 0) + 1
            assignments.append({
                "primitive_index": primitive_index,
                "material_index": material_index,
                "mode": primitive.get("mode", 4),
                "has_indices": "indices" in primitive,
                "attribute_names": sorted(primitive.get("attributes", {}).keys())
            })
        mesh_rows.append({"mesh_index": mesh_index, "name": mesh.get("name", "Unnamed"), "primitives": assignments})

    material_rows, findings = [], []
    for material_index, material in enumerate(materials):
        pbr = material.get("pbrMetallicRoughness") or {}
        name = material.get("name", "Unnamed")
        lower = name.lower()
        base = pbr.get("baseColorFactor", [1, 1, 1, 1])
        metallic = pbr.get("metallicFactor", 1)
        roughness = pbr.get("roughnessFactor", 1)
        emissive = material.get("emissiveFactor", [0, 0, 0])
        alpha_mode = material.get("alphaMode", "OPAQUE")
        extensions = material.get("extensions", {})
        slots = {
            "base_color": texture_info(doc, pbr.get("baseColorTexture")),
            "metallic_roughness": texture_info(doc, pbr.get("metallicRoughnessTexture")),
            "normal": texture_info(doc, material.get("normalTexture")),
            "occlusion": texture_info(doc, material.get("occlusionTexture")),
            "emissive": texture_info(doc, material.get("emissiveTexture"))
        }
        row = {
            "index": material_index,
            "name": name,
            "has_pbr_metallic_roughness": isinstance(material.get("pbrMetallicRoughness"), dict),
            "base_color_factor": base,
            "metallic_factor": metallic,
            "roughness_factor": roughness,
            "emissive_factor": emissive,
            "alpha_mode": alpha_mode,
            "alpha_cutoff": material.get("alphaCutoff", 0.5),
            "double_sided": material.get("doubleSided", False),
            "texture_slots": slots,
            "extensions": sorted(extensions.keys()),
            "assigned_primitive_count": primitive_material_counts.get(material_index, 0)
        }
        row.update({
            "base_color_texture": bool(slots["base_color"]),
            "metallic_roughness_texture": bool(slots["metallic_roughness"]),
            "normal_texture": bool(slots["normal"]),
            "occlusion_texture": bool(slots["occlusion"]),
            "emissive_texture": bool(slots["emissive"])
        })
        material_rows.append(row)

        if re.search(r"(glass|canopy|windshield|window)", lower) and alpha_mode == "OPAQUE":
            findings.append({"severity": "warning", "material": name, "code": "glass_name_but_opaque", "detail": "Name suggests glazing, but alphaMode is OPAQUE; verify intended Unreal glass/reflection setup. OPAQUE may be intentional for armored dark glass."})
        if re.search(r"(^|[^a-z0-9])(lamp|light|beacon|glow|screen)([^a-z0-9]|$)", lower) and max(emissive or [0, 0, 0]) <= 0:
            findings.append({"severity": "warning", "material": name, "code": "light_name_without_emissive", "detail": "Light-like material has zero emissiveFactor; verify whether it should glow or is intentionally unlit."})
        if re.search(r"(glass|canopy|windshield|window|lens)", lower) and isinstance(metallic, (int, float)) and metallic > 0.4:
            findings.append({"severity": "review", "material": name, "code": "glazing_high_metallic", "detail": "Glazing/lens-like name has metallicFactor above 0.4; inspect appearance and intended material type."})
        if any(v and v.get("invalid_reference") for v in slots.values()):
            findings.append({"severity": "error", "material": name, "code": "invalid_texture_reference", "detail": "One or more texture slots reference a missing texture."})

    has_lod_extension = any("MSFT_lod" in (node.get("extensions") or {}) for node in doc.get("nodes", []))
    return {
        "file": path.name,
        "bytes": path.stat().st_size,
        "mesh_count": len(doc.get("meshes", [])),
        "primitive_count": sum(len(mesh.get("primitives", [])) for mesh in doc.get("meshes", [])),
        "node_count": len(doc.get("nodes", [])),
        "skin_count": len(doc.get("skins", [])),
        "animation_names": [a.get("name", "Unnamed") for a in doc.get("animations", [])],
        "has_msft_lod_extension": has_lod_extension,
        "materials": material_rows,
        "meshes": mesh_rows,
        "textures": images,
        "unassigned_primitive_count": unassigned_primitives,
        "materials_missing_pbr_block": sum(not m["has_pbr_metallic_roughness"] for m in material_rows),
        "textures_without_detected_dimensions": sum(t["dimensions"] is None for t in images),
        "findings": findings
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
    findings = [dict(file=item["file"], **finding) for item in results for finding in item["findings"]]
    report = {
        "report_type": "glb_source_visual_material_diagnostics",
        "source_file_count": len(files),
        "parsed_count": len(results),
        "failed_count": len(failures),
        "warning_count": sum(f["severity"] == "warning" for f in findings),
        "review_count": sum(f["severity"] == "review" for f in findings),
        "error_count": sum(f["severity"] == "error" for f in findings),
        "files": results,
        "findings": findings,
        "failures": failures,
        "limitations": [
            "heuristic material-name findings require human review and may be intentional",
            "glTF scalar factors and texture references do not prove Unreal material graph wiring or visual realism",
            "OPAQUE glazing may be intentional, especially for armored glass; do not force transparency without visual review",
            "absence of MSFT_lod does not rule out Unreal-generated LODs",
            "texture dimensions are detected only for supported embedded PNG/JPEG images",
            "this source diagnostic does not perform Unreal import, rendering, Android profiling or APK packaging"
        ]
    }
    REPORT.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    print("GLB source inventory:", len(results), "parsed;", len(failures), "failed")
    print("Material findings:", report["warning_count"], "warnings;", report["review_count"], "reviews;", report["error_count"], "errors")
    print("Report:", REPORT)
    if failures or report["error_count"]:
        raise SystemExit(1)


if __name__ == "__main__":
    main()
