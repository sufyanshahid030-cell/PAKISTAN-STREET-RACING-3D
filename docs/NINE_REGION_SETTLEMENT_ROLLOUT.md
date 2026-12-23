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


## Same complete game experience in every city

Sahiwal is the starting hub, **not** a reduced or special-case template. Every one of the nine city hubs must receive the same minimum world/gameplay structure, while its architecture, road character, terrain, landmarks, local settlements and ambient details remain city-specific.

The shared city scene minimum is currently enforced in `PakistanCityExperienceContract`:

- 9 named city districts/areas per hub;
- 6 landmark entries per hub;
- 8 procedural building blocks per district (72 minimum per city greybox);
- 2 primary arterials plus 10 district arterials in the common greybox layout;
- a city identity, terrain, regional feature pass and landmark pass.

The shared gameplay feature contract applies across hubs: Free Roam, Career/Story, races, drift/drag, police chase, parking, time trials, garage/upgrades, AI traffic/signals, day/night, weather, mobile HUD/controls, camera switching, graphics/performance settings and player progression. These are shared game systems, not a claim that every listed system has already been individually tested in every generated scene.

The generator validates the city catalog before generating any city, and uses the same district building count for Sahiwal, Samundri and the other hubs. City-specific differences are intentional visual/geographic identity, never missing core gameplay or lower content standards.

**Current quality label:** the procedural city generator still produces greybox geometry and landmark silhouettes. It does not yet represent finished detailed 3D cities, complete road networks, or the full verified settlement database. Unity scene generation and device performance remain unverified until run in the Unity Editor and on Android.


## Roadside kilometre and settlement signage

Every one of the nine hubs and every inter-city corridor must use the same road-sign standard: advance direction boards, destination boards, route/road identifiers, settlement-entry signs, junction/interchange signs and route-confirmation boards. Boards show the next verified town, village, chak, adda or junction and its remaining distance in kilometres; after a stop is passed, the next destination becomes the displayed target. The same data supports a destination-distance HUD.

The runtime formatter is in `PakistanRoadSignage`. It accepts ordered settlement names, their actual `PakistanSettlementKind`, cumulative road-chainage kilometres and the player's current chainage. It rejects missing, non-finite, non-increasing or out-of-range distance profiles rather than silently using the route catalog's rough planning estimates. Distances must be measured along the drivable road graph (not straight-line GPS distance); the sign renderer/physical sign placement and complete GIS chainage profiles still need to be connected and tested in Unity. Until those profiles are imported and audited, no exact kilometre value should be represented as verified.


### Runtime sign renderer and route-progress tracking

The shared runtime components now include `PakistanRouteProgressTracker` and `PakistanRoadsideSignageRenderer`. The tracker projects the player's world position onto an ordered road-centreline waypoint chain and interpolates the measured cumulative road kilometres. The renderer builds physical green destination boards at authored roadside anchors, shows up to three upcoming settlements with kilometre distances, and updates the in-car route-distance HUD. Reverse driving updates the chainage in reverse; arrival is shown when the measured route endpoint is reached. Incomplete or invalid profiles disable the display instead of showing invented numbers.

To enable this in a city scene, the scene authoring/import pipeline must provide: (1) the player's vehicle transform, (2) ordered road-centreline waypoint transforms, (3) a strictly increasing measured kilometre value for every waypoint, (4) ordered settlement names and their verified kinds at matching chainage points, (5) roadside sign anchor transforms and each anchor's chainage, and (6) the HUD text reference. The runtime renderer is implemented, but those real GIS-derived profiles and anchors have not yet been imported or wired into all nine generated city scenes. Unity compilation and in-game visual testing remain outstanding.


### Samundri is a selectable connected travel hub

The route catalog now includes explicit Sahiwal–Samundri and Samundri–Faisalabad legs, so Samundri is represented as a route endpoint as well as a settlement passed on the longer Sahiwal–Faisalabad corridor. Their catalog kilometre values are planning estimates only. They must not be copied to physical roadside boards or presented as verified driving distances; those displays require measured road-chainage profiles.


## Roadside shops, petrol pumps and traffic police

The shared roadside-interaction systems are implemented as reusable Unity components for all nine hubs and their connected corridors:

- **Shops:** grocery/general stores, medical stores, tyre and puncture shops, spare-parts shops, workshops, and food/hotel stops. Shop products have names, prices and stock; successful purchases add items to the persistent player inventory and deduct cash.
- **Petrol stations:** a vehicle fuel tank consumes fuel with distance and idle time. The player must enter a pump trigger and stop the vehicle before the station offers a 10-litre top-up or fill-to-full quote. The player can also request a bounded partial quantity through the station API. Refuelling deducts the calculated cost and restores the requested amount up to tank capacity. An empty tank cuts engine propulsion while allowing the car to coast.
- **Traffic police:** checkpoint triggers hold the vehicle until it stops, then inspect driving licence, vehicle registration, insurance and vehicle fitness. Clear papers allow the player to continue; missing papers result in a fine. The document profile persists locally.

The city-scene generator creates nine district shop shells, two petrol-pump shells and one traffic-police checkpoint exactly once per generated hub, with trigger volumes and a shared mobile roadside interaction HUD. Petrol pumps have a roadside forecourt beside the north-south arterial, away from the central junction; the document checkpoint is placed on that arterial away from the city-centre crossroads. A regression test guards against duplicate service generation. These are greybox placements on the current procedural arterial layout, not verified real-world business addresses. Final art, GIS-accurate positioning, in-game UI review and Unity/device testing are still required. Fuel price, shop stock and fine values are tunable game-balance defaults, not claims about current real-world prices or law.


### Unlimited player money and toll plazas

The player progression profile has an always-on unlimited-cash mode: the cash display remains at the maximum supported integer value, spending attempts succeed without reducing the balance, and saved profile loads preserve the setting. This is a gameplay convenience setting, not a real-money purchase feature. The city roadside service generator also creates one stylized three-lane toll plaza at the outer arterial approach of every generated city. Each toll checkpoint asks the player to stop, completes a short booth check, processes its configured fee, and releases the vehicle; current generated toll fee is zero while unlimited cash is enabled. These are city-scene greybox toll plazas, not a claim that every real intercity motorway toll point has been mapped or built.


## Car showrooms and walkable player

- The city world builder now calls `PakistanCarShowroomBuilder.BuildCity(city)` for each of the nine city scenes.
- Each generated city receives three separate showroom locations; each showroom has three procedural display cars, name/price signage and a walk-up trigger (27 showrooms and 81 assigned display slots across the nine hubs).
- Showroom stock is assigned from the 90-entry garage catalog while skipping the two default/starting vehicles; purchases reuse the persistent garage ownership and unlimited-cash transaction. Buying a car selects it for the garage.
- The prototype player vehicle now receives `PlayerVehicleExitController`: stop the car, exit to a generated third-person human character, walk with the character controller, buy/select showroom vehicles, then use ENTER CAR to return. The follow camera switches targets.
- Human and showroom visuals are currently procedural greybox models, not finished photorealistic character art or premium dealership interiors. The showroom generator and interaction source require Unity scene generation, compile, Play Mode and Android touch testing; these have not been verified in this environment.


## Tour mode, scenic photos and selfies

- Prototype scene now attaches a Tour Mode controller to the player vehicle. Tour mode is a relaxed free-roam option and can be started/ended from its on-screen panel.
- The player can stop the car, exit at the current safe stopping location, walk around and use the photo panel to capture a scenery frame or a selfie.
- Photo composition switches the follow camera to a wide scenic framing or a front-facing selfie framing; the return-camera action restores the normal player follow view.
- Captures are written as PNG files under Unity `Application.persistentDataPath` on the device. They are app-private files at this stage; automatic export to the Android gallery/share sheet is not yet integrated.
- This controller does not create new high-detail scenic art by itself. Final scenic destinations, authored viewpoints, terrain/landmark dressing and photo testing in all nine generated city scenes remain dependent on Unity scene generation and runtime validation.


## Scenic tour stops in all nine city hubs

- Every generated city now receives three procedural scenic tour stops, each with a marked visitor parking bay, viewing deck, benches, trees and a clearly named photo-point sign based on that city's existing landmark catalog.
- This is a shared baseline so the Tour Mode experience is not limited to Sahiwal. The current structures are greybox placeholders placed algorithmically inside each city footprint; they are not surveyed real-world viewpoints, and their final road access, collision clearance, scenery art and photo framing still require Unity scene and device testing.


### Walk-cycle and mobile on-foot controls

- The procedural human now has separate shoulder/hip pivot objects for both arms and legs, so the walk cycle swings limbs around their joints rather than around the character origin.
- A speed-scaled procedural walk cycle animates both arms and legs while moving; the character returns to a neutral pose when stationary.
- Android on-foot movement now has a four-direction touch pad using repeat-press input. Desktop keyboard movement remains available.
- These are placeholder procedural animations and UI controls. They still need Unity compilation, Play Mode checks, and touch testing on the target Android device; they are not motion-captured character animation.


### Traffic signal visual and AI compliance pass
- Every generated city visual-detail pass now adds four approach-specific traffic signal heads, emissive red/yellow/green lamps, and timed opposing/cross-traffic phases.
- Each approach has a non-trigger stop-line collider carrying `TrafficSignalController`, so `WaypointAIDriver` can detect the signal and brake before treating it as a generic obstacle.
- Signal geometry is procedural greybox content; approach lane alignment, player stopping distance, signal timing, and visual visibility still require Unity Play Mode/device validation.


## Police pursuit, stations and hospital gameplay

The city roadside builder now adds the same emergency-service baseline to every generated hub:

- Each checkpoint checks the player's documents when the driver stops. Driving through above the configured evasion speed escalates to a police pursuit instead of silently applying the ordinary document fine.
- A pursuit cruiser follows the player's vehicle. When it catches the player, the vehicle is stopped and moved to the designated police-station arrival bay; the station interaction provides a release action.
- Each city receives three station facilities: Punjab Police, Traffic Police and Punjab Elite/Commando.
- Each city receives a Government hospital and a Private hospital, with emergency entrance and a vehicle interaction zone.
- Player collision impacts can add persistent injury severity. Hospital interactions provide doctor checkup, emergency treatment and surgery when the injury severity reaches the surgery threshold. Health and injury values persist locally.
- The prototype player vehicle is wired with the medical profile; the roadside HUD exposes hospital and station interactions.

**Verification limits:** this is newly committed source and regression-test coverage, not yet Unity-compiled or Play Mode/device-tested. Pursuit vehicle movement is currently a prototype follow behaviour rather than a fully traffic-aware police AI fleet; siren audio, officer animations, custody dialogue, ambulance driving, hospital interiors, beds, operating theatre animations and medical staff are not yet complete. Generated facilities are greybox placements, not surveyed real-world locations or exact official station/hospital branches. The government/private distinction is a gameplay category, not a verified directory of every city's hospitals.


## Ambulance response and visible hospital interior pass

- The player vehicle now has an emergency medical response controller. When the saved injury profile is not healthy, the player can request an ambulance from the emergency HUD.
- A generated ambulance with medical markings, wheels, roof beacon and a procedural siren approaches the player. The player must stop before loading into the ambulance.
- The ambulance then travels to the nearest generated Government or Private hospital and transfers the medical profile into hospital triage. Critical injuries use the surgery path; other injuries receive emergency treatment.
- Each generated hospital now has an open-front shell, reception counter, emergency ward partitions, patient beds, operating theatre table and theatre lamp. These are visible greybox props, not a finished walkable clinical interior.
- The ambulance controller is wired into the prototype player vehicle, and the city gameplay contract now requires ambulance dispatch, pickup, transport and hospital triage.

