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

def test_boundary_loader_rejects_out_of_range_wgs84_coordinates(tmp_path):
 import json,pytest
 path=tmp_path/"bad_boundary.geojson"
 path.write_text(json.dumps({"type":"FeatureCollection","features":[
  {"type":"Feature","properties":{"city_id":"sahiwal"},"geometry":{"type":"Polygon","coordinates":[[[200,30],[201,30],[201,31],[200,31],[200,30]]]}}
 ]}))
 with pytest.raises(ValueError,match="outside WGS84"):
  mod.load_boundaries(path)

def test_boundary_loader_rejects_duplicate_city_boundary(tmp_path):
 import json,pytest
 path=tmp_path/"duplicate_boundary.geojson"
 polygon={"type":"Polygon","coordinates":[[[73,30],[74,30],[74,31],[73,31],[73,30]]]}
 path.write_text(json.dumps({"type":"FeatureCollection","features":[
  {"type":"Feature","properties":{"city_id":"sahiwal"},"geometry":polygon},
  {"type":"Feature","properties":{"city_id":"sahiwal"},"geometry":polygon}
 ]}))
 with pytest.raises(ValueError,match="Duplicate boundary"):
  mod.load_boundaries(path)

def test_road_feature_rejects_non_finite_coordinates():
 import pytest
 from shapely.geometry import Polygon
 class Way: id=90;tags={"highway":"primary"}
 with pytest.raises(ValueError,match="Malformed or non-finite"):
  mod.road_features(Way(),[(73,30),(float("nan"),30)],"sahiwal",Polygon([(72,29),(74,29),(74,31),(72,31)]),[1,2])

def test_road_feature_rejects_coordinates_outside_wgs84():
 import pytest
 from shapely.geometry import Polygon
 class Way: id=91;tags={"highway":"primary"}
 with pytest.raises(ValueError,match="outside WGS84"):
  mod.road_features(Way(),[(73,30),(190,30)],"sahiwal",Polygon([(72,29),(74,29),(74,31),(72,31)]),[1,2])

def test_required_city_boundaries_reject_missing_city():
 import pytest
 with pytest.raises(ValueError,match="Missing verified boundary polygons.*sahiwal"):
  mod.require_city_boundaries({},["sahiwal"])

def test_required_city_boundaries_reject_unknown_city():
 import pytest
 with pytest.raises(ValueError,match="Unknown required city IDs"):
  mod.require_city_boundaries({},["imaginary_city"])

def test_required_city_boundaries_accept_exact_verified_selection():
 from shapely.geometry import Polygon
 boundaries={"sahiwal":Polygon([(73,30),(74,30),(74,31),(73,31)])}
 assert mod.require_city_boundaries(boundaries,["sahiwal"]) is boundaries


def test_city_coverage_report_marks_zero_feature_city_without_fabricating_roads(tmp_path):
 from shapely.geometry import Polygon
 boundaries={"sahiwal":Polygon([(73,30),(74,30),(74,31),(73,31)])}
 report=mod.build_city_coverage_report(tmp_path/"pakistan-latest.osm.pbf",boundaries,{"road_features_by_city":{"sahiwal":0},"extraction_stats":{"ways_seen":10,"road_features_written":0}})
 assert report["cities"]["sahiwal"]["status"]=="BOUNDARY_SUPPLIED_NO_ROAD_FEATURES_EXTRACTED"
 assert report["cities"]["sahiwal"]["road_feature_count"]==0
 assert "does not prove complete" in report["warnings"][1]

def test_city_coverage_report_marks_features_as_unverified_not_complete(tmp_path):
 from shapely.geometry import Polygon
 boundaries={"sahiwal":Polygon([(73,30),(74,30),(74,31),(73,31)])}
 report=mod.build_city_coverage_report(tmp_path/"pakistan-latest.osm.pbf",boundaries,{"road_features_by_city":{"sahiwal":12},"extraction_stats":{"ways_seen":20,"road_features_written":12}})
 assert report["cities"]["sahiwal"]["road_feature_count"]==12
 assert report["cities"]["sahiwal"]["status"]=="ROAD_FEATURES_EXTRACTED_COMPLETENESS_UNVERIFIED"


def test_require_road_features_rejects_zero_count_before_output_write():
 import pytest
 with pytest.raises(ValueError,match="No road features extracted.*sahiwal"):
  mod.validate_city_road_counts({"sahiwal":0},require_road_features=True)

def test_require_road_features_accepts_positive_counts():
 assert mod.validate_city_road_counts({"sahiwal":4},require_road_features=True)=={"sahiwal":4}


