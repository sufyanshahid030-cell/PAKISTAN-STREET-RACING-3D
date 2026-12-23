import pathlib
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
STOP = ROOT / "Assets/Scripts/World/BusPassengerStop.cs"
BUS = ROOT / "Assets/Scripts/World/BusRouteVehicle.cs"
ROUTES = ROOT / "Assets/Editor/PakistanRegionalHighwayTrafficBuilder.cs"
REGIONAL = ROOT / "Assets/Editor/PakistanRegionalRouteBuilder.cs"


class RegionalBusPassengerTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.stop = STOP.read_text(encoding="utf-8")
        cls.bus = BUS.read_text(encoding="utf-8")
        cls.routes = ROUTES.read_text(encoding="utf-8")
        cls.regional = REGIONAL.read_text(encoding="utf-8")

    def test_bus_stop_tracks_queue_and_visible_passengers(self):
        self.assertIn("waitingPassengers", self.stop)
        self.assertIn("RefreshQueueVisuals()", self.stop)
        self.assertIn("CreatePrimitive(PrimitiveType.Capsule)", self.stop)
        self.assertIn("TakeWaitingPassengers", self.stop)

    def test_bus_dwell_disables_waypoint_driver_then_resumes(self):
        self.assertIn("driver.enabled = false", self.bus)
        self.assertIn("WaitForSeconds(dwellSeconds)", self.bus)
        self.assertIn("driver.enabled = true", self.bus)
        self.assertIn("ConfigureDoor", self.bus)

    def test_bus_exchange_respects_capacity_and_tracks_boarding(self):
        self.assertIn("passengerCapacity - passengers", self.bus)
        self.assertIn("totalBoarded", self.stop)
        self.assertIn("totalAlighted", self.stop)
        self.assertIn("CompleteBusExchange", self.bus)

    def test_regional_routes_spawn_buses_in_both_directions(self):
        self.assertIn("CreateBusDirection(root, busTemplate, label + \" Bus Outbound\"", self.routes)
        self.assertIn("CreateBusDirection(root, busTemplate, label + \" Bus Inbound\"", self.routes)
        self.assertIn("AddComponent<BusRouteVehicle>()", self.routes)

    def test_generated_shelters_have_passenger_trigger(self):
        self.assertIn("passengerZone.AddComponent<BusPassengerStop>()", self.regional)
        self.assertIn("passengerStop.Configure(stop.name + \" Bus Stop\", 4, 8)", self.regional)

    def test_gateway_builder_receives_road_axis(self):
        self.assertIn("BuildRoadsideSettlement(stop, centre, side, axis, label, i)", self.regional)
        self.assertIn("BuildVillageEntryGateway(stop.name, centre, side, axis, route, index)", self.regional)


if __name__ == "__main__":
    unittest.main()
