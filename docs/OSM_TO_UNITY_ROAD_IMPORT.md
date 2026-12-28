# OSM to Unity road import

1. Extract roads from a public OSM PBF using `tools/import_osm_city_roads.py` and verified city boundary polygons.
2. Audit source coverage with `tools/audit_osm_city_roads.py`.
3. Convert one city to Unity local metres and a directed segment graph:

```bash
python tools/export_unity_roads.py roads.geojson --city sahiwal --origin-lon <verified-longitude> --origin-lat <verified-latitude> --output Assets/StreamingAssets/Maps/sahiwal.roads.json
```

4. In Unity Editor run **PSR > Maps > Import OSM Roads From Unity JSON...**.

Schema v2 includes road strips, graph nodes and directed edges. Shared OSM geometry vertices are snapped to 0.1 m for node identity. `oneway=yes` creates forward edges only; `oneway=-1` reverses direction; other values are treated as bidirectional. Graph component counts are diagnostic, not proof of correct road routing.

Limitations: intersections only connect where the source geometry shares a vertex; geometric crossings without a shared OSM node are not auto-connected. Bridges/tunnels may be over-connected if OSM source vertices coincide. No lane-level topology, turn restrictions, signals, sidewalks, road markings, terrain conformity or streaming chunks are generated. Validate projection scale, topology, source coverage and overpass separation in Unity before replacing any greybox city. Keep OSM attribution and ODbL compliance. Proposed planning roads are not existing roads.