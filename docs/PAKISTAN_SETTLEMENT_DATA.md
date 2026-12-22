# Pakistan settlement data pipeline

The world requirement is **all settlements, not just named city hubs**: cities, towns, villages, mauzas/dehs, chak settlements, hamlets, addas, junctions and small roadside clusters.

## Authoritative coverage baseline

- Pakistan Bureau of Statistics (PBS) describes rural administrative geography down to Qanungo circles, patwar circles / union councils and Mauzas / Dehs / Villages, and urban geography down to municipal corporations, committees, town committees and cantonments: https://www.pbs.gov.pk/gis/
- PBS Mouza Census describes its rural mouza coverage and the 2020 report: https://www.pbs.gov.pk/mouza-census/
- PBS Punjab Mouza Census 2020 reports Sahiwal District with 509 rural populated mouzas and 1,323 total settlements across its two tehsils (Sahiwal and Chichawatni). These are an administrative baseline, not a count of every separately named OSM hamlet or street: https://www.pbos.gov.pk/wp-content/uploads/2020/07/mouza_census_2020_punjab_report.pdf
- Punjab Gazette village demarcation notification for Sahiwal: https://lgcd.punjab.gov.pk/system/files/Sahiwal_7.pdf
- OSM is useful for named place points and road connectivity, but coverage is volunteer-maintained and can omit small villages.

## Import

Obtain the relevant PBS mouza/locality CSV and an OSM GeoJSON extract for the target districts. Keep source files outside the game repo unless redistribution terms permit it.

```bash
python tools/build_settlement_database.py \
  --pbs-csv /path/to/pbs_mouzas.csv \
  --osm-geojson /path/to/pakistan_places.geojson \
  --out Assets/StreamingAssets/PakistanSettlements.json
```

Repeat `--pbs-csv` or `--osm-geojson` for multiple source files. PBS rows may have no coordinates; matching OSM points by normalized name, district and tehsil can fill coordinates. The importer never fabricates a location. Review spelling variants, duplicates and boundary assignments before accepting an export.

## Coverage audit (required before world placement)

Run the audit after every import. It reports record totals by district/tehsil, missing GPS coordinates, unverified coordinate/admin provenance, duplicate keys and missing expected administrative units. It exits with code 2 while any required coverage or verification is incomplete.

```bash
python tools/audit_settlement_coverage.py \\
  --database Assets/StreamingAssets/PakistanSettlements.json \\
  --expected-district Sahiwal \\
  --expected-tehsil Sahiwal:Sahiwal \\
  --expected-tehsil Sahiwal:Chichawatni \\
  --report build/settlement-coverage.json
```

Add every required district and tehsil for the target world to the command. A passing audit means the imported records meet these data checks; it does not prove that unrecorded hamlets exist in the source datasets or that the roads/3D world are complete. The audit also rejects duplicate IDs, missing names/IDs/sources, malformed rows, unverified coordinates and points outside broad Pakistan sanity bounds (23.5–37.5°N, 60.5–77.9°E). Those bounds are only a typo detector, not official borders; verify edge cases against authoritative GIS before release.

## Game integration contract

`PakistanSettlementDatabase.Load(TextAsset)` reads the generated JSON. Records preserve district, tehsil, kind, provenance and separate administrative/coordinate verification flags. Do not place a settlement in a drivable world until it has a valid coordinate and a road-graph connection. Ungeocoded PBS settlements remain in the database for research and are not silently dropped.

## Important scope distinction

Sahiwal District includes Sahiwal and Chichawatni tehsils; the 2020 PBS table baseline is 509 populated mouzas and 1,323 total settlements. The in-game Sahiwal region should cover the full district and road links to adjacent districts, not only Sahiwal city limits. The same district/tehsil/mouza workflow must be repeated for each of the nine hub regions. A truly exhaustive nine-region build needs source datasets, geocoding, road topology, world streaming and a large amount of 3D content; the current city greyboxes and route stop catalog are not that finished world.
