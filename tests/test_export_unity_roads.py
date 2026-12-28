import importlib.util, sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
SPEC=importlib.util.spec_from_file_location("export_unity_roads",ROOT/"tools"/"export_unity_roads.py")
MOD=importlib.util.module_from_spec(SPEC); sys.modules[SPEC.name]=MOD; SPEC.loader.exec_module(MOD)
def test_exports_city_geometry_and_directed_intersection_graph():
    data={"type":"FeatureCollection","features":[
      {"type":"Feature","properties":{"city_id":"sahiwal","osm_way_id":7,"highway":"primary","name":"Railway Road","oneway":"yes"},"geometry":{"type":"LineString","coordinates":[[73.1,30.67],[73.101,30.67],[73.102,30.67]]}},
      {"type":"Feature","properties":{"city_id":"sahiwal","osm_way_id":8,"highway":"residential","oneway":"no"},"geometry":{"type":"LineString","coordinates":[[73.101,30.669],[73.101,30.67],[73.101,30.671]]}},
      {"type":"Feature","properties":{"city_id":"lahore","osm_way_id":9,"highway":"primary"},"geometry":{"type":"LineString","coordinates":[[73.1,30.67],[73.2,30.67]]}}]}
    out=MOD.export(data,"sahiwal",73.1,30.67)
    assert out["schemaVersion"]==2 and out["roadCount"]==2
    graph=out["graph"]; assert len(graph["nodes"])==5
    assert graph["directedEdgeCount"]==6
    assert graph["connectedComponentCount"]==1
    one_way=[e for e in graph["edges"] if e["osmWayId"]=="7"]
    assert len(one_way)==2 and all(e["from"]=="n_"+e["fromNode"][2:] for e in one_way)
    assert not any(e["fromNode"]==one_way[0]["toNode"] and e["toNode"]==one_way[0]["fromNode"] for e in one_way)
def test_reverse_oneway_and_disconnected_components():
    roads=[{"osmWayId":"1","name":"","highway":"residential","widthMeters":5,"oneway":"-1","surface":"","points":[[0,0],[10,0]]},{"osmWayId":"2","name":"","highway":"service","widthMeters":3.5,"oneway":"no","surface":"","points":[[100,0],[110,0]]}]
    graph=MOD._graph(roads)
    assert graph["directedEdgeCount"]==3 and graph["connectedComponentCount"]==2
    assert any(e["fromNode"]=="n_10.0_0.0" and e["toNode"]=="n_0.0_0.0" for e in graph["edges"])
