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
    assert MODULE.audit(path)["cities"] == {}
