from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]

class OnFootWorkshopPresenceTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = (ROOT / "Assets/Scripts/World/PlayerOnFootServiceHUD.cs").read_text(encoding="utf-8")

    def test_on_foot_hud_tracks_workshop_colliders_independently(self):
        self.assertIn("Dictionary<int, VehicleWorkshopService> workshopsInRange", self.source)
        self.assertIn("workshopsInRange[colliderId] = found;", self.source)
        self.assertIn("workshopsInRange.Remove(other.GetInstanceID())", self.source)

    def test_compound_workshop_presence_refreshes_on_enter_stay_and_exit(self):
        self.assertIn("TrackWorkshopCollider(other);", self.source)
        self.assertIn("private void OnTriggerStay(Collider other)", self.source)
        self.assertIn("RefreshNearestWorkshop();", self.source)

    def test_nearest_workshop_is_selected_and_destroyed_references_are_pruned(self):
        self.assertIn("float nearestDistance = float.PositiveInfinity;", self.source)
        self.assertIn("staleWorkshopColliderIds.Add(entry.Key);", self.source)
        self.assertIn("workshopsInRange.Remove(staleWorkshopColliderIds[i]);", self.source)

    def test_disabling_on_foot_hud_clears_workshop_contacts(self):
        self.assertIn("private void OnDisable()", self.source)
        self.assertIn("workshopsInRange.Clear();", self.source)
        self.assertIn("workshop = null;", self.source)

if __name__ == "__main__":
    unittest.main()
