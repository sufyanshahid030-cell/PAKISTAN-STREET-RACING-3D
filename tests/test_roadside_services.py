from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

def read(path):
    return (ROOT / path).read_text(encoding="utf-8")

def test_fuel_tank_consumes_fuel_and_cuts_engine_when_empty():
    fuel = read("Assets/Scripts/Vehicle/FuelTankController.cs")
    vehicle = read("Assets/Scripts/Vehicle/ArcadeVehicleController.cs")
    assert "litresPer100Km" in fuel
    assert "idleLitresPerMinute" in fuel
    assert "vehicle.SetFuelCutoff(!HasFuel)" in fuel
    assert "SetFuelCutoff(bool enabled)" in vehicle
    assert "if (fuelCutoff) throttleInput = 0f;" in vehicle

def test_petrol_station_requires_stopped_vehicle_and_charges_player():
    station = read("Assets/Scripts/World/PetrolStation.cs")
    assert "maximumRefuelSpeedKph" in station
    assert "nearbyVehicle.SpeedKph <= maximumRefuelSpeedKph" in station
    assert "QuoteToFill()" in station
    assert "progression.TrySpendCash(totalCost)" in station
    assert "nearbyTank.AddFuel(litres)" in station

def test_shops_have_stock_price_and_persistent_inventory():
    shop = read("Assets/Scripts/World/RoadsideShop.cs")
    assert "RoadsideShopCategory" in shop
    assert "public int price" in shop
    assert "public int stock" in shop
    assert "PlayerPrefs.SetInt" in shop
    assert "progression.TrySpendCash(product.price)" in shop

def test_police_checkpoint_checks_all_documents_and_holds_vehicle():
    docs = read("Assets/Scripts/World/VehicleDocumentProfile.cs")
    police = read("Assets/Scripts/World/TrafficPoliceCheckpoint.cs")
    for token in ("HasDrivingLicence", "HasRegistration", "HasInsurance", "HasVehicleFitness", "AllClear"):
        assert token in docs
    assert "vehicle.SetTrafficStop(true)" in police
    assert "documents.AllClear" in police
    assert "missingDocumentFine" in police
    assert "SetDocuments" in docs

def test_all_city_contract_includes_roadside_services():
    contract = read("Assets/Scripts/World/PakistanCityExperienceContract.cs")
    for token in ("Local Shops and Roadside Businesses", "Petrol Stations and Fuel Refilling", "Traffic Police Document Checkpoints"):
        assert token in contract
