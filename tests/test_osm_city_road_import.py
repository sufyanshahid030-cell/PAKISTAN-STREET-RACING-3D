import importlib.util,json,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
spec=importlib.util.spec_from_file_location("osm_roads",ROOT/"tools"/"import_osm_city_roads.py")
mod=importlib.util.module_from_spec(spec);sys.modules[spec.name]=mod;spec.loader.exec_module(mod)
def test_city_catalog_and_major_local_road_classes():
 assert len(mod.CITY_IDS)==16 and {"sahiwal","lahore","karachi","islamabad","faisalabad","samundri","murree"}<=mod.CITY_IDS
 assert {"motorway","primary","secondary","tertiary","residential","service","living_street"}<=mod.ROAD_CLASSES
def test_boundary_validation_requires_known_city_polygon(tmp_path):
 p=tmp_path/"b.geojson";p.write_text(json.dumps({"type":"FeatureCollection","features":[{"type":"Feature","properties":{"city_id":"sahiwal"},"geometry":{"type":"Polygon","coordinates":[[[73,30],[73.1,30],[73.1,30.1],[73,30.1],[73,30]]]}}]}))
 assert mod.load_boundaries(p)["sahiwal"].is_valid
def test_empty_boundary_is_rejected(tmp_path):
 p=tmp_path/"empty.geojson";p.write_text('{"type":"FeatureCollection","features":[]}')
 try:mod.load_boundaries(p)
 except ValueError as e:assert "No city boundaries" in str(e)
 else:raise AssertionError("Must not invent fallback city bounds")
def test_road_clipping_preserves_source_way():
 from shapely.geometry import Polygon
 class Way:
  id=123;tags={"highway":"primary","name":"GT Road"}
 features=mod.road_features(Way(),[(-1,.5),(2,.5)],"sahiwal",Polygon([(0,0),(1,0),(1,1),(0,1),(0,0)]))
 assert len(features)==1 and features[0]["properties"]["osm_way_id"]==123
 assert list(features[0]["geometry"]["coordinates"][0])==[0.0,.5]
 assert list(features[0]["geometry"]["coordinates"][-1])==[1.0,.5]
