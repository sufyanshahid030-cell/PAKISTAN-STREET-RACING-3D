from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "Assets/Scripts/Vehicle/VehicleEngineController.cs"


class PerVehicleElectricalPersistenceTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SOURCE.read_text(encoding="utf-8")

    def test_engine_subscribes_to_garage_selection_and_unsubscribes(self):
        self.assertIn('garage.SelectionChanged += HandleVehicleSelectionChanged;', self.source)
        self.assertIn('garage.SelectionChanged -= HandleVehicleSelectionChanged;', self.source)

    def test_switch_saves_old_vehicle_and_loads_new_vehicle_electrics(self):
        self.assertIn('SaveBattery();\n            vehicleId = definition.id;\n            LoadElectricalState();', self.source)
        self.assertIn('PlayerPrefs.GetFloat(BatterySavePrefix + vehicleId, 100f)', self.source)
        self.assertIn('PlayerPrefs.GetFloat(AlternatorSavePrefix + vehicleId, 100f)', self.source)
        self.assertIn('PlayerPrefs.GetFloat(WiringSavePrefix + vehicleId, 100f)', self.source)

    def test_low_battery_after_vehicle_switch_prevents_running_engine(self):
        self.assertIn('if (batteryChargePercent < minimumStartChargePercent && State == VehicleEngineState.Running)', self.source)
        self.assertIn('State = VehicleEngineState.Stalled;', self.source)
        self.assertIn('vehicle.SetThrottle(0f);', self.source)


if __name__ == "__main__":
    unittest.main()
