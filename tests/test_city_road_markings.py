from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

def read(path):
    return (ROOT / path).read_text(encoding="utf-8")

def test_all_primary_and_district_arterials_use_road_markings():
    source = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    assert source.count("CreateMarkedRoad(") >= 5
    assert '"Primary North South Arterial"' in source
    assert '"Primary East West Arterial"' in source
    assert '"North South District Road "' in source
    assert '"East West District Road "' in source

def test_marked_road_builder_adds_centre_and_two_edge_stripes():
    source = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    assert '" - Yellow Centre Line"' in source
    assert '" - Left Edge Line"' in source
    assert '" - Right Edge Line"' in source
    assert "CreateRoadStripe" in source

def test_road_stripes_do_not_add_physics_colliders():
    source = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    stripe = source.split("private static void CreateRoadStripe", 1)[1].split("private static void CreateRoad(", 1)[0]
    assert "Object.DestroyImmediate(collider)" in stripe
    assert "SetColor(stripe, color)" in stripe