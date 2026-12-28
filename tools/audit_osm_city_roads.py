#!/usr/bin/env python3
"""Audit imported OSM city-road GeoJSON without inventing missing roads."""
import argparse
import json
import math
from collections import Counter, defaultdict
from pathlib import Path

EARTH_RADIUS_M = 6371008.8

def haversine(a, b):
    lon1, lat1 = map(math.radians, a[:2]); lon2, lat2 = map(math.radians, b[:2])
    dlat, dlon = lat2-lat1, lon2-lon1
    h = math.sin(dlat/2)**2 + math.cos(lat1)*math.cos(lat2)*math.sin(dlon/2)**2
    h = min(1.0, max(0.0, h))
    return 2 * EARTH_RADIUS_M * math.asin(math.sqrt(h))

def _endpoint_key(point, node_id, layer):
    if node_id not in (None, ""):
        return ("osm", str(node_id), str(layer or "0"))
    return ("coord", round(float(point[0]), 6), round(float(point[1]), 6), str(layer or "0"))

def _component_summary(endpoint_pairs):
    adjacency = defaultdict(set)
    for index, (start, end) in enumerate(endpoint_pairs):
        adjacency[start].add(index)
        adjacency[end].add(index)
    unseen = set(range(len(endpoint_pairs)))
    sizes = []
    while unseen:
        seed = unseen.pop()
        stack = [seed]
        size = 0
        while stack:
            current = stack.pop()
            size += 1
            start, end = endpoint_pairs[current]
            for key in (start, end):
                for neighbour in adjacency[key]:
                    if neighbour in unseen:
                        unseen.remove(neighbour)
                        stack.append(neighbour)
        sizes.append(size)
    return len(sizes), max(sizes, default=0)

def audit(path):
    data = json.loads(Path(path).read_text(encoding="utf-8"))
    if data.get("type") != "FeatureCollection":
        raise ValueError("Input must be a GeoJSON FeatureCollection")
    by_city = {}
    for feature in data.get("features", []):
        props = feature.get("properties") or {}; city = str(props.get("city_id", "")).lower()
        geom = feature.get("geometry") or {}
        if geom.get("type") != "LineString": continue
        coords = geom.get("coordinates") or []
        if len(coords) < 2: continue
        if any(len(point) < 2 or not all(math.isfinite(float(v)) for v in point[:2]) for point in coords):
            raise ValueError(f"Non-finite or malformed coordinates in city {city!r}")
        row = by_city.setdefault(city, {"features": 0, "named": 0, "unnamed": 0, "classes": Counter(), "oneway_yes": 0, "bridges": 0, "tunnels": 0, "length_km_approx": 0.0, "endpoint_keys": set(), "way_ids": set(), "duplicate_way_ids": 0, "endpoint_pairs": []})
        row["features"] += 1
        if props.get("name") or props.get("name_en") or props.get("name_ur"): row["named"] += 1
        else: row["unnamed"] += 1
        row["classes"][props.get("highway", "unknown")] += 1
        if str(props.get("oneway", "no")).lower() in ("yes", "1", "true"): row["oneway_yes"] += 1
        if str(props.get("bridge", "no")).lower() not in ("", "no", "false", "0"): row["bridges"] += 1
        if str(props.get("tunnel", "no")).lower() not in ("", "no", "false", "0"): row["tunnels"] += 1
        way_id = str(props.get("osm_way_id", ""))
        if way_id in row["way_ids"]: row["duplicate_way_ids"] += 1
        row["way_ids"].add(way_id)
        node_ids = props.get("osm_node_ids") or []
        layer = props.get("layer")
        if layer in (None, ""):
            bridge = str(props.get("bridge", "no")).lower()
            tunnel = str(props.get("tunnel", "no")).lower()
            layer = 1 if bridge not in ("", "no", "false", "0") else -1 if tunnel not in ("", "no", "false", "0") else 0
        start = _endpoint_key(coords[0], node_ids[0] if node_ids else None, layer)
        end = _endpoint_key(coords[-1], node_ids[-1] if len(node_ids) >= len(coords) else None, layer)
        row["endpoint_pairs"].append((start, end))
        row["endpoint_keys"].update((start, end))
        row["length_km_approx"] += sum(haversine(a, b) for a, b in zip(coords, coords[1:])) / 1000.0
    report = {"source": "OpenStreetMap contributors", "input": str(path), "cities": {}}
    for city, row in sorted(by_city.items()):
        components, largest = _component_summary(row["endpoint_pairs"])
        row["unique_endpoint_count"] = len(row["endpoint_keys"])
        row["endpoint_connected_components"] = components
        row["largest_endpoint_component_road_features"] = largest
        row["length_km_approx"] = round(row["length_km_approx"], 3)
        row["named_road_percent"] = round(100 * row["named"] / row["features"], 1) if row["features"] else 0.0
        row["road_classes"] = dict(sorted(row["classes"].items()))
        row["notes"] = ["Endpoint connectivity uses OSM endpoint node IDs where available and coordinate fallback for clipped endpoints.", "This is not a full intersection/turn-restriction topology analysis; roads may connect at interior vertices."]
        for key in ("classes", "endpoint_keys", "way_ids", "endpoint_pairs"): row.pop(key, None)
        report["cities"][city] = row
    return report

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("geojson", type=Path)
    parser.add_argument("--output", type=Path)
    args = parser.parse_args()
    report = audit(args.geojson)
    rendered = json.dumps(report, ensure_ascii=False, indent=2)
    if args.output: args.output.write_text(rendered + "\n", encoding="utf-8")
    print(rendered)

if __name__ == "__main__": main()