**Verification limits:** source regression checks cover dispatch, pickup, transport, triage and generated interior props. The ambulance follows a direct prototype path, not a road-network route planner; it does not yet navigate traffic, avoid obstacles or use a real ambulance model. The procedural siren and primitive ambulance are placeholders. No doctors, paramedics, patient animations, stretcher transfer, operation animation, hospital room navigation or Unity/device runtime verification is complete. The generated hospitals are city greybox facilities, not verified real-world addresses.


### Emergency system integration refinement

- The roadside player HUD now ensures a medical profile and ambulance response controller are attached to the player vehicle, so the emergency feature is not limited to the prototype scene's explicit component list.
- Ambulance roof beacons now alternate red and blue with point-light flashes while the generated siren plays.
- Ambulance arrival moves the player's vehicle into the hospital service zone and registers the patient at reception, so the hospital HUD can continue checkup and treatment.
- Surgery is now an eight-second timed procedure with a visible countdown/status. The operating-theatre spotlight switches on during the procedure and turns off at completion.
- Both hospital types receive a marked ambulance emergency bay.

The siren and flashing lights are procedural prototype effects. Unity runtime, audio output, mobile frame cost and real traffic navigation remain unverified.


### Hospital admission and discharge safeguards

- Ambulance arrival places the player vehicle inside the hospital's interaction area and records the patient at that hospital.
- Hospital admission is saved with the medical profile, preventing an immediate repeated ambulance request while the patient is admitted.
- Checkup, treatment and surgery mark the player as admitted. The player can use the hospital discharge interaction once no operation is running.
- Hospital interaction buttons are locked during the timed operation, and the operating-theatre light follows the procedure state.


### Police pursuit vehicle detail

The pursuit vehicle now has a blue-and-white police cruiser body, cabin, roof bar, wheels, alternating red/blue emergency beacons and a procedural police siren. The siren and lights stop and are cleaned up when the driver is arrested at the station. This remains a prototype procedural cruiser, not a final scanned police vehicle or traffic-aware police driving AI.


### Hospital staff and monitoring detail pass

- Every generated government and private hospital now includes four clearly named procedural staff figures: receptionist, emergency doctor, nurse and operating surgeon.
- Staff figures use shared primitive construction helpers, uniform/skin materials, shoes and medical masks for doctor/surgeon roles. Decorative colliders are removed so they do not obstruct player or ambulance movement.
- Emergency ward receives a patient monitor prop with screen, ECG trace and stand.
- This is a visual greybox pass only: staff are static figures, not rigged/animated characters. Doctor AI, reception dialogue, stretcher handling, animated surgery and Unity/device runtime verification remain outstanding.


### Ambulance connected-road graph routing pass

- Ambulance dispatch now consumes explicitly authored, bidirectional road links (`pointA` to `pointB`) rather than assuming every road waypoint belongs to one linear array.
- The controller builds a weighted graph from the linked transforms and runs a shortest-path search using measured segment lengths. Branches and intersections are supported; disconnected road components fail safely rather than allowing a cross-country straight-line shortcut.
- Both the patient pickup leg and the hospital leg use the same graph search. The nearest graph nodes must be within the configured 45-metre snap guard, and the destination is appended only after a valid connected route is found.
- Scene authors must still assign the road-link graph in each supported city/corridor. The graph is not automatically populated from GIS yet; obstacle-aware lane navigation, traffic-light compliance, dynamic detours and road-side direction restrictions are still outstanding. Unity and Android runtime tests remain required.


### Ambulance traffic-signal compliance pass

- Ambulance route movement now performs a forward sphere-cast for authored traffic-signal stop-line colliders. It uses the same `TrafficSignalController` state as AI traffic.
- Red and yellow phases first trigger an emergency-priority request for the detected approach. The selected signal becomes green while the other signals in the same authored junction group are forced red; independent junction groups retain their normal cycle. The ambulance then proceeds on its connected road path. If another owner already holds priority, the ambulance waits before the stop line. Priority is released after the signal is passed, the ambulance is destroyed, or the signal is disabled. Trigger colliders are ignored to avoid false stops.
- This is a first-pass junction-group override, not a full production traffic-control network. Generated central arterial signals share one group ID; additional intersections must be assigned their own stable group IDs. The override still permits only one active emergency-priority owner at a time. Signals must be present and correctly positioned on the ambulance road path; junction lane selection, signal priority/pre-emption, cross-traffic negotiation, dynamic detours and runtime verification remain outstanding. Unity and Android runtime tests are required.

### Ambulance world-space siren audio pass
- The spawned ambulance siren now uses 3D world-space audio with linear distance falloff, near/far distances, and a restrained Doppler effect. It should be loudest near the ambulance and fade with distance rather than sounding like a global 2D UI alarm.
- This remains source-level implementation; final loudness, mix, occlusion, and mobile performance require Unity/device audio testing.


### Ambulance end-to-end routing completion pass
- Dispatch now starts at the selected hospital emergency access point and drives to the player for pickup; it no longer spawns at the patient's position and instantly reports arrival.
- Hospital selection evaluates reachable hospitals by authored road-graph length instead of straight-line distance. The return leg targets the hospital emergency entrance rather than the building centre.
- Every generated city now receives an authored ambulance road graph: a connected 5×5 arterial-junction grid, intermediate nodes at no more than 25 m spacing, and dedicated access spurs to both generated hospital entrances. The runtime ambulance controller auto-discovers this scene network when no links are assigned manually.
- Response and hospital-transport legs have watchdog timeouts. Failure/cancellation paths release vehicle traffic stop, emergency signal priority, siren audio resources, and route state.
- The siren is 3D world-space audio with distance falloff; red/blue beacon lights alternate. Emergency signal priority is scoped to the authored junction group.
- The ambulance is still a procedural greybox vehicle and the authored graph is a generated local arterial/access-road approximation, not surveyed GIS navigation. Hospital staff remain static figures. Unity scene generation, C# compilation, runtime path following, collision, audio mix, and Android-device testing remain required before calling the feature release-ready.


- Ambulance traffic-following now detects other active vehicle controllers ahead with a non-trigger sphere cast and brakes to a configurable safe gap before proceeding. The player car is also treated as an obstacle, so the ambulance can stop beside the patient rather than drive through the vehicle.
- The procedural ambulance visual pass now includes front and side glass, rear doors and medical cross, grille, headlamps, roof lightbar base, and side emergency identity labels. Red/blue beacon lights and the generated spatial siren remain active during response and are released on completion or timeout.


### Walkable character mobile interaction pass
- Added an on-screen EXIT VEHICLE control for mobile when the car is stopped. The exit routine checks both sides of the vehicle for a clear character spawn point and raycasts to the road surface before creating the on-foot character.
- Existing on-foot movement pad and ENTER CAR control remain available. This is a source-level control pass; touch-device layout, camera transitions, and character collision still need Unity/device validation.


### Police pursuit traffic/audio pass
- Police pursuit siren now uses 3D world-space audio with distance falloff. The cruiser performs a forward sphere-cast for other AI/player vehicles and slows its chase movement when traffic blocks the path; the pursued target is excluded from obstacle blocking.
- Pursuit cleanup now stops and releases its generated siren clip and cruiser object when the arrest completes, the target vehicle disappears, or the controller is destroyed.
- This is still a simplified pursuit prototype, not a complete road-network police AI or physically simulated police vehicle. Unity/runtime and mobile-device testing remain outstanding.


### Police station interior build pass
- Replaced the single opaque station block with an open-front shell so the interior is visible in the generated city scene.
- Each of the three station types in every city now gets reception counter, booking desk and monitor, holding-cell walls/bars, bench, roof and entrance sign.
- Kept the existing arrest arrival trigger and station release interaction. This is still a static greybox interior: no animated officers, custody dialogue, evidence/booking progression or detailed building art yet. Scene generation and collision/interaction still need Unity runtime testing.


- Ambulance mobile panel now displays both health and injury severity, supports explicit cancellation during dispatch/pickup/transport, and uses the common reset path to release the vehicle stop, emergency signal priority, siren clip, spawned ambulance and route state.


- Ambulance and police cruiser emergency beacon meshes now alternate visibility in sync with their point lights; previously only the light components blinked while both colored beacon meshes remained visible.


## Police pursuit connected-road routing pass

- Police pursuit now discovers the generated city's shared ambulance road graph and computes a shortest connected path from the cruiser to the fleeing vehicle using the graph's bidirectional road links.
- The cruiser follows ordered road waypoints instead of steering directly across buildings and blocks; the target route is refreshed at a configurable interval as the player moves.
- Pursuit routing rejects missing, disconnected, or oversized graph data and retains the existing traffic-obstacle slowdown, siren, emergency light, arrest and cleanup behavior.
- This uses the current authored city road graph as a first routing layer. It is not yet a verified full GIS street network, lane-level traffic navigation, or a Unity-tested police chase. If a route cannot be built, the existing direct pursuit steering remains as a fallback so the encounter does not silently freeze.


## Police arrest and station escort pass

- When the cruiser catches a fleeing player, the vehicle is held and the evasion fine is processed once; the player vehicle is then escorted behind the police cruiser toward the configured station arrival point.
- The escort reuses the city's connected road-link graph and follows its ordered shortest-path waypoints. The escort cruiser respects the existing traffic-vehicle obstruction check.
- At the station arrival point the vehicle is secured, the cruiser siren/object are cleaned up, and the station receives the existing arrested status for its release interaction.
- If no usable road graph or station arrival point is configured, the controller retains a safe fallback to the configured station point; this fallback is not a verified road route.
- This is source-level behavior plus regression coverage. Unity scene wiring, road graph coverage and physical gameplay still require Unity/device verification.


## Police station fine settlement gate

- The checkpoint-evasion fine is charged immediately when the player is arrested if the wallet can cover it.
- If the wallet cannot cover the fine, the case remains outstanding and the station refuses release until the player can pay the full amount.
- Station UI/status now receives the actual refusal reason instead of reporting a false successful release. The release path only clears the arrest and resets checkpoints after settlement succeeds.
- Regression coverage checks both the pursuit fine gate and the station release guard.


## Police station staffing visual pass

- Each generated Punjab Police, Traffic Police and Elite/Commando station now receives visible reception, duty and constable/commando staff figures in its open-front interior.
- Figures are static procedural placeholders using shared character-part generation; they are not rigged, animated, voiced or AI-driven officers.


## Traffic police checkpoint boom-barrier interaction

- The checkpoint boom barrier is now wired to the inspection controller and animates upward after clear documents or successful fine payment.
- It remains closed while the vehicle is held for inspection or cannot pay the required fine. When a driver evades the checkpoint, the barrier opens so the pursuit can proceed.
- The barrier uses a simple vertical movement animation and is still a greybox prop, not a full motorized barrier asset with sound or sensors.


## Roadside traffic-police staffing pass

- Each generated city checkpoint now places a visible Traffic Police Constable and Traffic Police Inspector beside the document-check area.
- These are static greybox figures; walking, hand signals, document handover and arrest animations remain future character-animation work.


## Police station document renewal service

- At a police station, the mobile roadside HUD now offers paid renewal for missing driving licence, vehicle registration, insurance and fitness documents.
- The combined renewal fee is calculated from missing items only (up to Rs 7,200), charged through the player's wallet, then all four document flags are persisted.
- This is a gameplay document-renewal abstraction, not a real legal process or government verification integration.


