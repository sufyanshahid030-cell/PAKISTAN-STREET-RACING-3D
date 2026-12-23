# Sahiwal Regional Road Greybox Batch

## Included in generated Sahiwal city scene
The editor builder `PakistanRegionalRouteBuilder` is called during city generation and reads the route catalog for these corridors:
- Sahiwal to Lahore (N-5-labelled regional exit)
- Sahiwal to Faisalabad (Samundri-labelled regional exit)

The route stop order is read from `PakistanRouteCatalog.GetTravelPlan`. The builder creates visual road segments, gravel shoulders, centre lane dashes, edge lines, junction aprons and give-way markings, roadside poles/arms/lamp heads, simple tree placeholders, village-belt entry gateways, roadside settlement building clusters, destination signs, small dhaba forecourts, benches, and covered bus shelters.

## Accuracy and limitations
This is a Unity editor-generated greybox, not a surveyed GIS road network. The route catalogue's stop list supplies names and ordering, not geographic coordinates. Distances and positions must not be treated as real navigation or measured road distances. Do not add real-world settlement names or claim exact locations until verified GIS/gazetteer data with coordinate provenance is imported into `PakistanSettlementDatabase`.

## Runtime status
Roadside dhaba counters now have a simple paid chai/meal interaction with locally persisted sales counts. Fuel forecourts include a trigger connected to the existing PetrolStation wallet/fuel system and three pump visual dispensers. Service props remain greybox placeholders; no real-world brand, fuel pricing feed, food inventory, cooking simulation or passenger schedule is connected. Selected regional town/service approaches now include zebra crossing stripes, raised central refuge islands, pedestrian waiting pads and crossing signs. These are static greybox markings/props only: pedestrian AI, signal-controlled crossing phases and collision-safe crossing behavior are not implemented. Regional corridors now add synchronized opposing-direction traffic-signal stop lines at selected town/service approaches, using the existing TrafficSignalController. The signal colliders are intended for AI stop-line detection; signal spacing, lane coverage and phase behavior still require Unity Play Mode validation. The Sahiwal regional corridors receive four directional car waypoint loops (Lahore outbound/inbound and Faisalabad outbound/inbound) using TrafficSpawner, TrafficVehicleProfile, ArcadeVehicleController and WaypointAIDriver, with two pooled cars configured per direction. They also receive four regional bus loops (two corridors, both directions), using a procedural bus template and BusRouteVehicle, plus four heavy-goods-truck loops (both corridors and directions) using a separate 9.8-tonne Rigidbody template and the existing traffic AI stack. Bus shelters now have passenger queue triggers; waiting passenger visuals update as passengers board, and buses dwell briefly with doors opening, exchange passengers within capacity, then resume waypoint driving. This remains greybox simulation: the routes are illustrative, buses are not yet tied to verified real timetable/stops, and Play Mode tuning is required. This is still greybox AI traffic: turnaround paths and vehicle spacing need Unity Play Mode tuning, and buses stop only at their current passenger triggers; real route timetables and surveyed stop placement are not connected. Streetlight illumination, detailed surveyed buildings, and verified GIS settlement placement remain outstanding. The editor generation code has not yet been compiled or played in Unity in this environment.

## Validation
Source-level Python tests cover route catalog usage, corridor generation, signs, service-area props, lane markings, junctions, street furniture, village entry gateways, highway traffic setup and regional signal stop-line generation. These tests do not replace Unity compilation or Android device QA.


## Regional highway safety dressing

Both Sahiwal regional corridor greyboxes now generate low-poly metal guardrails on both road edges, periodic support posts, reflective red/white delineator markers, and a clearly labelled emergency stopping lay-by. These are scene-dressing and collision-surface placeholders; they are not certified road engineering dimensions, real surveyed placement, illuminated reflectors, or a working emergency-service call point. Unity collision and vehicle clearance checks remain required.
