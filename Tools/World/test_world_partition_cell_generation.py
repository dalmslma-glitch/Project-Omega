import copy
import json
import unittest
from pathlib import Path
from GenerateWorldPartitionCells import build_plan, build_plan_all_layers, generate_cells

ROOT = Path(__file__).resolve().parents[2]
TEMPLATE = json.loads((ROOT / "Config/WorldStreamingPlan.template.json").read_text(encoding="utf-8"))

class WorldPartitionCellGenerationTests(unittest.TestCase):
    def ready_plan(self):
        doc = copy.deepcopy(TEMPLATE)
        region = doc["regions"][0]
        region["bounds_unreal_cm"] = [[0, 0, -100], [60000, 40000, 9000]]
        region["origin_unreal_cm"] = [0, 0, 0]
        return doc

    def test_generates_clipped_edge_cells_deterministically(self):
        plan = self.ready_plan()
        result = build_plan(plan, "SY_DAMASCUS_METRO", "Environment")
        cells = result["regions"][0]["cells"]
        self.assertEqual(len(cells), 6)
        self.assertEqual(cells[0]["cell_id"], "SY_DAMASCUS_METRO_000_000")
        self.assertEqual(cells[-1]["bounds_unreal_cm"], [[51200.0, 25600.0, -100], [60000, 40000.0, 9000]])
        self.assertEqual(result, build_plan(plan, "SY_DAMASCUS_METRO", "Environment"))

    def test_generates_unique_cells_for_every_required_data_layer(self):
        result = build_plan_all_layers(self.ready_plan(), "SY_DAMASCUS_METRO")
        cells = result["regions"][0]["cells"]
        self.assertEqual(len(cells), 18)
        self.assertEqual({cell["data_layer"] for cell in cells}, {"Environment", "Gameplay", "POI"})
        ids = [cell["cell_id"] for cell in cells]
        self.assertEqual(len(ids), len(set(ids)))
        self.assertIn("SY_DAMASCUS_METRO_ENVIRONMENT_000_000", ids)
        self.assertIn("SY_DAMASCUS_METRO_GAMEPLAY_000_000", ids)
        self.assertIn("SY_DAMASCUS_METRO_POI_000_000", ids)
        self.assertEqual(result, build_plan_all_layers(self.ready_plan(), "SY_DAMASCUS_METRO"))

    def test_all_layer_generation_refuses_existing_cells(self):
        plan = self.ready_plan()
        plan["regions"][0]["cells"] = [{"cell_id": "EXISTING"}]
        with self.assertRaises(ValueError):
            build_plan_all_layers(plan, "SY_DAMASCUS_METRO")

    def test_refuses_missing_source_bounds(self):
        with self.assertRaises(ValueError):
            build_plan(TEMPLATE, "SY_DAMASCUS_METRO", "Environment")

    def test_refuses_unknown_data_layer(self):
        with self.assertRaises(ValueError):
            build_plan(self.ready_plan(), "SY_DAMASCUS_METRO", "Unknown")

    def test_refuses_overwriting_existing_cells(self):
        plan = self.ready_plan()
        plan["regions"][0]["cells"] = [{"cell_id": "EXISTING"}]
        with self.assertRaises(ValueError):
            build_plan(plan, "SY_DAMASCUS_METRO", "Environment")

    def test_rejects_non_finite_or_invalid_bounds(self):
        region = self.ready_plan()["regions"][0]
        region["bounds_unreal_cm"] = [[0, 0, 0], [float("inf"), 10, 10]]
        with self.assertRaises(ValueError):
            generate_cells(region, 256, "Environment")

if __name__ == "__main__":
    unittest.main()
