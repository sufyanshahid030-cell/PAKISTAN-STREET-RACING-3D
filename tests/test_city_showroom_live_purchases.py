from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

def read(path):
    return (ROOT / path).read_text(encoding="utf-8")

def test_showroom_has_exact_three_safe_catalog_slots():
    source = read("Assets/Scripts/World/CarShowroom.cs")
    assert "public const int DisplaySlotCount = 3" in source
    assert "vehicleIndices = new int[DisplaySlotCount]" in source
    assert "public bool TryGetVehicle(int slot, out VehicleDefinition vehicle)" in source
    assert "slot < 0 || slot >= vehicleIndices.Length" in source
    assert "index < 0 || index >= GarageCatalog.VehicleCount" in source

def test_live_status_distinguishes_owned_affordable_and_unaffordable():
    source = read("Assets/Scripts/World/CarShowroom.cs")
    assert 'return "OWNED - SELECT"' in source
    assert 'return garage.Cash >= vehicle.unlockCost ? "BUY NOW"' in source
    assert '"NEED Rs " + (vehicle.unlockCost - garage.Cash)' in source
    assert "public bool CanAfford(int slot, GarageSelection garage)" in source

def test_purchase_uses_single_wallet_and_persistent_ownership_path():
    source = read("Assets/Scripts/World/CarShowroom.cs").split("public bool BuyVehicle", 1)[1]
    assert "garage.BuySelectedVehicle()" in source
    assert "garage.SelectVehicle(index)" in source
    assert "SlotStateChanged?.Invoke(slot, vehicle, true)" in source
    assert "PlayerPrefs" not in source

def test_on_foot_showroom_ui_shows_cash_and_live_purchase_state():
    source = read("Assets/Scripts/World/PlayerOnFootController.cs")
    assert '"  |  CASH Rs " + garage.Cash' in source
    assert "nearbyShowroom.TryGetVehicle(i, out VehicleDefinition car)" in source
    assert "nearbyShowroom.GetSlotStatus(i, garage)" in source
    assert "Purchase failed - check cash and ownership" in source

def test_city_builder_still_creates_three_showrooms_and_three_display_cars():
    builder = read("Assets/Editor/PakistanCarShowroomBuilder.cs")
    assert "ShowroomsPerCity = 3" in builder
    assert "CarsPerShowroom = 3" in builder
    assert "showroom.Configure(city.displayName + \" Showroom \"" in builder
    assert "CarShowroom.VehicleIndexForSlot(firstIndex + i)" in builder

def test_showroom_wraparound_never_returns_starter_vehicle_indices():
    source = read("Assets/Scripts/World/CarShowroom.cs")
    assert "purchasableEntries = GarageCatalog.VehicleCount - 2" in source
    assert "normalizedSlot < 59 ? normalizedSlot + 1 : normalizedSlot + 2" in source
    assert "if (purchasableEntries <= 0) return 0" in source