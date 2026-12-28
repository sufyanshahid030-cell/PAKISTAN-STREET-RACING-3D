import importlib.util
import json
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[1]
SPEC = importlib.util.spec_from_file_location("osm_roads", ROOT / "tools" / "import_osm_city_roads.py")
MODULE = importlib.util.module_from_spec(SPEC)
sys.modules[SPEC.name] = MODULE
SPEC.loader.exec_module(MODULE)

def test_catalog_contains_all_sixteen_cities():
    assert len(MODULE.CITY_IDS) == 16
    assert {"sahiwal", "lahore", "karachi", "islamabad", "faisalabad", "samundri", "murree"} <= MODULE.CITY_IDS

def test_road_classes_include_local_and_major_roads():
    assert {"motorway", "primary", "secondary", "tertiary", "residential", "service", "living_street"} <= MODULE.ROAD_CLASSES

def test_geojson_boundaries_require_real_city_ids_and_valid_polygons(tmp_path):
    path = tmp_path / "boundaries.geojson"
    path.write_text(json.dumps({"type":"FeatureCollection","features":[{"type":"Feature","properties":{"city_id":"sahiwal"},"geometry":{"type":"Polygon","coordinates":[[[73.0,30.0],[73.1,30.0],[73.1,30.1],[73.0,30.1],[73.0,30.0]]]}}]}))
    boundaries = MODULE.load_boundaries(path)
    assert "sahiwal" in boundaries
    assert boundaries["sahiwal"].is_valid

def test_empty_or_unknown_boundary_data_is_rejected(tmp_path):
    path = tmp_path / "empty.geojson"
    path.write_text('{"type":"FeatureCollection","features":[]}')
    try:
        MODULE.load_boundaries(path)
    except ValueError as exc:
        assert "No city boundaries" in str(exc)
    else:
        raise AssertionError("Empty boundaries must never trigger invented fallback geometry")
