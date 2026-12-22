#!/usr/bin/env python3
"""Merge PBS mouza/locality CSV and OpenStreetMap GeoJSON into a Unity-ready settlement database.

The tool deliberately does not invent coordinates. PBS records can be imported without
coordinates and later matched to OSM points by normalized name + district/tehsil.
"""
from __future__ import annotations
import argparse
import csv
import json
import re
import unicodedata
from pathlib import Path

def norm(value: str) -> str:
    value = unicodedata.normalize("NFKC", value or "").casefold()
    value = re.sub(r"[^a-z0-9]+", " ", value)
    return " ".join(value.split())

def slug(value: str) -> str:
    value = norm(value).replace(" ", "-")
    return value or "unnamed"

def first(row, names):
    for key in names:
        if key in row and str(row[key]).strip():
            return str(row[key]).strip()
    return ""

def classify(kind: str, name: str) -> str:
    value = (kind + " " + name).casefold()
    if "city" in value or "municipal corporation" in value:
        return "city"
    if "town" in value or "municipal committee" in value or "tehsil" in value:
        return "town"
    if any(token in value for token in ("hamlet", "village", "mouza", "chak", "deh", "killi", "basti")):
        return "village"
    if any(token in value for token in ("junction", "adda", "mor", "bridge", "interchange")):
        return "junction"
    if any(token in value for token in ("suburb", "neighbourhood", "neighborhood", "locality", "quarter", "isolated_dwelling")):
        return "settlement"
    return "settlement"

def valid_coord(lat, lon):
    try:
        lat, lon = float(lat), float(lon)
    except (TypeError, ValueError):
        return None, None
    if not (-90 <= lat <= 90 and -180 <= lon <= 180):
        return None, None
    return lat, lon

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--pbs-csv", action="append", default=[], help="PBS mouza/locality CSV; repeatable")
    parser.add_argument("--osm-geojson", action="append", default=[], help="OSM place-point GeoJSON; repeatable")
    parser.add_argument("--out", required=True)
    parser.add_argument("--default-province", default="Punjab")
    args = parser.parse_args()

    records = {}
    def upsert(name, district, tehsil, kind, lat, lon, source, verified):
        if not name:
            return
        lat, lon = valid_coord(lat, lon)
        key = (norm(name), norm(district), norm(tehsil))
        if not key[0]:
            return
        current = records.get(key)
        item = {
            "id": slug(district + "-" + tehsil + "-" + name),
            "name": name,
            "kind": classify(kind, name),
            "province": args.default_province,
            "district": district,
            "tehsil": tehsil,
            "latitude": lat,
            "longitude": lon,
            "source": source,
            "administrativelyVerified": bool(verified),
            "coordinateVerified": lat is not None and lon is not None and source.startswith("OpenStreetMap")
        }
        if current:
            if current["latitude"] is None and lat is not None:
                current["latitude"], current["longitude"] = lat, lon
                current["coordinateVerified"] = item["coordinateVerified"]
            current["administrativelyVerified"] |= item["administrativelyVerified"]
            if source not in current["source"].split("; "):
                current["source"] += "; " + source
            if current["kind"] == "settlement" and item["kind"] != "settlement":
                current["kind"] = item["kind"]
            return
        records[key] = item

    for filename in args.pbs_csv:
        with Path(filename).open(encoding="utf-8-sig", newline="") as stream:
            for row in csv.DictReader(stream):
                row = {norm(k).replace(" ", "_"): v for k, v in row.items()}
                name = first(row, ("mouza_name", "village_name", "locality_name", "settlement_name", "name"))
                district = first(row, ("district", "district_name"))
                tehsil = first(row, ("tehsil", "tehsil_name", "taluka"))
                kind = first(row, ("status", "type", "kind", "urban_rural"))
                lat = first(row, ("latitude", "lat", "y"))
                lon = first(row, ("longitude", "lon", "lng", "x"))
                upsert(name, district, tehsil, kind, lat, lon, "Pakistan Bureau of Statistics", True)

    for filename in args.osm_geojson:
        data = json.loads(Path(filename).read_text(encoding="utf-8"))
        for feature in data.get("features", []):
            props = feature.get("properties") or {}
            geometry = feature.get("geometry") or {}
            if geometry.get("type") != "Point":
                continue
            coords = geometry.get("coordinates") or []
            if len(coords) < 2:
                continue
            tags = props.get("tags") or props
            name = first(tags, ("name:en", "name", "name:ur", "name:pa"))
            district = first(tags, ("addr:district", "district", "is_in:district"))
            tehsil = first(tags, ("addr:subdistrict", "subdistrict", "tehsil", "is_in:county"))
            # Many OSM extracts do not carry district/tehsil tags. Only inherit an
            # administrative label when this normalized place name is unique in PBS.
            if name and not district and not tehsil:
                candidates = [item for key, item in records.items() if key[0] == norm(name)]
                if len(candidates) == 1:
                    district = candidates[0]["district"]
                    tehsil = candidates[0]["tehsil"]
            place = first(tags, ("place", "type"))
            upsert(name, district, tehsil, place, coords[1], coords[0], "OpenStreetMap contributors", False)

    output = {
        "schemaVersion": 1,
        "coordinateSystem": "WGS84",
        "settlements": sorted(records.values(), key=lambda x: (norm(x["district"]), norm(x["tehsil"]), norm(x["name"])))
    }
    target = Path(args.out)
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_text(json.dumps(output, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    missing = sum(1 for item in output["settlements"] if item["latitude"] is None)
    print(f"Wrote {len(output['settlements'])} unique settlements to {target}; {missing} need coordinates.")
    print("No missing coordinate was guessed. Review duplicates and OSM/PBS spellings before release.")

if __name__ == "__main__":
    main()
