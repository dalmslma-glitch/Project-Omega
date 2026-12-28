import copy
import hashlib
import json
import tempfile
import unittest
from pathlib import Path

from PrepareCityGISForUnreal import prepare
from GenerateWorldPartitionCells import build_plan_all_layers
from GenerateFeatureCellIndex import COORDINATE_SYSTEM

ROOT = Path(__file__).resolve().parents[2]
GIS_TEMPLATE = json.loads((ROOT / "Data/World/SY_DAMASCUS_METRO/manifest.template.json").read_text(encoding="utf-8"))
MAPPING = ROOT / "Config/WorldFeatureLayerMapping.json"
PLAN_TEMPLATE = json.loads((ROOT / "Config/WorldStreamingPlan.template.json").read_text(encoding="utf-8"))


def geometry(kind, local=False):
    z = 0 if local else None
    def p(x, y):
        return [x, y, z] if local else [x / 1000.0, y / 1000.0]
    ring = [p(100, 100), p(200, 100), p(200, 200), p(100, 200), p(100, 100)]
    if kind == "Point":
        coords = p(100, 100)
    elif kind == "MultiPoint":
        coords = [p(100, 100), p(150, 150)]
    elif kind == "LineString":
        coords = [p(100, 100), p(200, 200)]
    elif kind == "MultiLineString":
        coords = [[p(100, 100), p(200, 200)]]
    elif kind == "Polygon":
        coords = [ring]
    elif kind == "MultiPolygon":
        coords = [[ring]]
    else:
        raise AssertionError(kind)
    return {"type": kind, "coordinates": coords}


class PrepareCityGISForUnrealTests(unittest.TestCase):
    def make_fixture(self, root):
        package = copy.deepcopy(GIS_TEMPLATE)
        package["status"] = "SOURCE_READY"
        package["source"] = {
            "source_id": "test_dataset_01",
            "provider": "Test GIS Provider",
            "dataset": "Synthetic unit-test fixture",
            "license": "CC0-1.0 test fixture",
            "attribution": "Unit tests only",
            "source_date": "2026-12-01",
            "source_url": "https://example.com/test-dataset",
        }
        converted = root / "converted"
        converted.mkdir()
        for layer in package["layers"]:
            kind = layer["geometry_types"][0]
            feature = {
                "type": "Feature",
                "id": layer["id"] + "_001",
                "properties": {"feature_id": layer["id"] + "_001", "source_id": "test_dataset_01"},
                "geometry": geometry(kind),
            }
            source_doc = {"type": "FeatureCollection", "features": [feature]}
            layer_dir = root / "layers"
            layer_dir.mkdir(exist_ok=True)
            source_path = layer_dir / (layer["id"] + ".geojson")
            source_raw = json.dumps(source_doc).encode("utf-8")
            source_path.write_bytes(source_raw)
            layer["path"] = "layers/" + source_path.name
            layer["sha256"] = hashlib.sha256(source_raw).hexdigest()

            local_feature = copy.deepcopy(feature)
            local_feature["geometry"] = geometry(kind, local=True)
            local_doc = {"type": "FeatureCollection", "coordinate_system": COORDINATE_SYSTEM,
                         "features": [local_feature]}
            (converted / (layer["id"] + ".local.geojson")).write_text(
                json.dumps(local_doc), encoding="utf-8")
        manifest = root / "manifest.json"
        manifest.write_text(json.dumps(package), encoding="utf-8")
        plan = copy.deepcopy(PLAN_TEMPLATE)
        region = plan["regions"][0]
        region["bounds_unreal_cm"] = [[0, 0, 0], [51200, 51200, 10000]]
        region["origin_unreal_cm"] = [0, 0, 0]
        ready_plan = build_plan_all_layers(plan, "SY_DAMASCUS_METRO")
        plan_path = root / "streaming.json"
        plan_path.write_text(json.dumps(ready_plan), encoding="utf-8")
        return manifest, converted, plan_path

    def test_prepares_all_canonical_layers_and_feature_indexes(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            manifest, converted, plan = self.make_fixture(root)
            output = root / "output"
            result = prepare(manifest, MAPPING, plan, converted, output)
            self.assertEqual(result["status"], "UNREAL_STAGING_INDEXES_READY")
            self.assertEqual(result["layer_count"], 11)
            self.assertEqual(result["feature_count"], 11)
            self.assertTrue((output / "city_import_preparation.json").is_file())
            self.assertEqual(len(list(output.glob("feature_index_*.json"))), 11)

    def test_rejects_template_package(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            manifest = root / "manifest.json"
            manifest.write_text(json.dumps(GIS_TEMPLATE), encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "SOURCE_READY"):
                prepare(manifest, MAPPING, PLAN_TEMPLATE, root, root / "out")

    def test_rejects_missing_converted_layer(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            manifest, converted, plan = self.make_fixture(root)
            (converted / "road_network.local.geojson").unlink()
            with self.assertRaisesRegex(ValueError, "missing converted file"):
                prepare(manifest, MAPPING, plan, converted, root / "out")

    def test_rejects_feature_id_drift(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            manifest, converted, plan = self.make_fixture(root)
            path = converted / "road_network.local.geojson"
            doc = json.loads(path.read_text(encoding="utf-8"))
            doc["features"][0]["properties"]["feature_id"] = "wrong_id"
            path.write_text(json.dumps(doc), encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "feature IDs/order differ"):
                prepare(manifest, MAPPING, plan, converted, root / "out")

    def test_refuses_nonempty_output_directory(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            manifest, converted, plan = self.make_fixture(root)
            output = root / "out"
            output.mkdir()
            (output / "keep.txt").write_text("keep", encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "must be empty"):
                prepare(manifest, MAPPING, plan, converted, output)


if __name__ == "__main__":
    unittest.main()
