from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

def read(path):
    return (ROOT / path).read_text(encoding="utf-8")

def test_market_access_builder_is_wired_into_city_generation():
    source = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    assert "PakistanSahiwalMarketAccessBuilder.BuildCity(city);" in source

def test_market_access_is_sahiwal_only_and_rebuild_safe():
    source = read("Assets/Editor/PakistanSahiwalMarketAccessBuilder.cs")
    assert 'city.id != "sahiwal"' in source
    assert 'GameObject.Find(RootName)' in source
    assert 'Object.DestroyImmediate(old)' in source

def test_two_access_roads_connect_railway_market_and_arterial():
    source = read("Assets/Editor/PakistanSahiwalMarketAccessBuilder.cs")
    assert 'float[] xPositions = { -72f, 72f };' in source
    assert 'Railway Market Access Road ' in source
    assert 'float arterialZ = 0f;' in source
    assert 'float marketZ = -city.worldSize * 0.105f;' in source
    assert 'Mathf.Abs(marketZ - arterialZ) + 8f' in source

def test_crossings_signage_and_parking_are_generated():
    source = read("Assets/Editor/PakistanSahiwalMarketAccessBuilder.cs")
    assert 'BuildCrossing(root.transform, x, arterialZ' in source
    assert 'BuildCrossing(root.transform, x, marketZ' in source
    assert 'Zebra Crossing Stripe' in source
    assert 'new Vector3(8.2f, 0.025f, 0.42f)' in source
    assert 'BuildDirectionSign(root.transform' in source
    assert 'BuildParkingBays(root.transform, marketZ)' in source
    assert 'Railway Road Parking Bay' in source
