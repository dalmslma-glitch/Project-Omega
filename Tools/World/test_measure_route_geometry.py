import unittest

from MeasureRouteGeometry import geometry_length_km, measure_feature_collection


def sourced_feature(geometry=None, route_id="TEST_ROUTE"):
    return {
        "type": "Feature",
        "properties": {
            "route_id": route_id, "source_id": "SRC_01", "provider": "Open data provider",
            "dataset": "Licensed route sample", "license": "ODbL-1.0",
            "attribution": "Provider attribution", "source_date": "2026-12-01",
            "source_url": "https://data.example.org/routes"
        },
        "geometry": geometry or {"type": "LineString", "coordinates": [[0, 0], [1, 0]]}
    }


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
        feature = sourced_feature()
        del feature["properties"]["license"]
        with self.assertRaisesRegex(ValueError, "missing provenance"):
            measure_feature_collection({"type": "FeatureCollection", "features": [feature]})

    def test_rejects_invalid_latitude(self):
        with self.assertRaisesRegex(ValueError, "Out-of-range"):
            geometry_length_km({"type": "LineString", "coordinates": [[0, 91], [1, 91]]})

    def test_rejects_nan_and_boolean_coordinates(self):
        for coordinates in ([[0, float("nan")], [1, 0]], [[False, 0], [1, 0]]):
            with self.subTest(coordinates=coordinates):
                with self.assertRaisesRegex(ValueError, "finite numeric"):
                    geometry_length_km({"type": "LineString", "coordinates": coordinates})

    def test_rejects_invalid_source_date(self):
        feature = sourced_feature()
        feature["properties"]["source_date"] = "last year"
        with self.assertRaisesRegex(ValueError, "source_date"):
            measure_feature_collection({"type": "FeatureCollection", "features": [feature]})

    def test_rejects_non_http_source_url(self):
        feature = sourced_feature()
        feature["properties"]["source_url"] = "not-a-url"
        with self.assertRaisesRegex(ValueError, "source_url"):
            measure_feature_collection({"type": "FeatureCollection", "features": [feature]})

    def test_rejects_duplicate_route_ids(self):
        with self.assertRaisesRegex(ValueError, "Duplicate route"):
            measure_feature_collection({"type": "FeatureCollection", "features": [sourced_feature(), sourced_feature()]})

    def test_requires_feature_properties_object(self):
        feature = sourced_feature()
        feature["properties"] = []
        with self.assertRaisesRegex(ValueError, "properties"):
            measure_feature_collection({"type": "FeatureCollection", "features": [feature]})


if __name__ == "__main__":
    unittest.main()
