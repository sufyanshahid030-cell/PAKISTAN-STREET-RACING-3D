import pathlib
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
BUILDER = ROOT / "Assets/Editor/PakistanRegionalHighwayTrafficBuilder.cs"
CITY_BUILDER = ROOT / "Assets/Editor/PakistanCityWorldBuilder.cs"


class PakistanRegionalHighwayTrafficTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = BUILDER.read_text(encoding="utf-8")
        cls.city_source = CITY_BUILDER.read_text(encoding="utf-8")

    def test_only_sahiwal_regional_scene_receives_highway_traffic(self):
        self.assertIn('city.id != "sahiwal"', self.source)
        self.assertIn("PakistanRegionalHighwayTrafficBuilder.BuildSahiwal(city)", self.city_source)

    def test_both_regional_corridors_have_two_directions(self):
        self.assertIn('"N5 Lahore", "sahiwal", "lahore"', self.source)
        self.assertIn('"Samundri Faisalabad", "sahiwal", "faisalabad"', self.source)
        self.assertIn('label + " Outbound"', self.source)
        self.assertIn('label + " Inbound"', self.source)

    def test_ai_traffic_uses_existing_vehicle_and_waypoint_systems(self):
        self.assertIn("AddComponent<TrafficVehicleProfile>()", self.source)
        self.assertIn("AddComponent<ArcadeVehicleController>()", self.source)
        self.assertIn("AddComponent<WaypointAIDriver>()", self.source)
        self.assertIn("spawner.Configure(template, route, VehiclesPerDirection, true)", self.source)

    def test_traffic_template_is_hidden_after_pool_configuration(self):
        self.assertIn("template.SetActive(false)", self.source)
        self.assertIn("VehiclesPerDirection = 2", self.source)

    def test_route_positions_are_explicitly_illustrative(self):
        self.assertIn("not surveyed road coordinates", self.source)
        docs = (ROOT / "docs/SAHIWAL_REGIONAL_ROADS.md").read_text(encoding="utf-8")
        self.assertIn("not a surveyed GIS road network", docs)


if __name__ == "__main__":
    unittest.main()
