import unittest

from MeasureRouteGeometry import geometry_length_km, measure_feature_collection

class RouteGeometryTests(unittest.TestCase):
    def test_one_degree_equator(self):
        distance = geometry_length_km({
            "type": "LineString",
            "coordinates": [[0, 0], [1, 0]],
        })
        self.assertAlmostEqual(distance, 111.195, places=2)

    def test_polyline_sums_segments(self):
        geometry = {"type": "LineString", "coordinates": [[0, 0], [1, 0], [1, 1]]}
        self.assertGreater(geometry_length_km(geometry), 220.0)
        self.assertLess(geometry_length_km(geometry), 223.0)

    def test_multiline_sums_each_part(self):
        geometry = {
            "type": "MultiLineString",
            "coordinates": [[[0, 0], [1, 0]], [[2, 0], [3, 0]]],
        }
        self.assertAlmostEqual(geometry_length_km(geometry), 222.39, places=1)

    def test_requires_provenance(self):
        document = {
            "type": "FeatureCollection",
            "features": [{
                "type": "Feature",
                "properties": {"route_id": "TEST_ROUTE"},
                "geometry": {"type": "LineString", "coordinates": [[0, 0], [1, 0]]},
            }],
        }
        with self.assertRaisesRegex(ValueError, "missing provenance"):
            measure_feature_collection(document)

    def test_rejects_invalid_latitude(self):
        with self.assertRaisesRegex(ValueError, "Out-of-range"):
            geometry_length_km({"type": "LineString", "coordinates": [[0, 91], [1, 91]]})

if __name__ == "__main__":
    unittest.main()
