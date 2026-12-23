import pathlib
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
VENDOR = ROOT / "Assets/Scripts/World/RegionalRoadsideVendor.cs"
NEEDS = ROOT / "Assets/Scripts/World/RegionalPlayerNeeds.cs"
VENDOR_ANIM = ROOT / "Assets/Scripts/World/RegionalVendorIdleAnimation.cs"
BUILDER = ROOT / "Assets/Editor/PakistanRegionalRouteBuilder.cs"


class RegionalRoadsideVendorTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.vendor = VENDOR.read_text(encoding="utf-8")
        cls.needs = NEEDS.read_text(encoding="utf-8")
        cls.vendor_anim = VENDOR_ANIM.read_text(encoding="utf-8")
        cls.builder = BUILDER.read_text(encoding="utf-8")

    def test_vendor_has_three_stocked_products_and_prices(self):
        self.assertIn('"Cold Water", "Snack Pack", "Fruit Cup"', self.vendor)
        self.assertIn("int[] prices = { 80, 100, 150 }", self.vendor)
        self.assertIn("DailyStock = 12", self.vendor)

    def test_purchase_requires_nearby_player_cash_and_stock(self):
        self.assertIn("nearbyPlayer.TrySpendCash(prices[index])", self.vendor)
        self.assertIn("stock[index] <= 0", self.vendor)
        self.assertIn("stock[index]--", self.vendor)

    def test_stock_and_sales_persist_with_stable_vendor_identity(self):
        self.assertIn('DateTime.UtcNow.ToString("yyyyMMdd")', self.vendor)
        self.assertIn('PlayerPrefs.SetInt(Key("sold" + index), sold[index])', self.vendor)
        self.assertIn("StableVendorId", self.vendor)
        self.assertIn("if (initialized) LoadStock()", self.vendor)
        self.assertIn("private void Awake() => LoadStock()", self.vendor)
        self.assertNotIn("vendorName.GetHashCode()", self.vendor)

    def test_purchase_adds_inventory_and_use_consumes_item(self):
        self.assertIn("InventoryKey(index)", self.vendor)
        self.assertIn("private void Consume(int index)", self.vendor)
        self.assertIn("playerNeeds.ConsumeWater()", self.vendor)
        self.assertIn("playerNeeds.ConsumeSnack()", self.vendor)
        self.assertIn("playerNeeds.ConsumeFruit()", self.vendor)
        self.assertIn('GUILayout.Button("USE"', self.vendor)

    def test_player_needs_decay_and_persist(self):
        self.assertIn("hungerDrainPerMinute", self.needs)
        self.assertIn("thirstDrainPerMinute", self.needs)
        self.assertIn("PlayerPrefs.SetFloat(HungerKey, hunger)", self.needs)
        self.assertIn("PlayerPrefs.SetFloat(ThirstKey, thirst)", self.needs)
        self.assertIn("public void ConsumeWater()", self.needs)
        self.assertIn("public void ConsumeSnack()", self.needs)
        self.assertIn("public void ConsumeFruit()", self.needs)

    def test_shopkeeper_idle_animation_is_lightweight(self):
        self.assertIn("Mathf.Sin(t)", self.vendor_anim)
        self.assertIn("baseRotation", self.vendor_anim)

    def test_regional_service_area_builds_kiosk_and_interaction_zone(self):
        self.assertIn("Kiosk Shopkeeper Greybox", self.builder)
        self.assertIn("AddComponent<RegionalVendorIdleAnimation>()", self.builder)
        self.assertIn("Kiosk Purchase Trigger", self.builder)
        self.assertIn("AddComponent<RegionalRoadsideVendor>()", self.builder)
        self.assertIn('vendorService.Configure(stop.name + " Roadside Kiosk")', self.builder)


if __name__ == "__main__":
    unittest.main()
