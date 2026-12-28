import copy
import json
import unittest
from pathlib import Path
from ValidateWorldFeatureLayerMapping import validate

ROOT = Path(__file__).resolve().parents[2]
MAPPING = json.loads((ROOT / "Config/WorldFeatureLayerMapping.json").read_text(encoding="utf-8"))
GIS = json.loads((ROOT / "Data/World/SY_DAMASCUS_METRO/manifest.template.json").read_text(encoding="utf-8"))
PLAN = json.loads((ROOT / "Config/WorldStreamingPlan.template.json").read_text(encoding="utf-8"))


class WorldFeatureLayerMappingTests(unittest.TestCase):
    def test_canonical_mapping_passes(self):
        count, targets = validate(MAPPING, GIS, PLAN)
        self.assertEqual(count, 11)
        self.assertEqual(targets, ["Environment", "Gameplay", "POI"])

    def test_rejects_missing_source_layer(self):
        mapping = copy.deepcopy(MAPPING)
        mapping["layers"].pop()
        with self.assertRaises(ValueError):
            validate(mapping, GIS, PLAN)

    def test_rejects_duplicate_source_layer(self):
        mapping = copy.deepcopy(MAPPING)
        mapping["layers"].append(copy.deepcopy(mapping["layers"][0]))
        with self.assertRaises(ValueError):
            validate(mapping, GIS, PLAN)

    def test_rejects_undeclared_target_data_layer(self):
        mapping = copy.deepcopy(MAPPING)
        mapping["layers"][0]["data_layer"] = "Invented"
        with self.assertRaises(ValueError):
            validate(mapping, GIS, PLAN)

    def test_rejects_gis_manifest_layer_mismatch(self):
        gis = copy.deepcopy(GIS)
        gis["layers"].pop()
        with self.assertRaises(ValueError):
            validate(MAPPING, gis, PLAN)

    def test_rejects_missing_semantic_role(self):
        mapping = copy.deepcopy(MAPPING)
        mapping["layers"][0]["role"] = ""
        with self.assertRaises(ValueError):
            validate(mapping, GIS, PLAN)


if __name__ == "__main__":
    unittest.main()
