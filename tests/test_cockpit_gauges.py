from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


class CockpitGaugeTests(unittest.TestCase):
    def test_gauge_bars_use_live_rpm_fuel_and_battery(self):
        source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        method = source[source.index("private void UpdateDashboardReadout()"):source.index("public void SetBodyKitStyle")]
        for token in ("BuildGaugeBar(rpm01, 10)", "BuildGaugeBar(fuel / 100f, 5)",
                      "BuildGaugeBar(battery / 100f, 5)", "dashboardGaugeReadout.color"):
            self.assertIn(token, method)

    def test_indicator_and_hazard_telltales_blink(self):
        source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        method = source[source.index("private void UpdateDashboardReadout()"):source.index("public void SetBodyKitStyle")]
        for token in ("Mathf.Repeat(Time.time, 0.8f)", "lamps.LeftIndicatorOn",
                      "lamps.RightIndicatorOn", "lamps.HazardsOn"):
            self.assertIn(token, method)

    def test_dashboard_uses_real_line_breaks_not_literal_backslash_n(self):
        source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        method = source[source.index("private void UpdateDashboardReadout()"):source.index("public void SetBodyKitStyle")]
        self.assertIn(' + "\\n" +', method)
        self.assertNotIn(' + "\\\\n" +', method)

    def test_gauge_helper_clamps_segments(self):
        source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        self.assertIn("Mathf.Clamp01(value)", source)
        self.assertIn("new string('|', filled)", source)
        self.assertIn("new string('.', segments - filled)", source)


if __name__ == "__main__":
    unittest.main()
