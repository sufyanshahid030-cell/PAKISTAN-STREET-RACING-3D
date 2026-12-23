from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def source(path):
    return (ROOT / path).read_text(encoding="utf-8")


def test_makkah_auto_customer_jobs_reserve_two_distinct_bays():
    queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
    builder = source("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
    assert "FittingBayX = { 2.5f, 9.5f }" in queue
    assert "FindFreeFittingBay" in queue
    assert "fittingBayIndex[nearest] = freeBay" in queue
    assert "FITTING BAY 1" in builder
    assert "FITTING BAY 2" in builder


def test_makkah_auto_limits_orders_to_available_fitters_and_shared_bays():
    queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
    shop = source("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    assert "public int ActiveCustomerJobs" in queue
    assert "business.ActiveFitterCount" in queue
    assert "playerShop.IsFitting" in queue
    assert "customerQueue.ActiveCustomerJobs > 0" in shop


def test_off_shift_staff_are_not_assigned_customer_conversations_or_fitting():
    queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
    fitter = source("Assets/Scripts/World/MakkahAutoFitterAnimation.cs")
    identity = source("Assets/Scripts/World/MakkahAutoNpcIdentity.cs")
    assert "!identity.isOnDuty" in queue
    assert "public bool IsOnDuty" in fitter
    assert "working = value && IsOnDuty" in fitter
    assert "public bool isOnDuty = true" in identity


def test_player_decoration_orders_reserve_stock_refund_failed_payment_and_post_sale():
    shop = source("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
    assert "business.TryReservePackage(selectedJob)" in shop
    assert "business.TryReleasePackageReservation(selectedJob)" in shop
    assert "business.RecordCustomerSale(selectedJob, agreedTotal" in shop
    assert "GetPackageStock(i)" in shop
    assert "TryReleasePackageReservation(int packageIndex)" in manager


def test_player_decoration_completion_waits_until_business_manager_initializes():
    shop = source("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
    assert "if (!fitting) completeOnStart = true" in shop
    assert "if (completeOnStart) CompleteFitting()" in shop
    assert "PendingBusinessSaleKey" in shop


def test_customer_vehicle_and_assigned_bay_are_restored_after_reload():
    queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
    assert 'PlayerPrefs.GetInt(key + "Bay", 0)' in queue
    assert "customerState[index] == 2 || customerState[index] == 3" in queue
    assert "FittingBayX[Mathf.Clamp(fittingBayIndex[index], 0, 1)]" in queue


def test_makkah_auto_builds_physical_bay_lines_and_numbered_labels():
    builder = source("Assets/Editor/PakistanMakkahAutoDecorationBuilder.cs")
    assert "Bay 1 left safety line" in builder
    assert "Bay 2 right safety line" in builder
    assert "AddBayNumber" in builder


def test_only_hamza_and_ahmar_count_as_fitter_capacity():
    manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
    fitter = source("Assets/Scripts/World/MakkahAutoFitterAnimation.cs")
    queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
    assert "for (int i = 2; i < staffNames.Length; i++)" in manager
    assert 'identity.assignedDuty == "LED / electrical fitter"' in fitter
    assert "jobOrder >= availableFitters" in queue


def test_completed_customer_car_keeps_bay_reserved_until_delivery():
    queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
    assert "customerState[i] == 2 || customerState[i] == 3 || customerState[i] == 5" in queue
    assert "customerState[i] != 2 && customerState[i] != 3 && customerState[i] != 5" in queue


def test_customer_exit_lane_clears_before_workshop_bay_can_be_rebooked():
    queue = source("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
    assert "customerState[i] == 6 && vehicleRouteStep[i] < 1" in queue
    assert "customerState[i] != 5 && !(customerState[i] == 6 && vehicleRouteStep[i] < 1)" in queue


def test_paid_workshop_services_credit_business_ledger_on_completion():
    service = source("Assets/Scripts/World/MakkahAutoWorkshopService.cs")
    manager = source("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
    assert "business.RecordWorkshopServiceSale(ServicePrices" in service
    assert "public bool RecordWorkshopServiceSale(int saleAmount)" in manager
    assert "grossRevenue = Mathf.Min(2000000000, grossRevenue + saleAmount)" in manager
    assert "expenses = Mathf.Min(2000000000, expenses + Mathf.Max(150, saleAmount / 4))" in manager


def test_expired_paid_service_completes_after_business_manager_awake():
    service = source("Assets/Scripts/World/MakkahAutoWorkshopService.cs")
    assert "if (remaining <= 0f) completeOnStart = true" in service
    assert "if (completeOnStart) CompleteService()" in service
