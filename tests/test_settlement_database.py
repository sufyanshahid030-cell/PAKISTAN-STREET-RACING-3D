import csv
import json
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path


ROOT = Path(__file__).resolve().parents[1]
BUILDER = ROOT / "tools" / "build_settlement_database.py"


class SettlementDatabaseBuilderTests(unittest.TestCase):
    def test_merge_dedup_ambiguous_names_and_coordinate_provenance(self):
        with tempfile.TemporaryDirectory() as temp:
            temp = Path(temp)
            pbs = temp / "pbs.csv"
            osm = temp / "osm.geojson"
            output = temp / "settlements.json"

            with pbs.open("w", newline="", encoding="utf-8") as stream:
                writer = csv.DictWriter(
                    stream,
                    fieldnames=["mouza_name", "district", "tehsil", "status"],
                )
                writer.writeheader()
                writer.writerow({
                    "mouza_name": "Chak 10", "district": "Sahiwal",
                    "tehsil": "Sahiwal", "status": "rural",
                })
                writer.writerow({
                    "mouza_name": "Same Name", "district": "Sahiwal",
                    "tehsil": "Sahiwal", "status": "village",
                })
                writer.writerow({
                    "mouza_name": "Same Name", "district": "Sahiwal",
                    "tehsil": "Chichawatni", "status": "village",
                })

            osm.write_text(json.dumps({
                "type": "FeatureCollection",
                "features": [
                    {
                        "type": "Feature",
                        "properties": {"name": "Chak 10", "place": "hamlet"},
                        "geometry": {"type": "Point", "coordinates": [73.1, 30.7]},
                    },
                    {
                        "type": "Feature",
                        "properties": {"name": "Same Name", "place": "village"},
                        "geometry": {"type": "Point", "coordinates": [73.2, 30.8]},
                    },
                ],
            }), encoding="utf-8")

            subprocess.run(
                [
                    sys.executable, str(BUILDER),
                    "--pbs-csv", str(pbs),
                    "--osm-geojson", str(osm),
                    "--out", str(output),
                ],
                check=True,
                capture_output=True,
                text=True,
            )

            data = json.loads(output.read_text(encoding="utf-8"))
            rows = data["settlements"]
            self.assertEqual(data["schemaVersion"], 1)
            self.assertEqual(data["coordinateSystem"], "WGS84")
            self.assertEqual(len(rows), 4)

            chak = next(x for x in rows if x["name"] == "Chak 10")
            self.assertEqual(chak["district"], "Sahiwal")
            self.assertEqual(chak["tehsil"], "Sahiwal")
            self.assertEqual(chak["kind"], "village")
            self.assertEqual(chak["latitude"], 30.7)
            self.assertEqual(chak["longitude"], 73.1)
            self.assertTrue(chak["administrativelyVerified"])
            self.assertTrue(chak["coordinateVerified"])
            self.assertIn("Pakistan Bureau of Statistics", chak["source"])
            self.assertIn("OpenStreetMap contributors", chak["source"])

            same_name = [x for x in rows if x["name"] == "Same Name"]
            self.assertEqual(len(same_name), 3)
            self.assertEqual(
                sum(1 for x in same_name if x["district"] == "Sahiwal"), 2
            )
            ambiguous = next(
                x for x in same_name if not x["district"] and not x["tehsil"]
            )
            self.assertFalse(ambiguous["administrativelyVerified"])
            self.assertEqual(ambiguous["latitude"], 30.8)

    def test_missing_coordinates_are_not_guessed(self):
        with tempfile.TemporaryDirectory() as temp:
            temp = Path(temp)
            pbs = temp / "pbs.csv"
            output = temp / "settlements.json"
            with pbs.open("w", newline="", encoding="utf-8") as stream:
                writer = csv.DictWriter(
                    stream, fieldnames=["name", "district", "tehsil"]
                )
                writer.writeheader()
                writer.writerow({
                    "name": "Unmapped Chak", "district": "Sahiwal",
                    "tehsil": "Sahiwal",
                })
            subprocess.run(
                [
                    sys.executable, str(BUILDER),
                    "--pbs-csv", str(pbs), "--out", str(output),
                ],
                check=True,
                capture_output=True,
                text=True,
            )
            row = json.loads(output.read_text(encoding="utf-8"))["settlements"][0]
            self.assertIsNone(row["latitude"])
            self.assertIsNone(row["longitude"])
            self.assertFalse(row["coordinateVerified"])
            self.assertTrue(row["administrativelyVerified"])


if __name__ == "__main__":
    unittest.main()
