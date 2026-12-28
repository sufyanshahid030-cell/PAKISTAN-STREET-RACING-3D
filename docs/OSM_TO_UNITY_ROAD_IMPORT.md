# OSM road pipeline and Unity import

Use a verified GeoJSON city boundary and a local OSM PBF. Extract roads with:
`python tools/import_osm_city_roads.py --pbf pakistan-latest.osm.pbf --boundaries data/osm/city_boundaries.geojson --output roads.geojson`

Export local-metre Unity data:
`python tools/export_unity_roads.py roads.geojson --city sahiwal --origin-lon <verified-longitude> --origin-lat <verified-latitude> --output sahiwal.roads.json`

Import from Unity Editor: **PSR > Maps > Import OSM Roads From Unity JSON...**.

The exporter retains clipped parts of the same OSM way, one-way direction, names, road classes, surface, lanes, speed, access, bridge/tunnel and layer. Graph nodes include vertical layer, so grade-separated crossings at different layer values are not falsely joined. Connected-component diagnostics now use weak/undirected connectivity, while edges remain directed. The audit tool `tools/audit_road_graph.py` checks graph references, duplicates, isolated nodes and components; it can calculate shortest directed paths by node ID.

OSM's `layer=*` describes vertical ordering at crossings; bridge/tunnel ways commonly use positive/negative layers. This does not encode absolute elevation. Missing or incorrect tags can still produce incorrect junctions. Geometry is coordinate-snapped (0.1 m), not yet joined using original OSM node IDs. Turn restrictions, traffic signals, lane-level routing, terrain conformance, road markings, sidewalks and streaming remain future work.

Never replace placeholder greybox roads until verified boundaries, origin, scale and imported road coverage have been checked in Unity. Preserve © OpenStreetMap contributors attribution and ODbL 1.0 obligations.

## Runtime routing and graph integrity

The imported Unity graph component exposes `FindShortestPath(startNodeId, endNodeId, out path, out distance)`. It searches directed edges, so one-way restrictions are respected. It returns false when either endpoint is absent or no directed route exists. Distances are calculated from local-metre node coordinates. This is a basic shortest-distance route, not a production traffic-aware navigation engine; it does not yet apply turn restrictions, access profiles, speed limits or turn penalties.

The Python graph audit can be run with:
```bash
python tools/audit_road_graph.py sahiwal.roads.json
python tools/audit_road_graph.py sahiwal.roads.json --route <start-node-id> <end-node-id>
```
