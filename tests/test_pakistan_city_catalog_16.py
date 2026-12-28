from pathlib import Path
import re
import unittest

ROOT = Path(__file__).resolve().parents[1]

class PakistanCityCatalogTests(unittest.TestCase):
    def test_catalog_contains_sixteen_unique_city_hubs(self):
        source = (ROOT / "Assets/Scripts/World/PakistanCityCatalog.cs").read_text(encoding="utf-8")
        ids = re.findall(r'new PakistanCityDefinition\("([^"]+)"', source)
        self.assertEqual(len(ids), 16)
        self.assertEqual(len(set(ids)), 16)
        self.assertIn('"Sethi House" }, 920f, 18f),', source)
        self.assertIn('new PakistanCityDefinition("rawalpindi"', source)
        contract = (ROOT / "Assets/Scripts/World/PakistanCityExperienceContract.cs").read_text(encoding="utf-8")
        self.assertIn("RequiredCityCount = 16", contract)
        self.assertIn("DistrictsPerCity = 9", contract)
        self.assertIn("LandmarksPerCity = 6", contract)

    def test_seven_additional_cities_have_editor_generation_entries(self):
        source = (ROOT / "Assets/Editor/PakistanCityWorldBuilder.cs").read_text(encoding="utf-8")
        for name in ("Rawalpindi", "Gujranwala", "Hyderabad", "Quetta", "Bahawalpur", "Sialkot", "Abbottabad"):
            self.assertIn("Generate Selected City/" + name, source)

    def test_showroom_catalog_wrap_keeps_three_stock_slots_distinct(self):
        source = (ROOT / "Assets/Scripts/World/CarShowroom.cs").read_text(encoding="utf-8")
        self.assertIn("purchasableEntries = GarageCatalog.VehicleCount - 2", source)
        self.assertIn("slot % purchasableEntries", source)
        self.assertIn("return normalizedSlot < 59 ? normalizedSlot + 1 : normalizedSlot + 2", source)

if __name__ == "__main__":
    unittest.main()
