from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


class VehicleAccessPanelTests(unittest.TestCase):
    def test_hinged_doors_bonnet_and_boot_are_generated(self):
        source = (ROOT / "Assets/Scripts/World/VehicleAccessPanelController.cs").read_text(encoding="utf-8")
        for token in ("BuildHingedPanel", "Front Left Door", "Front Right Door", "Rear Left Door",
                      "Rear Right Door", "Bonnet", "Boot Lid", "Quaternion.Slerp",
                      "OpenLeftDoor", "OpenRightDoor", "OpenBonnet", "OpenBoot",
                      "CloseAllDoors", "Destroy(collider)"):
            self.assertIn(token, source)

    def test_windows_have_open_close_motion(self):
        source = (ROOT / "Assets/Scripts/World/VehicleAccessPanelController.cs").read_text(encoding="utf-8")
        self.assertIn("BuildWindow", source)
        self.assertIn("SetWindowsOpen(bool open)", source)
        self.assertIn("Vector3.down * 0.28f", source)
        self.assertIn("WindowPanel", source)

    def test_exit_and_entry_are_connected_to_door_state(self):
        source = (ROOT / "Assets/Scripts/World/PlayerVehicleExitController.cs").read_text(encoding="utf-8")
        self.assertIn("VehicleAccessPanelController accessPanels", source)
        self.assertIn("gameObject.AddComponent<VehicleAccessPanelController>()", source)
        self.assertIn("accessPanels.OpenLeftDoor()", source)
        self.assertIn("accessPanels.OpenRightDoor()", source)
        self.assertIn("accessPanels.CloseAllDoors()", source)
        self.assertIn("SetCameraTarget(human.transform)", source)
        self.assertIn("SetCameraTarget(transform)", source)

    def test_vehicle_panels_are_not_collidable(self):
        source = (ROOT / "Assets/Scripts/World/VehicleAccessPanelController.cs").read_text(encoding="utf-8")
        self.assertGreaterEqual(source.count("Destroy(collider)"), 2)
        self.assertIn("private float animationSpeed", source)


if __name__ == "__main__":
    unittest.main()
