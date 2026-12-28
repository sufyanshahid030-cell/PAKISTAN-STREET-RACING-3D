import importlib.util,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
spec=importlib.util.spec_from_file_location("osm_roads",ROOT/"tools"/"import_osm_city_roads.py")
mod=importlib.util.module_from_spec(spec);sys.modules[spec.name]=mod;spec.loader.exec_module(mod)
def test_clipping_preserves_original_osm_node_identity():
 from shapely.geometry import Polygon
 class Way: id=88;tags={"highway":"primary","name":"Railway Road"}
 features=mod.road_features(Way(),[(-1,.5),(.5,.5),(2,.5)],"sahiwal",Polygon([(0,0),(1,0),(1,1),(0,1),(0,0)]),[11,22,33])
 assert features[0]["properties"]["osm_node_ids"]==[None,22,None]
def test_invalid_node_location_is_not_silently_filtered():
 import inspect
 assert "any(not n.location.valid() for n in nodes)" in inspect.getsource(mod.extract)
def test_consecutive_duplicate_coordinates_are_collapsed_without_shifting_later_ids():
 from shapely.geometry import Polygon
 class Way: id=89;tags={"highway":"primary","name":"Duplicate junction test"}
 features=mod.road_features(Way(),[(-1,.5),(.25,.5),(.25,.5),(2,.5)],"sahiwal",Polygon([(0,0),(1,0),(1,1),(0,1),(0,0)]),[11,22,23,33])
 # GEOS removes the zero-length repeated vertex during intersection; the
 # retained first source ID stays aligned and clipped endpoints remain null.
 assert features[0]["properties"]["osm_node_ids"]==[None,22,None]
