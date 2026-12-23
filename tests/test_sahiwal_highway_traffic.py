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

    def test_regional_corridors_generate_ai_traffic_signal_stop_lines(self):
        regional = (ROOT / "Assets/Editor/PakistanRegionalRouteBuilder.cs").read_text(encoding="utf-8")
        self.assertIn("BuildHighwaySignalStops(axis, side, route.stops", regional)
        self.assertIn("AddComponent<TrafficSignalController>()", regional)
        self.assertIn("signal.Configure(16f, 3f, 16f", regional)
        self.assertIn('"outbound"', regional)
        self.assertIn('"inbound"', regional)

    def test_regional_signal_phases_are_shared_by_opposing_approaches(self):
        regional = (ROOT / "Assets/Editor/PakistanRegionalRouteBuilder.cs").read_text(encoding="utf-8")
        self.assertIn('string group = route.Replace(" ", "-") + "-signal-" + i;', regional)
        self.assertIn("direction * 3.2f", regional)

    def test_regional_signal_approaches_include_zebra_crossings_and_refuges(self):
        regional = (ROOT / "Assets/Editor/PakistanRegionalRouteBuilder.cs").read_text(encoding="utf-8")
        self.assertIn("BuildPedestrianCrossings(axis, side, route.stops", regional)
        self.assertIn('"Zebra Stripe " + stripe', regional)
        self.assertIn('"Central Refuge"', regional)
        self.assertIn('"Pedestrian Waiting Pad " + edge', regional)
        self.assertIn('"PEDESTRIAN\\\\nCROSSING"', regional)

    def test_route_positions_are_explicitly_illustrative(self):
        self.assertIn("not surveyed road coordinates", self.source)
        docs = (ROOT / "docs/SAHIWAL_REGIONAL_ROADS.md").read_text(encoding="utf-8")
        self.assertIn("not a surveyed GIS road network", docs)


if __name__ == "__main__":
    unittest.main()
