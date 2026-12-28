import importlib.util,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
spec=importlib.util.spec_from_file_location("export_unity_roads",ROOT/"tools"/"export_unity_roads.py")
mod=importlib.util.module_from_spec(spec);sys.modules[spec.name]=mod;spec.loader.exec_module(mod)
def road(points,way,layer=0,oneway="no"):
 return {"points":points,"oneway":oneway,"osmWayId":str(way),"name":"test","highway":"primary","widthMeters":10,"surface":"asphalt","layer":layer}
def test_grade_separated_crossing_does_not_connect():
 graph=mod._graph([road([[0,0],[10,10]],1,0),road([[0,10],[10,0]],2,1)])
 assert graph["connectedComponentCount"]==2
 assert len(graph["nodes"])==4
def test_same_layer_shared_junction_connects():
 graph=mod._graph([road([[0,0],[10,10]],1),road([[0,10],[10,0]],2)])
 assert graph["connectedComponentCount"]==1
def test_oneway_edges_and_reverse_oneway():
 a=mod._graph([road([[0,0],[10,0]],1,0,"yes")])
 b=mod._graph([road([[0,0],[10,0]],2,0,"-1")])
 assert a["directedEdgeCount"]==1 and a["edges"][0]["fromNode"].startswith("n_0.0")
 assert b["edges"][0]["fromNode"].startswith("n_10.0")
def test_components_are_weak_components_even_for_one_way():
 graph=mod._graph([road([[0,0],[10,0]],1,0,"yes"),road([[10,0],[20,0]],2,0,"yes")])
 assert graph["connectedComponentCount"]==1
def test_export_retains_clipped_segments_and_layer():
 data={"type":"FeatureCollection","features":[{"type":"Feature","properties":{"city_id":"sahiwal","osm_way_id":7,"segment_index":0,"highway":"primary","oneway":"yes","layer":"1","bridge":"yes"},"geometry":{"type":"LineString","coordinates":[[73.1,30.67],[73.101,30.67]]}}]}
 out=mod.export(data,"sahiwal",73.1,30.67)
 assert out["schemaVersion"]==3 and out["roads"][0]["layer"]==1
 assert out["graph"]["nodes"][0]["layer"]==1
