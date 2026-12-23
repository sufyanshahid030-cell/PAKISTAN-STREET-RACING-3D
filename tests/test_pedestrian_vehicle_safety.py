from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "Assets/Scripts/World/PedestrianWalker.cs"


class PedestrianSafetyTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SOURCE.read_text(encoding="utf-8")

    def test_pedestrian_detects_approaching_drivable_vehicles(self):
        self.assertIn("Physics.OverlapSphereNonAlloc", self.source)
        self.assertIn("GetComponentInParent<ArcadeVehicleController>()", self.source)
        self.assertIn("vehicle.SpeedKph < 4f", self.source)

    def test_pedestrian_waits_and_stops_walk_cycle_for_vehicle(self):
        self.assertIn("vehicleApproachingCached = IsVehicleApproaching()", self.source)
        self.assertIn("if (vehicleApproachingCached)", self.source)
        self.assertIn("vehicleScanTimer <= 0f", self.source)
        self.assertIn("AnimateWalkCycle(false)", self.source)
        self.assertIn("return;", self.source)

    def test_pedestrian_holds_yield_after_vehicle_clears(self):
        self.assertIn("vehicleClearHoldSeconds", self.source)
        self.assertIn("vehicleClearTimer = vehicleClearHoldSeconds", self.source)
        self.assertIn("vehicleClearTimer > 0f", self.source)

    def test_ground_alignment_does_not_snap_to_vehicle_body(self):
        self.assertIn("GetComponentInParent<ArcadeVehicleController>() != null) continue", self.source)

    def test_pedestrian_aligns_to_ground_without_allocating_raycast_arrays(self):
        self.assertIn("Physics.RaycastNonAlloc", self.source)
        self.assertIn("AlignToGround()", self.source)
        self.assertIn("private readonly RaycastHit[] groundHits", self.source)

    def test_pedestrian_obstacle_detection_is_configurable(self):
        self.assertIn("obstacleDetectionDistance", self.source)
        self.assertIn("obstacleDetectionDistance", self.source)
        self.assertIn("Vector3.Dot(velocity.normalized, toPedestrian.normalized)", self.source)
        self.assertIn("closing > 0.25f", self.source)


if __name__ == "__main__":
    unittest.main()
