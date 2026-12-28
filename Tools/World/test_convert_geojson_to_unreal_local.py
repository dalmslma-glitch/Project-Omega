import unittest
from ConvertGeoJSONToUnrealLocal import convert, position, project

class ConversionTests(unittest.TestCase):
 def test_origin_zero(self): self.assertEqual(project(36.3,33.5,36.3,33.5),(0.0,0.0))
 def test_east_positive_x(self): self.assertGreater(project(36.31,33.5,36.3,33.5)[0],0)
 def test_north_positive_y(self): self.assertGreater(project(36.3,33.51,36.3,33.5)[1],0)
 def test_cm_and_elevation(self): self.assertEqual(position([36.3,33.5,12.5],36.3,33.5),[0.0,0.0,1250.0])
 def test_missing_z_zero(self): self.assertEqual(position([36.3,33.5],36.3,33.5),[0.0,0.0,0.0])
 def test_polygon_nesting(self):
  f={"type":"Feature","id":"p","properties":{"feature_id":"p"},"geometry":{"type":"Polygon","coordinates":[[[36.3,33.5],[36.31,33.5],[36.31,33.51],[36.3,33.5]]]}}
  out=convert({"type":"FeatureCollection","features":[f]},36.3,33.5)
  self.assertEqual(len(out["features"][0]["geometry"]["coordinates"][0]),4)
 def test_invalid_origin(self):
  with self.assertRaisesRegex(ValueError,"Invalid WGS84"):project(36,33,200,33)
 def test_antipode(self):
  with self.assertRaisesRegex(ValueError,"antipode"):project(180,0,0,0)
 def test_duplicate_ids(self):
  f={"type":"Feature","id":"x","properties":{"feature_id":"x"},"geometry":{"type":"Point","coordinates":[36,33]}}
  with self.assertRaisesRegex(ValueError,"duplicate"):convert({"type":"FeatureCollection","features":[f,f]},36,33)
 def test_nan_elevation(self):
  with self.assertRaisesRegex(ValueError,"Elevation"):position([36,33,float("nan")],36,33)

if __name__=="__main__":unittest.main()
