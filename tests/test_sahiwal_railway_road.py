from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

def read(path):
    return (ROOT / path).read_text(encoding="utf-8")

def test_sahiwal_city_scene_invokes_railway_road_builder():
    source = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    assert "PakistanSahiwalRailwayRoadBuilder.BuildCity(city);" in source

def test_railway_road_builder_is_sahiwal_only_and_rebuild_safe():
    source = read("Assets/Editor/PakistanSahiwalRailwayRoadBuilder.cs")
    assert 'city.id != "sahiwal"' in source
    assert 'GameObject.Find(RootName)' in source
    assert 'Object.DestroyImmediate(old)' in source

def test_railway_road_market_has_six_interactive_businesses():
    source = read("Assets/Editor/PakistanSahiwalRailwayRoadBuilder.cs")
    assert '"Auto Parts Centre", "Tyre and Puncture Shop", "Car Accessories", "General Store", "Tea Hotel", "Workshop"' in source
    assert "AddComponent<RoadsideShop>()" in source
    assert "AddComponent<VehicleWorkshopService>()" in source
    assert "business.Configure(" in source

def test_railway_crossing_and_marked_road_are_generated():
    source = read("Assets/Editor/PakistanSahiwalRailwayRoadBuilder.cs")
    assert "CreateRailCrossing(root.transform, roadZ, roadWidth)" in source
    assert '"Railway Track Rail"' in source
    assert '"Railway Track Sleeper"' in source
    assert '"RAILWAY CROSSING - LOOK BOTH WAYS"' in source
    assert '"Railway Road Centre Dash"' in source