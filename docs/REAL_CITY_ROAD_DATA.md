## Real Pakistan road-network ingestion (OSM)

City road geometry must come from a real geospatial road dataset, not from the procedural greybox grid. `tools/import_osm_city_roads.py` extracts OSM road ways and preserves OSM IDs, names, road classes, refs, one-way, lanes, surface, speed, bridge/tunnel and access tags.

### Required inputs
- A local Pakistan/regional `.osm.pbf` extract from Geofabrik or another legally usable OSM distribution.
- A verified GeoJSON `FeatureCollection` of city boundary polygons. Every feature must have `properties.city_id` matching one of the 16 catalog IDs. The repository includes an empty example only; it intentionally does not invent city boundaries.
- Python dependencies: `python -m pip install -r tools/requirements-osm.txt`.

### Run
```bash
python tools/import_osm_city_roads.py --pbf pakistan-latest.osm.pbf --boundaries data/osm/city_boundaries.geojson --output Assets/StreamingAssets/Maps/PakistanCityRoads.geojson
```

### Data integrity and limits
- The importer rejects empty, invalid, duplicate or unknown city boundary polygons; it never falls back to hand-drawn rectangles.
- Road ways are selected by intersection with each supplied boundary and retain OSM metadata. A way intersecting multiple city polygons can appear in more than one city output; final production processing should clip/split at city boundaries and build a connected node/edge graph.
- This creates source GeoJSON only. It does not yet generate Unity meshes, colliders, lane-level driving graphs, or verified city scenes.
- OpenStreetMap data is community-maintained and may be incomplete. Verify important roads and boundaries against authoritative/local sources. Preserve attribution and comply with ODbL 1.0 when distributing derived databases.
- Existing procedural city grids, Railway Road connectors and village feeder greyboxes are placeholders, not verified real roads; do not present them as final geography.