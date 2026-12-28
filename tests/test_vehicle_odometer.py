from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


class VehicleOdometerTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.vehicle = (ROOT / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs").read_text(encoding="utf-8")
        cls.visual = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        cls.hud = (ROOT / "Assets/Scripts/UI/RoadsideInteractionHUD.cs").read_text(encoding="utf-8")
        cls.condition = (ROOT / "Assets/Scripts/World/VehicleConditionController.cs").read_text(encoding="utf-8")
        cls.workshop_hud = (ROOT / "Assets/Scripts/UI/RoadsideInteractionHUD.cs").read_text(encoding="utf-8")

    def test_odometer_and_trip_are_exposed_and_resettable(self):
        for token in ("public float OdometerKm => odometerKm;",
                      "public float TripDistanceKm => tripDistanceKm;",
                      "public void ResetTripMeter()", "tripDistanceKm = 0f;"):
            self.assertIn(token, self.vehicle)

    def test_distance_uses_planar_physics_position(self):
        self.assertIn("Vector3.ProjectOnPlane(current - lastOdometerPosition, Vector3.up).magnitude", self.vehicle)
        self.assertIn("odometerKm += kilometres;", self.vehicle)
        self.assertIn("tripDistanceKm += kilometres;", self.vehicle)

    def test_scene_teleports_and_invalid_values_are_ignored(self):
        self.assertIn("float.IsNaN(distance) || float.IsInfinity(distance) || distance > maximumPlausibleStep", self.vehicle)
        self.assertIn("lastOdometerPosition = current;", self.vehicle)

    def test_vehicle_distance_profile_is_saved_per_garage_vehicle(self):
        for token in ("PSR_Vehicle_OdometerKm_", "PSR_Vehicle_TripKm_", "garage.SelectionChanged += OnGarageVehicleChanged",
                      "PlayerPrefs.SetFloat(OdometerKeyPrefix + odometerVehicleId", "PlayerPrefs.SetFloat(TripMeterKeyPrefix + odometerVehicleId",
                      "private void OnApplicationPause(bool paused)", "private void OnApplicationQuit()"):
            self.assertIn(token, self.vehicle)

    def test_maintenance_uses_the_authoritative_vehicle_odometer(self):
        self.assertIn('PlayerPrefs.GetFloat("PSR_VehicleOdometer_" + vehicleId, 0f)', self.vehicle)
        self.assertIn("float authoritativeOdometer = vehicle.OdometerKm;", self.condition)
        self.assertIn("float travelled = authoritativeOdometer - lastVehicleOdometerKm;", self.condition)
        self.assertNotIn("vehicle.SpeedKph * Time.deltaTime / 3600f", self.condition)
        self.assertIn("odometerBaselineReady = false;", self.condition)

    def test_trip_reset_is_persisted_and_mobile_hud_exposes_reset(self):
        self.assertIn("tripDistanceKm = 0f;", self.vehicle)
        self.assertIn("SaveDistanceProfile();", self.vehicle)
        self.assertIn('"RESET TRIP"', self.hud)
        self.assertIn("drivingVehicle.ResetTripMeter();", self.hud)

    def test_full_service_includes_cooling_only_faults(self):
        self.assertIn("vehicleCondition.NeedsCoolingService);", self.workshop_hud)
        self.assertIn("vehicleCondition.NeedsOilService || vehicleCondition.NeedsCoolingService);", self.workshop_hud)
        self.assertIn("vehicleCondition.CoolingSystemQuote()", self.workshop_hud)

    def test_trip_computer_is_placed_above_roadside_service_panel(self):
        self.assertIn("float panelY = 12f;", self.workshop_hud)
        self.assertIn("float y = Screen.height * 0.34f;", self.workshop_hud)

    def test_cockpit_displays_both_distance_counters_in_kilometres(self):
        self.assertIn('drivingVehicle.OdometerKm.ToString("000000.0") + " km"', self.visual)
        self.assertIn('drivingVehicle.TripDistanceKm.ToString("0.00") + " km"', self.visual)


    def test_vehicle_switch_does_not_charge_new_vehicle_mileage_to_old_oil_profile(self):
        update = self.condition.split("private void Update()", 1)[1].split("public void ApplyImpact", 1)[0]
        self.assertIn("bool selectedVehicleChanged = garage != null", update)
        self.assertIn("if (vehicle != null && !selectedVehicleChanged)", update)
        self.assertIn("selectedVehicleChanged)", update)
        self.assertIn("oilHealth = Mathf.Max(0f, oilHealth - travelled * Mathf.Max(0.001f, oilWearPerKm))", update)



if __name__ == "__main__":
    unittest.main()
