# Verified-boundary OSM to Unity road pipeline

Download the free public Pakistan OSM PBF from [Geofabrik](https://download.geofabrik.de/asia/pakistan/). Public extract is stripped of contributor personal metadata; OSM-derived data is ODbL 1.0 and needs attribution.

1. Supply a verified GeoJSON FeatureCollection with one valid polygon per selected city and `properties.city_id` matching the game catalog.
2. Install dependencies: `python -m pip install -r tools/requirements-osm.txt`.
3. Extract and clip roads:

```bash
python tools/import_osm_city_roads.py --pbf pakistan-latest.osm.pbf --boundaries data/osm/city_boundaries.geojson --output roads.geojson
```

4. Export a city:

```bash
python tools/export_unity_roads.py roads.geojson --city sahiwal --origin-lon <verified-longitude> --origin-lat <verified-latitude> --output sahiwal.roads.json
```

5. In Unity run **PSR > Maps > Import OSM Roads From Unity JSON...**.

Importer now clips/splits road ways at supplied polygon boundaries. Export schema v3 keeps multiple segments from the same OSM way, creates local-metre road strips and directed graph edges. Geometry coordinate nodes are snapped to 0.1m. `oneway=yes` is forward, `oneway=-1` reverse, other values bidirectional.

Important limitations: coordinate snapping is not equivalent to OSM node identity; grade-separated bridge/tunnel crossings need topology rules; turn restrictions, lane-level routing, signals, sidewalks, markings, terrain conformity and streaming are not implemented. Component counts are diagnostics only. Verify boundaries, origin, scale, coverage and graph topology in Unity before replacing greybox roads. Existing/proposed planning roads must remain separate. OSM attribution and ODbL obligations apply to distributed derived databases.