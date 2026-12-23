from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


class AnimatedCockpitTests(unittest.TestCase):
    def test_steering_input_is_exposed_for_cockpit_animation(self):
        source = (ROOT / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs").read_text(encoding="utf-8")
        self.assertIn("public float SteeringInput => steerInput;", source)

    def test_steering_wheel_and_gear_lever_are_animated(self):
        source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        for token in ("steeringWheelVisual", "gearLeverVisual", "drivingVehicle.SteeringInput",
                      "dashboardTransmission.CurrentGear", "Quaternion.Slerp",
                      "Live Dashboard Readout", "dashboardReadout.text"):
            self.assertIn(token, source)

    def test_dashboard_readout_contains_live_speed_gear_and_rpm(self):
        source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        for token in ("drivingVehicle.SpeedKph", "dashboardTransmission.GearLabel",
                      "dashboardTransmission.EngineRpm", 'dashboardReadout.text = "000 km/h'):
            self.assertIn(token, source)


if __name__ == "__main__":
    unittest.main()
