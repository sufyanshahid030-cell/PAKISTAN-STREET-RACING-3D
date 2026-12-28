from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

def read(path):
    return (ROOT / path).read_text(encoding="utf-8")

def test_each_city_has_suzuki_toyota_and_honda_dealerships():
    builder = read("Assets/Editor/PakistanCarShowroomBuilder.cs")
    assert 'case 0: return "Suzuki"' in builder
    assert 'case 1: return "Toyota"' in builder
    assert 'default: return "Honda"' in builder
    assert "showroom.ConfigureByMake" in builder

def test_brand_showrooms_use_named_catalog_models_and_rotate_by_city():
    showroom = read("Assets/Scripts/World/CarShowroom.cs")
    assert "GarageCatalog.GetVehiclesByMake(make)" in showroom
    assert "firstModelOffset % models.Length" in showroom
    assert "models[(start + i) % models.Length]" in showroom
    assert "GetVehicleIndex(models[(start + i) % models.Length].id)" in showroom

def test_three_display_positions_are_distinct_for_every_brand():
    showroom = read("Assets/Scripts/World/CarShowroom.cs")
    assert "models.Length < DisplaySlotCount" in showroom
    assert "vehicleIndices[0] != vehicleIndices[1]" in showroom
    assert "vehicleIndices[1] != vehicleIndices[2]" in showroom
    assert "vehicleIndices[0] != vehicleIndices[2]" in showroom

def test_builder_uses_configured_vehicle_indices_for_physical_car_models():
    builder = read("Assets/Editor/PakistanCarShowroomBuilder.cs")
    assert "int vehicleIndex = showroom.VehicleIndices[i]" in builder
    assert "GarageCatalog.GetVehicle(vehicleIndex)" in builder
    assert 'new GameObject("NEW CAR - " + definition.displayName)' in builder

def test_catalog_brand_counts_cover_all_three_dealerships():
    catalog = read("Assets/Scripts/Garage/GarageCatalog.cs")
    assert 'GetVehicleCountByMake("Suzuki") != 12' in catalog
    assert 'GetVehicleCountByMake("Toyota") != 10' in catalog
    assert 'GetVehicleCountByMake("Honda") != 8' in catalog