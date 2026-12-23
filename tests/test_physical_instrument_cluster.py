from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


class PhysicalInstrumentClusterTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")

    def test_three_live_needle_channels_are_updated(self):
        for token in ("speedometerNeedle.localRotation", "tachometerNeedle.localRotation",
                      "temperatureNeedle.localRotation", "Mathf.Clamp01(speed / 240f)",
                      "Mathf.InverseLerp(50f, 125f, temperature)"):
            self.assertIn(token, self.source)

    def test_cluster_creates_three_distinct_dials(self):
        for token in ('CreateInstrumentDial("Speedometer Dial"',
                      'CreateInstrumentDial("Tachometer Dial"',
                      'CreateInstrumentDial("Temperature Dial"'):
            self.assertIn(token, self.source)

    def test_dial_has_face_ticks_and_pivoted_needle(self):
        start = self.source.index("private Transform CreateInstrumentDial")
        end = self.source.index("private Renderer CreateInteriorPart", start)
        method = self.source[start:end]
        for token in ('" Face"', "for (int tick = 0; tick < 9; tick++)",
                      '" Tick " + tick', '" Needle Pivot"', '" Live Needle"',
                      "return pivot.transform;"):
            self.assertIn(token, method)

    def test_needle_geometry_has_no_physics_collider(self):
        start = self.source.index("private Transform CreateInstrumentDial")
        end = self.source.index("private Renderer CreateInteriorPart", start)
        method = self.source[start:end]
        self.assertIn("if (needleCollider != null) DestroyObject(needleCollider);", method)
        self.assertIn("if (hubCollider != null) DestroyObject(hubCollider);", method)


if __name__ == "__main__":
    unittest.main()
