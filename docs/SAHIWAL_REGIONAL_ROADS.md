# Sahiwal Regional Road Greybox Batch

## Included in generated Sahiwal city scene
The editor builder `PakistanRegionalRouteBuilder` is called during city generation and reads the route catalog for these corridors:
- Sahiwal to Lahore (N-5-labelled regional exit)
- Sahiwal to Faisalabad (Samundri-labelled regional exit)

The route stop order is read from `PakistanRouteCatalog.GetTravelPlan`. The builder creates visual road segments, gravel shoulders, centre lane dashes, edge lines, junction aprons and give-way markings, roadside poles/arms/lamp heads, simple tree placeholders, village-belt entry gateways, roadside settlement building clusters, destination signs, small dhaba forecourts, benches, and covered bus shelters.

## Accuracy and limitations
This is a Unity editor-generated greybox, not a surveyed GIS road network. The route catalogue's stop list supplies names and ordering, not geographic coordinates. Distances and positions must not be treated as real navigation or measured road distances. Do not add real-world settlement names or claim exact locations until verified GIS/gazetteer data with coordinate provenance is imported into `PakistanSettlementDatabase`.

## Runtime status
Roadside dhaba counters now sell chai and meals into the same saved drink/snack bag used by roadside kiosks; players can consume them from the dhaba menu to restore thirst/hunger. The dhaba forecourt generates three outdoor dining tables with serving mats, meal plates and chai glasses, six stools, a stove/pot/serving shelf/menu-board kitchen dressing, six procedural greybox customers that walk in from a nearby approach, take a stool, perform timed eating/head gestures, then stand and leave in a loop. A tray-carrying counter worker walks between the serving counter and all three tables, performs a serving gesture, and returns to the counter. Each generated service area also has a staffed greybox kiosk with a lightweight idle sway/breathing animation with cold water, snack packs and fruit cups; purchases use the player wallet, finite stock is saved locally, stock replenishes on the next UTC date, and sales totals persist. Prices are prototype values. Purchases add cold water, snack packs and fruit cups to a locally saved player bag; the kiosk menu also shows bag counts and lets the player consume items. A lightweight player needs component tracks hunger and thirst, drains them slowly during active play, saves them locally, and restores needs when the matching item is consumed. Water restores thirst, snacks restore hunger, and fruit restores both modestly. This is a basic survival/lifestyle loop only: no health penalty, stamina penalty, animation, or medical treatment is connected yet. Fuel forecourts include a trigger connected to the existing PetrolStation wallet/fuel system and three pump visual dispensers. Service props remain greybox placeholders; no real-world brand, fuel pricing feed, cooking simulation or passenger schedule is connected. Selected regional town/service approaches now include zebra crossing stripes, raised central refuge islands, pedestrian waiting pads and crossing signs. These are static greybox markings/props only: crossing agents now wait for a clear vehicle scan corridor before walking once to the opposite waiting pad. This is lightweight capsule greybox AI, not a rigged human animation or a formal traffic-signal pedestrian phase; overlap-scan safety and timing require Unity Play Mode testing. Regional corridors now add synchronized opposing-direction traffic-signal stop lines at selected town/service approaches, using the existing TrafficSignalController. The signal colliders are intended for AI stop-line detection; signal spacing, lane coverage and phase behavior still require Unity Play Mode validation. The Sahiwal regional corridors receive four directional car waypoint loops (Lahore outbound/inbound and Faisalabad outbound/inbound) using TrafficSpawner, TrafficVehicleProfile, ArcadeVehicleController and WaypointAIDriver, with two pooled cars configured per direction. They also receive four regional bus loops (two corridors, both directions), using a procedural bus template and BusRouteVehicle, plus four heavy-goods-truck loops (both corridors and directions) using a separate 9.8-tonne Rigidbody template and the existing traffic AI stack. Bus shelters now have passenger queue triggers; waiting passenger visuals update as passengers board, and buses dwell briefly with doors opening, exchange passengers within capacity, then resume waypoint driving. This remains greybox simulation: the routes are illustrative, buses are not yet tied to verified real timetable/stops, and Play Mode tuning is required. This is still greybox AI traffic: turnaround paths and vehicle spacing need Unity Play Mode tuning, and buses stop only at their current passenger triggers; real route timetables and surveyed stop placement are not connected. Settlement frontages now spawn three articulated greybox sidewalk walkers per generated settlement cluster; dhaba/bus-stop service areas add two more customer footfall walkers. Walkers loop only within their configured footpath strip, swing arms/legs, face their travel direction, and pause when a vehicle/heavy Rigidbody is detected ahead. These are procedural capsule-part humanoids, not final character meshes, NavMesh agents, or crowd-navigation; pedestrian density/performance and collision clearance require Unity device testing. Streetlight illumination, detailed surveyed buildings, and verified GIS settlement placement remain outstanding. The editor generation code has not yet been compiled or played in Unity in this environment.

