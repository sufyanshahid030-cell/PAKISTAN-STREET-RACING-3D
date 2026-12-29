# Verified-boundary OSM to Unity road pipeline

This repository contains the extraction/export/import tooling, but it does **not** currently contain a verified city-boundary dataset or a downloaded Pakistan OSM PBF. The example file `data/osm/city_boundaries.example.geojson` is intentionally empty. Therefore no city can honestly be marked as having complete imported real-world roads yet.

## Required source data

- Free public Pakistan OSM PBF: [Geofabrik Pakistan extract](https://download.geofabrik.de/asia/pakistan/).
- A separately verified GeoJSON FeatureCollection containing one valid Polygon/MultiPolygon per selected city. Each feature must carry a `city_id` matching the game catalog. Do not use invented rectangles or generated city extents as official boundaries.
- Verified origin longitude/latitude for each exported city, recorded with the boundary version and source date.

## Extraction and import

Install the Python dependencies:

```bash
python -m pip install -r tools/requirements-osm.txt
```

Extract roads only inside supplied city polygons:

```bash
python tools/import_osm_city_roads.py --pbf pakistan-latest.osm.pbf --boundaries data/osm/city_boundaries.geojson --output roads.geojson
```

Audit the extracted coverage without padding missing cities:

```bash
python tools/audit_osm_city_roads.py roads.geojson --output reports/osm-road-audit.json
```

The default audit checks all 16 game city IDs and explicitly lists absent cities as `NOT_IMPORTED`. To audit a smaller subset, pass repeated `--expected-city` options, for example `--expected-city sahiwal --expected-city lahore`. A city with road features is marked `ROAD_FEATURES_PRESENT_NOT_COMPLETENESS_VERIFIED`; this is not a claim that its real road network is complete.

Export one city to local metres and a directed graph:

```bash
python tools/export_unity_roads.py roads.geojson --city sahiwal --origin-lon <verified-longitude> --origin-lat <verified-latitude> --output sahiwal.roads.json
```

In Unity run **PSR > Maps > Import OSM Roads From Unity JSON...**. Keep imported OSM roads under their own root and do not delete greybox roads until visual alignment, coverage, scale, topology and performance are accepted.

## Topology guarantees and limits

- Original OSM node IDs are preserved for retained source vertices.
- The exporter keeps IDs aligned when near-duplicate local-metre vertices are removed.
- Graph identity uses OSM node ID plus vertical layer, avoiding false joins of unrelated nearby nodes and grade-separated roads.
- One-way direction is retained: `oneway=yes` is forward, `oneway=-1` is reverse, and other values are treated as bidirectional.
- Clipped synthetic endpoints have no source OSM node ID and use coordinate fallback for joining.
- Consecutive zero-length duplicate vertices may be collapsed by the geometry engine during clipping; the retained first vertex ID remains aligned.
- Bridge/tunnel separation depends on OSM layer tagging. Turn restrictions, traffic signals, lane-level routing, turn penalties, traffic-aware routing, sidewalks, markings, terrain conformance and streaming are not fully implemented.

The coverage audit reports endpoint-connected components and the largest component size. It joins endpoints by OSM node identity and vertical layer when available, with coordinate fallback for synthetic clipped endpoints. This is an endpoint-only diagnostic, not proof of full intersection or turn-restriction topology. Road length and named-road ratios are also not proof of full coverage. Preserve OSM attribution and ODbL 1.0 obligations in every distributed derived map package. Record source, extract date, boundary version and verification status.


## Sahiwal reference material and boundary-selection warning

The Punjab Local Government & Community Development Department's District Sahiwal Land Use & Zoning Plan contains separate Municipal Corporation Sahiwal and District Sahiwal maps. It identifies existing roads, railway, canals, built-up areas and administrative/planning boundaries. Use the map edition and boundary type that matches the game area; do not confuse the district polygon with the municipal-city polygon, and do not treat proposed ring/structure-plan roads as existing roads.

- District Sahiwal Land Use & Zoning Plan (official report): https://pmu-lgcdd.gop.pk/wp-content/uploads/2025/03/District-Sahiwal-Land-Use-and-Zoning-Plan-Report.pdf
- Urban Unit Sahiwal Regional Plan: https://urbanunit.gov.pk/Download/publications/Files/19/2024/Sahiwal%20Regional%20Plan_Urban%20Planning_28%20June_%202024%20.pdf
- OSM Sahiwal boundary candidate discovery (not a pre-approved boundary): https://tools.paintmaps.com/map-cropping/PK/4-1108692363/samples

These references are source leads, not vector boundary data committed to this repository. The Paintmaps page suggests a broad Sahiwal-area bounding box, not a verified municipal polygon. A human/GIS review must identify the correct OSM relation or digitized official polygon and record its source, administrative level, retrieval date and geometry checksum before import. Do not use the separate Sahiwal in Sargodha district.


## Sahiwal OSM candidate discovery (not yet verified)

Two Overpass QL templates are committed under `data/osm/queries/`:

- `sahiwal_boundary_candidates.overpassql` lists administrative boundary relation candidates in a broad Sahiwal-area bounding box. The box is only a discovery extent; it is not the city boundary.
- `sahiwal_roads_for_verified_relation.overpassql` previews highway ways inside a relation area after a human replaces the placeholder with a verified relation ID. Never use an unreviewed candidate ID.

The candidate extent is published by the Paintmaps Sahiwal sample page (30.165903–30.933878 N, 72.393281–73.377608 E), which also suggests searching OSM boundary relations. It may cover the wider district/region and must not be used as the municipal boundary. Cross-check candidates against the official District Sahiwal planning report, which distinguishes Municipal Corporation Sahiwal and district planning geography. The official plan is a cartographic reference, not a committed vector boundary. References: https://tools.paintmaps.com/map-cropping/PK/4-1108692363/samples and https://pmu-lgcdd.gop.pk/wp-content/uploads/2025/03/District-Sahiwal-Land-Use-and-Zoning-Plan-Report.pdf.


## Metric edge lengths and routing audit

Unity road graph exports now store a precomputed `lengthMeters` on every directed edge. This avoids repeatedly looking up endpoint coordinates during route search and makes the route cost explicit in the exported graph. The graph audit rejects non-finite, zero or negative supplied edge lengths. Legacy graph files without this field remain readable by the audit, which derives their edge cost from node coordinates. These lengths represent planar local-metre segment distance only; they do not account for traffic, turn penalties, elevation or travel time.


## Unity runtime route safety

The Unity runtime uses a binary min-heap for Dijkstra frontier selection and skips stale queue entries. Before building adjacency, it rejects null edges, empty endpoint IDs, unknown nodes, self-loops and invalid/non-positive edge costs. This prevents null dictionary-key exceptions and malformed directed edges from entering a route search. Automated source-contract tests cover the heap path and endpoint guards; Unity compilation and device play tests are still separate release gates.


## Cached Unity route graph

The runtime now builds and validates its node-index dictionary and directed adjacency lists once, on the first route query after initialization. Subsequent path searches reuse that immutable cache and allocate only their per-query Dijkstra cost/predecessor arrays and heap. Calling `Initialize` with a new graph invalidates the cache so the next route query rebuilds it. Invalid graph data is cached as invalid until reinitialization, avoiding repeated expensive validation of the same broken payload. This optimization reduces repeated dictionary construction and edge traversal for GPS/routing requests; it does not change one-way direction or route costs. Automated source-contract tests cover cache reuse, invalidation and empty-graph rejection.


The Unity exporter now fails closed for ambiguous or time-dependent `oneway` values such as `reversible` and `alternating`. It only creates forward edges for `yes/1/true`, reverse edges for `-1`, and paired directed edges for explicit bidirectional values `no/0/false` or a missing value. Unsupported values are rejected with the OSM way ID rather than silently treated as two-way roads. Time-dependent access and conditional one-way rules require a separate time-aware routing implementation.
