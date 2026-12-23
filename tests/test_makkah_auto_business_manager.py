from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def read(path):
    return (ROOT / path).read_text(encoding="utf-8")


def test_makkah_auto_business_manager_persists_inventory_and_financial_ledger():
    source = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
    for token in (
        "PSR_MakkahBusiness_",
        "Wholesale",
        "RecordCustomerSale",
        "Restock",
        "businessCash",
        "expenses",
        "PlayerPrefs.Save()",
        "CompletedJobs",
    ):
        assert token in source


def test_makkah_auto_customer_orders_require_stock_and_record_completed_sales():
    source = read("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
    assert "business.CanFulfilPackage(customerPackage[nearest])" in source
    assert "business.RecordCustomerSale(customerPackage[index], customerQuote[index], 5)" in source
    assert "customerState[index] == 6 && vehicleRouteStep[index] >= 4" in source


def test_makkah_auto_business_office_is_attached_to_railway_road_shop():
    source = read("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
    assert "root.AddComponent<PakistanStreetRacing.MakkahAutoBusinessManager>();" in source
    assert "root.AddComponent<PakistanStreetRacing.MakkahAutoCustomerQueue>();" in source


def test_makkah_auto_business_office_handles_multiple_player_colliders():
    source = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
    assert "HashSet<int> nearbyPlayerColliders" in source
    assert "nearbyPlayerColliders.Add(other.GetInstanceID())" in source
    assert "nearbyPlayerColliders.Remove(other.GetInstanceID())" in source


def test_business_office_exposes_stock_restock_reviews_daily_sales_and_upgrades():
    source = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
    for token in ("Customer reviews:", "Today's sales:", "UPGRADE SHOP LEVEL", "RESTOCK +1", "Average:"):
        assert token in source
