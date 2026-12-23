import pathlib
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
BUILDER = ROOT / "Assets/Editor/PakistanRegionalHighwayTrafficBuilder.cs"


class RegionalHeavyTrafficTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = BUILDER.read_text(encoding="utf-8")

    def test_trucks_are_added_to_both_corridors_and_directions(self):
        self.assertIn('"N5 Lahore", "sahiwal", "lahore"', self.source)
        self.assertIn('"Samundri Faisalabad", "sahiwal", "faisalabad"', self.source)
        self.assertIn('label + " Heavy Truck Outbound"', self.source)
        self.assertIn('label + " Heavy Truck Inbound"', self.source)

    def test_heavy_truck_has_dedicated_mass_and_collision_body(self):
        self.assertIn("BuildTruckTemplate(root.transform)", self.source)
        self.assertIn("body.mass = 9800f", self.source)
        self.assertIn("collider.size = new Vector3(2.55f, 2.7f, 10.2f)", self.source)

    def test_trucks_reuse_existing_traffic_ai_stack(self):
        self.assertIn("truck.AddComponent<TrafficVehicleProfile>()", self.source)
        self.assertIn("truck.AddComponent<ArcadeVehicleController>()", self.source)
        self.assertIn("truck.AddComponent<WaypointAIDriver>()", self.source)
        self.assertIn("spawner.Configure(template, route, 1, true)", self.source)

    def test_truck_visual_parts_do_not_add_duplicate_colliders(self):
        self.assertIn('AddBusPart(truck.transform, "Truck Cargo Bed"', self.source)
        self.assertIn('AddBusPart(truck.transform, "Truck Cabin"', self.source)
        self.assertIn("RemoveCollider(wheel)", self.source)

    def test_template_is_disabled_after_spawner_setup(self):
        self.assertIn("truckTemplate.SetActive(false)", self.source)
        self.assertIn("4 heavy trucks configured", self.source)


if __name__ == "__main__":
    unittest.main()
