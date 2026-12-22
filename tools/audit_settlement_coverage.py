#!/usr/bin/env python3
"""Audit settlement export integrity and world-placement readiness."""
from __future__ import annotations

import argparse
import json
import sys
import unicodedata
from collections import defaultdict
from pathlib import Path


# Broad WGS84 bounds for Pakistan and its administered territories. These are
# sanity bounds, not official administrative boundaries or a substitute for GIS.
PAKISTAN_BOUNDS = (23.5, 37.5, 60.5, 77.9)


def norm(value: str) -> str:
    value = unicodedata.normalize("NFKC", value or "").casefold()
    return " ".join(value.split())


def coordinates(row: dict):
    try:
        lat = float(row.get("latitude"))
        lon = float(row.get("longitude"))
    except (TypeError, ValueError):
        return None
    if not (-90 <= lat <= 90 and -180 <= lon <= 180) or (lat == 0 and lon == 0):
        return None
    return lat, lon


def is_in_pakistan(lat: float, lon: float) -> bool:
    south, north, west, east = PAKISTAN_BOUNDS
    return south <= lat <= north and west <= lon <= east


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
    outside_pakistan = []
    unverified_admin = []
    missing_sources = []
    missing_identity = []
    seen_keys = set()
    seen_ids = set()
    duplicate_keys = []
    duplicate_ids = []
    malformed_rows = []

    for index, row in enumerate(rows):
        if not isinstance(row, dict):
            malformed_rows.append(index)
            continue
        name = str(row.get("name") or "").strip()
        district = str(row.get("district") or "").strip()
        tehsil = str(row.get("tehsil") or "").strip()
        record_id = str(row.get("id") or "").strip()
        if not name or not record_id:
            missing_identity.append({"index": index, "name": name, "id": record_id})
        if district:
            districts[norm(district)] += 1
        if district and tehsil:
            tehsils[(norm(district), norm(tehsil))] += 1

        key = (norm(name), norm(district), norm(tehsil))
        if key in seen_keys:
            duplicate_keys.append({"name": name, "district": district, "tehsil": tehsil})
        seen_keys.add(key)
        if record_id:
            normalized_id = norm(record_id)
            if normalized_id in seen_ids:
                duplicate_ids.append(record_id)
            seen_ids.add(normalized_id)

        point = coordinates(row)
        if point is None:
            missing_coordinates.append(name or f"row:{index}")
        else:
            lat, lon = point
            if not row.get("coordinateVerified", False):
                unverified_coordinates.append(name)
            if not is_in_pakistan(lat, lon):
                outside_pakistan.append({"name": name, "latitude": lat, "longitude": lon})
        if not row.get("administrativelyVerified", False):
            unverified_admin.append(name)
        if not str(row.get("source") or "").strip():
            missing_sources.append(name or f"row:{index}")

    missing_districts = [
        value for value in args.expected_district
        if norm(value) not in districts
    ]
    missing_tehsils = []
    for pair in args.expected_tehsil:
        if ":" not in pair:
            raise SystemExit(f"Expected tehsil must be district:tehsil: {pair}")
        district, tehsil = (norm(part.strip()) for part in pair.split(":", 1))
        if (district, tehsil) not in tehsils:
            missing_tehsils.append(f"{district}:{tehsil}")

    blockers = (
        missing_coordinates, unverified_coordinates, outside_pakistan,
        unverified_admin, missing_sources, missing_identity, malformed_rows,
        duplicate_keys, duplicate_ids, missing_districts, missing_tehsils,
    )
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
        "coordinatesOutsidePakistanBoundsCount": len(outside_pakistan),
        "unverifiedAdministrativeCount": len(unverified_admin),
        "missingSourceCount": len(missing_sources),
        "missingIdentityCount": len(missing_identity),
        "malformedRowsCount": len(malformed_rows),
        "duplicateKeysCount": len(duplicate_keys),
        "duplicateIdsCount": len(duplicate_ids),
        "readyForWorldPlacement": not any(blockers),
    }
    rendered = json.dumps(report, ensure_ascii=False, indent=2)
    print(rendered)
    if args.report:
        target = Path(args.report)
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_text(rendered + "\n", encoding="utf-8")
    return 0 if report["readyForWorldPlacement"] else 2


if __name__ == "__main__":
    sys.exit(main())
