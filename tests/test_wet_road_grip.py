from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]
WEATHER = ROOT / "Assets/Scripts/World/WeatherController.cs"
VEHICLE = ROOT / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs"


class WetRoadGripTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.weather = WEATHER.read_text(encoding="utf-8")
        cls.vehicle = VEHICLE.read_text(encoding="utf-8")

    def test_rain_preset_reduces_global_road_grip_and_clear_restores_it(self):
        self.assertIn("GlobalGripMultiplier", self.weather)
        self.assertIn("preset == WeatherPreset.Rain ? 0.78f : 1f", self.weather)
        self.assertIn("GlobalGripMultiplier = 1f", self.weather)

    def test_wet_grip_affects_lateral_traction_and_braking(self):
        self.assertIn("* speedGrip * WeatherController.GlobalGripMultiplier", self.vehicle)
        self.assertIn("tyreConditionMultiplier * WeatherController.GlobalGripMultiplier, ForceMode.Force", self.vehicle)

    def test_dense_fog_does_not_apply_rain_traction_penalty(self):
        self.assertIn("preset == WeatherPreset.Rain ? 0.78f : 1f", self.weather)


if __name__ == "__main__":
    unittest.main()