## Nine-city sidewalk pedestrian pass

- Every generated city now receives four sidewalk walking corridors (north, south, east and west) and eight lightweight pedestrian figures.
- Pedestrians walk between authored sidewalk endpoints and use simple procedural arm/leg swing. Their body-part materials are shared through a cache to avoid one material allocation per primitive.
- These are low-poly placeholder people on fixed sidewalk segments. They do not yet navigate arbitrary streets, cross traffic at zebra crossings, enter shops, or use full skeletal animation/voice.


## Police station arrest registration reliability fix

- The generated arrest arrival transform is now parented to its owning station.
- Once the police escort reaches the station, the pursuit controller explicitly registers the arrest with that exact station facility. This avoids relying solely on a trigger-enter event that may have fired before the escort status changed.
- Station release now receives the correct pending arrest after the escort completion callback.


### Police station arrest-registration safety pass
- Police pursuit now exposes an explicit readiness state that is true only after arrest, after escort completion, and while the arrested player vehicle still exists.
- Police stations register only a pursuit in that state; they no longer infer arrest readiness from a status-message substring. This prevents an in-progress escort or stale unrelated pursuit from being registered as a completed station arrival.
- Regression coverage added to `tests/test_roadside_services.py`.
- Source validation does not replace Unity scene and device testing.


### Police station assignment and regression correction
- Corrected a stale source-regression assertion after replacing status-string matching with explicit arrest readiness.
- Arrest registration now also checks the exact station arrival Transform assigned to the pursuit. A different police station cannot accidentally claim the same arrested player.
- Added regression coverage for station assignment.


### Police station on-foot custody handoff
- After the police escort reaches its assigned station and the vehicle is positioned at the arrival point, the pursuit controller asks the player's `PlayerVehicleExitController` to move the player into the existing on-foot character mode.
- Station arrest registration follows the arrival handoff. If the player vehicle has no exit controller, the arrest remains registered in the existing vehicle-based fallback state.
- This reuses the current mobile on-foot controls and walk animation; it does not yet add a dedicated custody room cutscene, officer escort animation, or Unity runtime verification.
- Regression coverage checks that the handoff occurs during station arrival.


### Police station case registration and custody gate
- A completed arrest is received by its assigned station, but release is now blocked until the player registers the arrest case at the station desk.
- Case registration assigns a local sequential case number and changes station status to driver-in-custody.
- The roadside interaction panel exposes case registration and only enables the release control after registration. Existing outstanding evasion fine payment remains enforced by the pursuit controller.
- Case numbering is session-local prototype data, not a persistent police database or a legal simulation. Officer animations, custody cutscenes and Unity runtime testing remain outstanding.


### Traffic checkpoint fine payment interaction
- Vehicles with clear documents are released after the inspection stop. Vehicles with missing documents remain held and see the exact missing papers plus the fine amount.
- The checkpoint no longer silently withdraws money every update frame. The player explicitly taps the mobile `PAY CHECKPOINT FINE` action; successful payment releases the vehicle and raises the boom barrier.
- Insufficient funds keep the vehicle stopped and display the payment failure. This is a prototype fine flow; formal receipts, appeals and persistent offence history are not implemented yet.


### Persistent traffic-police fine receipts
- Successfully paid checkpoint fines are now recorded locally with receipt number, checkpoint name, offence, missing-document details, amount and local payment time.
- The roadside HUD displays the latest receipt and lifetime receipt count / total paid.
- The local PlayerPrefs ledger retains the most recent 40 receipts to bound storage. This is device-local prototype data, not cloud-synchronised or tamper-proof financial records.


### Government/private hospital billing pass
- Government hospital prototype fees: emergency treatment Rs 1,200; surgery Rs 8,000.
- Private hospital prototype fees: emergency treatment Rs 3,500; surgery Rs 20,000.
- Mobile hospital UI shows charges before the player selects a procedure. A treatment or operation cannot start unless the wallet successfully pays; insufficient cash leaves the procedure unstarted and shows the required amount.
- Doctor checkup remains free. Ambulance handover uses the same hospital treatment/surgery gate. Last successful bill amount is displayed while the patient remains at the hospital.
- These are game-economy prototype prices, not real-world medical prices. Unity runtime and ambulance handover testing remain pending.


### Hospital admission and patient-history pass
- A bounded local hospital visit ledger now stores walk-in/ambulance admissions, doctor checkups, treatment, surgery start/completion, and discharge events with hospital type, details, amount and local timestamp. The latest 50 events are retained on device.
- Hospital HUD shows current admission number, latest recorded event, amount, time and total retained records.
- Ambulance handover now counts as a successful admission even when treatment/surgery payment is pending. The patient remains admitted and the hospital reports the required amount instead of falsely reporting that admission failed.
- History is device-local prototype data, not cloud medical records. Unity runtime, actual ambulance path and treatment workflow remain unverified.


### Supervised hospital recovery and discharge safety
- Hospital recovery is now an explicit 10-second supervised ward process. It restores the admitted patient's health to 100 and injury severity to zero, then records recovery completion.
- Discharge is locked while an operation/recovery is active or until the patient is fully recovered. The patient remains assigned to the hospital while recovery runs, even if a trigger exit event occurs.
- Direct treatment/surgery and ambulance handover ensure an admission record exists before recording procedures.
- Hospital HUD exposes START SUPERVISED RECOVERY and only enables discharge when the patient is fit. Unity/device validation remains pending.


### On-foot hospital and police-station interaction pass
- Exiting the vehicle now creates an on-foot medical profile using the same device-persisted injury values and attaches a dedicated service HUD.
- The player can use hospital checkup, treatment, surgery, recovery and fit-to-leave discharge controls while walking; the same HUD exposes arrest case booking and custody release at the assigned station.
- Hospital and station proximity is detected by the on-foot character, rather than relying only on the disabled vehicle collider. Wallet charging continues through the player's vehicle progression component.
- Unity trigger/collider behaviour and the full exit/enter/booking flow still require Editor and Android device testing.


### Checkpoint inspection safety gate
- The checkpoint no longer exposes or accepts fine payment as soon as a vehicle enters. The driver must stop and complete the configured document-inspection duration first.
- Accelerating during inspection resets the inspection timer and clears its completion state. Fine payment becomes available only after the inspection completes and missing documents are confirmed.
- Inspection state and the previous receipt are reset between vehicles. This prevents premature payment and stale receipt display.


### Hospital recovery medical prerequisites and bed occupancy
- Recovery can only begin after a paid treatment or a completed surgery. Critical injuries cannot bypass the surgery path by selecting basic treatment.
- The hospital keeps an admitted patient assigned until discharge, even if the player briefly exits the trigger. A second patient cannot silently replace an admitted patient in the same prototype bed/facility.
- These single-patient facility rules are a prototype limitation; a multi-bed ward/admission queue is still future work.


### Persistent police case register
- Police station case numbers now continue from the last saved record across game sessions instead of resetting to 1001 every launch.
- Booking records station name/type, case number, opened time and custody status. A successful release closes the case with station and close time.
- The latest 50 cases are retained locally; the on-foot station HUD shows saved case count and latest record. This is a local game ledger, not a legal/official police database.


### On-foot to vehicle medical-state synchronization
- Injury, health and hospitalization changes made while walking are copied back into the vehicle's medical profile before the temporary human character is destroyed on vehicle re-entry.
- This prevents the car's older in-memory medical values from overwriting newer hospital treatment/recovery values after the player gets back into the car.


### Vehicle-to-foot service proximity handoff
- The vehicle roadside HUD now exposes its currently detected hospital and police station to the exit controller.
- When the human character is spawned, its on-foot service HUD inherits those facilities immediately. This avoids losing the hospital/custody interaction if the character spawns already inside a trigger and Unity does not emit a fresh trigger-enter event.


### Ambulance hospital-capacity and handover guard
- Ambulance route selection now filters out hospitals that are already treating another admitted patient or are in an active operation/recovery state, while allowing the same arriving patient profile.
- At arrival, hospital admission is confirmed before the player vehicle is moved to the hospital arrival point. If the selected facility can no longer accept the patient, dispatch is safely cancelled instead of falsely reporting an arrival.
- Current facilities remain single-patient prototype wards; Unity scene and multi-trigger behaviour require runtime verification.


### Hospitalized-driver vehicle lock and patient identity continuity
- A driver marked as hospitalized can no longer drive away. Vehicle physics/controller and mobile driving input are locked while the player is admitted; the player can still exit the stationary vehicle and walk to hospital interactions.
- Hospital admission ownership transfers from the vehicle medical profile to the spawned on-foot character, including while an operation or recovery is in progress. This ensures treatment, recovery and discharge act on the same live player profile.
- Re-entering the vehicle is blocked until hospital discharge. After discharge, the player can return to the vehicle and driving controls are restored.
- This is source-level safety logic; trigger order, surgery-in-progress and Android input require Unity runtime verification.


### Police custody confinement and release gate
- At police station arrival, the player vehicle is locked against re-entry and the on-foot character is placed in custody mode.
- Custody mode disables walking input and hides the enter-car action. The player cannot leave the station or drive away before completing the case registration and successful release process.
- The lock is cleared only after the station release succeeds (including payment of any outstanding evasion fine). A failed/insufficient-funds release leaves the player in custody.
- This is a gameplay confinement gate; animated officer escort and a detailed custody/interview sequence remain separate future work.


### On-foot roadside shop purchase interaction
- The on-foot character now detects nearby roadside shops and displays their product names, stock, owned quantity and prices.
- Players can buy products while walking; purchases use the existing wallet and device-persistent PlayerRoadsideInventory, so the same inventory is visible after returning to the car.
- The shop detected by the vehicle HUD is passed into the on-foot HUD at exit time, avoiding a missed initial trigger when the character spawns inside the shop area.
- Petrol refuelling remains vehicle-only; this patch adds shop shopping on foot, not fuel-can refuelling.


### Hospital ward confinement safety
- A hospitalized on-foot character is now held in place during the admission/recovery state. This prevents leaving the ward while surgery or supervised recovery is required.
- The walking controller observes the medical profile, so a successful hospital discharge automatically unlocks movement without requiring a scene reload. Vehicle re-entry remains separately blocked until discharge.
- Police custody remains the higher-priority movement lock; Unity trigger and UI timing still need device validation.


### Responsive roadside interaction panels
- Both the in-vehicle roadside/emergency panel and on-foot services panel now use a scroll view inside their bounded screen area.
- Hospital history rows, police booking controls, petrol actions and shop purchases remain accessible on smaller phone screens instead of extending beyond the fixed panel and becoming unreachable.


### Persistent roadside shop stock
- Each shop now stores remaining stock per product in local PlayerPrefs. The storage key uses the shop name/category, rounded world position and item ID, so different shops do not share one global stock count.
- Purchases decrement and save stock immediately. Returning to the same shop or restarting the game reloads the remaining quantity instead of replenishing its shelf stock.
- This is device-local prototype inventory; multiplayer/server-authoritative stock and restocking schedules remain future work.


### In-car stock-aware shop controls
- The in-vehicle roadside shop panel now displays each product's remaining shelf quantity and price, and disables buying when stock is empty or the player cannot afford it. The on-foot and in-car purchase paths share the same persistent shop stock and wallet checks.


