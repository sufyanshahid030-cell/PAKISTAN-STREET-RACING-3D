import importlib.util,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
spec=importlib.util.spec_from_file_location("export_unity_roads",ROOT/"tools"/"export_unity_roads.py")
mod=importlib.util.module_from_spec(spec);sys.modules[spec.name]=mod;spec.loader.exec_module(mod)
def road(points,way,nodeids,layer=0):
 return {"points":points,"osmNodeIds":nodeids,"oneway":"no","osmWayId":str(way),"name":"test","highway":"primary","widthMeters":10,"surface":"asphalt","layer":layer}
def test_shared_osm_node_connects_roads():
 graph=mod._graph([road([[0,0],[10,0]],1,[101,202]),road([[10.02,0],[20,0]],2,[202,303])])
 assert graph["connectedComponentCount"]==1 and len(graph["nodes"])==3
def test_unrelated_osm_nodes_do_not_merge_by_coordinate_snap():
 graph=mod._graph([road([[0,0],[10,0]],1,[1,2]),road([[10.02,0],[20,0]],2,[3,4])])
 assert graph["connectedComponentCount"]==2
def test_grade_separated_crossing_does_not_connect():
 graph=mod._graph([road([[0,0],[10,10]],1,[1,2],0),road([[0,10],[10,0]],2,[3,4],1)])
 assert graph["connectedComponentCount"]==2
def test_missing_node_ids_use_coordinate_fallback():
 graph=mod._graph([road([[0,0],[10,0]],1,[None,None]),road([[10.02,0],[20,0]],2,[None,None])])
 assert graph["connectedComponentCount"]==1
def test_oneway_is_directed():
 graph=mod._graph([dict(road([[0,0],[10,0]],1,[1,2]),oneway="yes")])
 assert graph["directedEdgeCount"]==1
def test_export_keeps_node_identity_and_layers():
 data={"type":"FeatureCollection","features":[{"type":"Feature","properties":{"city_id":"sahiwal","osm_way_id":7,"segment_index":0,"osm_node_ids":[101,102],"highway":"primary","oneway":"yes","layer":"1"},"geometry":{"type":"LineString","coordinates":[[73.1,30.67],[73.101,30.67]]}}]}
 out=mod.export(data,"sahiwal",73.1,30.67)
 assert out["roads"][0]["osmNodeIds"]==[101,102] and out["graph"]["nodes"][0]["id"]=="osm_101_l1"
def test_near_duplicate_coordinate_does_not_shift_osm_node_ids():
 data={"type":"FeatureCollection","features":[{"type":"Feature","properties":{"city_id":"sahiwal","osm_way_id":9,"segment_index":0,"osm_node_ids":[501,999,502],"highway":"primary","oneway":"no","layer":"0"},"geometry":{"type":"LineString","coordinates":[[73.1,30.67],[73.1000001,30.67],[73.101,30.67]]}}]}
 out=mod.export(data,"sahiwal",73.1,30.67)
 road_out=out["roads"][0]
 assert road_out["osmNodeIds"]==[501,502]
 assert [n["id"] for n in out["graph"]["nodes"]]==["osm_501_l0","osm_502_l0"]
def test_export_rejects_non_positive_scale():
 data={"type":"FeatureCollection","features":[]}
 try: mod.export(data,"sahiwal",73.1,30.67,0)
 except ValueError as exc: assert "positive" in str(exc)
 else: raise AssertionError("Non-positive scale must be rejected")

def test_export_rejects_out_of_range_origin():
 data={"type":"FeatureCollection","features":[]}
 try: mod.export(data,"sahiwal",190,30)
 except ValueError as exc: assert "WGS84" in str(exc)
 else: raise AssertionError("Invalid origin must be rejected")

def test_export_rejects_non_finite_origin():
 data={"type":"FeatureCollection","features":[]}
 try: mod.export(data,"sahiwal",float("nan"),30)
 except ValueError as exc: assert "finite" in str(exc)
 else: raise AssertionError("Non-finite origin must be rejected")

def test_export_rejects_non_finite_road_coordinate():
 data={"type":"FeatureCollection","features":[
  {"type":"Feature","properties":{"city_id":"sahiwal","osm_way_id":92,"osm_node_ids":[1,2],"highway":"primary"},"geometry":{"type":"LineString","coordinates":[[73.1,30.67],[float("nan"),30.68]]}}
 ]}
 try: mod.export(data,"sahiwal",73.1,30.67)
 except ValueError as exc: assert "Non-finite coordinate" in str(exc)
 else: raise AssertionError("Non-finite road coordinate must be rejected")


def test_graph_edges_include_precomputed_metric_lengths():
 graph=mod._graph([road([[0,0],[3,4]],1,[101,102])])
 assert graph["edges"][0]["lengthMeters"]==5.0


def test_reverse_oneway_creates_only_reverse_directed_edge():
 graph=mod._graph([dict(road([[0,0],[10,0]],71,[710,720]),oneway="-1")])
 assert graph["directedEdgeCount"]==1
 assert graph["edges"][0]["fromNode"]=="osm_720_l0"
 assert graph["edges"][0]["toNode"]=="osm_710_l0"

def test_export_graph_edge_counts_match_actual_directed_edges():
 data={"type":"FeatureCollection","features":[
  {"type":"Feature","properties":{"city_id":"sahiwal","osm_way_id":72,"osm_node_ids":[721,722],"highway":"primary","oneway":"no"},"geometry":{"type":"LineString","coordinates":[[73.1,30.67],[73.101,30.67]]}}
 ]}
 out=mod.export(data,"sahiwal",73.1,30.67)
 assert out["graph"]["directedEdgeCount"]==len(out["graph"]["edges"])==2
 assert out["graph"]["connectedComponentCount"]==1


def test_ambiguous_time_dependent_oneway_is_rejected_not_made_bidirectional():
 import pytest
 with pytest.raises(ValueError,match="refusing to invent bidirectional routing"):
  mod._graph([dict(road([[0,0],[10,0]],73,[731,732]),oneway="reversible")])

def test_false_and_zero_oneway_values_remain_bidirectional():
 for value in ("no","false","0",""):
  graph=mod._graph([dict(road([[0,0],[10,0]],74,[741,742]),oneway=value)])
  assert graph["directedEdgeCount"]==2
