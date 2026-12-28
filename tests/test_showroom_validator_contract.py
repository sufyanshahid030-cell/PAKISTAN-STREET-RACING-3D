from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

def test_source_validator_accepts_brand_specific_showroom_builder():
    validator = (ROOT / "tools/validate_source.py").read_text(encoding="utf-8")
    showroom_section = validator.split("showroom_builder_path", 1)[1].split("if showroom_path.is_file()", 1)[0]
    assert '"showroom.ConfigureByMake"' in showroom_section
    assert '"showroom.VehicleIndices[i]"' in showroom_section
    assert '"CarShowroom.VehicleIndexForSlot"' not in showroom_section

def test_brand_specific_builder_keeps_three_city_dealerships_and_display_cars():
    builder = (ROOT / "Assets/Editor/PakistanCarShowroomBuilder.cs").read_text(encoding="utf-8")
    assert "ShowroomsPerCity = 3" in builder
    assert "CarsPerShowroom = 3" in builder
    assert "showroom.ConfigureByMake" in builder
    assert "showroom.VehicleIndices[i]" in builder
    assert 'new GameObject("NEW CAR - " + definition.displayName)' in builder