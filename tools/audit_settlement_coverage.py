#!/usr/bin/env python3
"""Audit settlement export completeness without treating missing data as complete."""
from __future__ import annotations

import argparse
import json
import sys
import unicodedata
from collections import defaultdict
from pathlib import Path


def norm(value: str) -> str:
    value = unicodedata.normalize("NFKC", value or "").casefold()
    return " ".join(value.split())


def has_coordinates(row: dict) -> bool:
    try:
        lat = float(row.get("latitude"))
        lon = float(row.get("longitude"))
    except (TypeError, ValueError):
        return False
    return -90 <= lat <= 90 and -180 <= lon <= 180 and (lat != 0 or lon != 0)


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--database", required=True, help="Settlement JSON export")
    parser.add_argument("--expected-district", action="append", default=[])
    parser.add_argument(
        "--expected-tehsil", action="append", default=[],
        help="Expected district:tehsil pair; repeat for every required tehsil",
    )
    parser.add_argument("--report", help="Optional JSON report output path")
    args = parser.parse_args()

    data = json.loads(Path(args.database).read_text(encoding="utf-8"))
    if data.get("schemaVersion") != 1 or not isinstance(data.get("settlements"), list):
        raise SystemExit("Unsupported settlement database schema")

    rows = data["settlements"]
    districts = defaultdict(int)
    tehsils = defaultdict(int)
    missing_coordinates = []
    unverified_coordinates = []
    unverified_admin = []
    missing_sources = []
    seen = set()
    duplicates = []

    for row in rows:
        name = str(row.get("name") or "").strip()
        district = str(row.get("district") or "").strip()
        tehsil = str(row.get("tehsil") or "").strip()
        if district:
            districts[district] += 1
        if district and tehsil:
            tehsils[(district, tehsil)] += 1
        key = (norm(name), norm(district), norm(tehsil))
        if key in seen:
            duplicates.append({"name": name, "district": district, "tehsil": tehsil})
        seen.add(key)
        if not has_coordinates(row):
            missing_coordinates.append(name)
        if has_coordinates(row) and not row.get("coordinateVerified", False):
            unverified_coordinates.append(name)
        if not row.get("administrativelyVerified", False):
            unverified_admin.append(name)
        if not str(row.get("source") or "").strip():
            missing_sources.append(name)

    missing_districts = [x for x in args.expected_district if x not in districts]
    missing_tehsils = []
    for pair in args.expected_tehsil:
        if ":" not in pair:
            raise SystemExit(f"Expected tehsil must be district:tehsil: {pair}")
        district, tehsil = (part.strip() for part in pair.split(":", 1))
        if (district, tehsil) not in tehsils:
            missing_tehsils.append(f"{district}:{tehsil}")

    report = {
        "schemaVersion": 1,
        "totalRecords": len(rows),
        "districtCounts": dict(sorted(districts.items())),
        "tehsilCounts": {
            f"{district}:{tehsil}": count
            for (district, tehsil), count in sorted(tehsils.items())
        },
        "missingExpectedDistricts": missing_districts,
        "missingExpectedTehsils": missing_tehsils,
        "missingCoordinatesCount": len(missing_coordinates),
        "unverifiedCoordinatesCount": len(unverified_coordinates),
        "unverifiedAdministrativeCount": len(unverified_admin),
        "missingSourceCount": len(missing_sources),
        "duplicateKeysCount": len(duplicates),
        "readyForWorldPlacement": not any((
            missing_coordinates, unverified_coordinates, unverified_admin,
            missing_sources, duplicates, missing_districts, missing_tehsils,
        )),
    }
    rendered = json.dumps(report, ensure_ascii=False, indent=2)
    print(rendered)
    if args.report:
        target = Path(args.report)
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_text(rendered + "\\n", encoding="utf-8")
    return 0 if report["readyForWorldPlacement"] else 2


if __name__ == "__main__":
    sys.exit(main())