### Persistent vehicle damage, tyre punctures and workshop service
- Every drivable ArcadeVehicleController automatically receives a VehicleConditionController. Collision impacts above the configured threshold reduce body condition; severe impacts also reduce tyre condition and can cause a puncture.
- Body and tyre condition are saved locally per selected garage vehicle ID. Changing the selected vehicle loads that vehicle's own saved condition.
- Damage affects engine acceleration, maximum speed, braking and lateral grip. Tyre damage/puncture further reduces speed, braking and grip.
- Every generated city already has TyreAndPuncture, SpareParts and Workshop shop categories in its shared shop roster. These locations now receive a VehicleWorkshopService component.
- A car must be within 28 metres of the service point and stopped at or below 1.5 km/h. The player can pay for body repair, tyre replacement or a combined full service. The on-foot HUD can service the parked car without losing the vehicle's condition profile.
- Service prices are calculated from missing condition and charged through PlayerProgression. Unity collision tuning, actual trigger overlap, vehicle swapping and phone controls still require in-Editor/device testing; this is not a claim of verified physical tyre simulation or detailed mechanic animations.


### Vehicle maintenance receipt history
- Successful body repairs, tyre replacements and combined full services now create a local receipt containing receipt number, workshop, vehicle ID, service type, amount and timestamp.
- The latest 40 receipts are retained across sessions. Vehicle and on-foot service panels show the latest receipt, total receipt count and cumulative maintenance spending.
- Failed purchases or failed repairs do not create receipts. The ledger is local to this device and is not a cloud/accounting service.


### Driving HUD vehicle-condition warnings
- The driving HUD now displays live body and tyre condition while the player is on the road. A punctured tyre is explicitly labelled, and low condition uses warning colours so the player knows when workshop service is needed.


### Vehicle odometer, engine-oil wear and workshop oil-change pass
- Each selected garage vehicle now retains its own odometer and engine-oil condition locally. Distance accumulates from measured planar driving speed; oil condition gradually wears with distance and is saved in bounded intervals to avoid writing PlayerPrefs every frame.
- Low oil condition reduces engine acceleration and top speed through a separate engine-condition multiplier. Workshop HUD displays engine-oil percentage and odometer, and exposes a paid oil-change action. Combined full service includes body repair, tyres and oil change in one quote.
- Vehicle switching reloads that vehicle saved oil and odometer values. This is a gameplay maintenance model, not a real engine-temperature or mechanical simulation. Unity runtime and Android testing remain pending.


### Engine temperature, overheating and radiator maintenance
- Engine temperature update is called continuously and responds to throttle load, vehicle speed and idle cooling. Coolant condition affects cooling efficiency; coolant condition is persisted per selected vehicle and collision impacts can reduce it.
- Above the configurable overheating threshold, engine condition degrades over time and the driving/workshop panel displays an overheating warning. Low oil also increases heat generation; oil and cooling condition both affect engine performance.
- Workshops offer radiator/coolant service for Rs 1,400, and combined full service includes coolant restoration. This is an arcade maintenance simulation, not a detailed thermodynamic engine model. Visual steam/smoke, radiator leak particles, fan animation, temperature sensor hardware and Unity/Android runtime verification remain outstanding.


### Vehicle overheating visual and cooling-fan pass
- Vehicle condition now creates a thermal visual controller automatically. When engine temperature crosses the overheating threshold, it emits world-space steam particles above the engine-bay effect anchor; low coolant combined with elevated temperature emits a separate radiator coolant mist.
- Existing model transforms named engine bay / radiator / hood and cooling fan / radiator fan are discovered automatically. The fan rotates faster as engine temperature rises. If a model has no named engine anchor, a conservative generated anchor is placed from its renderer bounds; a fan is animated only when a matching fan transform exists.
- Particle effects are runtime-generated placeholders. Exact placement, particle look, fan axis, smoke/steam intensity and performance must be checked against each vehicle prefab in Unity and on Android. No real radiator leak physics or detailed engine-bay mesh is claimed.

 
- Driving HUD now shows live engine temperature and coolant percentage on a separate line below body/tyre condition. It displays an overheating stop warning or low-coolant warning using threshold-based colour changes.


### Vehicle engine and radiator-fan audio pass
- Each ArcadeVehicleController now automatically attaches a VehicleEngineAudio component. It creates procedural looping engine and cooling-fan clips at runtime, avoiding external audio asset dependencies for this prototype pass.
- Engine pitch/volume respond to vehicle speed, throttle load, overheating and oil wear. Radiator fan pitch/volume respond to engine temperature. Both sources use 3D world-space audio with bounded hearing distances.
- These are synthesized placeholder tones, not recorded vehicle-specific engine samples. Gear shifts, exhaust pops, starter/crank, idle variations by car model and final audio mixing remain future polish. Check clipping, loop quality, Android speaker/headphone output and performance in Unity/device testing.


### Automatic/manual transmission, RPM and gear audio pass
- Every drivable vehicle now attaches a six-forward-speed transmission controller. Automatic mode shifts using configurable speed thresholds; reverse is selected when the player requests reverse at low speed. Manual mode exposes gear up/down controls on the driving HUD, and neutral can be selected through the transmission API while nearly stopped.
- Gear ratios change acceleration torque and the maximum speed available in each gear. The controller calculates idle-to-redline RPM, and the driving HUD displays gear, RPM and a simple rev bar.
- Engine audio pitch now follows transmission RPM, and each gear change plays a short generated shift transient. The system is an arcade transmission foundation: clutch slip, torque-converter behaviour, per-car gearbox ratios, differential simulation and a full manual clutch pedal are not implemented yet. Verify shift timing, RPM response and mobile HUD touch usability in Unity/device testing.


### Manual clutch, per-car ratios and RPM limiter pass
- Manual mode now requires the clutch pedal to be held before upshift/downshift, neutral selection or reverse selection. The mobile HUD exposes a clutch toggle, N and R controls, plus a visible limiter warning.
- Automatic shifts briefly disengage the clutch in the drivetrain model before restoring torque. Clutch engagement multiplies driven-wheel torque, rather than being a display-only control.
- Each vehicle prefab can tune its own forward ratios, final-drive ratio, reverse ratio and shift thresholds in the Inspector. A runtime configuration method accepts a vehicle-specific ratio array; no universal vehicle database values are fabricated.
- RPM is bounded around the configured redline and the limiter progressively cuts engine torque above its start threshold. Gear ratios determine the gear-specific speed ceiling and torque multiplication.
- This remains an arcade drivetrain model, not a full simulation of clutch temperature/wear, engine stall, gearbox damage, synchronisers or torque-converter slip. Verify each car's ratios, manual controls and limiter response in Unity and on Android before release.


### Engine ignition, starter, start/stop and manual stall pass
- Every drivable vehicle now receives an engine-state controller with Off, Starting, Running and Stalled states. Existing gameplay compatibility is preserved by defaulting spawned vehicles to Running; the player can stop and restart the engine from the mobile driving HUD.
- Starting runs a short crank interval before drive torque is enabled. A generated starter-crank sound plays on the Starting transition, and the engine loop is muted while the engine is Off or Stalled. The transmission RPM display shows a low cranking RPM while Starting and zero while Off/Stalled.
- Engine stop is rejected while the vehicle is moving. Optional manual-transmission stall logic detects sustained throttle lugging at very low speed with the clutch released; automatic mode is excluded. The stall detector is configurable and can be disabled per vehicle.
- This is a gameplay ignition model: battery charge, starter wear, key animation, fuel-system integration and vehicle-specific recorded starter sounds are not included. Unity compilation, runtime testing and Android touch/audio verification remain pending.


### Fuel-gated ignition, starter battery and alternator pass
- FuelTankController now reports fuel availability to the engine state controller. An engine with an empty tank enters STALLED, cuts throttle and cannot be restarted until refuelled.
- Starting requires both fuel and minimum battery charge. Each crank attempt consumes a configurable battery percentage; a running engine slowly restores charge through a simplified alternator model.
- Fuel consumption now pauses while the engine is OFF or STALLED, so a coasting vehicle does not burn fuel as if its engine were running. Existing distance-based and idle consumption remain active while running.
- Driving HUD displays live fuel percentage/litres and starter battery charge. Battery charge is a session-level prototype value; battery degradation, parked parasitic drain, jump-starting, battery replacement and persistent per-car battery profiles are not yet implemented.
- Petrol station refuelling uses the existing wallet transaction and restores fuel availability; the driver must manually restart a stalled engine after refuelling. Unity/Android interaction and charging rates still need runtime verification.


### Per-vehicle battery persistence, jump-start and replacement
- Starter battery charge now saves locally per selected garage vehicle ID and reloads when that vehicle is selected again. Battery state is flushed on disable and application pause, with bounded writes during normal charge changes.
- A vehicle with insufficient battery cannot crank. At a stopped workshop, the player can pay Rs 1,200 for a jump-start, restoring a limited 25% charge; the engine must still be started manually and fuel must be available.
- A paid battery replacement costs Rs 4,500 and restores charge to 100%. Both actions require the vehicle to be stopped and use the normal wallet transaction, so failed payments do not change battery state.
- Workshop HUD exposes live battery percentage and both actions. Battery ageing, cold-weather start load, alternator faults, battery model tiers and actual cable/technician animations remain future work. Unity compilation and device-level persistence/transaction tests remain pending.


### Alternator, wiring and parked-battery fault pass
- Every vehicle engine profile tracks alternator and wiring health independently, persisted by selected garage vehicle ID alongside battery charge.
- High-impact collisions can damage alternator and wiring condition. Alternator condition scales charging output; wiring faults increase parked battery drain. Severe alternator failure stops charging, so battery charge can continue falling while driving.
- Workshop HUD exposes alternator/wiring condition and fault warnings. A stopped vehicle can pay Rs 1,800 for electrical repair, restoring both systems.
- These are simplified gameplay fault models; no detailed circuit simulation, individual fuse/relay components, real-time voltmeter animation or authored electrical workshop props yet. Unity compilation, collision calibration, persistence across actual garage swaps and Android UI testing remain unverified.


### Vehicle lighting, indicators and horn pass
- Every ArcadeVehicleController automatically attaches VehicleLightingController. It creates paired front spot headlights, rear tail/brake lamps and front/rear left/right indicator lamps using vehicle bounds.
- Mobile HUD controls toggle headlights, hazards, left/right turn indicators and horn. Brake lamps follow brake input; indicators flash on a timed cycle. Horn is a generated spatial audio tone (placeholder, not a recorded Pakistani vehicle horn).
- Generated lamp placement is a generic bounds-based fallback. Per-model authored lamp anchors, lens meshes/emissive materials, high/low beam switching, indicator auto-cancel, reverse lamps, bulb/fuse failure and recorded horn variations remain future work. Unity compilation, visual alignment, audio mixing and Android touch-layout verification remain pending.


### Reverse lamps and selectable high/low beam pass
- Reverse white lamps now activate from transmission reverse gear; they turn off when leaving reverse.
- Headlight control now includes selectable low/high beam intensity, range and spot angle. A mobile HUD toggle selects the beam mode.
- These are generated Light components only; per-vehicle lamp meshes, beam projection/shader tuning, glare controls and night-road validation require Unity scene and device testing.


### Indicator auto-cancel and battery-powered lighting pass
- Corrected indicator placement to create one independent lamp at each front/rear corner; left and right signals no longer each create duplicate lamps on both sides.
- Turn indicators now cancel after a substantial heading change (65 degrees), after 12 seconds, or after 0.18 km of travel. Hazards remain manually controlled.
- Parked engine-off accessories consume battery charge. Low battery scales headlight brightness and a fully depleted battery disables powered lamps; engine running is exempt from parked accessory drain.
- Battery use is a simplified percentage model, not a measured electrical load. Lamp positioning is still generated from model bounds, and Unity scene/device testing is required for visual fit, touch layout and night visibility.


