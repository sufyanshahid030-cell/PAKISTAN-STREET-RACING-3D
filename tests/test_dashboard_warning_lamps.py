from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


class DashboardWarningLampTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")

    def test_five_warning_lamps_are_created(self):
        for name in ("Temperature Warning Lamp", "Oil Pressure Warning Lamp",
                     "Battery Warning Lamp", "Fuel Warning Lamp", "Electrical Warning Lamp"):
            self.assertIn(name, self.source)

    def test_warning_lamps_follow_live_vehicle_faults(self):
        for token in ("SetWarningLamp(temperatureWarningLamp, condition != null && condition.IsOverheating)",
                      "SetWarningLamp(oilWarningLamp, condition != null && oil < 15f)",
                      "SetWarningLamp(batteryWarningLamp, battery < 18f)",
                      "SetWarningLamp(fuelWarningLamp, fuel < 12f)",
                      "SetWarningLamp(electricalWarningLamp, engineStatus != null && engineStatus.HasElectricalFault)"):
            self.assertIn(token, self.source)

    def test_inactive_lamps_are_dim_and_active_lamps_red(self):
        start = self.source.index("private static void SetWarningLamp")
        end = self.source.index("private static string BuildGaugeBar", start)
        method = self.source[start:end]
        self.assertIn("active ? new Color(1f, 0.12f, 0.035f)", method)
        self.assertIn("new Color(0.045f, 0.055f, 0.065f)", method)

    def test_previous_instrument_test_python_syntax_is_valid(self):
        test_source = (ROOT / "tests/test_physical_instrument_cluster.py").read_text(encoding="utf-8")
        compile(test_source, "test_physical_instrument_cluster.py", "exec")


if __name__ == "__main__":
    unittest.main()