## Validation
Source-level Python tests cover route catalog usage, corridor generation, signs, service-area props, lane markings, junctions, street furniture, village entry gateways, highway traffic setup, regional signal stop-line generation, pedestrian crossing agents, sidewalk crowd loops, stocked roadside kiosk purchase interactions, saved consumable inventory, a basic persisted hunger/thirst loop, dhaba food bag integration, dining furniture, customer approach/seating/eating/departure cycles, tray-carrying worker table-service loops, and kitchen/dining props. These tests do not replace Unity compilation or Android device QA.


## Regional highway safety dressing

Both Sahiwal regional corridor greyboxes now generate low-poly metal guardrails on both road edges, periodic support posts, reflective red/white delineator markers, and a clearly labelled emergency stopping lay-by. These are scene-dressing and collision-surface placeholders; they are not certified road engineering dimensions, real surveyed placement, illuminated reflectors, or a working emergency-service call point. Unity collision and vehicle clearance checks remain required.


## Player table-side dhaba ordering

Each of the three generated outdoor dining tables now has its own player interaction trigger. When the player approaches, the table menu offers chai or a meal, checks shared bag capacity before charging the wallet, prevents a second order while one is pending, and delivers the purchased consumable into the shared saved inventory after a short preparation delay. Chai is stored in the existing drink slot and meals in the existing meal slot, so the player can consume them through the dhaba counter's DRINK/EAT controls. This is a lightweight timed service interaction: it does not yet physically move the player into a chair, animate a dedicated waiter delivering the player's order, or simulate cooking/food models. If a table object is disabled while an order is pending, the pending UI state is reset; a paid order is not refunded, so this interruption edge case needs later persistence/refund handling.



## Waiter delivery queue

Player orders placed at any of the three dining tables are now queued to the generated counter worker. The waiter walks from the counter to the exact ordering table, performs a serving gesture with a tray visual sized for chai or a meal, completes the order into the shared saved consumable inventory, and returns to the counter. Multiple accepted table orders are processed sequentially, avoiding simultaneous movement conflicts. If the waiter component is disabled, queued orders are unlocked for retry; Unity lifecycle and scene-unload behavior still require runtime validation. This remains procedural greybox movement and a visual serving gesture, not a cooked food simulation or final character animation.


The waiter tray now has separate lightweight chai-glass and meal-plate props. During delivery, the visible prop switches to match the player's queued order; these are simple primitive visuals and do not represent detailed food meshes.


## Dhaba cooking visual pass

The generated cooking stove now has a lightweight pulsing emissive flame, rising steam particles, and subtle pot simmer motion. These are visual-only effects: no ingredient inventory, cooking timer, recipe logic, food-state progression, or audio is implemented yet. Particle appearance and mobile performance need Unity/Android validation.


## Order-driven kitchen preparation

Table orders now enter the waiter queue, wait for the dhaba kitchen to prepare the selected item, and only then proceed to the table. Chai preparation uses a 5-second cooking phase; meals use 9 seconds. Steam emission and flame/pot animation intensify during preparation. This is a timed gameplay simulation with simple visual props, not ingredient-specific cooking, realistic food meshes, or a full recipe inventory.


## Dhaba business stock, ledger and served food visuals

Each generated roadside dhaba now owns a locally persisted business ledger with independent daily chai/meal stock, daily sales counts, lifetime gross revenue, estimated operating costs, cash balance and calculated net profit. Stock replenishes to configured starter quantities on a UTC date change. Table orders check stock and bag capacity before taking payment; the ledger records the sale and estimated per-item cost. After waiter delivery, a procedural chai glass or meal plate with curry and rice visuals appears on the ordering table, while the consumable is also added to the player's saved bag. These are low-poly primitive food representations, not final art assets. The business ledger does not yet include staff payroll, owner restocking purchases, suppliers or tax. Prices and cost estimates are prototype values. Unity/Android runtime validation remains required.

Roadside structures and props are visual placeholders until detailed, verified asset and GIS passes are complete.


## Pedestrian crossing safety hardening

Regional pedestrian crossing agents now recheck the road corridor on every movement update, not only before starting. If a vehicle enters while a pedestrian is crossing, the pedestrian pauses and restarts the full clear-road interval before moving again. The scan uses a fixed NonAlloc collider buffer during normal operation and falls back to a complete overlap query if that buffer saturates, avoiding a false-clear result on crowded roads. Player vehicles, AI vehicles and heavy rigidbodies are treated as traffic; the pedestrian's own colliders and trigger volumes are excluded. This remains lightweight greybox AI and requires Unity Play Mode validation for real vehicle speeds, scan radius, crossing geometry and multi-pedestrian interactions.
