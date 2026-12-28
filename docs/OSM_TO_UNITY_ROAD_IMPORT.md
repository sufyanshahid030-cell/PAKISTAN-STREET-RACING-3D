# OSM road pipeline and Unity import

Use a verified GeoJSON city boundary and local OSM PBF. Extract:
`python tools/import_osm_city_roads.py --pbf pakistan-latest.osm.pbf --boundaries data/osm/city_boundaries.geojson --output roads.geojson`

Export:
`python tools/export_unity_roads.py roads.geojson --city sahiwal --origin-lon <verified-longitude> --origin-lat <verified-latitude> --output sahiwal.roads.json`

In Unity Editor choose **PSR > Maps > Import OSM Roads From Unity JSON...**.

The importer is editor-only, but serializable road models and `PakistanImportedRoadGraph` now live under `Assets/Scripts/World`, so the imported directed graph and shortest-path API are available in player builds. `FindShortestPath(startNodeId, endNodeId, out path, out distance)` respects directed edges and returns a metre distance. It uses a basic shortest-distance Dijkstra implementation, not traffic-aware navigation.

The graph preserves OSM road layer metadata, so differently layered overpasses/tunnels are not joined merely because their 2D coordinates cross. This relies on accurate OSM tagging. Geometry is coordinate-snapped to 0.1m, not yet connected using original OSM node identity; turn restrictions, access profiles, signals, lane routing, terrain conformance, markings, sidewalks and streaming are not yet implemented.

Run focused road regression tests with `python -m pytest -q tests/test_road_graph_audit.py tests/test_export_unity_roads.py tests/test_osm_city_road_import.py`. The full legacy pytest discovery currently has unrelated failures in older feature-contract tests; the CI road suite is scoped to the road pipeline while existing validator and unittest steps remain enabled.

Do not replace greybox roads until verified boundaries, origin, scale and coverage have been checked in Unity. Preserve © OpenStreetMap contributors attribution and ODbL 1.0 obligations.
