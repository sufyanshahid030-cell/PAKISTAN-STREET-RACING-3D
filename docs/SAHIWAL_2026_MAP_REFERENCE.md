## Sahiwal 2026 geographic reference and road-data audit

Use the District Sahiwal (Punjab) planning geography, not the separate Municipal Committee Sahiwal in District Sargodha. Official District Sahiwal land-use/zoning material includes existing roads, railway, canals, built-up areas and a 2023–2043 proposed structure-road plan. The proposed ring road/structure roads are future proposals, not existing roads.

2026 administrative context: Punjab LG&CD's District Sahiwal page lists Metropolitan Corporation Sahiwal and tehsil/local committees. A March 6, 2026 report records new municipal committees in Harappa, Kameer, Noor Shah and Kassowal and expansion of Municipal Corporation Sahiwal and Municipal Committee Chichawatni. These administrative changes must not be interpreted as proof that every surrounding settlement is part of the continuous built-up city.

Useful public references:
- District Sahiwal land-use and zoning plan: https://pmu-lgcdd.gop.pk/wp-content/uploads/2025/03/District-Sahiwal-Land-Use-and-Zoning-Plan-Report.pdf
- Punjab LG&CD District Sahiwal: https://lgcd.punjab.gov.pk/district-sahiwal
- Urban Unit Sahiwal city profile and land-use maps: https://urbanunit.gov.pk/Download/publications/Files/8/2021/PCIIP%20Cities%20Profile-Sahiwal.pdf
- March 6, 2026 municipal boundary/committee report: https://www.dawn.com/news/1978890

After extraction, run `python tools/audit_osm_city_roads.py Assets/StreamingAssets/Maps/PakistanCityRoads.geojson --output reports/osm-road-audit.json`. The report counts road ways by city, named/unnamed ways, highway classes, one-way roads, bridges, tunnels and approximate length. It intentionally does not claim full street coverage or connected graph quality; endpoint counts are not a topology proof. Empty city results remain empty rather than being padded with generated roads.

2026 rule: render verified existing roads separately from proposed future alignments. Record source, date, city boundary version and OSM attribution in every distributed map package.