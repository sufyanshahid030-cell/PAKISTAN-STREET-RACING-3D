from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


class VehicleMirrorTests(unittest.TestCase):
    def test_both_mirrors_are_generated(self):
        source = (ROOT / "Assets/Scripts/Vehicle/VehicleMirrorController.cs").read_text(encoding="utf-8")
        for token in ("Left Side Mirror", "Right Side Mirror", "Reflective Glass",
                      "BuildMirror", "BuildMirrors", "Destroy(collider)"):
            self.assertIn(token, source)

    def test_fold_and_adjustment_controls_are_bounded(self):
        source = (ROOT / "Assets/Scripts/Vehicle/VehicleMirrorController.cs").read_text(encoding="utf-8")
        for token in ("ToggleFold", "FoldMirrors", "UnfoldMirrors", "AdjustHorizontal",
                      "AdjustVertical", "ResetMirrorAim", "SetMirrorAim",
                      "Mathf.Clamp(horizontalAim + delta, -25f, 25f)",
                      "Mathf.Clamp(verticalAim + delta, -15f, 15f)"):
            self.assertIn(token, source)

    def test_all_player_vehicles_receive_mirror_controller(self):
        source = (ROOT / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs").read_text(encoding="utf-8")
        self.assertIn("GetComponent<VehicleMirrorController>() == null", source)
        self.assertIn("AddComponent<VehicleMirrorController>()", source)

    def test_mirror_animation_and_player_only_hud(self):
        source = (ROOT / "Assets/Scripts/Vehicle/VehicleMirrorController.cs").read_text(encoding="utf-8")
        self.assertIn("Quaternion.Slerp", source)
        self.assertIn("GetComponent<PlayerVehicleExitController>() == null", source)
        self.assertIn("MIRRORS: FOLDED", source)


if __name__ == "__main__":
    unittest.main()
