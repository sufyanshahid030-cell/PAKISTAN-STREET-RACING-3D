from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

def read(path):
    return (ROOT / path).read_text(encoding="utf-8")

def test_display_label_binds_to_showroom_slot_and_refreshes_live_status():
    source = read("Assets/Scripts/World/CarShowroomDisplayLabel.cs")
    assert "CarShowroom showroom" in source
    assert "TextMesh textMesh" in source
    assert "showroom.TryGetVehicle(slot, out VehicleDefinition vehicle)" in source
    assert "showroom.GetSlotStatus(slot, garage)" in source
    assert "InvokeRepeating(nameof(Refresh), 0.5f, 0.5f)" in source

def test_display_label_shows_make_price_and_performance_and_status_color():
    source = read("Assets/Scripts/World/CarShowroomDisplayLabel.cs")
    for token in ["GarageCatalog.GetMakeName(vehicle)", '"\\nRs "', '"ACC "', '"HND "', '"SPD "', '"OWNED - SELECT"', '"BUY NOW"']:
        assert token in source

def test_display_label_subscribes_and_unsubscribes_without_leaking():
    source = read("Assets/Scripts/World/CarShowroomDisplayLabel.cs")
    assert "showroom.SlotStateChanged += OnSlotStateChanged" in source
    assert "showroom.SlotStateChanged -= OnSlotStateChanged" in source
    assert "CancelInvoke(nameof(Refresh))" in source

def test_builder_attaches_live_labels_and_branded_exterior_sign():
    builder = read("Assets/Editor/PakistanCarShowroomBuilder.cs")
    assert "display.AddComponent<CarShowroomDisplayLabel>()" in builder
    assert "displayLabel.Configure(showroom, label, i)" in builder
    assert 'make.ToUpperInvariant() + " MOTORS"' in builder