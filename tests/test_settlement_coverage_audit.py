import json
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path


ROOT = Path(__file__).resolve().parents[1]
AUDITOR = ROOT / "tools" / "audit_settlement_coverage.py"


class SettlementCoverageAuditTests(unittest.TestCase):
    def run_audit(self, data, *extra):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        database = Path(temp.name) / "settlements.json"
        database.write_text(json.dumps(data), encoding="utf-8")
        return subprocess.run(
            [sys.executable, str(AUDITOR), "--database", str(database), *extra],
            capture_output=True,
            text=True,
        )

    def test_complete_verified_coverage_passes(self):
        result = self.run_audit(
            {
                "schemaVersion": 1,
                "settlements": [{
                    "name": "Sahiwal", "district": "Sahiwal", "tehsil": "Sahiwal",
                    "latitude": 30.66, "longitude": 73.10,
                    "coordinateVerified": True, "administrativelyVerified": True,
                    "source": "PBS; OpenStreetMap contributors",
                }],
            },
            "--expected-district", "Sahiwal",
            "--expected-tehsil", "Sahiwal:Sahiwal",
        )
        self.assertEqual(result.returncode, 0, result.stderr)
        self.assertTrue(json.loads(result.stdout)["readyForWorldPlacement"])

    def test_incomplete_data_fails_closed(self):
        result = self.run_audit(
            {
                "schemaVersion": 1,
                "settlements": [{
                    "name": "Unmapped Chak", "district": "Sahiwal", "tehsil": "Sahiwal",
                    "latitude": None, "longitude": None,
                    "coordinateVerified": False, "administrativelyVerified": True,
                    "source": "Pakistan Bureau of Statistics",
                }],
            },
            "--expected-district", "Sahiwal",
            "--expected-district", "Lahore",
        )
        self.assertEqual(result.returncode, 2)
        report = json.loads(result.stdout)
        self.assertFalse(report["readyForWorldPlacement"])
        self.assertEqual(report["missingCoordinatesCount"], 1)
        self.assertEqual(report["missingExpectedDistricts"], ["Lahore"])


if __name__ == "__main__":
    unittest.main()
