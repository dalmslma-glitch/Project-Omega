import sys
import tempfile
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(ROOT / "Tools/World"))
from AnalyzeProceduralFacadeSurfaces import analyze_mesh


class ProceduralFacadeSurfaceTests(unittest.TestCase):
    def make_obj(self, text):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        path = Path(temp.name) / "sample.obj"
        path.write_text(text, encoding="utf-8")
        return path

    def test_reports_large_vertical_plane_without_claiming_openings(self):
        path = self.make_obj(
            "v 0 0 0\nv 0 400 0\nv 0 400 300\nv 0 0 300\n"
            "usemtl Plaster\nf 1 2 3 4\n"
        )
        result = analyze_mesh(path)
        self.assertEqual(result["vertex_count"], 4)
        self.assertEqual(result["face_count"], 1)
        self.assertFalse(result["automatic_opening_detection"])
        self.assertFalse(result["automatic_module_placement"])
        self.assertEqual(len(result["candidate_vertical_surfaces"]), 1)
        self.assertEqual(result["candidate_vertical_surfaces"][0]["opening_status"],
                         "UNKNOWN_REQUIRES_VISUAL_OR_TOPOLOGY_REVIEW")

    def test_ignores_horizontal_floor_for_facade_candidates(self):
        path = self.make_obj(
            "v 0 0 0\nv 400 0 0\nv 400 400 0\nv 0 400 0\nf 1 2 3 4\n"
        )
        result = analyze_mesh(path)
        self.assertEqual(result["candidate_vertical_surfaces"], [])

    def test_rejects_non_finite_vertices(self):
        path = self.make_obj(
            "v 0 0 0\nv nan 400 0\nv 0 400 300\nf 1 2 3\n"
        )
        with self.assertRaises(ValueError):
            analyze_mesh(path)

    def test_rejects_out_of_range_face_indices(self):
        path = self.make_obj("v 0 0 0\nv 0 1 0\nv 0 1 1\nf 1 2 9\n")
        with self.assertRaises(ValueError):
            analyze_mesh(path)


if __name__ == "__main__":
    unittest.main()
