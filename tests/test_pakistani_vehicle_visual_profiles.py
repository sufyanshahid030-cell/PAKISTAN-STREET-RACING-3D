from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def test_pakistani_vehicle_visuals_have_named_body_profiles():
    source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
    for token in (
        'Has(name, "Wagon R", "Bolan", "N-Box")',
        'Has(name, "Mehran", "Alto", "Khyber", "Passo")',
        'Has(name, "Corolla", "Civic", "Accord", "City Aspire", "Yaris")',
        "bool tallHatch",
        "bool compactHatch",
        "bool longSedan",
        "float cabinHeight",
        "float cabinLength",
    ):
        assert token in source


def test_vehicle_profiles_preserve_pickup_suv_and_shared_rendering_paths():
    source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
    assert 'Has(name, "Ravi Pickup", "Hilux Revo")' in source
    assert 'Has(name, "Fortuner", "Land Cruiser", "Prado", "Vezel", "BR-V", "Jimny", "Vitara")' in source
    assert "CreateInteriorDetails(width, length, cabinZ, cabinLength, cabinHeight)" in source
    assert "ApplyDefinition(VehicleDefinition definition, Color paint)" in source
