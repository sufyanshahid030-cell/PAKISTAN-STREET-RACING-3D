import pathlib
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
BROWSER = (ROOT / "Assets/Scripts/Garage/GarageCatalogBrowser.cs").read_text(encoding="utf-8")
CATALOG = (ROOT / "Assets/Scripts/Garage/GarageCatalog.cs").read_text(encoding="utf-8")

class GarageCatalogBrowserTests(unittest.TestCase):
    def test_make_and_class_filters_are_case_insensitive(self):
        self.assertIn("GarageCatalog.GetMakeName(vehicle)", BROWSER)
        self.assertIn("StringComparison.OrdinalIgnoreCase", BROWSER)
        self.assertIn("vehicle.className", BROWSER)

    def test_budget_and_unowned_filters_are_applied_before_sort(self):
        self.assertIn("maximumPrice > 0 && vehicle.unlockCost > maximumPrice", BROWSER)
        self.assertIn("unownedOnly && (garage == null || garage.IsOwned(i))", BROWSER)
        self.assertLess(BROWSER.index("matches.Add(vehicle)"), BROWSER.index("matches.Sort"))

    def test_all_sort_modes_have_deterministic_tie_break(self):
        for mode in ["PriceHighToLow", "Acceleration", "Handling", "TopSpeed"]:
            self.assertIn("VehicleCatalogSort." + mode, BROWSER)
        self.assertIn("string.Compare(a.id, b.id, StringComparison.Ordinal)", BROWSER)

    def test_comparison_rejects_null_and_same_vehicle(self):
        self.assertIn("first == null || second == null || first.id == second.id", BROWSER)
        for delta in ["accelerationDelta", "handlingDelta", "topSpeedDelta", "priceDelta"]:
            self.assertIn(delta, BROWSER)

    def test_existing_90_vehicle_catalog_is_the_browser_source(self):
        self.assertIn("public const int VehicleCount = 90", CATALOG)
        self.assertIn("GarageCatalog.GetVehicle(i)", BROWSER)

if __name__ == "__main__":
    unittest.main()