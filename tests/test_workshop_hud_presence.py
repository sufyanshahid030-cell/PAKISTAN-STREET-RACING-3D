from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]

class WorkshopHudPresenceTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = (ROOT / "Assets/Scripts/UI/RoadsideInteractionHUD.cs").read_text(encoding="utf-8")

    def test_hud_tracks_workshop_colliders_individually(self):
        self.assertIn("Dictionary<int, VehicleWorkshopService> nearbyWorkshopColliders", self.source)
        self.assertIn("nearbyWorkshopColliders[colliderId] = workshop;", self.source)
        self.assertIn("nearbyWorkshopColliders.Remove(other.GetInstanceID())", self.source)

    def test_hud_refreshes_workshop_presence_on_trigger_stay(self):
        self.assertIn("private void OnTriggerStay(Collider other)", self.source)
        self.assertIn("TrackWorkshopCollider(other);", self.source)
        self.assertIn("RefreshNearbyWorkshop();", self.source)

    def test_hud_selects_nearest_workshop_and_prunes_destroyed_references(self):
        self.assertIn("float nearestDistance = float.PositiveInfinity;", self.source)
        self.assertIn("staleWorkshopColliderIds.Add(entry.Key);", self.source)
        self.assertIn("nearbyWorkshop = candidate;", self.source)

    def test_hud_clears_workshop_cache_when_disabled(self):
        self.assertIn("nearbyWorkshopColliders.Clear();", self.source)

if __name__ == "__main__":
    unittest.main()
