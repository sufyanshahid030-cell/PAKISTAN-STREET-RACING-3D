from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]

class TowTruckDestinationTrafficTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = (ROOT / "Assets/Scripts/World/TowTruckRoadDispatchController.cs").read_text(encoding="utf-8")

    def test_tow_truck_does_not_treat_its_stranded_destination_as_blocking_traffic(self):
        traffic = self.source.split("private bool FindTraffic(", 1)[1].split("private bool FindSignal(", 1)[0]
        self.assertIn("target != null", traffic)
        self.assertIn("collider.transform == target", traffic)
        self.assertIn("collider.transform.IsChildOf(target)", traffic)
        self.assertIn("collider.GetComponentInParent<ArcadeVehicleController>() == null", traffic)

    def test_target_is_retained_until_the_winch_reaches_the_breakdown_vehicle(self):
        outbound = self.source.split("private void Update()", 1)[1].split("private void MoveAlongRoute()", 1)[0]
        self.assertIn("if (!returning && target == null)", outbound)
        self.assertIn("BeginLoadingForTransport(target)", outbound)
        self.assertIn("target = null;", outbound)

if __name__ == "__main__":
    unittest.main()
