from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]

class VehicleServiceLedgerLifetimeTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.ledger = (ROOT / "Assets/Scripts/World/VehicleServiceLedger.cs").read_text(encoding="utf-8")
        cls.hud = (ROOT / "Assets/Scripts/UI/RoadsideInteractionHUD.cs").read_text(encoding="utf-8")

    def test_lifetime_count_and_spend_are_persisted_separately_from_bounded_receipts(self):
        self.assertIn("LifetimeCountKey", self.ledger)
        self.assertIn("LifetimeTotalKey", self.ledger)
        self.assertIn("public static long LifetimeCount", self.ledger)
        self.assertIn("public static long TotalSpent", self.ledger)
        self.assertIn("MaximumReceipts = 40", self.ledger)

    def test_legacy_ledger_migrates_existing_receipts_to_lifetime_totals(self):
        self.assertIn("EnsureLifetimeCounters()", self.ledger)
        self.assertIn("if (!PlayerPrefs.HasKey(LifetimeCountKey)) WriteLong(LifetimeCountKey, count);", self.ledger)
        self.assertIn("if (!PlayerPrefs.HasKey(LifetimeTotalKey)) WriteLong(LifetimeTotalKey, total);", self.ledger)

    def test_receipt_numbers_continue_after_old_receipts_are_trimmed(self):
        self.assertIn("long lifetimeCount = LifetimeCount;", self.ledger)
        self.assertIn("(int)lifetimeCount + 1", self.ledger)
        self.assertIn("WriteLong(LifetimeCountKey, lifetimeCount + 1);", self.ledger)

    def test_hud_distinguishes_recent_receipts_from_lifetime_totals(self):
        self.assertIn("RECENT RECEIPTS:", self.hud)
        self.assertIn("LIFETIME SERVICES:", self.hud)
        self.assertIn("TOTAL SPENT Rs ", self.hud)

if __name__ == "__main__":
    unittest.main()
