import json
import tempfile
import unittest
from pathlib import Path

from ValidateCityGISPackage import validate_package


class CityGISPackageTests(unittest.TestCase):
    def make_package(self, root, geometry=None, source_id="SRC_1", status="SOURCE_READY"):
        (root / "layers").mkdir(exist_ok=True)
        feature = {
            "type": "Feature",
            "id": "road_001",
            "properties": {"feature_id": "road_001", "source_id": source_id},
            "geometry": geometry or {"type": "LineString", "coordinates": [[36.2, 33.5], [36.21, 33.51]]}
        }
        (root / "layers/roads.geojson").write_text(json.dumps({"type":"FeatureCollection","features":[feature]}), encoding="utf-8")
        package = {
            "schema_version": 1, "package_id": "TEST_CITY", "region_id": "SY_DAMASCUS_METRO",
            "package_version": "1", "status": status, "horizontal_crs": "OGC:CRS84",
            "coordinate_order": "longitude, latitude",
            "source": {"source_id": source_id, "provider": "Provider", "dataset": "Roads v1",
                       "license": "ODbL-1.0", "attribution": "Provider attribution", "source_date": "2026-12-01"},
            "layers": [{"id":"road_network","path":"layers/roads.geojson","geometry_types":["LineString"],"required":True}]
        }
        manifest = root / "manifest.json"
        manifest.write_text(json.dumps(package), encoding="utf-8")
        return manifest

    def test_valid_package(self):
        with tempfile.TemporaryDirectory() as directory:
            manifest = self.make_package(Path(directory))
            self.assertEqual(validate_package(manifest), (1, 1))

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
            layer_path = manifest.parent / package["layers"][0]["path"]
            layer = json.loads(layer_path.read_text(encoding="utf-8"))
            layer["features"][0]["properties"]["source_id"] = "OTHER"
            layer_path.write_text(json.dumps(layer), encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "source_id"):
                validate_package(manifest)

    def test_rejects_bad_coordinate(self):
        with tempfile.TemporaryDirectory() as directory:
            manifest = self.make_package(Path(directory), geometry={"type":"LineString","coordinates":[[36, 95],[36.1, 33.6]]})
            with self.assertRaisesRegex(ValueError, "out of range"):
                validate_package(manifest)

    def test_rejects_unclosed_polygon(self):
        with tempfile.TemporaryDirectory() as directory:
            polygon={"type":"Polygon","coordinates":[[[36,33],[36.1,33],[36.1,33.1],[36,33.1]]]}
            manifest=self.make_package(Path(directory),geometry=polygon)
            package=json.loads(manifest.read_text(encoding="utf-8"))
            package["layers"][0]["geometry_types"]=["Polygon"]
            manifest.write_text(json.dumps(package),encoding="utf-8")
            with self.assertRaisesRegex(ValueError,"rings"):
                validate_package(manifest)


if __name__ == "__main__":
    unittest.main()
