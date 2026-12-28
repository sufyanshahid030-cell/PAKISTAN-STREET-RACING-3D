import importlib.util
import json
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[1]
SPEC = importlib.util.spec_from_file_location("audit_roads", ROOT / "tools" / "audit_osm_city_roads.py")
MODULE = importlib.util.module_from_spec(SPEC)
sys.modules[SPEC.name] = MODULE
SPEC.loader.exec_module(MODULE)

def test_audit_reports_named_unnamed_classes_and_length(tmp_path):
    path = tmp_path / "roads.geojson"
    path.write_text(json.dumps({"type":"FeatureCollection","features":[
        {"type":"Feature","properties":{"city_id":"sahiwal","osm_way_id":12,"name":"Railway Road","highway":"primary","oneway":"yes"},"geometry":{"type":"LineString","coordinates":[[73.0,30.0],[73.01,30.0]]}},
        {"type":"Feature","properties":{"city_id":"sahiwal","osm_way_id":13,"highway":"residential"},"geometry":{"type":"LineString","coordinates":[[73.01,30.0],[73.02,30.0]]}}
    ]}))
    report = MODULE.audit(path)["cities"]["sahiwal"]
    assert report["features"] == 2
    assert report["named"] == 1 and report["unnamed"] == 1
    assert report["road_classes"] == {"primary": 1, "residential": 1}
    assert report["oneway_yes"] == 1
    assert report["length_km_approx"] > 1.0

def test_empty_dataset_does_not_claim_city_coverage(tmp_path):
    path = tmp_path / "empty.geojson"
    path.write_text('{"type":"FeatureCollection","features":[]}')
    report = MODULE.audit(path)
    assert report["expected_city_coverage"]["status"] == "NO_EXPECTED_CITY_ROADS_IMPORTED"
    assert report["cities"]["sahiwal"]["coverage_status"] == "NOT_IMPORTED"

def test_endpoint_components_use_osm_node_identity(tmp_path):
    path = tmp_path / "components.geojson"
    path.write_text(json.dumps({"type":"FeatureCollection","features":[
        {"type":"Feature","properties":{"city_id":"sahiwal","osm_way_id":1,"layer":"0","osm_node_ids":[10,11]},"geometry":{"type":"LineString","coordinates":[[73.0,30.0],[73.01,30.0]]}},
        {"type":"Feature","properties":{"city_id":"sahiwal","osm_way_id":2,"layer":"0","osm_node_ids":[11,12]},"geometry":{"type":"LineString","coordinates":[[73.01,30.0],[73.02,30.0]]}},
        {"type":"Feature","properties":{"city_id":"sahiwal","osm_way_id":3,"layer":"0","osm_node_ids":[20,21]},"geometry":{"type":"LineString","coordinates":[[73.01,30.0],[73.03,30.0]]}}
    ]}))
    report = MODULE.audit(path)["cities"]["sahiwal"]
    assert report["endpoint_connected_components"] == 2
    assert report["largest_endpoint_component_road_features"] == 2

def test_same_coordinate_with_distinct_osm_nodes_is_not_joined(tmp_path):
    path = tmp_path / "separate_nodes.geojson"
    path.write_text(json.dumps({"type":"FeatureCollection","features":[
        {"type":"Feature","properties":{"city_id":"sahiwal","osm_way_id":1,"osm_node_ids":[1,2]},"geometry":{"type":"LineString","coordinates":[[73.0,30.0],[73.01,30.0]]}},
        {"type":"Feature","properties":{"city_id":"sahiwal","osm_way_id":2,"osm_node_ids":[3,4]},"geometry":{"type":"LineString","coordinates":[[73.01,30.0],[73.02,30.0]]}}
    ]}))
    report = MODULE.audit(path)["cities"]["sahiwal"]
    assert report["endpoint_connected_components"] == 2

def test_non_finite_coordinates_are_rejected(tmp_path):
    path = tmp_path / "bad.geojson"
    path.write_text(json.dumps({"type":"FeatureCollection","features":[
        {"type":"Feature","properties":{"city_id":"sahiwal"},"geometry":{"type":"LineString","coordinates":[[73.0,30.0],[float("nan"),30.0]]}}
    ]}))
    import pytest
    with pytest.raises(ValueError, match="Non-finite"):
        MODULE.audit(path)

def test_bridge_layer_does_not_join_at_same_osm_node(tmp_path):
    path = tmp_path / "grade_separated.geojson"
    path.write_text(json.dumps({"type":"FeatureCollection","features":[
        {"type":"Feature","properties":{"city_id":"sahiwal","osm_way_id":1,"osm_node_ids":[1,99]},"geometry":{"type":"LineString","coordinates":[[73.0,30.0],[73.01,30.0]]}},
        {"type":"Feature","properties":{"city_id":"sahiwal","osm_way_id":2,"bridge":"yes","osm_node_ids":[99,2]},"geometry":{"type":"LineString","coordinates":[[73.01,30.0],[73.02,30.0]]}}
    ]}))
    report = MODULE.audit(path)["cities"]["sahiwal"]
    assert report["endpoint_connected_components"] == 2

def test_expected_city_report_marks_absent_cities_not_imported(tmp_path):
    path = tmp_path / "partial.geojson"
    path.write_text(json.dumps({"type":"FeatureCollection","features":[
        {"type":"Feature","properties":{"city_id":"sahiwal","osm_way_id":1},"geometry":{"type":"LineString","coordinates":[[73.0,30.0],[73.01,30.0]]}}
    ]}))
    report = MODULE.audit(path, expected_cities=("sahiwal", "lahore", "faisalabad"))
    coverage = report["expected_city_coverage"]
    assert coverage["status"] == "PARTIAL_CITY_ROAD_DATA"
    assert coverage["missing_city_ids"] == ["faisalabad", "lahore"]
    assert report["cities"]["lahore"]["coverage_status"] == "NOT_IMPORTED"
    assert report["cities"]["sahiwal"]["coverage_status"] == "ROAD_FEATURES_PRESENT_NOT_COMPLETENESS_VERIFIED"

def test_empty_dataset_marks_all_expected_cities_not_imported(tmp_path):
    path = tmp_path / "empty_expected.geojson"
    path.write_text('{"type":"FeatureCollection","features":[]}')
    report = MODULE.audit(path, expected_cities=("sahiwal", "lahore"))
    assert report["expected_city_coverage"]["status"] == "NO_EXPECTED_CITY_ROADS_IMPORTED"
    assert report["cities"]["sahiwal"]["coverage_status"] == "NOT_IMPORTED"

def test_out_of_range_geographic_coordinates_are_rejected(tmp_path):
    path = tmp_path / "out_of_range.geojson"
    path.write_text(json.dumps({"type":"FeatureCollection","features":[
        {"type":"Feature","properties":{"city_id":"sahiwal"},"geometry":{"type":"LineString","coordinates":[[73.0,30.0],[190.0,30.0]]}}
    ]}))
    import pytest
    with pytest.raises(ValueError, match="outside WGS84"):
        MODULE.audit(path)