- Driving dashboard now shows the active electrical warning (alternator fault, wiring drain or low battery) below the engine control, using a warning color.


### Vehicle lighting fuse, bulb and indicator-relay fault pass
- Added a per-selected-vehicle lighting fault profile saved locally. It tracks separate headlight, signal and rear-light fuses, four individual indicator bulbs and indicator-relay condition.
- Collision impacts can blow the relevant circuit fuse, damage the indicator relay and fail an individual indicator bulb. Headlights, turn signals, tail/brake/reverse lamps now respect their circuit power; indicator bulbs fail independently.
- Workshop exposes a paid Rs 2,200 lighting repair action. Successful payment restores fuses, indicator bulbs and relay; insufficient cash leaves the fault state unchanged.
- This is a simplified impact-threshold electrical fault model, not a component-level wiring simulation. Fuses and lamps are still generated Light components without authored bulb meshes; inspect circuit behaviour, save/load and visual alignment in Unity and on Android before release.


### Visible vehicle lamp lens pass
- Each generated headlight, tail/brake, reverse and indicator Light now receives a visible lens mesh with a matching emissive material; the lens renderer follows the corresponding lamp's on/off state.
- Headlight lenses follow the low/high-beam power state; tail, brake, reverse and individual indicator lenses follow their existing electrical/fuse logic.
- Generated lens geometry is a first-pass spherical placeholder placed at the generated lamp anchor, not a model-specific factory headlamp assembly. Per-car authored lamp sockets, lens textures, beam photometry and night-scene validation remain pending Unity/Android testing.


### Per-vehicle authored lamp anchor support
- Lamp generation now searches the vehicle hierarchy for matching authored transforms such as headlight-left/right, tail-light-left/right, front/rear indicator-left/right, brake-light and reverse-light anchors.
- When a matching socket exists, the Light and visible lens are parented directly to that model anchor. If no matching socket exists, the existing renderer-bounds placement is retained as a safe generic fallback.
- This enables different car prefabs to supply their own lamp positions without changing the shared controller. Existing catalog prefabs still need anchor naming/authoring review; the fallback is not a substitute for per-model validation.


### Front fog-light control pass
- Added a separate pair of warm front fog lamps, with their own mobile HUD toggle.
- Fog lamps follow the headlight fuse and available battery power; leaving them on while the engine is off consumes additional accessory charge.
- This is a simple generated spot-light/lens representation. Beam spread, fog-volume scattering and per-car factory fog-lamp placement require in-engine visual tuning.


### Automatic headlight mode
- Added a separate AUTO LIGHTS control. It samples scene ambient illumination (and directional sun intensity when assigned) and switches headlights on below a dark threshold, off above a brighter threshold.
- Two thresholds provide hysteresis to reduce rapid flickering around dusk/dawn. Automatic headlamps still respect battery charge and the headlight fuse, and their actual use contributes to parked accessory battery drain.
- The feature depends on the scene's ambient lighting / sun values being driven by the day-night system. It is not a clock-based Pakistan sunrise/sunset model; tune thresholds and validate across day, night, weather and graphics presets in Unity.


### High-mounted brake lamp and brake-pressure response
- Added a third high-mounted centre brake lamp with its own visible lens, alongside the left/right brake lamps.
- Brake lamp intensity now scales with the vehicle brake input instead of staying at one fixed brightness. All brake lamps remain tied to the rear-light fuse and battery.
- This is a generated third-light anchor/point-light approximation; actual placement depends on matching authored model anchor names or the bounds fallback. Validate on each car prefab in Unity.


### Rear fog lamp, weather visibility and HUD toggle correction
- Added an independently controlled rear fog lamp, gated by battery and rear fuse, with its own visible lens.
- Headlight reach and intensity now respond to Unity scene fog settings (linear, exponential and exponential-squared). Front fog lamps extend their effective range modestly as scene fog thickens.
- Corrected a HUD control-flow defect found during review: the high-beam toggle call had become detached from its button condition, so GUI repaints could repeatedly toggle the beam. It now runs only when the HIGH/LOW BEAM button is pressed.
- Weather response is driven by RenderSettings fog, not a fully simulated rain/wet-road visibility model. Scene weather presets must configure these fog values; verify all vehicle prefabs and screen layouts in Unity.


- Follow-up HUD layout pass moved the rear fog control fully inside the bottom screen bounds and spaced the four right-column lighting controls consistently. Device safe-area and different aspect-ratio checks remain part of Unity validation.



### Vehicle lamp anchor side-name compatibility correction
- Fixed authored lamp socket detection so side markers are checked before underscores and hyphens are normalised.
- Prefab socket names such as `Headlight_L`, `Headlight_R`, `FL_Lamp_L`, `Rear-Fog-Left` and word-form Left/Right anchors can now be distinguished instead of being rejected by a suffix check that ran after separator removal.
- The generic renderer-bounds placement remains the fallback when no matching authored socket exists.
- Added source regression tests for left/right suffixes, word-form names and bounds fallback. Actual prefab naming and lamp placement still require Unity visual inspection on each vehicle model.



### Per-vehicle fuel persistence pass
- Fuel level is now stored independently under each selected garage vehicle ID; switching the active vehicle saves the outgoing tank and loads the incoming vehicle's own fuel level.
- Fuel is saved after meaningful consumption, immediately after refuelling, when the component is disabled, and when Android pauses the app.
- Loading fuel reapplies engine fuel availability/cutoff and notifies HUD listeners, so a saved empty tank cannot silently start with a full tank after reopening.
- Added regression checks for per-vehicle keys, garage selection changes, pause/disable/refuel saves and engine cutoff propagation.
- This uses local PlayerPrefs storage; it is not cloud-synchronised across devices.



### Per-vehicle electrical state switching pass
- Engine battery charge, alternator health and wiring health now follow the selected garage vehicle ID instead of remaining attached to whichever vehicle was selected when the scene first loaded.
- Switching vehicles saves the previous vehicle's electrical state, then loads the new vehicle's saved values. A vehicle with insufficient saved battery charge cannot remain running after selection.
- The engine controller subscribes/unsubscribes to the garage selection event and saves electrical state on disable and Android pause.
- Added regression checks for selection lifecycle, per-vehicle battery/alternator/wiring keys and low-battery engine gating.


## Per-vehicle condition persistence pass

Vehicle switching now saves the outgoing vehicle's body condition, tyre condition, oil health, odometer, coolant health and engine temperature before loading the selected vehicle's stored values. Engine temperature is stored per vehicle and clamped to the supported 20–130 C range on load. The switch path reapplies handling immediately after loading, preventing the previous vehicle's degraded handling from leaking into the newly selected vehicle. Regression coverage is included in `tests/test_vehicle_electrical_persistence.py`. This is local PlayerPrefs persistence; cloud sync and Unity runtime verification remain separate work.


## Vehicle handling-assist pass

The arcade vehicle controller now scales lateral grip progressively with speed and adds configurable yaw-rate damping to reduce unwanted spin at speed. Handbrake use reduces the yaw assist so controlled drift rotation remains possible. These are arcade handling assists, not a wheel-by-wheel ABS/traction-control simulation. Values are serialized and clamped in the Unity Editor validation path. The regression contract is in `tests/test_vehicle_handling_assists.py`. Actual handling balance still requires Unity Play Mode and device testing with the final vehicle prefabs.


## Four-point vehicle suspension pass

Every drivable vehicle now auto-attaches a configurable four-point suspension controller. Each corner samples ground with non-allocating raycasts, ignores the vehicle's own Rigidbody colliders, and applies spring/damper force at the suspension contact point. Front and rear anti-roll coupling reduces excessive body roll when both sides of an axle are grounded. Spring travel, spring strength, damping, anti-roll and four local anchor positions can be tuned per vehicle prefab. The FixedUpdate path avoids creating a fresh anchor array each physics tick. This remains an arcade Rigidbody suspension layer; wheel meshes, per-wheel tyre forces, ABS and Unity Play Mode tuning still require follow-up and runtime validation. Regression coverage is in `tests/test_vehicle_suspension.py`.


### Suspension anti-roll force-direction correction

A source review caught and corrected the anti-roll force sign: when one side is more compressed, the stabilizing force now acts upward on that compressed side and downward on the opposite side. A dedicated regression assertion protects the force direction. Final balance still requires in-engine testing on representative car prefabs and uneven road colliders.


## Wet-road vehicle traction integration

The weather controller now exposes a global road-grip multiplier: Rain applies a 0.78 grip factor, while Clear and Dense Fog retain normal tyre grip. The arcade vehicle controller applies this factor to lateral tyre grip and braking force, so wet weather changes vehicle handling rather than only adding rain particles. Disabling the weather controller restores neutral grip. This is a simplified global wet-road model; puddles, aquaplaning, per-surface friction maps and tyre compound differences are not yet implemented. Regression coverage is in `tests/test_wet_road_grip.py`.


## Pedestrian vehicle-awareness and ground alignment

Pedestrian walkers now perform a non-allocating forward sphere cast for approaching drivable vehicles. When a moving car occupies the pedestrian's forward path, the pedestrian pauses movement and stops the limb swing until the path clears. Walkers also sample the ground below their feet and align their vertical position to the nearest valid surface hit. Detection distance, radius and ground-check distance are configurable. This is a basic local avoidance/wait behaviour, not a full sidewalk navigation mesh, traffic-light-aware crossing, crowd avoidance or collision reaction/medical simulation. Regression coverage is in `tests/test_pedestrian_vehicle_safety.py`.


## All-direction pedestrian vehicle-yield detection

Pedestrian safety detection now checks nearby vehicles in a local radius rather than casting only along the pedestrian's walking direction. A pedestrian yields when a drivable vehicle is close, moving above the configured low-speed threshold, and its velocity vector is closing toward the pedestrian. This catches vehicles approaching from road-parallel and cross-traffic directions. The query uses a reusable non-allocating overlap buffer. The earlier walk-pause and ground alignment behaviour remains. This is a proximity/closing-velocity safety heuristic, not a full pedestrian crossing controller or crowd navigation system. Regression coverage is in `tests/test_pedestrian_vehicle_safety.py`.

## Traffic signal registry optimization

Traffic signals now register and unregister with their enabled lifecycle. Emergency priority lamp refresh iterates this active registry rather than allocating a scene-wide `FindObjectsOfType` array on each request/release. Priority ownership and junction-group state remain enforced. The registry prunes destroyed Unity objects while refreshing. Regression coverage is in `tests/test_traffic_signal_registry.py`.


### Pedestrian clearance hold and ground-query filtering

Pedestrians now retain a short configurable 0.65-second yield after a vehicle stops closing, reducing rapid stop/start flicker as a car passes. Ground snapping explicitly ignores colliders belonging to drivable vehicles so a passing vehicle body cannot become the pedestrian's temporary ground surface. Tests cover both behaviours. The value remains a local safety heuristic and needs play-mode tuning with the generated sidewalk geometry.


## Traffic junction fairness and priority aging

