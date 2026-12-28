#!/usr/bin/env python3
"""Extract attributed OSM road ways inside supplied city boundary polygons."""
from __future__ import annotations
import argparse
import json
from pathlib import Path
from typing import Any

CITY_IDS = {"lahore", "islamabad", "karachi", "faisalabad", "sahiwal", "samundri", "murree", "multan", "peshawar", "rawalpindi", "gujranwala", "hyderabad", "quetta", "bahawalpur", "sialkot", "abbottabad"}
ROAD_CLASSES = {"motorway", "motorway_link", "trunk", "trunk_link", "primary", "primary_link", "secondary", "secondary_link", "tertiary", "tertiary_link", "unclassified", "residential", "living_street", "service", "pedestrian", "track", "road", "busway"}

def load_boundaries(path: Path):
    try:
        from shapely.geometry import shape
    except ImportError as exc:
        raise SystemExit("Missing dependency: install tools/requirements-osm.txt") from exc
    data = json.loads(path.read_text(encoding="utf-8"))
    if data.get("type") != "FeatureCollection":
        raise ValueError("Boundary input must be a GeoJSON FeatureCollection")
    boundaries = {}
    for feature in data.get("features", []):
        city_id = str(feature.get("properties", {}).get("city_id", "")).lower()
        if city_id not in CITY_IDS:
            raise ValueError(f"Unknown/missing city_id on boundary feature: {city_id!r}")
        if city_id in boundaries:
            raise ValueError(f"Duplicate boundary for {city_id}")
        geometry = shape(feature["geometry"] )
        if geometry.is_empty or not geometry.is_valid or geometry.geom_type not in ("Polygon", "MultiPolygon"):
            raise ValueError(f"Invalid polygon boundary for {city_id}")
        boundaries[city_id] = geometry
    if not boundaries:
        raise ValueError("No city boundaries supplied; do not substitute invented rectangles")
    return boundaries

def road_feature(way: Any, coords: list[tuple[float, float]], city_id: str, polygon: Any):
    from shapely.geometry import LineString
    if len(coords) < 2:
        return None
    line = LineString(coords)
    if not line.is_valid or line.is_empty or not line.intersects(polygon):
        return None
    tags = way.tags
    highway = tags.get("highway", "")
    if highway not in ROAD_CLASSES:
        return None
    return {"type": "Feature", "geometry": line.__geo_interface__, "properties": {
        "city_id": city_id, "osm_way_id": int(way.id), "name": tags.get("name", ""),
        "name_en": tags.get("name:en", ""), "name_ur": tags.get("name:ur", ""),
        "highway": highway, "ref": tags.get("ref", ""), "oneway": tags.get("oneway", "no"),
        "lanes": tags.get("lanes", ""), "surface": tags.get("surface", ""),
        "maxspeed": tags.get("maxspeed", ""), "bridge": tags.get("bridge", "no"),
        "tunnel": tags.get("tunnel", "no"), "access": tags.get("access", ""),
        "service": tags.get("service", ""), "source": "OpenStreetMap",
    }}

def extract(pbf: Path, boundaries: dict, output: Path):
    try:
        import osmium
    except ImportError as exc:
        raise SystemExit("Missing dependency: install tools/requirements-osm.txt") from exc
    features = []
    class Handler(osmium.SimpleHandler):
        def way(self, way):
            highway = way.tags.get("highway", "")
            if highway not in ROAD_CLASSES or not way.nodes:
                return
            try:
                coords = [(float(node.lon), float(node.lat)) for node in way.nodes if node.location.valid()]
            except Exception:
                return
            for city_id, polygon in boundaries.items():
                feature = road_feature(way, coords, city_id, polygon)
                if feature is not None:
                    features.append(feature)
    Handler().apply_file(str(pbf), locations=True)
    output.parent.mkdir(parents=True, exist_ok=True)
    collection = {"type": "FeatureCollection", "name": "PakistanCityRoads", "features": features,
        "metadata": {"source": "OpenStreetMap contributors", "license": "ODbL 1.0",
        "attribution": "© OpenStreetMap contributors", "boundary_source": "User-supplied verified GeoJSON",
        "geometry_note": "Ways are retained whole when they intersect a supplied city polygon; clip/split for final city-edge rendering."}}
    output.write_text(json.dumps(collection, ensure_ascii=False, separators=(",", ":")), encoding="utf-8")
    counts = {city_id: sum(1 for f in features if f["properties"]["city_id"] == city_id) for city_id in boundaries}
    return counts

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--pbf", required=True, type=Path, help="Local OSM PBF extract")
    parser.add_argument("--boundaries", required=True, type=Path, help="GeoJSON FeatureCollection with city_id polygons")
    parser.add_argument("--output", required=True, type=Path, help="Output GeoJSON file")
    args = parser.parse_args()
    if not args.pbf.is_file(): raise SystemExit(f"PBF not found: {args.pbf}")
    boundaries = load_boundaries(args.boundaries)
    counts = extract(args.pbf, boundaries, args.output)
    print(json.dumps({"output": str(args.output), "road_features_by_city": counts}, indent=2))

if __name__ == "__main__": main()