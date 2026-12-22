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

    @staticmethod
    def verified_row(**overrides):
        row = {
            "id": "sahiwal-sahiwal-sahiwal",
            "name": "Sahiwal",
            "district": "Sahiwal",
            "tehsil": "Sahiwal",
            "latitude": 30.66,
            "longitude": 73.10,
            "coordinateVerified": True,
            "administrativelyVerified": True,
            "source": "PBS; OpenStreetMap contributors",
        }
        row.update(overrides)
        return row

    def test_complete_verified_coverage_passes(self):
        result = self.run_audit(
            {"schemaVersion": 1, "settlements": [self.verified_row()]},
            "--expected-district", "sahiwal",
            "--expected-tehsil", "SAHIWAL:Sahiwal",
        )
        self.assertEqual(result.returncode, 0, result.stderr)
        self.assertTrue(json.loads(result.stdout)["readyForWorldPlacement"])

    def test_incomplete_data_fails_closed(self):
        result = self.run_audit(
            {
                "schemaVersion": 1,
                "settlements": [self.verified_row(
                    id="unmapped-chak", name="Unmapped Chak",
                    latitude=None, longitude=None, coordinateVerified=False,
                )],
            },
            "--expected-district", "Sahiwal",
            "--expected-district", "Lahore",
        )
        self.assertEqual(result.returncode, 2)
        report = json.loads(result.stdout)
        self.assertFalse(report["readyForWorldPlacement"])
        self.assertEqual(report["missingCoordinatesCount"], 1)
        self.assertEqual(report["missingExpectedDistricts"], ["Lahore"])

    def test_out_of_country_coordinate_is_rejected(self):
        result = self.run_audit({
            "schemaVersion": 1,
            "settlements": [self.verified_row(latitude=40.0, longitude=73.1)],
        })
        self.assertEqual(result.returncode, 2)
        self.assertEqual(
            json.loads(result.stdout)["coordinatesOutsidePakistanBoundsCount"], 1
        )

    def test_duplicate_ids_and_missing_source_are_rejected(self):
        first = self.verified_row()
        second = self.verified_row(name="Harappa", id=first["id"], source="")
        result = self.run_audit({
            "schemaVersion": 1, "settlements": [first, second],
        })
        self.assertEqual(result.returncode, 2)
        report = json.loads(result.stdout)
        self.assertEqual(report["duplicateIdsCount"], 1)
        self.assertEqual(report["missingSourceCount"], 1)


if __name__ == "__main__":
    unittest.main()
