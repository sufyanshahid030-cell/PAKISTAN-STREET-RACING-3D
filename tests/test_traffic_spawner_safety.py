from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "Assets/Scripts/AI/TrafficSpawner.cs"


class TrafficSpawnerSafetyTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SOURCE.read_text(encoding="utf-8")

    def test_spawner_checks_vehicle_clearance_before_activating_spawn(self):
        self.assertIn("TryFindClearSpawnPose(i * spawnSpacing", self.source)
        self.assertIn("if (IsVehicleSpawnClear(position)) return true", self.source)
        self.assertIn("car.SetActive(true)", self.source)

    def test_spawn_clearance_uses_non_allocating_overlap_query(self):
        self.assertIn("Physics.OverlapSphereNonAlloc", self.source)
        self.assertIn("private readonly Collider[] spawnOverlaps", self.source)

    def test_spawn_clearance_ignores_non_vehicle_colliders_and_detects_active_cars(self):
        self.assertIn("GetComponentInParent<ArcadeVehicleController>()", self.source)
        self.assertIn("vehicle.gameObject.activeInHierarchy", self.source)

    def test_spawn_clearance_does_not_ignore_active_traffic_parented_to_spawner(self):
        vehicle_check = self.source.index('GetComponentInParent<ArcadeVehicleController>()')
        parent_filter = self.source.index('hit.transform.IsChildOf(transform)')
        self.assertLess(vehicle_check, parent_filter)
        self.assertIn('// Spawned traffic is parented under this spawner', self.source)
        self.assertIn('if (vehicle != null && vehicle.gameObject.activeInHierarchy) return false;', self.source)

    def test_saturated_spawn_overlap_buffer_rejects_ambiguous_spawn(self):
        self.assertIn("if (count >= spawnOverlaps.Length) return false;", self.source)
        self.assertIn("A full fixed buffer may have truncated an active vehicle", self.source)

    def test_route_length_rejects_non_finite_waypoint_positions(self):
        self.assertIn("private static bool IsFiniteVector(Vector3 value)", self.source)
        self.assertIn("!IsFiniteVector(from.position) || !IsFiniteVector(to.position)", self.source)
        self.assertIn("float.IsNaN(segmentLength) || float.IsInfinity(segmentLength)", self.source)
        self.assertIn("float.IsNaN(totalLength) || float.IsInfinity(totalLength)", self.source)

    def test_spawn_clearance_radius_is_normalized(self):
        self.assertIn("spawnVehicleClearanceRadius", self.source)
        self.assertIn("Mathf.Clamp(spawnVehicleClearanceRadius, 0.5f, 15f)", self.source)


if __name__ == "__main__":
    unittest.main()
