import copy
import json
import unittest
from pathlib import Path
from ValidateWorldStreamingPlan import validate

ROOT = Path(__file__).resolve().parents[2]
TEMPLATE = json.loads((ROOT / "Config/WorldStreamingPlan.template.json").read_text(encoding="utf-8"))

class WorldStreamingPlanTests(unittest.TestCase):
    def test_template_is_valid_and_contains_no_fabricated_cells(self):
        result = validate(TEMPLATE)
        self.assertEqual(result["regions"], 1)
        self.assertEqual(result["authored_cells"], 0)

    def test_rejects_bad_cell_size(self):
        doc = copy.deepcopy(TEMPLATE); doc["streaming_policy"]["cell_size_m"] = float("nan")
        with self.assertRaises(ValueError): validate(doc)

    def test_rejects_loading_range_smaller_than_cell(self):
        doc = copy.deepcopy(TEMPLATE); doc["streaming_policy"]["loading_range_m"] = 10
        with self.assertRaises(ValueError): validate(doc)

    def test_rejects_duplicate_regions(self):
        doc = copy.deepcopy(TEMPLATE); doc["regions"].append(copy.deepcopy(doc["regions"][0]))
        with self.assertRaises(ValueError): validate(doc)

    def test_rejects_authored_cell_without_bounds(self):
        doc = copy.deepcopy(TEMPLATE)
        doc["regions"][0]["cells"] = [{"cell_id":"DAMASCUS_00_00","data_layer":"Gameplay","bounds_unreal_cm":None}]
        with self.assertRaises(ValueError): validate(doc)

    def test_rejects_cell_outside_region_bounds(self):
        doc = copy.deepcopy(TEMPLATE); region = doc["regions"][0]
        region["bounds_unreal_cm"] = [[0,0,0],[1000,1000,100]]
        region["origin_unreal_cm"] = [0,0,0]
        region["cells"] = [{"cell_id":"DAMASCUS_00_00","data_layer":"Gameplay","bounds_unreal_cm":[[-1,0,0],[100,100,50]]}]
        with self.assertRaises(ValueError): validate(doc)

    def test_rejects_unknown_data_layer(self):
        doc = copy.deepcopy(TEMPLATE); region = doc["regions"][0]
        region["bounds_unreal_cm"] = [[0,0,0],[1000,1000,100]]
        region["origin_unreal_cm"] = [0,0,0]
        region["cells"] = [{"cell_id":"DAMASCUS_00_00","data_layer":"Unknown","bounds_unreal_cm":[[0,0,0],[100,100,50]]}]
        with self.assertRaises(ValueError): validate(doc)

    def test_rejects_missing_android_gate(self):
        doc = copy.deepcopy(TEMPLATE); doc["acceptance_gates"]["android_device_qa"] = False
        with self.assertRaises(ValueError): validate(doc)

if __name__ == "__main__":
    unittest.main()
