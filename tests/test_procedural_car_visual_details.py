from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def test_procedural_car_models_include_detailed_exterior_lighting():
    source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
    for part in (
        "Side Mirror Mount",
        "Mirror Indicator",
        "Front Fender Side Indicator",
        "Headlamp Inner LED",
        "Rear Reflector",
    ):
        assert part in source


def test_each_procedural_wheel_has_brake_disc_and_caliper_detail():
    source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
    assert 'CreatePart("Ventilated Brake Disc"' in source
    assert 'CreatePart("Sport Brake Caliper"' in source
    assert 'wheelFinishParts.Add(CreatePart("Wheel Hub"' in source
    assert "float outward = Mathf.Sign(position.x);" in source


def test_car_detail_meshes_are_created_without_extra_colliders():
    source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
    assert "private Renderer CreatePart(" in source
    method = source[source.index("private Renderer CreatePart("):]
    assert "DestroyObject(collider);" in method
