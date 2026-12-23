from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def read(path):
    return (ROOT / path).read_text(encoding="utf-8")


def test_makkah_business_manager_has_persistent_staff_payroll_and_roles():
    source = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
    for token in ("staffNames", "staffWages", "ProcessPayroll", "PayrollPayableKey", "SetStaffDuty", "ApplyStaffAssignments"):
        assert token in source
    identity = read("Assets/Scripts/World/MakkahAutoNpcIdentity.cs")
    assert "assignedDuty" in identity and "dailyWage" in identity


def test_makkah_business_upgrade_levels_create_physical_shop_visuals():
    source = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
    for token in ("Premium LED fascia extension", "Second fitting bay canopy", "Premium customer lounge", "ApplyUpgradeVisuals"):
        assert token in source


def test_makkah_business_reviews_are_based_on_service_and_upgrade_quality():
    source = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
    queue = read("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
    assert "CustomerReviewForPackage" in source
    assert "business.CustomerReviewForPackage(customerPackage[index])" in queue


def test_makkah_business_financial_ledger_separates_cash_revenue_and_expenses():
    source = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
    for token in ("RevenueKey", "BUSINESS CASH BALANCE", "NET PROFIT:", "grossRevenue - expenses", "salaryPayment"):
        assert token in source


def test_makkah_business_daily_sales_are_loaded_before_payroll_save():
    source = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
    assert source.index('dailyRevenue = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "DailyRevenue", 0));') < source.index("ProcessPayroll();")


def test_customer_order_reserves_stock_once_before_workshop_delivery():
    manager = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
    queue = read("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
    assert "public bool TryReservePackage(int packageIndex)" in manager
    assert "business.TryReservePackage(customerPackage[nearest])" in queue
    sale_method = manager[manager.index("public bool RecordCustomerSale"):manager.index("private void Restock")]
    assert "stock[packageIndex]--" not in sale_method
