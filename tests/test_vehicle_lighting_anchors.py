from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "Assets/Scripts/Vehicle/VehicleLightingController.cs"


class VehicleLightingAnchorTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SOURCE.read_text(encoding="utf-8")

    def test_authored_anchor_matcher_preserves_left_right_suffixes(self):
        self.assertIn('string rawCandidateName = candidate.name.ToLowerInvariant().Trim();', self.source)
        self.assertIn('rawCandidateName.EndsWith("_l")', self.source)
        self.assertIn('rawCandidateName.EndsWith("_r")', self.source)
        self.assertIn('rawCandidateName.Contains("_l_")', self.source)
        self.assertIn('rawCandidateName.Contains("_r_")', self.source)

    def test_authored_anchor_matching_still_supports_word_side_names(self):
        self.assertIn('rawCandidateName.Contains("left")', self.source)
        self.assertIn('rawCandidateName.Contains("right")', self.source)
        self.assertIn('if (wantsLeft && !candidateLeft) continue;', self.source)
        self.assertIn('if (wantsRight && !candidateRight) continue;', self.source)

    def test_bounds_fallback_remains_when_no_authored_anchor_exists(self):
        self.assertIn('if (authoredAnchor != null)', self.source)
        self.assertIn('bounds.extents.x', self.source)
        self.assertIn('bounds.extents.z', self.source)


if __name__ == "__main__":
    unittest.main()