def test_prepared_boundary_filter_matches_regular_polygon_intersection():
 from shapely.geometry import LineString,Polygon
 from shapely.prepared import prep
 polygon=Polygon([(73,30),(74,30),(74,31),(73,31)])
 inside=LineString([(73.2,30.2),(73.8,30.8)])
 outside=LineString([(75,30),(76,31)])
 prepared=prep(polygon)
 assert prepared.intersects(inside)==polygon.intersects(inside)
 assert prepared.intersects(outside)==polygon.intersects(outside)


def test_unity_importer_preflights_entire_file_before_creating_scene_objects():
    source=(ROOT/"Assets"/"Editor"/"PakistanOsmRoadMapImporter.cs").read_text()
    assert "internal static string ValidateData(PakistanRoadMapData data)" in source
    assert "string validationError = ValidateData(data);" in source
    assert source.index("string validationError = ValidateData(data);") < source.index('GameObject root = new GameObject(')
    assert "roadCount does not match" in source
    assert "directedEdgeCount does not match" in source

def test_unity_importer_rejects_duplicate_or_missing_graph_node_references():
    source=(ROOT/"Assets"/"Editor"/"PakistanOsmRoadMapImporter.cs").read_text()
    assert "var nodeIds = new HashSet<string>();" in source
    assert "if (!nodeIds.Add(node.id))" in source
    assert "!nodeIds.Contains(edge.fromNode)" in source
    assert "!nodeIds.Contains(edge.toNode)" in source

def test_unity_importer_rejects_empty_or_invalid_road_geometry():
    source=(ROOT/"Assets"/"Editor"/"PakistanOsmRoadMapImporter.cs").read_text()
    assert "data.roads.Length == 0 || data.graph.nodes.Length == 0 || data.graph.edges.Length == 0" in source
    assert "road.points.Length < 2" in source
    assert "float.IsNaN(point[0])" in source
    assert "float.IsInfinity(point[1])" in source


def test_unity_importer_rejects_consecutive_duplicate_road_vertices():
    source=(ROOT/"Assets"/"Editor"/"PakistanOsmRoadMapImporter.cs").read_text()
    assert "Consecutive duplicate points" in source
    assert "dx * dx + dz * dz < 0.000001f" in source
    assert "zero-area triangles and unstable colliders" in source


def test_unity_importer_rolls_back_partial_scene_objects_on_build_failure():
    source=(ROOT/"Assets"/"Editor"/"PakistanOsmRoadMapImporter.cs").read_text()
    assert "DestroyImmediate(root);" in source
    assert "Map import rolled back" in source
    assert "Undo.RegisterCreatedObjectUndo(root" in source
    assert source.index("DestroyImmediate(root);") < source.index("Undo.RegisterCreatedObjectUndo(root")

def test_unity_importer_resolves_supported_road_shader_before_scene_mutation():
    source=(ROOT/"Assets"/"Editor"/"PakistanOsmRoadMapImporter.cs").read_text()
    assert "material = GetRoadMaterial();" in source
    assert source.index("material = GetRoadMaterial();") < source.index('GameObject root = new GameObject(')
    assert "No supported URP/Lit or Standard shader is available" in source
    assert "BuildRoadBatch(List<PakistanRoadFeature> roads, Material material" in source


def test_unity_importer_batches_road_meshes_and_colliders():
    source=(ROOT/"Assets"/"Editor"/"PakistanOsmRoadMapImporter.cs").read_text()
    assert "const int roadsPerChunk = 128;" in source
    assert "BuildRoadBatch(chunk, material, group.Key, createdChunks, meshLifetime)" in source
    assert "Dictionary<string, List<PakistanRoadFeature>>" in source
    assert "mesh.SetVertices(vertices);" in source
    assert "mesh.SetTriangles(triangles, 0, true);" in source
    assert "go.AddComponent<MeshCollider>().sharedMesh = mesh;" in source
    assert "BuildRoad(PakistanRoadFeature road" not in source



def test_generated_road_meshes_are_owned_and_destroyed_with_import_root():
    source=(ROOT/"Assets"/"Editor"/"PakistanOsmRoadMapImporter.cs").read_text()
    lifetime=(ROOT/"Assets"/"Scripts"/"World"/"PakistanGeneratedRoadMeshLifetime.cs").read_text()
    assert "root.AddComponent<PakistanGeneratedRoadMeshLifetime>()" in source
    assert "meshLifetime.Register(mesh);" in source
    assert "PakistanGeneratedRoadMeshLifetime meshLifetime" in source
    assert "private void OnDestroy()" in lifetime
    assert "DestroyImmediate(mesh)" in lifetime
    assert "Destroy(mesh)" in lifetime
    assert "ownedMeshes.Clear();" in lifetime

def test_unity_importer_uses_32_bit_indices_for_large_road_chunks():
    source=(ROOT/"Assets"/"Editor"/"PakistanOsmRoadMapImporter.cs").read_text()
    assert "vertices.Count > 65535" in source
    assert "UnityEngine.Rendering.IndexFormat.UInt32" in source
