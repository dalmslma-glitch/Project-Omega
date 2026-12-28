import hashlib
import json
import tempfile
import unittest
from pathlib import Path

from ValidateCityGISPackage import REQUIRED_CITY_LAYERS, validate_package


class CityGISPackageTests(unittest.TestCase):
    def make_package(self, root, geometry=None, status="SOURCE_READY"):
        (root / "layers").mkdir(exist_ok=True)
        layers = []
        for layer_id in sorted(REQUIRED_CITY_LAYERS):
            geom = geometry if layer_id == "road_network" and geometry is not None else {
                "type": "LineString", "coordinates": [[36.2, 33.5], [36.21, 33.51]]
            }
            feature = {
                "type": "Feature", "id": layer_id + "_001",
                "properties": {"feature_id": layer_id + "_001", "source_id": "SRC_1"},
                "geometry": geom
            }
            relative = "layers/" + layer_id + ".geojson"
            path = root / relative
            path.write_text(json.dumps({"type": "FeatureCollection", "features": [feature]}), encoding="utf-8")
            layers.append({
                "id": layer_id, "path": relative, "geometry_types": [geom["type"]],
                "required": True, "sha256": hashlib.sha256(path.read_bytes()).hexdigest()
            })
        package = {
            "schema_version": 1, "package_id": "TEST_CITY", "region_id": "SY_DAMASCUS_METRO",
            "package_version": "1", "status": status, "horizontal_crs": "OGC:CRS84",
            "coordinate_order": "longitude, latitude",
            "source": {"source_id": "SRC_1", "provider": "Provider", "dataset": "Roads v1",
                       "license": "ODbL-1.0", "attribution": "Provider attribution",
                       "source_date": "2026-12-01", "source_url": "https://data.example.org/dataset"},
            "layers": layers
        }
        manifest = root / "manifest.json"
        manifest.write_text(json.dumps(package), encoding="utf-8")
        return manifest

    def refresh_hash(self, manifest, layer_id):
        package = json.loads(manifest.read_text(encoding="utf-8"))
        layer = next(item for item in package["layers"] if item["id"] == layer_id)
        path = manifest.parent / layer["path"]
        layer["sha256"] = hashlib.sha256(path.read_bytes()).hexdigest()
        manifest.write_text(json.dumps(package), encoding="utf-8")

    def test_valid_package(self):
        with tempfile.TemporaryDirectory() as directory:
            manifest = self.make_package(Path(directory))
            self.assertEqual(validate_package(manifest), (len(REQUIRED_CITY_LAYERS), len(REQUIRED_CITY_LAYERS)))

    def test_template_can_be_checked_without_source_files(self):
        with tempfile.TemporaryDirectory() as directory:
            manifest = self.make_package(Path(directory), status="TEMPLATE_NOT_SOURCE_READY")
            package = json.loads(manifest.read_text(encoding="utf-8"))
            package["source"] = {
                "source_id": "REPLACE_WITH_PROVIDER_DATASET_ID",
                "provider": "REQUIRED_PROVIDER_NAME",
                "dataset": "REQUIRED_DATASET_TITLE_AND_VERSION",
                "license": "REQUIRED_LICENSE_IDENTIFIER_AND_TERMS",
                "attribution": "REQUIRED_ATTRIBUTION_TEXT",
                "source_date": "YYYY-MM-DD",
                "source_url": "https://example.invalid/replace-with-source"
            }
            for layer in package["layers"]:
                (manifest.parent / layer["path"]).unlink()
            manifest.write_text(json.dumps(package), encoding="utf-8")
            self.assertEqual(validate_package(manifest), (len(REQUIRED_CITY_LAYERS), 0))

    def test_rejects_placeholder_provenance(self):
        with tempfile.TemporaryDirectory() as directory:
            manifest = self.make_package(Path(directory))
            package = json.loads(manifest.read_text(encoding="utf-8"))
            package["source"]["license"] = "REQUIRED_LICENSE"
            manifest.write_text(json.dumps(package), encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "provenance"):
                validate_package(manifest)

    def test_rejects_path_traversal(self):
        with tempfile.TemporaryDirectory() as directory:
            manifest = self.make_package(Path(directory))
            package = json.loads(manifest.read_text(encoding="utf-8"))
            package["layers"][0]["path"] = "../outside.geojson"
            manifest.write_text(json.dumps(package), encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "path"):
                validate_package(manifest)

    def test_rejects_source_mismatch(self):
        with tempfile.TemporaryDirectory() as directory:
            manifest = self.make_package(Path(directory))
            package = json.loads(manifest.read_text(encoding="utf-8"))
            path = manifest.parent / package["layers"][0]["path"]
            layer = json.loads(path.read_text(encoding="utf-8"))
            layer["features"][0]["properties"]["source_id"] = "OTHER"
            path.write_text(json.dumps(layer), encoding="utf-8")
            self.refresh_hash(manifest, package["layers"][0]["id"])
            with self.assertRaisesRegex(ValueError, "source_id"):
                validate_package(manifest)

    def test_rejects_bad_coordinate(self):
        with tempfile.TemporaryDirectory() as directory:
            manifest = self.make_package(Path(directory), geometry={"type":"LineString","coordinates":[[36,95],[36.1,33.6]]})
            self.refresh_hash(manifest, "road_network")
            with self.assertRaisesRegex(ValueError, "out of range"):
                validate_package(manifest)

    def test_rejects_unclosed_polygon(self):
        with tempfile.TemporaryDirectory() as directory:
            polygon={"type":"Polygon","coordinates":[[[36,33],[36.1,33],[36.1,33.1],[36,33.1]]]}
            manifest=self.make_package(Path(directory),geometry=polygon)
            with self.assertRaisesRegex(ValueError,"rings"):
                validate_package(manifest)

    def test_rejects_changed_file_hash(self):
        with tempfile.TemporaryDirectory() as directory:
            manifest = self.make_package(Path(directory))
            package = json.loads(manifest.read_text(encoding="utf-8"))
            path = manifest.parent / package["layers"][0]["path"]
            path.write_text(path.read_text(encoding="utf-8") + " ", encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "SHA-256"):
                validate_package(manifest)

    def test_rejects_missing_required_layer(self):
        with tempfile.TemporaryDirectory() as directory:
            manifest = self.make_package(Path(directory))
            package = json.loads(manifest.read_text(encoding="utf-8"))
            package["layers"] = [item for item in package["layers"] if item["id"] != "road_network"]
            manifest.write_text(json.dumps(package), encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "Missing required city layers"):
                validate_package(manifest)


if __name__ == "__main__":
    unittest.main()