The junction controller now records each waiting AI driver's arrival time and calculates an effective priority from its configured lane priority plus bounded wait-time aging. This prevents a steady stream of high-priority traffic from starving a lower-priority approach indefinitely. The existing short claim window still batches near-simultaneous arrivals, and arrival order breaks equal effective-priority ties. Wait records are removed when a vehicle exits, is promoted, is disabled/destroyed, or the junction is disabled. The aging rate is inspector-configurable and clamped to a safe range. This remains a single-conflict-zone reservation controller; multi-lane signal phases, pedestrian right-of-way, and physical gridlock resolution still need dedicated work. Regression coverage is in `tests/test_traffic_junction_fairness.py`.


## Traffic junction anti-starvation and spawn clearance batch

Junction reservation now uses wait-time aging so low-priority approaches are not starved indefinitely by a continuous stream of higher-priority vehicles. Traffic spawning now performs a reusable non-allocating overlap query before activating each route spawn point; if another active drivable vehicle (including the player car) occupies the clearance radius, that spawn slot is skipped rather than placing a vehicle inside it. Clearance radius is inspector-configurable and clamped. This is a local spawn-safety guard, not full traffic density management, lane occupancy prediction or road-capacity planning. Regression tests are in `tests/test_traffic_junction_fairness.py` and `tests/test_traffic_spawner_safety.py`.


## Traffic spawn gap filling and diagnostics

TrafficSpawner now checks the preferred route slot and up to six nearby half-spacing alternatives before skipping a blocked slot. Accepted vehicles are activated before the next slot is evaluated, so the reusable overlap check also reserves clearance against vehicles spawned earlier in the same batch. Candidate offsets are held in a static array to avoid per-slot allocations. The spawner exposes `SkippedSpawnCount`, reset on each spawn cycle, for diagnostics when all candidate positions are occupied. This improves density around blocked spawn points but does not replace road-capacity planning or live traffic despawning. Regression coverage is in `tests/test_traffic_spawner_gap_fill.py`.


## Roadside shop purchase receipts
- Every successful shop purchase records the shop name, item ID/name, amount, timestamp, and receipt number in a bounded 50-entry local PlayerPrefs ledger.
- The on-foot shop panel shows the latest three receipts and total recorded spending. Failed purchases do not create receipts.
- Inventory and stock remain local-device save data; this is not an online shared economy.


## Shop consumables and player needs
- Player hunger and thirst decrease slowly during play and persist locally.
- Water bottles restore thirst by 45 points; snack packs restore hunger by 35 points.
- Using a consumable removes exactly one owned item. The on-foot HUD displays need levels and enables use buttons only when the player owns the item and has room to benefit.
- This is a lightweight gameplay needs system; no health penalty is currently applied at zero hunger/thirst.


### First-aid consumables
- Roadside shop stock includes a first-aid kit.
- A player who is not hospitalized can consume one kit to restore up to 20 health and reduce injury severity by up to 15.
- First aid is a limited field aid; critical injuries still require hospital surgery/recovery.


### Basic roadside toolkit item

- Player inventory now supports safe, persistent item removal with quantity checks.
- A purchased `basic_toolkit` can be used at an eligible roadside workshop while the vehicle is serviceable/parked in range.
- One toolkit restores up to 15 body-condition points and 10 tyre-condition points; the item is consumed only when the vehicle has a repair need.
- The repair updates the vehicle's saved condition and reapplies handling multipliers.
- This is a simplified field repair, not a substitute for full workshop service, tyre replacement, or engine/electrical repairs.
- Source validation covers inventory removal, item consumption, condition changes, and the on-foot HUD gate. Unity scene and Android runtime behavior still require verification.


- Field toolkit repair is also available outside workshop trigger zones: the player must be on foot, within 5 metres of their own vehicle, and the vehicle must be stopped at 2 km/h or below. Workshop-only UI is not required for this limited repair.


### Connected city road graph validation
- Each generated city now runs a graph validation pass after the ambulance/tow road links and hospital access spurs are authored.
- The validator checks missing endpoints, non-finite coordinates, zero-length links and connected-component coverage using a configurable endpoint tolerance.
- A connected graph reports its node/link totals in the Unity Console; invalid or disconnected graphs emit an error tied to the generated network object.
- This validation proves only the authored waypoint graph is connected. It does not prove that every link is physically aligned with a drivable road, that GIS settlement coverage is complete, or that road routing has passed Unity/device testing.


### Ambulance and tow runtime road-graph gating
- Ambulance and tow dispatch now resolve only active scene road networks that pass the connected-graph validator. A missing, disconnected or malformed graph is rejected with a clear Unity Console diagnostic instead of being silently used.
- The generated five-by-five waypoint grid uses the same normalized offsets as the city district road builder, so its main waypoint corridors are authored over the matching district-road axes; hospital access spurs join the nearest grid node.
- Tow component shutdown no longer overwrites a successfully completed delivery with a false failure state. Active dispatch shutdown still reports a failure, allowing the recovery controller to apply its one-time refund.
- This is source-level route safety, not proof that each waypoint is physically centred on the rendered asphalt or that the nine city scenes have been regenerated. Unity Editor generation, route driving, collisions, signals and Android performance remain unverified.


### Generated city traffic signals
- Each generated city scene now authors four stop-line signal controllers at each of the 25 district-road grid crossings (100 approaches per city). Opposing directions share a phase; crossing approaches use an offset phase.
- Signal stop lines have physical colliders for `WaypointAIDriver` forward SphereCast detection, while lamp meshes are visual-only. Controllers use the existing `TrafficSignalController` timing/state logic.
- The signal builder is wired into `PakistanCityWorldBuilder.GenerateCity`, so regenerating all nine city scenes adds the signal network. This does not create realistic traffic volumes or guarantee every signal is reachable from every hand-authored traffic route; actual vehicle route authoring and Unity Play Mode inspection remain required.
- Current city geometry remains a procedural greybox. Signal placement is aligned to the generated district-road grid, not to surveyed GIS junctions.


### Junction-stable road-sign progress
- Route progress projection now resolves equally close road segments by preferring the candidate chainage closest to the previous frame's route progress. This reduces sudden distance-board jumps where route segments cross or run close together.
- Route profile validation also rejects non-finite waypoint coordinates before projection.
- This is a deterministic continuity tie-breaker, not full map-matching: at complex multi-level interchanges or when the player teleports between parallel roads, authored route profiles and runtime validation are still required.


### Generated two-way AI city traffic
- Every generated city now creates 16 rectangular traffic loops from the 5×5 district-road grid and two opposing lane paths per loop: 32 TrafficSpawner instances with one vehicle each (32 AI traffic vehicles configured per city).
- Each route waypoint is placed along the same normalized district-road axes used by the city road slabs. Opposing loops use opposite lane offsets so traffic is not authored on the same centreline.
- A lightweight procedural traffic car template includes Rigidbody, ArcadeVehicleController, WaypointAIDriver, body, cabin, windscreens and tyres. Existing AI logic handles red/yellow signals, forward obstacle detection, lane avoidance and safe stuck recovery.
- Scene generation only authors the traffic network. Actual Unity runtime spawning, driving stability, collision tuning, traffic density and Android frame cost have not been tested here; regenerate city scenes and validate in Play Mode before release.


- Traffic loop spawn anchors are now placed at mid-block route points rather than shared junction corners, and reverse routes retain the same mid-block spawn anchor while traversing the remaining waypoints in reverse order. This reduces initial spawn overlap and preserves the full route order in both directions.


- Ambient traffic cars carry a dedicated `TrafficVehicleProfile` marker. `ArcadeVehicleController` keeps the shared driving physics and transmission but skips player-only lighting, wipers, mirrors, engine audio, condition wear, roadside recovery and suspension components; traffic cars also skip player odometer persistence. This reduces per-car runtime overhead and prevents all AI cars from writing to the same default player mileage key.


### District pedestrian sidewalks and zebra crossings
- The pedestrian builder now authors sidewalks along both sides of all five north-south and five east-west district arterials: 20 sidewalk routes and 40 lightweight walkers per city.
- Walkers retain their vehicle-approach awareness, pause while a moving vehicle is closing in, and resume their walking animation and route after the vehicle clears.
- Every one of the 25 district-grid junctions receives four zebra-crossing approaches. Markings are batched into one generated mesh per city (600 painted stripe quads) to avoid hundreds of separate GameObjects.
- Crosswalks are visual road markings; a dedicated pedestrian signal phase and animated crossing behaviour are not implemented. Pedestrian/vehicle interaction and visual placement still require Unity Play Mode validation.


- Each generated walker now has one simple non-trigger capsule collider (the visual body parts remain collider-free). Forward AI traffic spherecasts can therefore treat pedestrians as obstacles and slow/avoid them instead of passing through their visual meshes.


- Traffic spawners, traffic signals, pedestrian routes and zebra-crossing meshes now replace their previous generated root before rebuilding. Re-running the city scene builder therefore does not stack duplicate versions of these systems.


- Traffic waypoint height is aligned to the generated road slabs (vehicle wheelbase at approximately road level), and zebra-crossing mesh vertices sit just above the greybox asphalt surface rather than floating above it.


### City junction right-of-way and pedestrian yielding
- Every generated city grid now authors 25 trigger-based conflict zones, each with a `TrafficJunctionController`. AI drivers entering a zone request permission; one vehicle is released at a time, configured lane priority is considered, and waiting-time aging prevents a low-priority approach from waiting forever.
- The junction controller tracks multi-collider overlap counts and releases permissions when a vehicle exits, is disabled, or the junction component is disabled. Existing signal stop-line checks remain a separate first stop condition, so red/yellow compliance is retained before the conflict zone.
- Generated sidewalk pedestrians use a simple proximity and closing-velocity check to pause when a moving vehicle approaches, then resume walking after a short clear interval. Their visual limbs are collider-free and a single capsule is used for detection.
- This is a procedural greybox traffic simulation foundation, not a complete traffic law model: no lane-specific turn rules, pedestrian signal phases, authored yield signs, measured city intersections or full navigation mesh are included. Validate collider placement, vehicle flow and pedestrian safety in Unity Play Mode.


- Pedestrian walker speed, vehicle-clear hold time, obstacle radius and ground-probe distance now normalize NaN/infinite/out-of-range runtime or Inspector values. Route start progress is clamped and each configure call clears any stale vehicle-yield timer.


- Pooled AI drivers now restore junction permission and clear steering/throttle/brake inputs on disable and before reconfiguration, preventing a recycled vehicle from inheriting a stale junction stop or reverse-recovery state.


### AI pedestrian hard-stop safety
- AI traffic forward scans now classify `PedestrianWalker` colliders separately from ordinary obstacles. If a pedestrian is in the projected forward vehicle path, the AI clears steering/throttle, applies full brake, and suppresses stuck/reverse recovery for that physics step.
- This check runs before lane-change/overtake logic. AI cars therefore do not treat a pedestrian as a vehicle to pass around. The existing pedestrian-side proximity check also pauses walkers when a moving car approaches.
- This is a conservative collision-avoidance layer, not a full pedestrian crossing simulator: pedestrian routes remain sidewalk segments, and crossing signal phases, crowd navigation, kerb ramps and measured crosswalk approach points still need authoring and Unity testing.


### Pedestrian zebra-crossing routes
- Every generated district-grid junction now receives two pedestrian route segments aligned to its zebra crossings: one crossing the north-south road and one crossing the east-west road.
- Each route has two sidewalk-side endpoints and a walking character that traverses the road rather than remaining only on parallel sidewalk loops. Crossing walkers reuse the same lightweight single-capsule collision body and limb animation.
- AI vehicles hard-stop when a crossing walker is detected in the forward sweep; pedestrians pause when a moving vehicle approaches nearby, allowing the vehicle to clear before continuing.
- This is a greybox crossing behaviour layer. It does not yet model pedestrian walk/stop signal heads, kerb ramps, crossing reservations, crowd groups or surveyed real-world crossing placements. Generated scene and Android performance still require Unity testing.


