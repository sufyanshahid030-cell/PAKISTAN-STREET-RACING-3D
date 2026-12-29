import importlib.util,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
spec=importlib.util.spec_from_file_location("road_graph_audit",ROOT/"tools"/"audit_road_graph.py")
auditmod=importlib.util.module_from_spec(spec);sys.modules[spec.name]=auditmod;spec.loader.exec_module(auditmod)
def sample():
 return {"cityId":"sahiwal","graph":{"nodes":[{"id":"a","x":0,"z":0},{"id":"b","x":3,"z":4},{"id":"c","x":9,"z":4}],"edges":[{"fromNode":"a","toNode":"b","osmWayId":"1"},{"fromNode":"b","toNode":"c","osmWayId":"2"}],"directedEdgeCount":2,"connectedComponentCount":1}}
def test_valid_graph_and_route_distance():
 d=sample();r=auditmod.audit(d);assert r["valid"] and r["componentCount"]==1
 route=auditmod.shortest_path(d,"a","c");assert route["reachable"] and route["nodePath"]==["a","b","c"] and route["distanceMeters"]==11
def test_one_way_direction_is_respected():
 d=sample();assert auditmod.shortest_path(d,"c","a")["reachable"] is False
def test_missing_endpoint_and_bad_edge_count_fail():
 d=sample();d["graph"]["edges"][0]["toNode"]="missing";d["graph"]["directedEdgeCount"]=99
 r=auditmod.audit(d);assert not r["valid"] and any("missing endpoint" in e for e in r["errors"])
def test_disconnected_graph_is_reported():
 d=sample();d["graph"]["edges"]=d["graph"]["edges"][:1];d["graph"]["directedEdgeCount"]=1
 r=auditmod.audit(d);assert r["componentCount"]==2 and r["warnings"]


def test_audit_rejects_invalid_edge_length():
 d=sample();d["graph"]["edges"][0]["lengthMeters"]=-1
 result=auditmod.audit(d)
 assert not result["valid"] and any("invalid lengthMeters" in e for e in result["errors"])

def test_shortest_path_uses_precomputed_edge_lengths():
 d=sample();d["graph"]["edges"][0]["lengthMeters"]=8;d["graph"]["edges"][1]["lengthMeters"]=9
 result=auditmod.shortest_path(d,"a","c")
 assert result["distanceMeters"]==17


def test_unity_runtime_uses_exported_metric_edge_cost_and_adjacency():
 source=(ROOT/"Assets"/"Scripts"/"World"/"PakistanImportedRoadGraph.cs").read_text()
 assert "public float lengthMeters" in source
 assert "builtAdjacency[from].Add" in source
 assert "foreach (KeyValuePair<int, float> nextEdge in adjacency[current.Node])" in source
 assert "float candidate = current.Cost + nextEdge.Value" in source


def test_unity_runtime_uses_heap_based_dijkstra_for_large_city_graphs():
 source=(ROOT/"Assets"/"Scripts"/"World"/"PakistanImportedRoadGraph.cs").read_text()
 assert "private sealed class MinHeap" in source
 assert "frontier.Push(start, 0f)" in source
 assert "HeapEntry current = frontier.Pop()" in source
 assert "if (current.Cost > costs[current.Node]) continue" in source


def test_unity_runtime_rejects_missing_edge_endpoint_ids_before_dictionary_lookup():
 source=(ROOT/"Assets"/"Scripts"/"World"/"PakistanImportedRoadGraph.cs").read_text()
 assert "string.IsNullOrWhiteSpace(edge.fromNode)" in source
 assert "string.IsNullOrWhiteSpace(edge.toNode)" in source


def test_unity_runtime_caches_validated_adjacency_between_route_queries():
    source=(ROOT/"Assets"/"Scripts"/"World"/"PakistanImportedRoadGraph.cs").read_text()
    assert "private bool cacheBuilt;" in source
    assert "private bool cacheValid;" in source
    assert "private bool EnsureGraphCache()" in source
    assert "if (cacheBuilt) return cacheValid;" in source
    assert "nodeIndices = indices;" in source
    assert "adjacency = builtAdjacency;" in source
    assert "if (string.IsNullOrEmpty(startId) || string.IsNullOrEmpty(endId) || !EnsureGraphCache()) return false;" in source
    assert "foreach (KeyValuePair<int, float> nextEdge in adjacency[current.Node])" in source

def test_unity_runtime_invalidates_cached_graph_when_reinitialized():
    source=(ROOT/"Assets"/"Scripts"/"World"/"PakistanImportedRoadGraph.cs").read_text()
    initialize=source[source.index("public void Initialize("):source.index("private bool EnsureGraphCache()")]
    assert "nodeIndices = null;" in initialize
    assert "adjacency = null;" in initialize
    assert "cacheBuilt = false;" in initialize
    assert "cacheValid = false;" in initialize

def test_unity_runtime_rejects_empty_graph_before_cache_creation():
    source=(ROOT/"Assets"/"Scripts"/"World"/"PakistanImportedRoadGraph.cs").read_text()
    assert "graph.nodes.Length == 0 || graph.edges.Length == 0" in source
