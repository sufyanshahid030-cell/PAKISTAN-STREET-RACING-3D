from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs"


class VehicleHandlingAssistTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SOURCE.read_text(encoding="utf-8")

    def test_high_speed_grip_is_scaled_separately_from_low_speed_grip(self):
        self.assertIn("highSpeedGripScale", self.source)
        self.assertIn("Mathf.Lerp(1f, highSpeedGripScale, NormalizedSpeed)", self.source)
        self.assertIn("* tyreConditionMultiplier * speedGrip", self.source)

    def test_yaw_stability_assist_damps_unwanted_rotation(self):
        self.assertIn("yawStabilityAssist", self.source)
        self.assertIn("-body.angularVelocity.y * yawAssist", self.source)
        self.assertIn("ForceMode.Acceleration", self.source)

    def test_handbrake_reduces_stability_assist_for_controlled_drifts(self):
        self.assertIn("handbrakeStabilityScale", self.source)
        self.assertIn("handbrake ? handbrakeStabilityScale : 1f", self.source)

    def test_handling_assists_are_clamped_in_editor_validation(self):
        self.assertIn("yawStabilityAssist = SafeRange(yawStabilityAssist, 1.6f, 0f, 8f)", self.source)
        self.assertIn("highSpeedGripScale = SafeRange(highSpeedGripScale, 0.78f, 0.1f, 1f)", self.source)


if __name__ == "__main__":
    unittest.main()
