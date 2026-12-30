import sys
import tempfile
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(ROOT / "Tools/World"))
from ExtractFacadeComponentCandidates import analyze_mesh


class FacadeComponentCandidateTests(unittest.TestCase):
    def make_obj(self, content):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        path = Path(temp.name) / "sample.obj"
        path.write_text(content, encoding="utf-8")
        return path

    def test_reports_vertical_glass_quad_without_claiming_opening(self):
        path = self.make_obj(
            "v 0 0 100\nv 0 120 100\nv 0 120 240\nv 0 0 240\n"
            "usemtl Glass\nf 1 2 3 4\n"
        )
        result = analyze_mesh(path)
        self.assertEqual(len(result["component_candidates"]), 1)
        item = result["component_candidates"][0]
        self.assertEqual(item["material"], "Glass")
        self.assertTrue(item["rectangular_quad"])
        self.assertEqual(item["projected_size_cm"], [120.0, 140.0])
        self.assertIn("REQUIRES_OPENING", item["status"])
        self.assertFalse(result["automatic_opening_detection"])
        self.assertFalse(result["automatic_door_window_placement"])

    def test_ignores_horizontal_glass_face(self):
        path = self.make_obj(
            "v 0 0 0\nv 120 0 0\nv 120 120 0\nv 0 120 0\n"
            "usemtl Glass\nf 1 2 3 4\n"
        )
        self.assertEqual(analyze_mesh(path)["component_candidates"], [])

    def test_ignores_unclassified_material(self):
        path = self.make_obj(
            "v 0 0 0\nv 0 120 0\nv 0 120 140\nv 0 0 140\n"
            "usemtl Plaster\nf 1 2 3 4\n"
        )
        self.assertEqual(analyze_mesh(path)["component_candidates"], [])

    def test_rejects_non_finite_vertex(self):
        path = self.make_obj(
            "v 0 0 0\nv nan 120 0\nv 0 120 140\nf 1 2 3\n"
        )
        with self.assertRaises(ValueError):
            analyze_mesh(path)

    def test_rejects_out_of_range_face_index(self):
        path = self.make_obj("v 0 0 0\nv 0 1 0\nv 0 1 1\nf 1 2 9\n")
        with self.assertRaises(ValueError):
            analyze_mesh(path)


if __name__ == "__main__":
    unittest.main()
