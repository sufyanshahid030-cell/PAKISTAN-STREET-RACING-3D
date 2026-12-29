#!/usr/bin/env python3
"""Convert clipped OSM roads into local metres and a directed graph."""
import argparse
import json
import math
from pathlib import Path

WIDTHS = {
    "motorway": 18.0, "motorway_link": 8.0, "trunk": 14.0,
    "trunk_link": 7.0, "primary": 12.0, "primary_link": 6.5,
    "secondary": 9.0, "secondary_link": 5.5, "tertiary": 7.0,
    "tertiary_link": 5.0, "unclassified": 5.5, "residential": 5.0,
    "living_street": 4.0, "service": 3.5, "pedestrian": 3.0,
    "track": 3.0, "road": 5.0, "busway": 7.0,
}


def _graph(roads):
    nodes = {}
    edges = []
    seen = set()

    def node_id(point, level, osm_node_id=None):
        x, z = round(point[0], 1), round(point[1], 1)
        key = (f"osm_{osm_node_id}_l{level}" if osm_node_id is not None
               else f"n_{x:.1f}_{z:.1f}_l{level}")
        nodes.setdefault(key, {"id": key, "x": x, "z": z, "layer": level})
        return key

    for road in roads:
        level = int(road.get("layer", 0))
        osm_ids = road.get("osmNodeIds") or []
        ids = [
            node_id(point, level, osm_ids[i] if i < len(osm_ids) else None)
            for i, point in enumerate(road["points"])
        ]
        for start_node, end_node in zip(ids, ids[1:]):
            if start_node == end_node:
                continue
            direction = str(road.get("oneway", "no")).strip().lower()
            if direction in ("yes", "1", "true"):
                pairs = [(start_node, end_node)]
            elif direction == "-1":
                pairs = [(end_node, start_node)]
            elif direction in ("no", "0", "false", ""):
                pairs = [(start_node, end_node), (end_node, start_node)]
            else:
                raise ValueError(
                    f"Unsupported time-dependent or ambiguous OSM oneway value {direction!r} "
                    f"on way {road.get('osmWayId', '')}; refusing to invent bidirectional routing"
                )
            for start, end in pairs:
                key = (start, end, road["osmWayId"])
                if key in seen:
                    continue
                seen.add(key)
                edges.append({
                    "fromNode": start, "toNode": end,
                    "lengthMeters": round(math.hypot(nodes[start]["x"]-nodes[end]["x"], nodes[start]["z"]-nodes[end]["z"]), 3),
                    "osmWayId": road["osmWayId"], "name": road["name"],
                    "highway": road["highway"], "widthMeters": road["widthMeters"],
                    "surface": road["surface"], "layer": level,
                })

    adjacency = {key: set() for key in nodes}
    for edge in edges:
        adjacency[edge["fromNode"]].add(edge["toNode"])
        adjacency[edge["toNode"]].add(edge["fromNode"])
    unseen = set(nodes)
    sizes = []
    while unseen:
        stack = [unseen.pop()]
        size = 0
        while stack:
            current = stack.pop()
            size += 1
            for neighbour in adjacency[current]:
                if neighbour in unseen:
                    unseen.remove(neighbour)
                    stack.append(neighbour)
        sizes.append(size)

    return {
        "nodes": list(nodes.values()), "edges": edges,
        "directedEdgeCount": len(edges),
        "connectedComponentCount": len(sizes),
        "largestComponentNodes": max(sizes, default=0),
    }


