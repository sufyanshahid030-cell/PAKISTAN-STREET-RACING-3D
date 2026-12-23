import pathlib
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
WALKER = ROOT / "Assets/Scripts/World/RegionalPedestrianWalker.cs"
BUILDER = ROOT / "Assets/Editor/PakistanRegionalRouteBuilder.cs"


class RegionalPedestrianWalkerTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.walker = WALKER.read_text(encoding="utf-8")
        cls.builder = BUILDER.read_text(encoding="utf-8")

    def test_articulated_humanoid_visual_is_built_at_runtime(self):
        for part in ("Torso", "Head", "Left Arm", "Right Arm", "Left Leg", "Right Leg"):
            self.assertIn(part, self.walker)
        self.assertIn("BuildHumanoid()", self.walker)

    def test_walk_cycle_animates_limbs_and_faces_direction(self):
        self.assertIn("leftArm.localRotation", self.walker)
        self.assertIn("rightLeg.localRotation", self.walker)
        self.assertIn("Quaternion.LookRotation(flat)", self.walker)

    def test_sidewalk_walkers_are_added_to_settlement_frontages(self):
        self.assertIn("Sidewalk Pedestrian", self.builder)
        self.assertIn("agent.Configure(lane - axis * 5f, lane + axis * 5f", self.builder)

    def test_service_areas_have_customer_footfall_loops(self):
        self.assertIn("Service Customer Pedestrian", self.builder)
        self.assertIn("agent.Configure(lane - roadAxis * 3.5f", self.builder)

    def test_pedestrian_avoids_vehicle_and_heavy_rigidbody_colliders(self):
        self.assertIn("Physics.OverlapSphere", self.walker)
        self.assertIn("GetComponentInParent<ArcadeVehicleController>()", self.walker)
        self.assertIn("body.mass >= 500f", self.walker)


if __name__ == "__main__":
    unittest.main()
