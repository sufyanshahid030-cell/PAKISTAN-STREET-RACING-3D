import pathlib
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
AGENT = ROOT / "Assets/Scripts/World/RegionalPedestrianCrossingAgent.cs"
BUILDER = ROOT / "Assets/Editor/PakistanRegionalRouteBuilder.cs"


class RegionalPedestrianCrossingTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.agent = AGENT.read_text(encoding="utf-8")
        cls.builder = BUILDER.read_text(encoding="utf-8")

    def test_agent_waits_for_vehicle_corridor_to_clear(self):
        self.assertIn("RoadIsOccupied()", self.agent)
        self.assertIn("Physics.OverlapSphereNonAlloc", self.agent)
        self.assertIn("clearSecondsRequired", self.agent)

    def test_agent_detects_game_vehicles_player_cars_and_heavy_rigidbodies(self):
        self.assertIn("GetComponentInParent<ArcadeVehicleController>()", self.agent)
        self.assertIn("GetComponentInParent<PlayerVehicleExitController>()", self.agent)
        self.assertIn("body.mass >= 500f", self.agent)

    def test_agent_walks_to_opposite_waiting_pad_once(self):
        self.assertIn("destination - transform.position", self.agent)
        self.assertIn("completed = true", self.agent)
        self.assertIn("walkSpeed", self.agent)

    def test_crossing_builder_spawns_agent_and_removes_primitive_collider(self):
        self.assertIn('" Pedestrian AI"', self.builder)
        self.assertIn("AddComponent<RegionalPedestrianCrossingAgent>()", self.builder)
        self.assertIn("agent.Configure(", self.builder)
        self.assertIn("DestroyImmediate(pedestrianCollider)", self.builder)

    def test_agent_rechecks_corridor_during_crossing_and_pauses_for_traffic(self):
        occupied = self.agent.index("if (RoadIsOccupied())")
        crossing = self.agent.index("if (!crossing)", occupied)
        movement = self.agent.index("transform.position += direction", crossing)
        self.assertLess(occupied, crossing)
        self.assertLess(crossing, movement)
        self.assertIn("crossing = false;", self.agent)
        self.assertIn("clearTimer = 0f;", self.agent)

    def test_saturated_non_alloc_scan_falls_back_to_complete_overlap_query(self):
        self.assertIn("count >= vehicleScanBuffer.Length", self.agent)
        self.assertIn("Physics.OverlapSphere(", self.agent)
        self.assertIn("QueryTriggerInteraction.Ignore", self.agent)

    def test_player_car_and_self_colliders_are_filtered_correctly(self):
        self.assertIn("candidate.transform.IsChildOf(transform)", self.agent)
        self.assertIn("PlayerVehicleExitController", self.agent)


if __name__ == "__main__":
    unittest.main()
