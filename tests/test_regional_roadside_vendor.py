import pathlib
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
VENDOR = ROOT / "Assets/Scripts/World/RegionalRoadsideVendor.cs"
BUILDER = ROOT / "Assets/Editor/PakistanRegionalRouteBuilder.cs"


class RegionalRoadsideVendorTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.vendor = VENDOR.read_text(encoding="utf-8")
        cls.builder = BUILDER.read_text(encoding="utf-8")

    def test_vendor_has_three_stocked_products_and_prices(self):
        self.assertIn('"Cold Water", "Snack Pack", "Fruit Cup"', self.vendor)
        self.assertIn("int[] prices = { 80, 100, 150 }", self.vendor)
        self.assertIn("DailyStock = 12", self.vendor)

    def test_purchase_requires_nearby_player_cash_and_stock(self):
        self.assertIn("nearbyPlayer.TrySpendCash(prices[index])", self.vendor)
        self.assertIn("stock[index] <= 0", self.vendor)
        self.assertIn("stock[index]--", self.vendor)

    def test_stock_replenishes_by_utc_day_and_sales_persist(self):
        self.assertIn("DateTime.UtcNow.ToString(\"yyyyMMdd\")", self.vendor)
        self.assertIn('PlayerPrefs.SetInt(Key("sold" + index), sold[index])', self.vendor)
        self.assertIn("StableVendorId", self.vendor)
        self.assertIn("if (initialized) LoadStock()", self.vendor)
        self.assertIn("private void Awake() => LoadStock()", self.vendor)
        self.assertNotIn("vendorName.GetHashCode()", self.vendor)

    def test_regional_service_area_builds_kiosk_and_interaction_zone(self):
        self.assertIn("Kiosk Shopkeeper Greybox", self.builder)
        self.assertIn("Kiosk Purchase Trigger", self.builder)
        self.assertIn("AddComponent<RegionalRoadsideVendor>()", self.builder)
        self.assertIn("vendorService.Configure(stop.name + \" Roadside Kiosk\")", self.builder)


if __name__ == "__main__":
    unittest.main()
