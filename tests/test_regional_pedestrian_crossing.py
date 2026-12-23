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
        self.assertIn("Physics.OverlapSphere", self.agent)
        self.assertIn("clearSecondsRequired", self.agent)

    def test_agent_detects_game_vehicles_and_heavy_rigidbodies(self):
        self.assertIn("GetComponentInParent<ArcadeVehicleController>()", self.agent)
        self.assertIn("body.mass >= 500f", self.agent)

    def test_agent_walks_to_opposite_waiting_pad_once(self):
        self.assertIn("destination - transform.position", self.agent)
        self.assertIn("completed = true", self.agent)
        self.assertIn("walkSpeed * Time.deltaTime", self.agent)

    def test_crossing_builder_spawns_agent_and_removes_primitive_collider(self):
        self.assertIn('" Pedestrian AI"', self.builder)
        self.assertIn("AddComponent<RegionalPedestrianCrossingAgent>()", self.builder)
        self.assertIn("agent.Configure(", self.builder)
        self.assertIn("DestroyImmediate(pedestrianCollider)", self.builder)


if __name__ == "__main__":
    unittest.main()
