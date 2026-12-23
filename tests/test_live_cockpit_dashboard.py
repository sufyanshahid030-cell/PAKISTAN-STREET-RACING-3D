from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


class LiveCockpitDashboardTests(unittest.TestCase):
    def test_steering_and_gear_animation_runs_each_frame(self):
        source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        update = source[source.index("private void Update()"):source.index("private void UpdateDashboardReadout()")]
        for token in ("drivingVehicle.SteeringInput", "Quaternion.Slerp",
                      "dashboardTransmission.CurrentGear", "Vector3.Lerp",
                      "UpdateDashboardReadout();"):
            self.assertIn(token, update)

    def test_live_dashboard_reads_vehicle_telemetry(self):
        source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        method = source[source.index("private void UpdateDashboardReadout()"):source.index("public void SetBodyKitStyle")]
        for token in ("drivingVehicle.SpeedKph", "dashboardTransmission.EngineRpm",
                      "fuelStatus.Fuel01", "engineStatus.BatteryChargePercent",
                      "engineStatus.StatusLabel", "lamps.LeftIndicatorOn",
                      "lamps.RightIndicatorOn", "dashboardReadout.text"):
            self.assertIn(token, method)

    def test_low_fuel_and_electrical_warnings_are_visible(self):
        source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        self.assertIn('"LOW FUEL"', source)
        self.assertIn('"LOW BATTERY"', source)
        self.assertIn("engineStatus.ElectricalWarning", source)
        self.assertIn("dashboardReadout.color", source)

    def test_steering_input_is_exposed_read_only(self):
        source = (ROOT / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs").read_text(encoding="utf-8")
        self.assertIn("public float SteeringInput => steerInput;", source)


if __name__ == "__main__":
    unittest.main()
