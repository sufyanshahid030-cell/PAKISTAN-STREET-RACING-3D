from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "Assets/Scripts/Vehicle/FuelTankController.cs"


class FuelPersistenceTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SOURCE.read_text(encoding="utf-8")

    def test_fuel_is_saved_per_selected_vehicle_id(self):
        self.assertIn('private const string FuelSavePrefix = "PSR_VehicleFuel_";', self.source)
        self.assertIn('garage.SelectedVehicle.id', self.source)
        self.assertIn('PlayerPrefs.SetFloat(FuelSavePrefix + vehicleId, currentLitres);', self.source)
        self.assertIn('PlayerPrefs.GetFloat(FuelSavePrefix + vehicleId, currentLitres)', self.source)

    def test_fuel_reloads_when_garage_vehicle_selection_changes(self):
        self.assertIn('garage.SelectionChanged += HandleVehicleSelectionChanged;', self.source)
        self.assertIn('garage.SelectionChanged -= HandleVehicleSelectionChanged;', self.source)
        self.assertIn('SaveFuel();\n            vehicleId = definition.id;\n            LoadFuel();', self.source)

    def test_fuel_saves_after_refill_pause_and_component_disable(self):
        self.assertIn('public void AddFuel(float litres)', self.source)
        self.assertIn('private void OnApplicationPause(bool paused)', self.source)
        self.assertIn('if (paused) SaveFuel();', self.source)
        self.assertIn('private void OnDisable()', self.source)
        self.assertIn('if (Mathf.Abs(currentLitres - lastSavedLitres) >= 0.1f) SaveFuel();', self.source)

    def test_loaded_fuel_updates_engine_cutoff_and_hud_event(self):
        self.assertIn('ApplyEngineState();\n            FuelChanged?.Invoke(CurrentLitres, CapacityLitres);', self.source)
        self.assertIn('engine.SetFuelAvailable(HasFuel);', self.source)
        self.assertIn('vehicle.SetFuelCutoff(!HasFuel);', self.source)


if __name__ == "__main__":
    unittest.main()
