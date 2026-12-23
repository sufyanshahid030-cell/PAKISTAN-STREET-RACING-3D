from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


def read(path):
    return (ROOT / path).read_text(encoding="utf-8")


class AiPhysicsOverflowSafetyTests(unittest.TestCase):
    def test_saturated_forward_query_fails_closed_without_allocating_all_hits(self):
        source = read("Assets/Scripts/AI/WaypointAIDriver.cs")
        scan = source[source.index("private void ScanForward"):source.index("private float GetRaceAwarenessMultiplier")]
        self.assertIn("hitCount >= obstacleHits.Length", scan)
        self.assertIn("pedestrianAhead = hitCount >= obstacleHits.Length", scan)
        self.assertIn("obstacleDistance = 0f", scan)
        self.assertNotIn("Physics.SphereCastAll", scan)

    def test_saturated_rear_query_blocks_reverse_recovery_without_allocating(self):
        source = read("Assets/Scripts/AI/WaypointAIDriver.cs")
        rear = source[source.index("private bool IsRearPathClear"):source.index("private float GetSideClearance")]
        self.assertIn("hitCount >= sideHits.Length", rear)
        self.assertIn("if (hitCount >= sideHits.Length) return false", rear)
        self.assertNotIn("Physics.SphereCastAll", rear)

    def test_saturated_side_lane_query_reports_zero_clearance_without_allocating(self):
        source = read("Assets/Scripts/AI/WaypointAIDriver.cs")
        side = source[source.index("private float GetSideClearance"):source.index("private void OnEnable")]
        self.assertIn("if (hitCount >= sideHits.Length) return 0f", side)
        self.assertNotIn("Physics.SphereCastAll", side)

    def test_ai_traffic_keeps_preallocated_physics_buffers(self):
        source = read("Assets/Scripts/AI/WaypointAIDriver.cs")
        self.assertIn("private readonly RaycastHit[] obstacleHits = new RaycastHit[12]", source)
        self.assertIn("private readonly RaycastHit[] sideHits = new RaycastHit[12]", source)


if __name__ == "__main__":
    unittest.main()