### Signal-controlled pedestrian crossing phases
- Generated traffic signal controllers now expose a stable junction-group and approach identifier (Northbound, Southbound, Eastbound, Westbound).
- Pedestrian crossing walkers bind to the matching vehicle approach signal for their junction. They wait while that vehicle approach is green or yellow and may enter the crossing only during its red phase.
- City scene generation now builds the traffic signal network before pedestrian crossing walkers, so the walkers can resolve their matching signal at authoring time.
- The existing approaching-vehicle proximity hold remains active as a second safety check while crossing.
- This is a basic phase interlock, not a dedicated pedestrian signal head or full four-phase traffic controller. The crossing waits on the road-axis red phase; no independent pedestrian clearance interval, countdown, accessibility beeper or turn-conflict model is implemented yet. Unity timing/scene behaviour remains unverified.

- Crossing walkers now fail closed: if the matching signal controller cannot be resolved, they remain stopped rather than entering an uncontrolled crossing. Ordinary sidewalk walkers are not signal-gated.
- Emergency-priority activation blocks pedestrian entry for the entire junction group, even if the particular vehicle approach signal used by the walker would otherwise report red.


### Pedestrian crossing reservation and vehicle red hold
- A crossing walker acquires a junction-wide pedestrian reservation only when its matched vehicle approach is red and no emergency priority is active.
- While any walker owns a reservation, every vehicle approach in that junction group reports red. This prevents the timed vehicle phase turning green while a pedestrian is still traversing the road.
- The walker releases its reservation after reaching the opposite sidewalk endpoint and also releases it when disabled. Multiple walkers are tracked independently; normal signal phases resume only after the last reservation clears.
- Emergency priority cannot override an active pedestrian reservation; it must wait for the crossing to clear. This is a source-level interlock and still needs Unity Play Mode timing, multi-walker, and emergency dispatch testing.

- Emergency-priority requests are rejected while a pedestrian reservation is active (rather than merely being visually masked by the red state). A walker also releases any previous reservation before it is reconfigured, preventing stale ownership when pooled/reused.


### Pedestrian runtime query budget
- Pedestrian vehicle-approach checks are sampled on a bounded 0.16-second interval instead of running OverlapSphereNonAlloc every rendered frame; the last approach result is cached and the existing clear-hold timer remains active.
- Ground alignment raycasts are sampled every 0.28 seconds instead of every movement frame.
- Per-walker randomized initial timer offsets stagger scans so all generated pedestrians do not issue physics queries on the same frame. Both intervals are finite/range-clamped in OnValidate and Awake.
- These are query-frequency reductions, not a measured FPS claim. Actual CPU/GPU impact, pedestrian density and collision behaviour require Unity profiling on target Android hardware.


### AI traffic physics-buffer overflow safety
- Forward vehicle scans use the preallocated 12-hit buffer. If it saturates, the AI applies a conservative hard stop instead of allocating a SphereCastAll result array or guessing which obstacle was omitted.
- Rear safety scans also fail closed when their 12-hit buffer saturates, preventing reverse recovery into an unclassified occupied area.
- This reduces allocation spikes in dense traffic at the cost of temporary cautious stops in unusually crowded scenes. Unity profiling and traffic-density tuning are still required.


### Ambient traffic spawn spacing and overflow safety
- Traffic spawn clearance now checks active AI vehicles even though pooled cars are parented under the spawner object; previously the parent-child filter could skip those cars and allow overlapping spawn positions.
- The 24-collider `OverlapSphereNonAlloc` buffer now fails closed when saturated, because the truncated result cannot prove a spawn slot is clear.
- Automated source tests cover parented active-car detection and saturated-buffer rejection. Scene density, actual overlap geometry and Android performance still need Unity Play Mode profiling.

- Side-lane and forward-diagonal merge corridor scans also fail closed on a saturated 12-hit buffer by reporting zero clearance; the AI will not merge into an incompletely classified lane. No `SphereCastAll` fallback remains in these AI traffic scans.

- Pedestrian vehicle-awareness overlap scans also stop and wait if their fixed collider buffer saturates; an incomplete vehicle list is never treated as proof that the crossing is clear.

- Ambient traffic route-length calculation now rejects null waypoint references and non-finite coordinates/segment totals before spawn capacity or spawn poses are calculated; malformed route geometry results in no traffic spawn rather than NaN positions.


## Sahiwal Railway Road flagship car-decoration shop

The Sahiwal scene builder now adds a dedicated large **MAKKAH AUTO** decoration centre on the Railway Road in-game corridor. It is separate from the generic roadside shops and has a showroom frontage, customer negotiation counter, accessory display walls and a fitting bay. Five fictionalized procedural NPC roles are included: the bearded older owner, his young adult son, a slightly heavier shop worker, and two fitters named Hamza (slim) and Ahmar (average build).

The interaction prototype lets the player choose decoration packages (lights, seat covers/mats, Android HD panel, ambient lighting, exterior trim or a combined package), negotiate the quote through up to three offers, accept the final rate, pay from player cash and start a timed fitting job. The price list is game-balance placeholder data, not a verified real-world Makkah Auto rate card. The NPCs are static greybox figures, not rigged or animated. The generated shop must be regenerated in Unity; Unity compile, Play Mode, collision/proximity and Android touch verification remain outstanding. The actual shop's public listings confirm a Railway Road Sahiwal presence, but do not independently verify staff identities or appearances.


### Makkah Auto fitting completion and installed car cosmetics

The Makkah Auto runtime now binds a fitting order to the nearby player vehicle and refuses to start a paid job when no car is in the fitting area. When the timer completes, it adds package-specific visual parts to that car (LED accents, seat-cover accents, an infotainment display, cabin ambient strips or a sport spoiler), stores the installed package per selected garage vehicle, and restores the visual parts when the same vehicle returns. Completed jobs are also written to the existing bounded ShopPurchaseLedger; the shop panel shows the latest Makkah Auto bill. These are prototype generic attachment positions, not model-specific fitted meshes. Verify alignment/collision and save restoration in Unity before treating them as production-ready.


Paid Makkah Auto fitting orders now store the selected package, target vehicle ID, agreed bill and UTC completion deadline in PlayerPrefs. A pending job resumes after an app restart; if its deadline has passed, completion records the installed package and receipt, and the next time that vehicle enters the shop the saved visual decoration is restored. This protects the paid order from being silently lost on app closure. PlayerPrefs is local-device persistence, not cloud account sync.


### Makkah Auto staff, fitting and billing interactions

The Sahiwal Railway Road flagship decoration shop now exposes separate rate-negotiation actions for the owner and the owner's son, followed by a paid fitting action. Hamza and Ahmar receive a lightweight procedural arm-work animation while the fitting timer is active; their arms return to rest when the job completes. Paid fitting jobs persist their selected package, vehicle identifier, agreed amount and UTC completion deadline so an app restart does not silently discard the order. Invalid/corrupt saved deadlines are cleared safely. Completed packages are stored per vehicle and re-applied when that vehicle returns to the shop. The bill counter is filtered to Makkah Auto receipts rather than the global roadside-shop ledger. Staff are fictionalized greybox NPCs based on requested gameplay roles, not verified depictions of real shop employees. Animation, trigger behaviour, vehicle-specific visual fit and Android performance still require Unity Play Mode and device testing.


### Makkah Auto workshop equipment and staff service batch
- Added a procedural mechanic workbench, lower cabinet, tool trolley/drawers, hydraulic floor jack, tyre rack, inspection lamp, Android demo panel, seat-cover sample stand, wheel guide and parts shelves to the Sahiwal Railway Road flagship shop.
- Added customer-facing shop-worker parts information and Hamza/Ahmar role/status dialogue controls.
- Bargaining now recalculates the displayed offer immediately after each negotiation action, avoiding a one-frame stale quote message.
- Equipment and dialogue are source-level procedural content; Unity rendering, collision, mobile layout and gameplay still require editor/device validation.


### Makkah Auto trigger reliability
- The shop tracks each entering player/vehicle collider independently. The customer panel and nearby vehicle reference remain active until the last tracked actor collider exits, avoiding premature UI closure on multi-collider vehicles.
- The player wallet reference is cleared when the final tracked collider leaves the shop zone.


### Makkah Auto fitting-bay parking and mobile panel
- Payment and fitting can only begin when the player's car is physically inside the marked fitting-bay bounds; simply entering the showroom no longer qualifies.
- The shop panel now uses a height capped to the current screen and a scroll view so its job list and staff controls remain reachable on short landscape displays.
- Bay bounds are local to the procedural shop root and should be visually checked against the generated scene in Unity before release.


### Fitting-bay visual parking guides
- Added four yellow boundary markings, two wheel stops and a PARK CAR HERE sign around the measured fitting area so the player has a clear visual parking target.
- The runtime parking check uses matching local-space bounds; scene alignment still needs Unity verification.


### Confirmed Makkah Auto NPC names
- The owner NPC is named **Mirza Maqsood** (Dari wale uncle).
- His son NPC is named **Mahad**.
- Builder labels, bargaining buttons, and negotiation status messages use these user-confirmed game character names. These are game NPC representations, not claims about real people's appearance or conduct.


### Makkah Auto character ages and beard styling
- Mirza Maqsood is authored as a 50-year-old owner with a mature, slightly salt-and-pepper full Dari.
- Mahad is authored as the 22-year-old owner's son who also works at the shop.
- The additional shop worker is 25 years old and retains the slightly heavier body build.
- Hamza is a slim fitter with a normal, natural-looking Dari; Ahmar is an average-build fitter with a much denser, rugged dark "rocky-metal" beard style. Ahmar is 25 years old and Hamza is 28 years old. Their ages are included in generated NPC object labels for debugging/content checks.
- Character ages are included in generated NPC object labels for debugging/content checks. Beard geometry is currently procedural low-poly greybox styling, not realistic hair grooming or a photorealistic character asset. Regenerate the Sahiwal scene and inspect the models in Unity before release.


### Makkah Auto NPC-specific customer conversations
- Added separate interaction buttons and role-specific dialogue for all five shop NPCs: Mirza Maqsood explains the quote/receipt process, Mahad guides upgrade choices, the shop worker explains parts, Hamza covers wiring/light alignment, and Ahmar explains trim/panel/exterior finishing.
- Dialogue is surfaced in the existing customer status panel and does not grant discounts, stock, warranty claims or gameplay rewards by itself. Package prices and stock remain prototype game data.
- Source regression tests verify each role, response and interaction button. Unity UI layout, NPC proximity targeting and device interaction still require Play Mode validation.


### Makkah Auto fitter hand tools and animation initialization fix
- Hamza and Ahmar now receive a procedural spanner and screwdriver attached to their respective arm transforms. Tool objects are hidden while idle and shown only during an active fitting job.
- Fitter animation is attached only after both arms and both tool hierarchies have been created. This fixes the earlier Awake-order issue where the component could cache no arms because it was added before the arm objects existed.
- The animation restores arm rest rotations and hides both tools when the fitting job completes. Tool meshes remain low-poly greybox props; hand grip, wrist alignment and animation quality require Unity Play Mode review.


