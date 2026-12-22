# Nine-region settlement rollout

This is the coverage worklist for the nine playable hub regions. It is a planning manifest, **not** a claim that the listed districts, villages, coordinates, roads, or 3D environments have already been imported.

## Non-negotiable data rules

1. Keep the official administrative name and source spelling for every mouza/deh/village/urban locality.
2. Preserve district and tehsil identity. Never merge same-name settlements across different administrative units.
3. Store WGS84 coordinates only when supplied by a traceable source; otherwise keep the record ungeocoded.
4. Keep administrative verification and coordinate verification as separate flags.
5. Import road geometry/topology separately from place names. A settlement is not drivable until it has a verified road-graph connection.
6. Record source date, licence/attribution and source URL with every source package before redistribution.
7. Audit each region and each inter-city corridor independently. A passing data audit is not proof of finished 3D content.

## Hub coverage worklist

| Hub | Administrative coverage target | Required rural/locality coverage |
|---|---|---|
| Sahiwal (starting hub) | Sahiwal District: Sahiwal and Chichawatni tehsils | Every available chak, mauza, village, basti, hamlet, adda and urban locality; include district boundary and links to adjacent districts. |
| Lahore | Lahore District and its current tehsil/urban administrative units | All urban localities, neighbourhoods, villages and peri-urban settlements inside the selected playable region. |
| Islamabad | Islamabad Capital Territory | All sectors, rural areas, villages, model villages and roadside settlements in ICT. |
| Karachi | All current Karachi districts intersecting the playable region | District-specific localities, dehs, villages, goths, neighbourhoods and coastal/industrial settlements; preserve district identity. |
| Faisalabad | Faisalabad District, including Samundri tehsil | All urban localities, chak villages, mauzas, towns and rural settlements. |
| Samundri | Samundri tehsil, Faisalabad District | Every revenue estate/mauza, chak, village, basti and roadside settlement; do not treat Samundri as a separate district. |
| Murree | Murree District and verified connected approach corridors | Hill villages, union-council localities, hamlets, roadside clusters and mountain-road junctions. |
| Multan | Multan District | Urban localities, mauzas, villages, bastis, peri-urban settlements and bypass-side places. |
| Peshawar | Peshawar District | Urban localities, villages, rural settlements, neighbourhoods and connected approach-road settlements. |

Administrative boundaries can change. Before importing a region, refresh the official district/tehsil list and record the version/date used. The above is a scope checklist, not a substitute for current boundary verification.

## Inter-city corridor worklist

The connected-road world must also include verified settlements between hubs, not just settlements inside hub districts. Build a route corridor inventory for:

- Sahiwal–Lahore
- Sahiwal–Faisalabad via Samundri
- Sahiwal–Multan
- Lahore–Islamabad
- Islamabad–Murree
- Islamabad–Peshawar
- Faisalabad–Multan
- Multan–Karachi

For each corridor, capture every sourced settlement intersecting the chosen road buffer, plus road junctions, bridges and motorway interchanges. Do not invent intermediate stops or claim that a short hand-written route list is exhaustive.

## Data acquisition limitation

PBS explains that the 2020 Mouza Census list used as the sampling frame is not published in the report; published reports provide aggregated statistics. PBS also identifies official GIS area lists and maps as the source for administrative geography. Obtain authorized mouza/revenue-estate lists and map products from PBS / provincial Boards of Revenue / Local Government where required, then supplement named place points and road geometry with properly attributed OpenStreetMap data. A public report's aggregate count must never be expanded into fabricated village names.

## Required completion evidence

A region is data-ready only after:
- all expected districts and tehsils are represented;
- source inventory and coverage date are recorded;
- duplicate keys and ambiguous name matches are reviewed;
- every settlement has a source record;
- all intended world placements have verified coordinates;
- every placed settlement connects to the road graph;
- the coverage audit passes.

Even then, 3D building/road art, streaming, traffic, collision and Android performance need separate Unity and device verification.