def export(data, city, origin_lon, origin_lat, scale=1.0):
    if data.get("type") != "FeatureCollection":
        raise ValueError("Expected GeoJSON FeatureCollection")
    if not math.isfinite(scale) or scale <= 0:
        raise ValueError("meters scale must be finite and positive")
    if not math.isfinite(origin_lon) or not math.isfinite(origin_lat):
        raise ValueError("origin longitude/latitude must be finite")
    if not (-180 <= origin_lon <= 180 and -90 <= origin_lat <= 90):
        raise ValueError("origin longitude/latitude must be within WGS84 ranges")

    cos_lat = math.cos(math.radians(origin_lat))
    roads = []
    for feature in data.get("features", []):
        properties = feature.get("properties") or {}
        geometry = feature.get("geometry") or {}
        if properties.get("city_id") != city or geometry.get("type") != "LineString":
            continue
        coordinates = geometry.get("coordinates") or []
        if len(coordinates) < 2:
            continue

        source_node_ids = properties.get("osm_node_ids") or []
        points = []
        aligned_node_ids = []
        for index, coordinate in enumerate(coordinates):
            if len(coordinate) < 2:
                raise ValueError(f"Malformed coordinate in OSM way {properties.get('osm_way_id', '')}")
            lon, lat = float(coordinate[0]), float(coordinate[1])
            if not math.isfinite(lon) or not math.isfinite(lat):
                raise ValueError(f"Non-finite coordinate in OSM way {properties.get('osm_way_id', '')}")
            if not (-180 <= lon <= 180 and -90 <= lat <= 90):
                raise ValueError(f"Coordinate outside WGS84 range in OSM way {properties.get('osm_way_id', '')}")
            point = [
                round((float(lon) - origin_lon) * 111320 * cos_lat * scale, 3),
                round((float(lat) - origin_lat) * 110540 * scale, 3),
            ]
            # Keep the source node ID in lockstep with the retained point.
            # Otherwise a removed near-duplicate vertex shifts every later ID.
            if not points or (
                (point[0] - points[-1][0]) ** 2
                + (point[1] - points[-1][1]) ** 2 > 0.01
            ):
                points.append(point)
                aligned_node_ids.append(
                    source_node_ids[index] if index < len(source_node_ids) else None
                )

        if len(points) < 2:
            continue
        highway = properties.get("highway", "residential")
        way_id = str(properties.get("osm_way_id", ""))
        segment = int(properties.get("segment_index", 0))
        bridge = properties.get("bridge", "no")
        tunnel = properties.get("tunnel", "no")
        layer_value = properties.get("layer")
        layer = int(layer_value or (
            1 if bridge not in ("no", "", None)
            else -1 if tunnel not in ("no", "", None) else 0
        ))
        roads.append({
            "osmWayId": way_id, "segmentIndex": segment,
            "name": (properties.get("name") or properties.get("name_en")
                     or properties.get("name_ur") or ""),
            "highway": highway, "widthMeters": WIDTHS.get(highway, 5.0),
            "oneway": str(properties.get("oneway", "no")),
            "surface": properties.get("surface", ""),
            "bridge": bridge, "tunnel": tunnel, "layer": layer,
            "ref": properties.get("ref", ""), "lanes": properties.get("lanes", ""),
            "maxspeed": properties.get("maxspeed", ""),
            "access": properties.get("access", ""),
            "osmNodeIds": aligned_node_ids, "points": points,
        })

    graph = _graph(roads)
    return {
        "schemaVersion": 3, "cityId": city,
        "coordinateSystem": "local-meters-xz-equirectangular",
        "origin": {"longitude": origin_lon, "latitude": origin_lat},
        "metersScale": scale, "source": "OpenStreetMap contributors",
        "license": "ODbL-1.0", "attribution": "© OpenStreetMap contributors",
        "roadCount": len(roads), "roads": roads, "graph": graph,
    }


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("geojson", type=Path)
    parser.add_argument("--city", required=True)
    parser.add_argument("--origin-lon", required=True, type=float)
    parser.add_argument("--origin-lat", required=True, type=float)
    parser.add_argument("--scale", type=float, default=1)
    parser.add_argument("--output", required=True, type=Path)
    args = parser.parse_args()
    if args.scale <= 0:
        raise SystemExit("--scale must be positive")
    output = export(
        json.loads(args.geojson.read_text(encoding="utf-8")),
        args.city, args.origin_lon, args.origin_lat, args.scale,
    )
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(
        json.dumps(output, ensure_ascii=False, separators=(",", ":")),
        encoding="utf-8",
    )
    print(json.dumps({
        "city": args.city, "roads": output["roadCount"],
        "nodes": len(output["graph"]["nodes"]),
        "directed_edges": output["graph"]["directedEdgeCount"],
        "components": output["graph"]["connectedComponentCount"],
    }, indent=2))


if __name__ == "__main__":
    main()