### Makkah Auto: proximity-based staff conversations
- Added `MakkahAutoNpcIdentity` to generated staff characters with stable role, display name and age.
- The shop tracks the player actor transform and selects the closest staff NPC within 3.5 metres.
- The panel offers a single conversation button for that nearest NPC; walking away removes the prompt. This replaces remote all-staff dialogue buttons.
- Source-level implementation only; Unity compilation and in-game proximity behaviour still require editor/device validation.


### Makkah Auto staff movement and player attention
- Added a lightweight procedural NPC behaviour to all five staff figures. Owner, son and shop worker make a short bounded side-to-side patrol with subtle idle/body/head motion; Hamza and Ahmar remain at the fitting bay with subtle idle motion so their tool-work animation remains in control of their arms.
- When the player approaches one NPC, that NPC turns toward the player and gives a small attentive head motion; other staff return to idle/rest attention.
- Movement is deliberately limited to a short 0.42 m patrol radius to keep the greybox characters near their assigned counters/work areas. Scene collision, foot-grounding and animation appearance need Unity Play Mode tuning.


### Makkah Auto Railway Road customer forecourt
- Added a separate customer waiting forecourt outside the shop interaction trigger, with three fictional customer NPCs (Ali, Bilal and Usman), visible WAITING nameplates, three greybox customer vehicles (sedan, hatchback and SUV), and marked parking bays.
- Customer display cars are static scenery and are not player-drivable, do not enter the player's fitting workflow, and do not create paid orders or rewards. A live customer-service queue, order negotiation, delivery and review gameplay are not implemented in this batch.
- The models are procedural primitive greybox placeholders. Scene placement, visual quality and Android performance still require Unity editor/Play Mode validation.


### Makkah Auto customer service gameplay prototype
- Added proximity-based customer desk UI for the three forecourt customers. The player must approach a customer to see the order panel.
- Each customer has a package request and starting quote; the player can accept the discussion, negotiate down in Rs 500 steps, accept the order, wait for a timed fitting state, and confirm delivery.
- Delivery increments a locally persisted customer-job count and reputation score. This prototype does not pay cash, debit player money, or install decoration onto the static display cars; customer quotes are gameplay dialogue values only, not actual shop income.
- Customer state and fitting timer are session-only; reputation and completed job count persist locally. Full save/restore of in-progress customer orders, actual customer-car decoration, audio/voice dialogue, and Unity runtime validation remain future work.


### Makkah Auto customer order persistence and decoration pass
- Customer order state, selected package, negotiated quote and UTC fitting deadline are now stored per customer in PlayerPrefs and restored when the scene reloads. Expired saved fitting timers restore directly to READY FOR DELIVERY; malformed timer values safely return the order to negotiation.
- Accepted jobs add visible package-specific greybox decoration parts to the corresponding static customer display car. These are visual prototypes, not production vehicle meshes.
- Delivery records local customer-service revenue, completed job count and reputation. This revenue is a separate Makkah Auto business statistic; it is not credited to the player's wallet/economy.
- Unity compile, Play Mode, visual placement and Android performance still require validation.


## Player-owned luxury home — Sahiwal

The starting hub receives a large player-owned estate with a two-storey mansion shell, private driveway, two-car garage frontage, walled compound, main gate, guard house, landscaped garden, fountain and swimming pool. A nearby interaction zone provides a home panel, persistent visit count and locally saved gate state. This is currently procedural greybox architecture and simple local interaction UI; furnished interiors, enterable rooms, animated gate mechanics, save-slot/cloud sync and Unity/device validation remain future work.


### Luxury home interior greybox

The Sahiwal player estate now authors open-shell ground and upper floor layouts instead of a single solid building block. Ground floor props include a lounge, TV wall, dining area and kitchen counters/island; upper floor props include a master bed/wardrobe, gaming desk, gym equipment and bathroom fixtures. The home interaction panel exposes a room directory and restores the saved main-gate state. These are procedural greybox props and room labels, not finished furnished interiors or a tested enterable first-person house; Unity scene generation, collision/navigation and device review remain outstanding.


### Mansion circulation and collision pass

The Sahiwal mansion greybox now includes a 14-step grand staircase with side balusters, handrails and an upper landing. Matching openings are left in the ground-floor ceiling and upper-floor slab so the stairwell is not capped by solid geometry. Interior partition walls are segmented around broad doorway gaps, and generated house primitives retain their colliders so floors, stairs, walls and furniture participate in physical collision. This is still a procedural greybox: stair slope, player capsule clearance, doorway widths, furniture obstruction and camera clipping must be checked in Unity Play Mode before calling the interior fully walkable.


The main estate gate is now a runtime-controlled sliding panel. Its saved open/closed state is restored when the home scene loads, and the panel moves smoothly to its target position when the player uses the home interaction UI. The gate is still a single greybox panel rather than a detailed two-leaf gate with motor/audio/obstruction sensing.


### Player estate car collection and perimeter security

The Sahiwal player estate now has four private display parking pads. PakistanPlayerHomeGarage reads the existing 90-car GarageCatalog and GarageSelection ownership flags, creates up to four procedural static vehicle display models for owned vehicles, reports the owned-car count, and lets the player cycle the selected garage vehicle through owned entries. The display can be refreshed after ownership changes. This uses the existing local garage ownership save keys; it does not create a separate duplicate ownership database or spawn four drivable cars.

The estate also has four slowly sweeping CCTV housings, an internal perimeter detection trigger, and a persistent arm/disarm control. When armed, non-player colliders entering the secured compound latch an alarm state and flash the red beacon until the player disarms the system. The armed state is stored locally. This is a first-pass local gameplay alarm, not a networked surveillance recording service, guard AI, audio siren, or theft/police dispatch simulation. The detection trigger and four display vehicles require Unity Play Mode validation for trigger filtering, player collision, layout clearance, and Android rendering cost.

The car collection opens as an exclusive, responsive panel from the home interaction menu, avoiding overlap with the home controls on smaller phone screens. The four display models are static showroom representations; selecting a car changes the existing garage selection and does not instantiate four separate drivable player vehicles.

The perimeter alarm explicitly ignores colliders belonging to the estate hierarchy (including its own static showroom vehicles and props), and the home interaction tracks all player colliders so one wheel/body collider exiting does not prematurely close the menu. These trigger-filtering paths are covered by source regression tests; Unity trigger behavior still needs runtime validation.


### Luxury mansion access, pool, garage shutters and guard patrol

The Sahiwal player estate greybox now has a two-stop lift between ground and upper floors. Its cabin moves between the two floor heights, the sliding doors open on arrival, the selected floor is saved locally, and a player standing inside the cabin is parented to it during travel so they are carried with the lift. The lift interaction trigger spans both stops.

The poolside interaction starts a 30-second relaxation session and records completed sessions locally. The water surface has a subtle procedural ripple/bob. This is a pool activity interaction and visual effect, not a full swimming locomotion or underwater physics system.

The front facade has two ground-floor garage openings with upward-sliding shutters. Both shutters can be toggled together from the home menu; their open/closed states persist independently. The openings and shutter positions are procedural greybox geometry and need collision/clearance checks in Unity.

A trusted security guard NPC patrols a short route beside the gate house. The perimeter alarm explicitly whitelists the guard so the estate's own security staff do not trigger the intruder alarm. The guard is a simple procedural capsule-character patrol, not a full pathfinding, combat, visitor-checking, or dialogue AI.

All four systems have source regression tests. Unity Play Mode still needs to validate elevator player carry and collider behavior, garage shutter clearance, pool trigger/session timing, guard patrol and mobile frame cost.

Pool geometry was refined after source review: the basin bottom is lowered and the deck is now four perimeter strips, leaving the water surface visible rather than covering it with one solid deck slab.


### Mansion room lighting and guarded visitor decisions

Four warm point-light groups have been added for the lounge, kitchen, master suite and gaming/gym area. The home menu exposes a separate lifestyle panel to switch all room lights together; the selected state is stored locally. A simple visitor event is raised at the main gate on a 75-second gameplay interval while the home scene is active. The player can approve or deny the waiting visitor; approval opens the estate gate through the existing gate controller, while denial leaves it closed. Visitor decisions and basic home activity counts are saved locally. This is a lightweight gameplay placeholder: there are no named visitor NPCs, visitor vehicles, identity checks, pathfinding, or persistent online visitor schedules. Lighting intensity/performance and the menu layout need Unity Play Mode and Android checks.


### Interior room access and furniture interactions

Four sliding interior door panels now serve the lounge, kitchen, master suite and gaming/gym areas. Each door has a nearby player interaction, opens sideways, disables its blocking collider while open, and saves its state locally. Four furniture interaction zones have also been added for the lounge TV, gaming desk, gym equipment and master bed. Using one records a named home activity in the existing local activity counter. Visitor approval now receives the estate's gate controller explicitly rather than searching for it indirectly. These are gameplay interaction placeholders; there is no full TV media playback, playable PC game, gym animation set, sleep time-skip or visitor NPC/vehicle yet. Unity collision, door clearance, and mobile UI need runtime verification.


### Mansion visitor arrival gameplay pass

The timed visitor event now creates a visible greybox guest named Ahmed, a blue sedan, wheels and a nameplate outside the estate gate. Approval opens the explicitly configured gate and moves the visitor car into the compound; after arrival the visitor scene prop is cleared and the gate is commanded closed. Denial removes the waiting visitor and leaves the gate closed. The visitor is parented under the estate hierarchy so the perimeter alarm does not mistake the estate's own scripted visitor prop for an intruder. This remains a scripted single-guest prototype: no traffic-road approach, vehicle AI/pathfinding, dialogue, identity verification, collision-safe gate sensors or persistent visitor schedule. Verify movement, gate timing and collider interactions in Unity Play Mode.


### Mansion furniture activity visual feedback

The lounge TV and gaming monitor now receive short blue/green screen-glow pulses when used. The treadmill gets a subtle rocking motion during the workout activity, and the master mattress gives a slight rest/breathing pulse. These effects are time-limited and attached to the generated furniture objects; they are visual feedback only, not real media playback, a playable PC game, treadmill belt simulation or a character sleep animation. Verify light cost, material appearance and trigger positioning in Unity on the target Android device.


### Player mansion kitchen and bathroom interaction batch
- Added persistent proximity controls for the mansion fridge, cooker, microwave, kitchen sink, bathroom sink and shower.
- Each control displays its current ON/OFF state and saves changes locally with PlayerPrefs. Water controls toggle a visible blue flow effect; appliance controls toggle their status light/effect.
- Added cooker, microwave, kitchen sink, bathroom tap and shower-head greybox props.
- Fixed a furniture interaction scope bug: activity visual effects now run only after the matching USE button is pressed, not on every GUI frame.
- These are interactive greybox appliance/water effects, not simulated cooking, food inventory, realistic plumbing or character bathing animations. Unity Play Mode and Android device behavior remain unverified.


### Player mansion pool swimming and diving batch
- Pool trigger now switches the on-foot character into a dedicated swim movement mode and restores walking when the player exits. Multiple player colliders are tracked so one collider exiting does not prematurely cancel swimming.
- Swimming uses the existing mobile movement pad at reduced speed, adds surface buoyancy correction, and animates the existing procedural arm/leg rig with swim strokes.
- Added a DIVE/SURFACE control for a shallow underwater movement mode. Pool water ripple and the optional relaxation session remain.
- Added a 20-second underwater oxygen meter; oxygen drains while diving, automatically forces the player back to the surface at zero, and recharges while surfaced.
- This is a first-pass character-controller swimming implementation: no underwater camera/post-processing, splash particles, or tested swimming animation rig. Unity Play Mode and Android device verification are still required.
