import copy
import json
import unittest
from pathlib import Path
from GenerateWorldPartitionCells import build_plan
from GenerateFeatureCellIndex import build_index, COORDINATE_SYSTEM

ROOT = Path(__file__).resolve().parents[2]
TEMPLATE = json.loads((ROOT / "Config/WorldStreamingPlan.template.json").read_text(encoding="utf-8"))


class FeatureCellIndexTests(unittest.TestCase):
    def ready_plan(self):
        plan = copy.deepcopy(TEMPLATE)
        region = plan["regions"][0]
        region["bounds_unreal_cm"] = [[0, 0, 0], [51200, 25600, 10000]]
        region["origin_unreal_cm"] = [0, 0, 0]
        return build_plan(plan, "SY_DAMASCUS_METRO", "Environment")

    def document(self, features):
        return {"type": "FeatureCollection", "coordinate_system": COORDINATE_SYSTEM,
                "features": features}

    def feature(self, fid, coords, data_layer="Environment"):
        return {"type": "Feature", "id": fid,
                "properties": {"feature_id": fid, "data_layer": data_layer},
                "geometry": {"type": "LineString", "coordinates": coords}}

    def test_assigns_features_and_reports_cross_cell_intersections(self):
        result = build_index(self.document([
            self.feature("inside", [[100, 100, 0], [200, 200, 10]]),
            self.feature("cross", [[25000, 100, 0], [26000, 200, 10]])
        ]), self.ready_plan(), "SY_DAMASCUS_METRO", "Environment")
        self.assertEqual(result["feature_count"], 2)
        self.assertEqual(result["assignments"][0]["cell_ids"], ["SY_DAMASCUS_METRO_000_000"])
        self.assertEqual(result["cross_cell_feature_count"], 1)
        self.assertEqual(result["cross_cell_features"][0]["feature_id"], "cross")

    def test_boundary_touch_is_assigned_to_both_cells(self):
        result = build_index(self.document([
            self.feature("seam", [[25600, 100, 0], [25600, 200, 10]])
        ]), self.ready_plan(), "SY_DAMASCUS_METRO", "Environment")
        self.assertEqual(len(result["assignments"][0]["cell_ids"]), 2)

    def test_rejects_unconverted_coordinate_contract(self):
        doc = self.document([self.feature("x", [[1, 1, 0], [2, 2, 0]])])
        doc["coordinate_system"] = "WGS84"
        with self.assertRaises(ValueError):
            build_index(doc, self.ready_plan(), "SY_DAMASCUS_METRO", "Environment")

    def test_rejects_duplicate_feature_ids(self):
        f = self.feature("same", [[1, 1, 0], [2, 2, 0]])
        with self.assertRaises(ValueError):
            build_index(self.document([f, copy.deepcopy(f)]), self.ready_plan(),
                        "SY_DAMASCUS_METRO", "Environment")

    def test_rejects_features_outside_all_cells(self):
        with self.assertRaises(ValueError):
            build_index(self.document([
                self.feature("outside", [[90000, 90000, 0], [91000, 91000, 0]])
            ]), self.ready_plan(), "SY_DAMASCUS_METRO", "Environment")

    def test_rejects_unknown_feature_data_layer(self):
        with self.assertRaises(ValueError):
            build_index(self.document([
                self.feature("bad", [[1, 1, 0], [2, 2, 0]], "Invented")
            ]), self.ready_plan(), "SY_DAMASCUS_METRO", "Environment")

    def test_rejects_region_without_cells(self):
        with self.assertRaises(ValueError):
            build_index(self.document([
                self.feature("x", [[1, 1, 0], [2, 2, 0]])
            ]), TEMPLATE, "SY_DAMASCUS_METRO", "Environment")


if __name__ == "__main__":
    unittest.main()
