from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


class CockpitTemperatureWarningTests(unittest.TestCase):
    def test_temperature_reads_live_condition_telemetry(self):
        source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        method = source[source.index("private void UpdateDashboardReadout()"):source.index("private static string BuildGaugeBar")]
        for token in ("condition.EngineTemperatureC", "condition.OilHealth", "condition.CoolantHealth",
                      "condition.IsOverheating", '"ENGINE TEMP  "', '"  TEMP " + BuildGaugeBar'):
            self.assertIn(token, method)

    def test_warning_telltales_cover_thermal_oil_coolant_electrical_and_fuel(self):
        source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        method = source[source.index("private void UpdateDashboardReadout()"):source.index("private static string BuildGaugeBar")]
        for token in ('warnings += "TEMP! "', 'warnings += "OIL! "',
                      'warnings += "COOLANT! "', 'warnings += "ELEC! "',
                      'warnings += "FUEL! "', '"SYSTEMS NORMAL"'):
            self.assertIn(token, method)

    def test_temperature_and_warning_displays_are_created_in_cabin(self):
        source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        for token in ("Live Engine Temperature Gauge", "Instrument Warning Tell-tales",
                      "dashboardTemperatureReadout = temperatureObject.AddComponent<TextMesh>()",
                      "dashboardWarningReadout = warningObject.AddComponent<TextMesh>()"):
            self.assertIn(token, source)

    def test_overheat_and_near_limit_use_distinct_colors(self):
        source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        self.assertIn("temperature >= 98f", source)
        self.assertIn("condition.IsOverheating", source)


if __name__ == "__main__":
    unittest.main()
