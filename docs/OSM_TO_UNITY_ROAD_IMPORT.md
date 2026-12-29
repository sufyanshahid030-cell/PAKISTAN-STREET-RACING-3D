# OSM road pipeline and Unity import

Use a verified GeoJSON city boundary and local OSM PBF. Extract:
`python tools/import_osm_city_roads.py --pbf pakistan-latest.osm.pbf --boundaries data/osm/city_boundaries.geojson --require-city sahiwal --output roads-sahiwal.geojson`

Export:
`python tools/export_unity_roads.py roads.geojson --city sahiwal --origin-lon <verified-longitude> --origin-lat <verified-latitude> --output sahiwal.roads.json`

Import in Unity Editor: **PSR > Maps > Import OSM Roads From Unity JSON...**. Runtime graph component is in `Assets/Scripts/World`.

The importer clips road ways to supplied verified polygons and preserves original OSM node IDs for retained source vertices, including distinct OSM IDs that share identical coordinates when those vertices remain distinct in the clipped geometry. It uses an ordered per-coordinate queue rather than a lossy coordinate-to-single-ID map. GEOS may collapse consecutive zero-length duplicate vertices during intersection; in that case the retained first vertex ID remains aligned and the redundant zero-length vertex is not emitted. The exporter keeps node IDs aligned with their coordinates when near-duplicate vertices are removed; this prevents an index shift from connecting a road vertex to the wrong source junction. Exporter uses OSM node identity plus vertical layer for topology; synthetic boundary-cut endpoints fall back to 0.1m coordinate snapping. This prevents unrelated nearby source nodes being merged only because they are close, and prevents differently layered overpasses/tunnels being joined in 2D. Ways with any invalid node location are skipped rather than silently joining across missing coordinates.

Edges remain directed for one-way rules. Weak connected components are reported separately. Runtime `FindShortestPath(startNodeId, endNodeId, out path, out distance)` calculates a basic shortest-distance directed path. It is not traffic-aware and does not yet apply turn restrictions, access profiles, speed limits or turn penalties.

Remaining topology limits: generated clipping endpoints are coordinate-snapped; bridge/tunnel correctness depends on OSM `layer` tagging; turn restrictions and traffic signals are not imported. Lane routing, terrain conformance, markings, sidewalks and streaming remain future work.

Run focused tests: `python -m pytest -q tests/test_road_graph_audit.py tests/test_export_unity_roads.py tests/test_osm_city_road_import.py`.

Do not replace greybox roads until verified boundaries, origin, scale and coverage are checked in Unity. Preserve © OpenStreetMap contributors attribution and ODbL 1.0 obligations.


The importer validates every supplied boundary as a non-empty valid Polygon/MultiPolygon with finite WGS84 longitude/latitude bounds, rejects duplicate/unknown city IDs, and rejects malformed/out-of-range road coordinates rather than exporting them. The output metadata records selected boundary city IDs and extraction counters (`ways_seen`, `road_ways_considered`, `ways_with_invalid_locations`, `road_features_written`). A way with an invalid source-node location is skipped as a whole to avoid drawing a false straight connection across missing geometry. These counters are diagnostics, not a completeness claim.

The Unity-road exporter also rejects non-finite/out-of-range WGS84 origins and malformed, non-finite or out-of-range source coordinates before converting degrees to local metres. Use a verified city origin in the same WGS84 coordinate reference as the extracted GeoJSON; do not estimate an origin from a greybox scene.

The importer supports repeated `--require-city` flags. It exits before processing the PBF if a requested city has no supplied verified polygon. The audit also rejects coordinates outside WGS84 longitude/latitude ranges. For Sahiwal, distinguish the District Sahiwal polygon from the Municipal Corporation city boundary and keep proposed planning roads separate from existing mapped roads.


## Per-city extraction report

Optionally create a machine-readable report alongside the clipped GeoJSON:

    python tools/import_osm_city_roads.py --pbf pakistan-latest.osm.pbf --boundaries data/osm/city_boundaries.geojson --require-city sahiwal --output roads-sahiwal.geojson --report reports/sahiwal-road-extraction.json

