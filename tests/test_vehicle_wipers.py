from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


class VehicleWiperTests(unittest.TestCase):
    def test_wiper_blades_are_procedurally_created_without_colliders(self):
        source = (ROOT / "Assets/Scripts/Vehicle/VehicleWiperController.cs").read_text(encoding="utf-8")
        for token in ("BuildWipers", "Left Windshield Wiper", "Right Windshield Wiper",
                      "BuildBlade", "Destroy(collider)", "localScale"):
            self.assertIn(token, source)

    def test_manual_and_automatic_controls_exist(self):
        source = (ROOT / "Assets/Scripts/Vehicle/VehicleWiperController.cs").read_text(encoding="utf-8")
        for token in ("ToggleWipers", "SetWipers", "ToggleAutomaticMode",
                      "SetAutomaticMode", "automaticMode", "CurrentPreset",
                      "WeatherPreset.Rain", "WIPERS: ON", "AUTO: ON"):
            self.assertIn(token, source)

    def test_wipers_sweep_and_stop(self):
        source = (ROOT / "Assets/Scripts/Vehicle/VehicleWiperController.cs").read_text(encoding="utf-8")
        self.assertIn("Mathf.Sin(phase) * sweepAngle", source)
        self.assertIn("float sweep = wipersOn ? Mathf.Sin(phase) * sweepAngle : 0f;", source)
        self.assertIn("Quaternion.Euler", source)
        self.assertIn("GetComponent<PlayerVehicleExitController>() == null", source)


if __name__ == "__main__":
    unittest.main()
