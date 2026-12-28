# OSM to Unity road import

1. Import PBF roads with `tools/import_osm_city_roads.py` and verified city boundary polygons.
2. Audit coverage with `tools/audit_osm_city_roads.py`.
3. Convert one city to Unity local metres:

```bash
python tools/export_unity_roads.py roads.geojson --city sahiwal --origin-lon 73.1 --origin-lat 30.67 --output Assets/StreamingAssets/Maps/sahiwal.roads.json
```

Replace the example origin with the authoritative coordinate origin chosen for the actual Sahiwal city boundary. The example is not a surveyed map datum.

4. In Unity Editor run **PSR > Maps > Import OSM Roads From Unity JSON...** and select the generated file.

The importer creates mesh road strips with colliders, one object per OSM way. It does not create junction nodes, lane-level topology, traffic signals, sidewalks, road markings, terrain conformity, streaming chunks or final materials. Validate projection scale, geometry, overlaps and map coverage in Unity before replacing any greybox city scene. Imported geometry remains OSM-derived and must retain attribution / ODbL compliance. Do not use this workflow to imply proposed structure roads are existing.