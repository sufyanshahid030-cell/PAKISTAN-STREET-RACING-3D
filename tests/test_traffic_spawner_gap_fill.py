from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "Assets/Scripts/AI/TrafficSpawner.cs"


class TrafficSpawnerGapFillTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SOURCE.read_text(encoding="utf-8")

    def test_blocked_spawn_slot_tries_nearby_route_alternatives(self):
        self.assertIn("TryFindClearSpawnPose(i * spawnSpacing", self.source)
        self.assertIn("SpawnSlotOffsets", self.source)
        self.assertIn("0.5f, -0.5f, 1f, -1f", self.source)

    def test_each_candidate_is_checked_before_vehicle_activation(self):
        self.assertIn("if (IsVehicleSpawnClear(position)) return true", self.source)
        self.assertLess(self.source.index("TryFindClearSpawnPose(i * spawnSpacing"), self.source.index("car.SetActive(true)"))

    def test_spawn_offsets_are_reused_without_per_spawn_array_allocation(self):
        self.assertIn("private static readonly float[] SpawnSlotOffsets", self.source)
        self.assertNotIn("float[] offsets =", self.source)

    def test_unavailable_slots_are_counted(self):
        self.assertIn("SkippedSpawnCount", self.source)
        self.assertIn("skippedSpawnCount++", self.source)


if __name__ == "__main__":
    unittest.main()