The report lists every supplied boundary, its extracted feature count, and a deliberately cautious status. BOUNDARY_SUPPLIED_NO_ROAD_FEATURES_EXTRACTED is a warning to inspect the boundary and PBF coverage; it is not proof that the city has no roads. ROAD_FEATURES_EXTRACTED_COMPLETENESS_UNVERIFIED means only that matching features were exported. Add --require-road-features to fail the command if any selected boundary produces zero road features. This check happens before the GeoJSON output is written, so a failed zero-feature import cannot leave a misleading empty roads file at the requested output path. The CLI also rejects a zero-byte PBF before starting extraction. These checks do not replace geographic completeness review or the road-graph audit.


## Large-PBF extraction performance

The importer prepares each verified city polygon once and reuses the prepared geometry for repeated way-intersection filtering while scanning the PBF. The extraction statistics include `boundary_intersection_checks`, making the number of city-boundary tests visible. Prepared geometry is only a performance optimization: exact polygon intersection and clipping are still used, and it does not alter boundary selection or imply complete road coverage.


## Unity runtime graph cost consistency and import preflight

The Unity runtime graph now reads each exported edge's lengthMeters rather than silently recomputing every edge cost from endpoint coordinates. It builds outgoing adjacency lists once per route query and only scans a settled node's outgoing edges. For older schema-v3 files where the new field deserializes as zero, it falls back to endpoint distance. Invalid endpoints, duplicate node IDs, non-finite node coordinates and invalid edge costs cause route failure rather than a fabricated route. The Editor importer also preflights the coordinate-system identifier, attribution, graph arrays, road widths and every road point before accepting the map. This is source-level and CI-tested; a Unity Editor import and Android runtime test still require a Unity environment and real source dataset.


## Large city route-search complexity

Unity's directed shortest-path search now uses a binary min-heap frontier with a prebuilt outgoing adjacency list and exported metric edge costs. This avoids repeated full-edge scans and the quadratic full-node minimum scan. Expected Dijkstra complexity is O((V + E) log V) for non-negative edge lengths. The heap skips stale frontier entries and preserves directed one-way routing. A Python CI source-contract test guards the Unity implementation shape; Unity compilation and device profiling remain outstanding.


## Fail-closed Unity import validation

The Editor importer validates the complete map payload before creating any GameObjects. It checks the exported road and directed-edge counts against their arrays, requires non-empty road/node/edge arrays, rejects duplicate or blank graph node IDs, verifies every directed edge references two distinct existing nodes and has a finite positive metric length, and checks every road has at least two finite X/Z points and a finite positive width. A rejected file leaves the Unity scene unchanged; it is not partially imported. This is guarded by source-contract tests in `tests/test_osm_city_road_import.py`. These tests do not replace a Unity Editor compilation/import using an actual verified city export.


## Transactional scene import

The Unity Editor importer now resolves its road shader before creating scene objects. It then builds the road meshes and graph under a temporary root; if any mesh/component creation throws, the entire temporary root is destroyed and the user is told that the import was rolled back. The Undo entry is registered only after all road meshes, the directed graph component and attribution object have been created successfully. This prevents a failed import from leaving a partially populated city in the scene. Source-contract tests cover the preflight, rollback and shader-resolution ordering; an actual Unity Editor import is still required to verify rendering and collider behaviour.


## Batched Unity road geometry

The Unity importer groups road features by OSM highway class and combines up to 128 features into each generated mesh/collider chunk. This reduces the number of scene GameObjects, MeshRenderers and MeshColliders compared with creating one object per road feature. Large chunks switch to 32-bit mesh indices when required. The batching preserves the exported road geometry and highway grouping; it does not add lane markings, sidewalks, terrain conformance, or visual road materials by class. The batch size is a conservative starting point and still needs profiling in Unity on the target Android device. CI source-contract tests check batching and index-format selection; actual Unity mesh/collider performance is not yet device-verified.


## Degenerate road geometry rejection

The Editor preflight also rejects consecutive duplicate X/Z vertices in a road polyline. Such zero-length segments can produce zero-area triangles and unstable MeshCollider geometry even when the point arrays are finite. The check runs before scene mutation and is covered by a CI source-contract test. It does not replace visual inspection of imported roads or Unity physics testing.


## Generated mesh ownership and cleanup

Each imported road-map root now owns the transient Mesh objects created for its batched road chunks. Destroying the imported root (including a failed transactional import rollback or an Undo removal) destroys those generated meshes in edit mode; play-mode destruction uses Unity's deferred Destroy path. This prevents transient native mesh objects from being orphaned when imported map objects are removed. CI checks the ownership registration and cleanup contract; Unity Editor Undo/scene-unload behaviour still requires an Editor test.
