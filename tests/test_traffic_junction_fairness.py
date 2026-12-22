from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "Assets/Scripts/AI/TrafficJunctionController.cs"


class TrafficJunctionFairnessTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SOURCE.read_text(encoding="utf-8")

    def test_each_waiting_driver_records_arrival_time(self):
        self.assertIn("Dictionary<WaypointAIDriver, float> waitStartedAt", self.source)
        self.assertIn("waitStartedAt[driver] = Time.time", self.source)

    def test_effective_priority_increases_with_wait_time(self):
        self.assertIn("candidate.JunctionPriority + Mathf.Max(0f, Time.time - arrivedAt) * priorityAgingPerSecond", self.source)
        self.assertIn("float effectivePriority", self.source)

    def test_wait_record_is_removed_when_driver_leaves_or_is_promoted(self):
        self.assertGreaterEqual(self.source.count("waitStartedAt.Remove("), 2)
        self.assertIn("waitStartedAt.Clear()", self.source)

    def test_priority_aging_is_bounded_and_configurable(self):
        self.assertIn("priorityAgingPerSecond", self.source)
        self.assertIn("Mathf.Clamp(priorityAgingPerSecond, 0f, 5f)", self.source)


if __name__ == "__main__":
    unittest.main()
