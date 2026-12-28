from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

def read(path):
    return (ROOT / path).read_text(encoding="utf-8")

def test_sahiwal_builder_is_called_from_city_generation():
    source = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    assert "PakistanSahiwalVillageRoadBuilder.BuildCity(city);" in source

def test_89_6r_feeder_builder_is_sahiwal_only_and_rebuild_safe():
    source = read("Assets/Editor/PakistanSahiwalVillageRoadBuilder.cs")
    assert 'city.id != "sahiwal"' in source
    assert 'GameObject.Find(RootName)' in source
    assert 'Object.DestroyImmediate(old)' in source
    assert '"89/6.R Feeder Road"' in source
    assert 'label.text = village + "  ->";' in source

def test_village_environment_includes_farms_drain_and_frontage():
    source = read("Assets/Editor/PakistanSahiwalVillageRoadBuilder.cs")
    assert "BuildFarmPlots(root.transform, start, end)" in source
    assert '"89/6.R Agricultural Field "' in source
    assert '"Village Irrigation Drain"' in source
    assert '"89/6.R Village House "' in source
    assert '"Village Direction Sign - "' in source