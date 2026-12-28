from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

def read(path):
    return (ROOT / path).read_text(encoding="utf-8")

def test_world_builder_menu_matches_sixteen_city_catalog():
    source = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    assert 'Generate All 16 Pakistan Cities' in source
    assert 'Generate All 9 Pakistan Cities' not in source

def test_every_district_receives_a_named_roadside_sign():
    source = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    assert "CreateDistrictSign(city, d, centre, cell)" in source
    assert '"Roadside Sign - " + objectName' in source
    assert "city.districts[index]" in source

def test_landmarks_receive_named_signs_and_readable_text_meshes():
    source = read("Assets/Editor/PakistanCityWorldBuilder.cs")
    assert "CreateWorldSign(city.landmarks[i]" in source
    assert 'AddComponent<TextMesh>()' in source
    assert "label.text = text.ToUpperInvariant()" in source
    assert "label.alignment = TextAlignment.Center" in source