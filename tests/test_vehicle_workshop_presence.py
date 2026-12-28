from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


class VehicleWorkshopPresenceTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = (ROOT / "Assets/Scripts/World/VehicleWorkshopService.cs").read_text(encoding="utf-8")

    def test_workshop_tracks_each_vehicle_collider_independently(self):
        self.assertIn("Dictionary<int, VehicleConditionController> vehiclesInZone", self.source)
        self.assertIn("vehiclesInZone[colliderId] = found;", self.source)
        self.assertIn("vehiclesInZone.Remove(other.GetInstanceID())", self.source)

    def test_workshop_refreshes_presence_on_enter_stay_and_exit(self):
        self.assertIn("OnTriggerEnter(Collider other) => TrackVehicleCollider(other)", self.source)
        self.assertIn("OnTriggerStay(Collider other) => TrackVehicleCollider(other)", self.source)
        self.assertIn("RefreshNearbyVehicle();", self.source)

    def test_workshop_chooses_nearest_stopped_vehicle_and_prunes_destroyed_references(self):
        self.assertIn("if (!CanServiceVehicle(candidate)) continue;", self.source)
        self.assertIn("float nearestDistance = float.PositiveInfinity;", self.source)
        self.assertIn("staleColliderIds.Add(entry.Key);", self.source)
        self.assertIn("vehiclesInZone.Remove(staleColliderIds[i]);", self.source)

    def test_disabling_workshop_clears_cached_vehicle_references(self):
        self.assertIn("private void OnDisable()", self.source)
        self.assertIn("vehiclesInZone.Clear();", self.source)
        self.assertIn("nearbyVehicle = null;", self.source)


if __name__ == "__main__":
    unittest.main()
