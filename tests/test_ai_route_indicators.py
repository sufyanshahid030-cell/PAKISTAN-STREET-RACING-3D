from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


def read(path):
    return (ROOT / path).read_text(encoding="utf-8")


class AiRouteIndicatorTests(unittest.TestCase):
    def test_ai_driver_uses_next_waypoint_geometry_for_turn_direction(self):
        source = read("Assets/Scripts/AI/WaypointAIDriver.cs")
        self.assertIn("Vector3.SignedAngle(incoming, outgoing, Vector3.up)", source)
        self.assertIn("current.position - waypoints[targetIndex - 1].position", source)
        self.assertIn("current.position - transform.position", source)
        self.assertIn("Mathf.Abs(turnAngle) < 24f", source)
        self.assertIn("turnAngle > 0f ? 1 : -1", source)

    def test_ai_turn_signal_is_activated_before_junction_with_speed_lookahead(self):
        source = read("Assets/Scripts/AI/WaypointAIDriver.cs")
        self.assertIn("Mathf.Max(28f, speedMps * 3.5f)", source)
        self.assertIn("distanceToJunction > signalDistance", source)
        self.assertIn("UpdateRouteIndicator();", source)

    def test_ai_indicator_does_not_restart_every_fixed_update(self):
        source = read("Assets/Scripts/AI/WaypointAIDriver.cs")
        self.assertIn("indicatorWaypointIndex == targetIndex", source)
        self.assertIn("indicatorWaypointIndex = targetIndex", source)

    def test_ai_indicator_control_is_idempotent_and_clears_hazards(self):
        source = read("Assets/Scripts/Vehicle/VehicleLightingController.cs")
        self.assertIn("public void SetAIIndicator(int direction)", source)
        self.assertIn("if (leftOn == nextLeft && rightOn == nextRight && !hazardsOn) return;", source)
        self.assertIn("hazardsOn = false;", source)
        self.assertIn("if (leftOn || rightOn) BeginIndicatorTurn();", source)

    def test_route_indicators_reset_when_ai_route_or_race_resets(self):
        source = read("Assets/Scripts/AI/WaypointAIDriver.cs")
        self.assertIn("indicatorWaypointIndex = -1;", source)
        self.assertIn("routeLighting.SetAIIndicator(0);", source)


if __name__ == "__main__":
    unittest.main()
