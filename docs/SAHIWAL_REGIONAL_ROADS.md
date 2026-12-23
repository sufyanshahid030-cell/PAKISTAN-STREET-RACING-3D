# Sahiwal Regional Road Greybox Batch

## Included in generated Sahiwal city scene
The editor builder `PakistanRegionalRouteBuilder` is called during city generation and reads the route catalog for these corridors:
- Sahiwal to Lahore (N-5-labelled regional exit)
- Sahiwal to Faisalabad (Samundri-labelled regional exit)

The route stop order is read from `PakistanRouteCatalog.GetTravelPlan`. The builder creates visual road segments, gravel shoulders, centre lane dashes, edge lines, junction aprons and give-way markings, roadside poles/arms/lamp heads, simple tree placeholders, village-belt entry gateways, roadside settlement building clusters, destination signs, small dhaba forecourts, benches, and covered bus shelters.

## Accuracy and limitations
This is a Unity editor-generated greybox, not a surveyed GIS road network. The route catalogue's stop list supplies names and ordering, not geographic coordinates. Distances and positions must not be treated as real navigation or measured road distances. Do not add real-world settlement names or claim exact locations until verified GIS/gazetteer data with coordinate provenance is imported into `PakistanSettlementDatabase`.

## Runtime status
Roadside dhaba counters now have a simple paid chai/meal interaction with locally persisted sales counts. Fuel forecourts include a trigger connected to the existing PetrolStation wallet/fuel system and three pump visual dispensers. Service props remain greybox placeholders; no real-world brand, fuel pricing feed, food inventory, cooking simulation or passenger schedule is connected. Bus passenger schedules, route traffic AI, streetlight illumination, detailed trees/buildings, lane markings at all city roads, and junction traffic signals are not implemented by this batch. The editor generation code has not yet been compiled or played in Unity in this environment.

## Validation
Source-level Python tests cover route catalog usage, corridor generation, signs, service-area props, lane markings, junctions, street furniture and village entry gateways. These tests do not replace Unity compilation or Android device QA.
