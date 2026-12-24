import pathlib
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
SCRIPT = ROOT / "Assets/Scripts/World/RoadsideDhaba.cs"
BUILDER = ROOT / "Assets/Editor/PakistanRegionalRouteBuilder.cs"


class RoadsideDhabaTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SCRIPT.read_text(encoding="utf-8")
        cls.builder = BUILDER.read_text(encoding="utf-8")

    def test_dhaba_requires_player_inside_trigger(self):
        self.assertIn("[RequireComponent(typeof(Collider))]", self.source)
        self.assertIn("OnTriggerEnter", self.source)
        self.assertIn("GetComponentInParent<PlayerProgression>()", self.source)
        self.assertIn("OnTriggerExit", self.source)

    def test_food_purchases_charge_wallet_before_recording_sale(self):
        self.assertIn("nearbyPlayer.TrySpendCash(price)", self.source)
        self.assertIn("mealsSold++", self.source)
        self.assertIn("teasSold++", self.source)
        self.assertIn("PlayerPrefs.Save()", self.source)

    def test_menu_displays_balance_and_two_food_options(self):
        self.assertIn('GUILayout.Label("CASH: Rs " + nearbyPlayer.Cash +', self.source)
        self.assertIn('"CHAI  Rs "', self.source)
        self.assertIn('"MEAL  Rs "', self.source)

    def test_generated_route_attaches_dhaba_to_trigger_collider(self):
        self.assertIn("dhabaZone.AddComponent<RoadsideDhaba>()", self.builder)
        self.assertIn("dhabaService.Configure(stop.name + \" Highway Dhaba\", 120, 350)", self.builder)

    def test_generated_fuel_station_uses_existing_fuel_wallet_system(self):
        self.assertIn("fuelRoot.AddComponent<PetrolStation>()", self.builder)
        self.assertIn("fuelRoot.GetComponent<BoxCollider>()", self.builder)
        self.assertIn("fuelZone.isTrigger = true", self.builder)


if __name__ == "__main__":
    unittest.main()
