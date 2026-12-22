from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]
SUSPENSION = ROOT / "Assets/Scripts/Vehicle/VehicleSuspensionController.cs"
VEHICLE = ROOT / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs"


class VehicleSuspensionTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.suspension = SUSPENSION.read_text(encoding="utf-8")
        cls.vehicle = VEHICLE.read_text(encoding="utf-8")

    def test_four_independent_suspension_points_are_configurable(self):
        for anchor in ("frontLeftAnchor", "frontRightAnchor", "rearLeftAnchor", "rearRightAnchor"):
            self.assertIn(anchor, self.suspension)

    def test_suspension_uses_ground_raycast_and_filters_own_vehicle(self):
        self.assertIn("Physics.RaycastNonAlloc", self.suspension)
        self.assertIn("hits[i].collider.attachedRigidbody == body", self.suspension)
        self.assertIn("QueryTriggerInteraction.Ignore", self.suspension)

    def test_spring_damper_and_anti_roll_apply_at_contact_points(self):
        self.assertIn("springStrength", self.suspension)
        self.assertIn("damperStrength", self.suspension)
        self.assertIn("body.AddForceAtPosition", self.suspension)
        self.assertIn("ApplyAntiRoll(0, 1)", self.suspension)
        self.assertIn("ApplyAntiRoll(2, 3)", self.suspension)

    def test_anti_roll_pushes_compressed_side_up_and_opposite_side_down(self):
        self.assertIn("body.AddForceAtPosition(axis * force, leftPoint, ForceMode.Force)", self.suspension)
        self.assertIn("body.AddForceAtPosition(-axis * force, rightPoint, ForceMode.Force)", self.suspension)

    def test_suspension_controller_is_attached_to_all_drivable_cars(self):
        self.assertIn("GetComponent<VehicleSuspensionController>()", self.vehicle)
        self.assertIn("gameObject.AddComponent<VehicleSuspensionController>()", self.vehicle)

    def test_fixed_update_does_not_allocate_anchor_arrays(self):
        fixed = self.suspension.split("private void FixedUpdate()", 1)[1].split("private void SampleAndApply", 1)[0]
        self.assertNotIn("new Vector3[", fixed)
        self.assertNotIn("new Vector3 {", fixed)


if __name__ == "__main__":
    unittest.main()
