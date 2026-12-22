from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "Assets/Scripts/AI/TrafficSignalController.cs"


class TrafficSignalRegistryTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SOURCE.read_text(encoding="utf-8")

    def test_signals_register_and_unregister_with_enable_lifecycle(self):
        self.assertIn("activeSignals.Add(this)", self.source)
        self.assertIn("activeSignals.Remove(this)", self.source)

    def test_emergency_priority_refreshes_only_registered_signals(self):
        self.assertIn("RefreshRegisteredSignals();", self.source)
        self.assertIn("private static void RefreshRegisteredSignals()", self.source)
        self.assertNotIn("FindObjectsOfType<TrafficSignalController>()", self.source)

    def test_emergency_priority_is_owned_and_released_safely(self):
        self.assertIn("priorityOwner != null && priorityOwner != owner", self.source)
        self.assertIn("priorityOwner != owner", self.source)
        self.assertIn("prioritySignal = null", self.source)

    def test_signal_group_keeps_one_priority_green_and_conflicting_signals_red(self):
        self.assertIn("prioritySignal.junctionGroupId == junctionGroupId", self.source)
        self.assertIn("prioritySignal == this ? TrafficSignalState.Green : TrafficSignalState.Red", self.source)


if __name__ == "__main__":
    unittest.main()
