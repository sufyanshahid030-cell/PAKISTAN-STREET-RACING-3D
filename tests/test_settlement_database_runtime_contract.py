import unittest
from pathlib import Path


ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "Assets" / "Scripts" / "World" / "PakistanSettlementDatabase.cs"


class SettlementDatabaseRuntimeContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = SOURCE.read_text(encoding="utf-8")

    def test_world_placement_requires_both_verification_flags_and_source(self):
        self.assertIn("coordinateVerified && administrativelyVerified && !string.IsNullOrWhiteSpace(source)", self.source)

    def test_duplicate_ids_are_filtered_case_insensitively(self):
        self.assertIn("new HashSet<string>(StringComparer.OrdinalIgnoreCase)", self.source)
        self.assertIn("if (!seenIds.Add(item.id.Trim()))", self.source)

    def test_loader_keeps_ungeocoded_records_out_of_world_placement(self):
        self.assertIn("ForWorldPlacement", self.source)
        self.assertIn("records[i].IsWorldPlaceable", self.source)


if __name__ == "__main__":
    unittest.main()
