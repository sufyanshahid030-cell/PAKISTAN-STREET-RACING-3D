# Garage and AI source systems

## Garage catalog
- 60 fictional vehicle entries with class labels, unlock-cost placeholders, and normalized acceleration/handling/top-speed ratings.
- 20 paint swatches.
- `GarageSelection` persists selected vehicle and paint indices with `PlayerPrefs`.
- Vehicle selection applies the catalog's acceleration and top-speed values to `ArcadeVehicleController`.
- `Configure(controller, renderers)` connects the garage to a spawned/preview vehicle. Assign only the renderers that should receive the body paint; wheels, glass and lights should be excluded.

## AI driving
`WaypointAIDriver` is a basic offline waypoint-following driver. Add it to an NPC vehicle that also has `ArcadeVehicleController`, then call `Configure(route, loopPath)` with an ordered array of scene waypoint transforms. This is an early steering prototype, not competitive racing AI or traffic avoidance.

## Important limitations
- The 60 catalog entries are data definitions, not 60 finished 3D car models. Licensed/real-world vehicle meshes, interiors, damage, sound and tuning still need assets and validation.
- Garage UI, unlock economy, save migration and preview scene integration remain to be built.
- AI currently follows a fixed waypoint route and does not yet avoid other vehicles or dynamic obstacles.
- Unity compilation and Android device testing have not been performed.


## Four-part vehicle tuning
- Engine, handling, brakes and suspension each have five persistent levels per vehicle.
- Suspension levels increase spring stiffness, damping and anti-roll response within guarded ranges.
- The garage HUD exposes a fourth suspension upgrade button in the generated prototype scene.
- Upgrade purchase uses the existing atomic profile transaction and is applied to the active vehicle.
- Real vehicle-specific suspension calibration and Unity driving validation remain pending.


## Per-vehicle paint profiles
- Each vehicle now saves its own selected paint swatch under a vehicle-ID-specific key; changing cars restores that car's previous color instead of applying one global paint choice to the whole garage.
- Existing profiles migrate their legacy selected paint to the currently selected vehicle only. Other vehicles begin with the default swatch until customized.
- Paint remains a cosmetic preview/body-renderer change and does not modify performance or purchase ownership.
- Regression coverage checks per-car save/load, legacy migration, and selection switching. Unity renderer appearance and save/reload behavior still require Play Mode/device verification.


## Per-vehicle wheel finish customization
- Added eight wheel/rim finish presets: silver, gunmetal, black, gold, bronze, white, blue and red.
- Each vehicle saves its rim finish independently by vehicle ID; selecting another vehicle restores its own saved finish.
- Procedural wheel-hub renderers receive the selected finish without creating per-frame materials.
- Garage prototype UI exposes a NEXT RIM FINISH control and current finish label.
- This is a procedural rim-color option, not a set of distinct licensed alloy-wheel mesh designs. Visual quality and persistence still require Unity Play Mode/device verification.


## Per-vehicle spoiler and registration plate
- Five procedural spoiler profiles: none, low lip, ducktail, GT wing and rally wing.
- Spoiler selection is stored independently for each vehicle and rebuilt on vehicle preview changes.
- Custom registration text is entered through the garage field, normalized to uppercase alphanumeric/space/hyphen and limited to eight characters.
- Front and rear TextMesh plate labels display the saved registration; each vehicle has its own plate profile.
- These are procedural placeholder meshes/text, not official provincial plate artwork or vehicle-specific aerodynamic kits. Unity visual, keyboard and Android on-screen keyboard tests remain outstanding.


## Window tint and underglow customization
- Six window tint presets: clear, smoke, midnight, blue, bronze and green. Tint is applied through renderer property blocks to the generated glass parts.
- Six underglow presets: off, blue, cyan, purple, red and green. Four emissive strips are generated under the chassis and share one material.
- Both selections persist independently per vehicle and restore when switching cars.
- These are lightweight procedural effects, not dynamic light sources or provincial tint-compliance simulation. Android GPU cost and glass transparency appearance need Unity/device validation.


## Window tint and underglow customization
- Six window tint presets: clear, smoke, midnight, blue, bronze and green. Tint is applied through renderer property blocks to generated glass parts.
- Six underglow presets: off, blue, cyan, purple, red and green. Four emissive strips are generated under the chassis and share one material.
- Both selections persist independently per vehicle and restore when switching cars.
- These are lightweight procedural effects, not dynamic light sources or provincial tint-compliance simulation. Android GPU cost and glass transparency appearance need Unity/device validation.

## Mobile garage layout
- Garage customization controls are placed in a vertically scrollable viewport so the expanded list can be reached on shorter landscape displays.
- Scroll viewport and content are generated in the prototype scene. Actual touch scrolling, keyboard overlap and safe-area behavior still require Android device verification.


## Exhaust, body kits and animated neon
- Five exhaust profiles per vehicle: stock, single, dual, quad and angled sport tips. Exhaust meshes are generated as lightweight collider-free preview parts.
- Five body-kit profiles per vehicle: stock, street lip, widebody, track and rally. Higher profiles add front/rear aero pieces, side extensions and skid plates.
- Exhaust and body-kit choices are saved under separate vehicle-ID keys and restored when switching cars.
- Underglow strips now animate a restrained emissive pulse using shared material plus renderer property blocks; no extra point lights are spawned.
- These are procedural preview parts, not model-specific aerodynamic kits or exhaust simulation. Verify clipping, mesh proportions, shader emission and Android GPU cost in Unity before release.


## Interior customization and cabin detail
- Procedural cabin now includes a dashboard, instrument cluster, centre display, steering column/wheel, gear lever/knob, front/rear seat cushions, backrests and headrests.
- Five per-vehicle interior themes: black, tan, red sport, blue sport and cream.
- Five per-vehicle ambient cabin-light colors: blue, cyan, purple, red and amber, applied through emissive material property blocks.
- Switching vehicles restores each vehicle's interior and cabin-light profile. Exhaust and body-kit profiles are also now explicitly reapplied by the main selection refresh path.
- Cabin pieces are lightweight preview geometry, not detailed rigged interiors; inspect visibility through glass, seat layout, steering-wheel orientation and shader/performance in Unity on target Android hardware.

 
## Hinged vehicle panels and entry/exit integration
- Added a procedural vehicle access-panel controller with four hinged doors, a bonnet, boot lid and four sliding window panes.
- Door, bonnet and boot panels interpolate smoothly toward open/closed rotations; window panes slide down/up through a lightweight local-position animation.
- The existing on-foot transition opens the selected side door before switching to the walkable character, then closes all doors when the player re-enters the vehicle.
- Generated panel colliders are removed to avoid adding unintended collision blockers to the driving body. The controller is auto-added to the player vehicle if no component is assigned.
- These are generic prototype panel meshes aligned to the shared procedural-car envelope; they are not yet fitted to each individual vehicle silhouette, and no hand/door-handle rig animation is claimed. Verify panel alignment, window transparency, entry clearance and mobile performance in Unity/Android.

 
## Windshield wipers and rain response
- Every vehicle now auto-adds a lightweight windshield-wiper controller alongside its existing lighting system.
- Two procedural front wiper arms sweep continuously while enabled; manual ON/OFF and AUTO mode controls are available in the vehicle HUD.
- AUTO mode follows the shared weather preset and activates during rain, then stops in clear or dense-fog presets.
- Wiper blades are collider-free. This is a generic two-blade front-windscreen prototype; rear wipers, model-specific blade geometry, washer-fluid spray and audio are not implemented yet. Verify blade placement against each vehicle windshield and mobile HUD layout in Unity/Android.

 
## Adjustable and folding side mirrors
- Every drivable vehicle auto-adds a procedural left/right side-mirror assembly.
- Both mirror housings animate between normal and folded positions; the driver can adjust horizontal and vertical mirror aim with bounded controls and reset the aim.
- Mirror supports, housings and glass use collider-free procedural meshes; the controls are player-only.
- This pass provides physical mirror housings and aim adjustment, not a live rendered rear-camera reflection or per-vehicle authored mirror geometry. Verify positioning, folding clearance and HUD placement in Unity/Android.

 
## Animated cockpit and live instrument readout
- The procedural steering wheel now follows the actual vehicle steering input with smoothed rotation.
- The gear lever shifts its visible position with the active transmission gear.
- A small in-cabin digital readout updates vehicle speed, selected gear and engine RPM while the car is driven.
- The steering input is exposed read-only for visual systems; vehicle physics and player input ownership are unchanged.
- This remains lightweight shared prototype geometry. It is not a model-specific instrument cluster, a fully legible first-person HUD on every camera, or a replacement for the external mobile HUD. Validate cockpit visibility, text orientation and scale on each vehicle in Unity/Android.

 
## Live cockpit dashboard and warning indicators
- The cockpit display updates speed, selected gear, engine RPM, fuel percentage, battery percentage and engine state from the active vehicle systems.
- Left/right turn-signal state is reflected on the display; low-fuel, low-battery and electrical-system warnings switch the display to a warning color.
- Fixed the previous cockpit update path so steering-wheel animation, gear-lever movement and dashboard telemetry are evaluated even when the vehicle has no underglow parts.
- These are shared prototype TextMesh instruments, not a fully authored per-car gauge cluster. Text legibility, camera visibility and all warning states require Unity and Android visual verification.

- Follow-up cockpit gauge pass: live RPM, fuel and battery bar gauges now fill from the vehicle telemetry; high RPM and active warnings use distinct display colors. Left/right indicators and hazard telltales blink in sync on the dashboard.
- Corrected a stale wiper regression assertion: the implementation uses an explicit zero-angle branch when wipers are off, so the test now checks that actual behavior instead of an outdated conditional expression.


## Engine temperature gauge and warning telltales
- The instrument cluster now reads the live engine temperature, coolant condition and oil condition from the vehicle maintenance controller.
- Temperature is shown numerically in Celsius and as a segmented gauge; near-limit temperature uses amber and overheating uses red.
- Warning telltales cover overheating, low engine oil, low coolant, electrical faults and low fuel. The dashboard shows a normal-systems state when no warning is active.
- This is a shared procedural TextMesh cluster. Actual readability, placement, warning timing and behavior during driving need Unity Play Mode and Android device verification.


## Physical animated instrument cluster
- Added separate speedometer, tachometer and engine-temperature dial faces with tick marks, center hubs and pivoted needles.
- Speed needle follows live vehicle speed (0–240 km/h); tachometer follows live engine RPM relative to redline; temperature needle follows the engine temperature range.
- Dial geometry is sized to fit the generated dashboard cluster and needle meshes have no physics colliders.
- The dials are procedural generic geometry, not model-specific OEM clusters. Unity scene visibility, camera angle, needle direction and Android rendering still require in-editor and device verification.


## Physical dashboard warning lamps
- Added five physical instrument-cluster telltale lamps for engine temperature, oil condition, battery, fuel and electrical-system faults.
- Each lamp follows the live vehicle subsystem state; inactive lamps stay dim and active warnings turn red.
- Corrected the Python test quoting issue that had caused the previous instrument-cluster CI run to fail during py_compile.
- Lamp appearance and visibility still need Unity Play Mode and Android device validation.


## Odometer and trip meter
- Added a per-vehicle runtime odometer and resettable trip-distance counter using planar Rigidbody movement.
- Invalid values and implausible position jumps (scene teleports/respawns) are ignored instead of inflating mileage.
- Cockpit gauge display shows total kilometres and current trip kilometres.
- Mileage persistence across app restarts is not yet implemented; Unity and Android behaviour still need runtime verification.


## Persistent odometer and trip computer
- Total odometer and trip distance are now stored separately for each selected garage vehicle using stable catalog vehicle IDs, rather than a shared player-wide counter.
- Distance profiles load when the garage vehicle changes and save in 0.25 km batches, on application pause, and on quit; trip reset immediately saves the cleared trip value.
- A compact in-drive trip computer displays ODO and TRIP values and exposes a RESET TRIP touch button without requiring the player to visit a workshop.
- Persistence uses local PlayerPrefs on the device; cloud sync and cross-device transfer are not included. Verify save timing, HUD safe-area placement and touch targets in Unity/Android.


## Unified vehicle odometer and maintenance wear
- The physics-based per-vehicle odometer is now the single distance source for the cockpit and engine-maintenance wear calculations; the previous independent speed-times-deltaTime counter is no longer accumulated.
- Existing maintenance odometer values migrate into the new per-vehicle mileage key when no new key exists, preserving older saved mileage.
- Vehicle switches establish a fresh distance baseline so switching cars does not apply another vehicle's accumulated mileage as oil wear.
- Oil wear continues to use travelled kilometres and retains the existing save cadence. Runtime lifecycle, vehicle switching and oil-wear behaviour still need Unity/Android verification.


## Workshop full-service coverage and trip-computer layout
- Full vehicle service is now enabled when coolant/cooling is the only outstanding maintenance fault, matching the total quote and the controller's full-service transaction.
- The trip computer has moved to the upper-right HUD area to reduce overlap with the roadside/emergency service panel, which occupies the right-middle area.
- Touch target and safe-area placement remain subject to Android device testing.


## Complete workshop service receipts
- Every paid workshop action now writes a bounded local receipt after the service succeeds: body repair, tyres, oil, radiator/coolant, battery jump-start, lighting/fuse repair, alternator/wiring repair, battery replacement and full service.
- Receipts capture workshop name, selected vehicle ID, service category, exact charged amount and local timestamp through the existing 40-entry service ledger.
- Failed, unavailable or unpaid service attempts do not create receipts. This ledger remains local PlayerPrefs data and is not cloud-synchronised.


## On-foot parked-car maintenance and service history
- When the player exits a vehicle near a workshop, parked-car service now offers body repair, tyre replacement, engine oil change, radiator/coolant service and a complete full-service quote covering all four systems.
- Oil and coolant actions use target-specific workshop methods, so the parked vehicle is serviced rather than relying on the workshop's currently-triggered vehicle reference.
- Both driving and on-foot service panels show the three newest receipts, including workshop name, vehicle ID, service type, amount and timestamp.


## On-foot electrical and lighting workshop services
- Parked vehicles can now receive battery replacement, jump-start, alternator/wiring repair, and lighting/fuse repair while the player is on foot.
- The on-foot panel displays battery, alternator and wiring condition plus lighting fault status. Each action uses the parked vehicle as its explicit target and writes a service receipt only after success.


## Vehicle breakdown and roadside towing
- Player vehicles receive a roadside recovery controller automatically alongside the driving and condition systems.
- Breakdown detection reports empty fuel, stalled engine, critically low battery, punctured tyre, critical body damage and severe overheating.
- When the player is on foot near the stopped vehicle, the service HUD exposes a paid tow-truck request (default Rs 2,500).
- Recovery is deliberately locked until a scene author assigns a safe recovery-point Transform with `ConfigureRecoveryPoint` or the serialized field. The system does not invent a destination or teleport to an arbitrary location.
- A successful request charges once, clears vehicle inputs and rigidbody velocity, then moves the vehicle to the configured anchor. It does not silently repair the underlying fault; the player must refuel or service the vehicle before driving again.
- Important integration gate: generated city scenes do not yet author and assign recovery anchors automatically. Until each scene has a validated safe anchor, the HUD reports that no safe tow destination is configured and the request remains disabled. Unity Play Mode and Android testing are still required.

- The shared city builder now creates three marked roadside recovery bays per generated city (27 across nine generated city scenes). Each bay is represented by a `VehicleRecoveryPoint` marker and the vehicle selects the nearest active marker marked safe for vehicle placement.
- This removes the manual per-vehicle anchor assignment requirement for newly generated city scenes. Existing saved scenes must be regenerated with the Unity editor builder to receive the new bays. Bay placement is procedural and still requires visual/collision review in Unity before release.

- Each generated recovery bay includes a procedural roadside-assistance truck with cab, windscreen, chassis, flatbed, wheel-lift beam, winch mast/arm, cable, hook, wheels and alternating amber warning beacons. Beacon updates use a shared `MaterialPropertyBlock`.
- Paid recovery now triggers a local winch loading/unloading animation at the nearest safe authored bay: the disabled vehicle is frozen, moved smoothly to the truck deck anchor, then unloaded beside the truck; its prior Rigidbody kinematic state and vehicle-controller enabled state are restored. This is a recovery-bay loading sequence, not a tow truck driving across the road network. There is no physical cable joint or road-following tow-truck dispatch yet.


### Tow recovery safety gate
- A recovery request verifies that the selected safe bay contains an available winch and configured loading deck before deducting the recovery fee.
- If the winch is missing or already busy, the request fails without charging the player.
- Winch shutdown restores the vehicle Rigidbody kinematic state and vehicle-controller enabled state, preventing a frozen player car after scene unload or component shutdown.
- Current limitation remains: recovery relocates the disabled vehicle to the nearest authored safe bay before the local winch animation. The tow truck does not yet drive to the breakdown over the road graph; this is not represented as a completed road-dispatch feature.


### Connected-road tow route planning foundation
- Added a reusable shortest-path planner that consumes the same scene-authored AmbulanceRoadLink graph used by emergency response.
- It validates graph size, requires both endpoints to snap within 45 metres of authored road nodes, and computes a shortest connected path using graph edge lengths.
- Disconnected or missing road networks return unavailable; no straight-line shortcut or fabricated route is used.
- This is the route-planning foundation only. The tow truck is not yet dispatched/moved along this path; runtime truck movement, traffic/signal compliance and pickup/return integration remain pending.


### Road-following tow truck dispatch
- Each generated recovery-bay tow truck now has a dispatch controller.
- Recovery validates a connected road-graph route from the truck's bay to the stranded vehicle before charging the player; it no longer teleports the disabled vehicle to the bay.
- The truck follows graph waypoints, stops for detected traffic vehicles and waits at red/yellow signals rather than taking an emergency signal override.
- On arrival it runs the configured winch sequence, waits for the winch to finish, then calculates and follows a connected return route to its bay.
- If the road graph is absent, disconnected, or endpoints are more than 45m from authored nodes, dispatch is rejected without charging.
- The winch now parents the disabled vehicle to the flatbed anchor and keeps its Rigidbody kinematic and driving controller disabled during the return trip. At the recovery bay it unloads the vehicle and restores the previous physics/controller states. This is a scripted secure-load animation, not a physical cable or wheel-lift simulation.
- Scene road graphs must be authored and assigned in each generated city. The current city builder does not automatically generate a complete GIS road graph.


### Tow recovery mobile progress and failure safety
- The on-foot service panel now stays visible for an active, completed or failed tow recovery and shows the live dispatch stage plus a 0–100% progress indicator.
- Dispatch progress follows the outbound road route, winch loading, return route and final unload; completion is only reported after the winch confirms the vehicle has been unloaded and restored.
- If the return road graph temporarily becomes unavailable after pickup, the tow truck keeps the vehicle secured on the flatbed and retries the connected return route every two seconds. It does not drop or teleport the secured vehicle.
- If a dispatch fails before successful delivery, the recovery controller refunds the paid recovery fee once and reports the failure so the player can retry after the road/access issue is resolved.
- This is still dependent on manually authored connected road graphs and Unity scene generation. Route motion, mobile HUD layout, refund behaviour and the full load/return/unload lifecycle require Unity Play Mode and Android device verification.

 
## In-car music library and HD LED media screen
- Every generated player car interior now has a dashboard-mounted LED infotainment screen backed by a Unity RenderTexture and VideoPlayer.
- The in-car media panel can open Android's system document picker for user-selected audio and video files. The Android helper copies the selected document into the app's private external media directory; the game does not scan the phone's storage or request broad storage permission.
- Audio uses UnityWebRequestMultimedia/AudioSource; video uses VideoPlayer with skip-on-drop enabled and a 1280×720 render target. Audio/video selection paths are stored locally so the player can replay the selected files.
- The panel provides add song, play/pause, stop audio, add video, screen on/off and stop video controls.
- Supported codecs depend on Unity's Android media backends and the device decoder. MP3/WAV/OGG and MP4/H.264/AAC are sensible test targets, not guaranteed for every Android device/file. 1280×720 is a target render texture, not a guarantee that every source plays at native HD.
- Video decode smoothness, audio codec compatibility, frame pacing, texture memory and Android native-picker lifecycle must be validated on real Unity Android builds. The Android plugin and generated car scene need a full Unity rebuild before the feature appears in game.

- The Android document picker now supports selecting multiple audio files in one operation. The in-car audio panel keeps a local playlist, remembers the selected track, and provides previous/next controls; video selection remains single-file to avoid large multi-video copies and excess memory use.
- Playlist entries are copied into app-private storage and persisted as paths. The game does not recursively scan the phone's music/video folders.


## In-car playlist reliability
- Multi-selected audio tracks are saved as an ordered playlist; natural track completion advances to the next song, while a single-track playlist stops at the end.
- Pause and explicit stop are tracked separately so a paused or manually stopped track is not mistaken for a completed track and auto-advanced.
- The cockpit media panel can remove the current playlist entry; clearing/removing the final entry deletes saved playlist preferences.
- Playback decoding, track-end timing, picker lifecycle and UI layout still require Unity Android device testing across supported file formats.


## AI route turn indicators
- AI drivers with a `VehicleLightingController` inspect the active and following route waypoint, calculate the signed turn angle, and activate left/right indicators before the junction.
- Indicator lead distance scales with speed (minimum 28 m or 3.5 seconds of travel), and the route waypoint latch prevents restarting the flash timer every physics tick.
- Straight route segments do not activate a turn signal; indicators reset when the route/race is reconfigured. The lighting controller retains its turn-angle, travel-distance and timeout auto-cancel behavior.
- This applies to AI vehicles carrying the lighting component; ambient traffic templates currently omit player lighting components for performance, so their visual indicator coverage is not yet complete. Verify signal placement and timing in Unity Play Mode.

 
## Petrol pump purchase interaction
- Petrol stations now show an in-world refuelling panel when a player vehicle enters the pump trigger.
- The panel displays live fuel litres, wallet cash, per-litre price and quote buttons for 5 L, 10 L or filling the tank.
- Refuelling still requires the vehicle to be stopped and uses the existing wallet spend transaction before fuel is added.
- Multi-collider vehicle bodies remain detected until the final collider exits the station trigger.
- The UI and trigger behavior are source-validated only; verify mobile touch layout, trigger geometry and wallet component placement in Unity Play Mode and on Android.


## Garage vehicle resale
- Garage supports selling a purchased vehicle for 50% of its catalogue unlock price.
- Sale clears ownership and credits cash through one PlayerProgression save transaction; the garage switches to another owned vehicle first.
- Free starter vehicles cannot be sold and the final owned vehicle cannot be sold.
- Cosmetic presets and upgrades remain keyed to the vehicle ID if repurchased; upgrade resale value is excluded.
- Verify UI layout and runtime transactions in Unity Play Mode.


## Career event progress and records
- The career HUD now shows total event progress, passed and remaining events, attempt count for the current event, and the best completed time.
- Career history exposes total and successful attempts per event while retaining its bounded 20-entry local history.
- Failed events remain retryable and do not advance career unlock progression; career rewards are paid only by the successful event completion path.
- This is source-level progress/history UI; validate race flow and screen layout in Unity Play Mode.


## Career rival difficulty scaling
- Career chapters apply a controlled rival pace multiplier: chapter 1 begins at 0.915x and chapter 8 reaches 1.16x, within the AI driver's supported 0.75–1.25 range.
- The active career event applies its multiplier to registered rival drivers; failure, completion, cancellation, and teardown restore standard 1.0x pace.
- Career HUD shows the active rival multiplier alongside attempts and personal-best time. Actual balance must be tuned in Unity Play Mode across vehicle classes and routes.


## Race standings and overtake feedback
- Race result screen lists up to eight entrants ordered by live race rank, including final time for finishers and lap/checkpoint progress for unfinished rivals.
- Position HUD detects rank changes and briefly announces an overtake or lost position.
- Standings use registered race entrants only; ambient traffic is not included. Verify text fit and sorting in Unity with different entrant counts.


## Race grid, countdown and finish presentation
- The prototype race now holds the player vehicle at its configured grid transform throughout the countdown, clears throttle/steering input, and zeroes rigidbody velocity before releasing the grid at GO.
- A race presentation component displays a large 3-2-1-GO overlay, plays procedural countdown tones and a finish sting, and emits a short celebratory particle burst when the player finishes.
- The system uses generated audio/particles rather than licensed sound or art. Verify mobile UI safe areas, physics release, audio mixing, and particle performance in Unity on device.

- The prototype boulevard now has a non-colliding three-lamp start gantry (red/amber/green) and a black-and-white chequered finish arch; countdown presentation controls the lamp sequence.

- Player vehicle engine audio now adds a controlled procedural rev pulse during the starting countdown and returns to normal load response at GO or when the presentation component is destroyed.


## Career and championship entry economy
- Each career event charges a displayed entry fee calculated as 10% of its listed prize, clamped to Rs 100–2,500. Winning still awards the full catalog prize and reputation; the HUD also shows the net cash difference after entry fee. A failed career attempt keeps the entry fee as the race cost.
- Championship events charge a default Rs 300 entry fee before the race starts. The series completion reward remains a separate idempotent claim. Entry fees are local profile-wallet transactions; unlimited-money test mode keeps the displayed wallet at its configured unlimited value.
- These are gameplay economy values, not real-money purchases. Validate wallet edge cases and HUD layout in Unity before release.

- Championship race results now grant a separate idempotent podium bonus per event: Rs 500/300/150 and 20/12/6 reputation for first/second/third. The unique claim ID includes championship series, run number and event index to prevent duplicate payout after reload/retry.


- Championship rivals now scale from 0.92x to 1.16x across the five-event series. The active multiplier is shown on the HUD and restored to 1.0x when the event ends or the HUD is disabled.

## Daily and weekly challenges, player stats and local leaderboard
- The prototype race now attaches a local challenge manager to the race session and displays daily/weekly progress on the HUD.
- Daily goals: finish one race, earn two podiums, and win one race. Weekly goals: finish five races, earn three podiums, and win three races. Rewards are Rs 200/400/600 daily and Rs 1,000/1,500/2,000 weekly, with reputation bonuses shown by the challenge system's reward calls.
- Challenge periods use the device-independent UTC calendar date and ISO-style Monday week key. Progress and claimed markers are stored locally in PlayerPrefs; there is no server validation or cross-device synchronization.
- Player profile statistics track total completed races, wins, podiums, top-five finishes, personal-best race time and win streaks. A local top-10 leaderboard sorts recorded player race times; it is not an online or multiplayer leaderboard.
- Challenge rewards use PlayerProgression's unique reward IDs so replaying or reopening the same period cannot intentionally pay the same challenge twice. The local records currently count completed races in the prototype race session only; other modes are not yet connected. Verify rollover, reward persistence and mobile HUD placement in Unity Play Mode and on Android.


## Player profile rank and trophy room
- The local profile board now derives a Rookie/Rising/Pro/Elite/Legend level from completed race activity and displays current/best win streaks.
- Six locally persisted trophies cover first race, first win, ten podiums, 25 races, ten wins and a sub-90-second personal best. Each trophy grants a one-time in-game cash/reputation reward through unique claim IDs.
- Bonus reward claims no longer increment the actual race-win counter; only race-result logic records wins. Trophy progress is tied to completed prototype races and local PlayerPrefs, not cloud accounts or online competition.
- Trophy unlock persistence, reward idempotency and the longer mobile board layout still need Unity Play Mode and Android device validation.


## Procedural car exterior detail pass
- Procedural catalog cars now include mirror mounts and indicator lenses, front fender indicators, inner LED-style headlamp strips and rear reflectors.
- Each wheel now has a ventilated brake-disc visual, sport/non-sport caliper finish and outward-facing alloy hub detail.
- Added parts are visual-only and are created through the existing collider-stripping helper; they do not alter the vehicle physics colliders or handling.
- These are improved procedural greybox visuals, not final authored photorealistic car assets. Review wheel alignment, transparency, lighting and mobile draw-call cost in Unity before release.


## City district wayfinding signs
- All nine generated city scenes now receive four district wayfinding sign assemblies during the existing visual-detail build pass.
- Sign labels are sourced directly from each city's configured district array; no new settlement or road names are invented.
- Each sign includes metal supports, a dark regional sign panel, trim and centered TextMesh lettering. Sign meshes are collider-free and marked static.
- These signs are procedural greybox assets. Orientation, text legibility, placement clearance and Urdu/local road-name data still require review in Unity before release.


## Sahiwal Railway Road Makkah Auto scene integration
- The Sahiwal city scene generator now invokes the Makkah Auto flagship showroom builder only for the Sahiwal city ID.
- Added an exterior forecourt, customer entrance canopy, framed glass entrance, four marked customer parking bays, wheel stops, roadside pylon sign, curb and two exterior lamp poles.
- Forecourt and painted parking details are aligned to the city ground/road elevation in the procedural layout.
- The shop's exact in-game placement remains a fictionalized design coordinate, not a surveyed real-world parcel. Unity scene generation and collision/vehicle-clearance checks remain required.


## Railway Road commercial shopfront strip
- Makkah Auto's Sahiwal builder now creates five neighboring fictional commercial storefronts: tyre house, car audio/LED centre, auto spare parts, car accessories, and wash/detailing.
- Each storefront has a colored shell, fascia sign with TextMesh lettering, glass display panels, roller shutter, entrance step, canopy, sidewalk and tactile-style paving details.
- A continuous footpath and kerb visually connect the shopfront row.
- These are generic fictional businesses and are not claims about the real Railway Road tenant list. The procedural strip's position, scale, collision and driving clearance must be checked in Unity.


## Railway Road street-life details
- The Sahiwal commercial strip now has four decorative street lamps, two public benches, three litter bins, and three small vendor carts (chai/snacks, cold drinks and fruit).
- Three static display/customer-car placeholders add parked street activity. They are visual-only props, not drivable or owned vehicles.
- Vendor carts are positioned behind the shop row; the lamps, benches and bins are distributed along the outer walkway edge. All parts use the builder's collider-free visual-part helper.
- These additions are procedural greybox assets. Verify actual spacing, road clearance, lighting at night, TextMesh readability and mobile performance in Unity before release.


## Makkah Auto interactive workshop service desk
- Added a separate interaction zone inside the Sahiwal Railway Road fitting bay with a reception counter, wash-bay frame/hose reel/drain and tyre inspection rack.
- Players on foot or in a supported vehicle can book an exterior wash (Rs 1,200), premium detailing (Rs 3,500), or tyre inspection (Rs 800). The wallet is charged through PlayerProgression before the timed service starts.
- Active service and UTC finish time are persisted locally and restored after reopening; invalid pending records are cleared. Multiple actor colliders are tracked so one collider exiting does not immediately cancel proximity.
- These are timed service activities and a service counter UI. The tyre option is inspection only, not a physical tyre replacement; wash/detailing currently do not change paint, dirt shaders or vehicle condition. Verify trigger overlap, wallet lookup, UI safe areas and persistence in Unity/Android.


## Makkah Auto service visuals and fitter job integration
- Customer fitting queue now checks active customer jobs and activates the existing Hamza/Ahmar procedural arm and hand-tool animations while any job is in the fitting state. The fitters return to their rest pose when all active jobs finish.
- Added a vehicle-attached temporary effects component for the paid workshop services: exterior wash uses a water-spray particle emitter, premium detailing uses a soft shine particle emitter, and tyre inspection rotates detected wheel transforms during the timed inspection.
- Effects are attached only when the service interaction detects a supported vehicle controller; walking up to the service desk does not attach vehicle particles to the player character.
- Particle effects are temporary and stop when the service timer ends. These are visual approximations, not a full water simulation, paint-condition system, physical wheel removal or tyre replacement. Verify particle rendering, wheel transform selection, NPC arm rig alignment, and vehicle trigger behavior in Unity/Android.


## Repeatable Makkah Auto customer orders
- After a customer delivery is completed, the desk now offers a NEXT CUSTOMER ORDER action instead of leaving that customer permanently finished.
- Starting the next order rotates that customer's package choice, assigns a deterministic new quote, clears the previous visual decoration package and returns the order to the waiting state.
- The lifetime completed-job, shop revenue and reputation counters remain intact across repeat orders. The three customer vehicles remain static display placeholders; no road departure/arrival pathfinding has been added yet.


## Makkah Auto customer vehicle arrival, fitting-bay and road-exit flow
- Customer order acceptance now sets a persisted "driving into workshop" state. Each greybox customer car moves along three local waypoints from the Railway Road forecourt through the showroom entrance and into the fitting bay.
- On reaching the bay, the order enters the existing timed fitting state, applies its decoration package and activates Hamza/Ahmar fitter animations.
- Delivery confirmation now starts a four-waypoint exit route: cars leave the bay, pass back through the entrance, return to the forecourt and continue outward onto the Railway Road side. Reputation, shop revenue and completed-job count are credited only after the car completes this exit route.
- Cars use kinematic Transform movement without Rigidbody/traffic integration. Route progress is restarted from the initial entry or bay exit position if the game is reopened mid-route; it is not yet waypoint-persisted. The shop shell and road collision interaction, NPC passenger behavior, turn indicators, brake lights and route traffic integration require Unity testing.


## Makkah Auto customer vehicle lights and fitter staging
- Procedural customer cars now have front headlamp details, rear tail/brake lamps, front/rear amber indicators and reverse lamps. During waypoint movement, turn indicators respond to lateral steering direction; reverse lamps respond to movement opposite the car's facing direction; brake lamps brighten near stops and while stationary. During fitting, all four amber indicators flash as hazard lights.
- Hamza and Ahmar are temporarily staged on opposite sides of the fitting-bay vehicle while a customer order is in the fitting state, then returned to their authored workshop positions after fitting. This is transform-based staging, not navigation or collision-aware mechanic movement.
- Light effects are visual material-color changes on procedural meshes; they are not real light sources and do not illuminate the road. Vehicle movement remains transform-based greybox motion without physics or live traffic integration.


## Makkah Auto fitter tool and upper-body animation
- Hamza and Ahmar now animate their upper-body lean while working. Their spanner and screwdriver hand tools each receive a separate rhythmic wrist/tool twist layered on top of the arm swing.
- Rest rotations are cached and restored when fitting ends, including when tools are hidden. This remains procedural transform animation, not a skeletal rig or physics-driven tool contact.


## Makkah Auto customer counter conversation
- After starting an order discussion, the customer walks from the waiting area to the workshop service counter, faces the counter area, pauses for a short mechanic conversation, then walks back to the original customer-car waiting point.
- The customer desk interaction range follows the customer's live position, so the player can approach the customer at the counter rather than an obsolete spawn marker.
- Simple procedural leg swing is used while walking. The interaction phases are persisted as transient states and safely reset to the waiting point after reload; the conversation timer and exact NPC route are not resumed mid-step.
- This is a scripted local interaction with a short timed conversation beat; it is not yet a voiced dialogue system, branching dialogue, lip-sync, or navigation-mesh pathfinding. Unity scene collision and visual alignment still require Play Mode testing.


## Makkah Auto customer conversation animation
- Customer queue characters now include simple face details (eyes and mouth) plus separate arm geometry. During the mechanic conversation beat, the customer performs alternating hand gestures and small head nods; the original arm/head pose is restored when the conversation ends.
- The nearest eligible shop NPC (Mahad, Mirza Maqsood or the age-25 shop worker) is selected through the NPC identity role and is asked to face the customer using the existing attention-focus behavior. The focus is cleared after the conversation.
- This remains lightweight procedural greybox animation: no voice lines, lip-sync, facial blendshapes, dialogue choices or rigged skeletal animation. NPC selection is proximity-based and requires visual validation in Unity.


## Makkah Auto mechanic conversation gestures
- The selected shop NPC now raises and moves both arms with a gentle conversational gesture while attending to a customer. When not interacting, the arms return to a subtle idle movement.
- Fitter arm animation is explicitly kept separate so customer conversation gestures do not override Hamza/Ahmar's tool-work animation.
- This is procedural transform motion on the existing greybox NPC models; it does not add dialogue audio, skeletal retargeting or collision-aware gestures.


## Makkah Auto timed shop dialogue
- The customer desk now displays a short timed Roman Urdu exchange between Ali and Mahad while the customer and selected shop NPC perform their conversation gestures.
- The exchange covers greeting, available upgrades, budget, package selection and quote preparation. It is a scripted presentation sequence; it does not yet change branching dialogue choices or generate a dynamic price from spoken input.


## Makkah Auto independent customer conversations
- Customer conversations now track their assigned mechanic per customer instead of sharing one global mechanic reference. A mechanic already speaking with another queued customer is skipped, avoiding one customer's conversation ending or redirecting another's attention.
- Dialogue speaker names are generated from the spawned customer name and the selected shop NPC identity (owner, son/Mahad or worker), rather than hard-coded Ali/Mahad labels for every customer.
- Mechanic attention is released for the correct customer when that conversation finishes. This remains a timed scripted exchange, not branching voice dialogue.


## Makkah Auto mechanic nameplate status
- Shop NPC nameplates now append a short "WITH CUSTOMER" status while that NPC is assigned to a customer conversation, then restore the original name-and-age label when the conversation ends.
- The status reads the NPC's live interaction-focus state and updates only when the displayed text changes.


## Makkah Auto business management office
- Added a persistent business office panel for the Railway Road flagship shop. It tracks package inventory, sold quantities, completed jobs, daily completed jobs/sales, wholesale and operating expenses, business cash position, customer review count and average rating.
- The six decoration packages each have a starter stock balance and wholesale cost. Customer orders are blocked when the selected package is out of stock. Restocking one unit spends business cash and updates inventory.
- A completed customer delivery consumes one package unit, records sale revenue less wholesale cost into the separate business cash ledger, records a small operating cost and adds a customer review.
- Three shop upgrade levels can be purchased from business cash. The upgrade level is currently a tracked progression/stat only; it does not yet expand physical showroom geometry or add staff slots.
- Business finances are separate from the player's racing wallet. The ledger and inventory persist locally with PlayerPrefs; no cloud multiplayer or real-money transactions are involved.


## Makkah Auto employees, payroll and physical upgrades
- Added persisted duty assignments and daily wage records for Mahad, the shop worker, Hamza and Ahmar. Assignments are copied onto their NPC identity components for use by the shop interaction/animation layer.
- Daily payroll is processed on UTC date changes, with elapsed offline days capped at 30 per launch. If the business cannot cover wages, the unpaid amount is tracked as payroll payable and paid down from later customer receipts.
- Customer review stars are now calculated from the shop's upgrade level and remaining package stock instead of always awarding five stars.
- Shop upgrades now add visible world geometry: level 1 adds a premium LED fascia and accessory rack; level 2 adds a second fitting-bay canopy and floor marking; level 3 adds a customer lounge and LED sign.
- Financial reporting separates cash balance, gross sales revenue, cumulative expenses and net profit. Business finances remain a local game ledger and do not affect the player's racing wallet.
- Staff duty selection currently updates persisted assignment metadata; unique task-specific NPC navigation/animations and physical staff attendance remain future work.

- Customer orders reserve and decrement one package from available stock at acceptance, preventing multiple simultaneous jobs from selling the same final unit. Delivery records the sale without consuming stock twice.


## Makkah Auto staff duty behaviour and shifts
- Employee duty changes now refresh their NPC task presentation. Inventory/customer-help duty shows a handheld stock clipboard; cleaning/display duty shows a cleaning tool; both use different idle arm-motion patterns. Counter duty uses a light sales/attention gesture, while fitters retain their separate tool animation when working on a car.
- The business office now persists each employee's ON/OFF shift state. Daily payroll includes only employees marked ON when the daily payroll run is processed.
- Duty and shift controls are local to the Makkah Auto business office. The current duty props/animations are lightweight visual behaviours, not full navigation, cleaning simulation, or stock-carrying interactions.


- Fitting duration now responds to employee shifts and shop upgrades. Two on-duty fitters use normal service time; one fitter increases time by 30%; no active fitters increases it by 80%. Shop upgrade levels reduce service time by 8%, 18%, and 28% respectively. This is applied to new customer fitting jobs; already-running jobs retain their saved timer.
- Saved staff duty/shift settings are loaded before payroll is calculated, so the previous shift selection is honoured after a game restart.


## Makkah Auto workshop operations batch
- The Railway Road workshop now has two visibly marked fitting bays. NPC customer orders reserve an available bay and are limited by the number of on-shift fitter roles; an occupied bay cannot be booked twice.
- Hamza and Ahmar are moved to the customer car's assigned bay. When two jobs are fitting, the two on-duty fitters are split across the two bays; off-shift fitters remain at their staff positions and do not animate tools.
- Player decoration purchases now use the same business stock ledger as NPC orders. Stock is reserved before the wallet is charged and released if payment fails. Completed player jobs are added to the Makkah Auto sales ledger and retain their purchase receipt.
- Player and NPC workshop jobs now block one another while a fitting is active, preventing both flows from using the same marked workshop floor at once.
- Customer car bay assignments and in-progress/ready vehicle positions are restored after reload. Customer discussions are assigned only to staff currently on duty.
- These remain procedural greybox vehicles, NPCs, and animations. Full NavMesh pathfinding, photorealistic staff/vehicle assets, voice dialogue, and Unity runtime verification remain outstanding.


- Fitter capacity is restricted to Hamza and Ahmar; assigning a sales or stock employee a fitter label cannot create a phantom mechanic. If staffing is reduced during concurrent jobs, the second job pauses until another qualified fitter returns. A completed vehicle keeps its bay reserved until the customer collects it.

- Bay reservations also remain held while a delivered customer car is moving through the workshop exit lane; the bay is released only after the vehicle clears the lane.

- Exterior wash, premium detailing, and tyre-inspection payments are now credited to the Makkah Auto business ledger when the paid service completes. The service cost is also reflected as an operating expense; expired paid services finish after the business manager has initialized.

## In-car media playback reliability
- Saved video selections are prepared again when the player car is initialized. The audio pipeline cancels previous loading requests when the user switches media, removes a track, or stops playback, preventing an old request from unexpectedly replacing the current selection.
- Car audio uses spatial playback settings. While a song is playing without a video, the HD infotainment LED screen displays the selected track title and a lightweight animated equalizer. Video playback takes over the screen while music visualization is hidden.
- Audio and video that were actively playing are resumed after the app returns from Android backgrounding; user-paused media remains paused.
- The Android picker copies user-selected files into app-private external storage. Actual supported codecs and performance still depend on the Android device's media decoders.

- Sales staff now physically walk from their current shop position to a customer during a counter conversation, stop at a respectful interaction distance, face the customer, and return to their saved station after the conversation. This uses lightweight transform movement, not NavMesh pathfinding.

- Customer conversations hold a priority focus lock on their assigned staff member so the shop's player-proximity attention system cannot pull the employee away mid-dialogue. Off-shift staff are excluded from direct player interactions.


## Showroom catalog browsing and vehicle comparison
- Added one shared catalog query for the full 90-car collection, including case-insensitive make and class filters, an optional maximum purchase price, and an unowned-only mode for showroom shopping.
- Results can be sorted by price (ascending/descending), acceleration, handling or top speed. Equal values use vehicle ID as a stable tie-break so ordering is deterministic.
- Added a comparison result that reports second-versus-first deltas for acceleration, handling, top speed and listed purchase price; null or same-vehicle comparisons are rejected.
- The query reuses the existing GarageCatalog and GarageSelection ownership state. It does not create a second wallet, ownership database, or purchase path; actual purchases continue through the existing atomic GarageSelection/PlayerProgression transaction.
- UI scene wiring, real-world vehicle pricing/spec accuracy, Unity Play Mode and Android performance still require validation.


## City showroom purchasing and live slot state
- Each city showroom now exposes exactly three validated catalog slots through a single safe lookup API. Invalid slot indices or invalid catalog references return unavailable instead of indexing outside the catalog.
- The walk-up display now reports live ownership and affordability: BUY NOW, NEED Rs amount, or OWNED - SELECT. Cash balance is visible beside the showroom name.
- Purchasing still runs through GarageSelection and PlayerProgression, preserving the existing atomic wallet debit and PlayerPrefs ownership key. A previously owned display car is selected without charging again.
- Successful purchases emit a slot-state event so scene/UI presenters can refresh their labels. The on-foot interaction reads the live state on each GUI refresh, including after cash or ownership changes.
- The procedural showroom mesh labels are still generated as static scene objects; the player interaction overlay is the live status source until a dedicated world-space showroom display presenter is wired in Unity.
- Automated source-contract tests cover slot bounds, affordability, duplicate purchase prevention, ownership selection, and city showroom generation. Unity trigger behaviour and in-scene visual layout still require Play Mode validation.

## Make-specific city showroom network
- Each city's three dealership buildings are now brand-specific: Suzuki, Toyota and Honda, with three vehicles from that make in each building.
- The 30 named Pakistani-market vehicles are sourced directly from GarageCatalog.GetVehiclesByMake; the showroom builder no longer accidentally mixes fictional catalogue vehicles into the three local-brand dealership fronts.
- City offsets rotate the three displayed models within each make's catalog. Every showroom keeps three distinct models even when the model list wraps for later cities.
- The existing generic 90-car showroom/garage catalog remains available through GarageSelection and GarageCatalogBrowser; this brand-specific layout only governs the three physical dealership buildings generated per city.
- Make allocation is Suzuki 12, Toyota 10, Honda 8. With 16 city hubs this creates 48 branded dealership buildings and 144 display positions, with catalog models rotating across cities rather than claiming 144 unique real-world models.
## Showroom validation contract update
- Updated the source validator to recognize the make-specific showroom generation path (ConfigureByMake plus the configured VehicleIndices array) instead of requiring the older generic VehicleIndexForSlot builder path.
- Added a regression test ensuring the validator and builder stay aligned, while retaining the generic slot mapping API for existing callers and older tests.
## Live 3D showroom display placards
- Each generated display car now receives a world-space TextMesh presenter bound to its showroom and slot.
- Placards refresh twice per second and immediately after a successful slot purchase/selection event. They show make/model, price, live affordability/ownership state and acceleration/handling/speed ratings.
- Status colors distinguish owned, affordable and currently unaffordable cars. The exterior showroom fascia now identifies the Suzuki, Toyota or Honda dealership instead of using a generic sign.
- The presenter subscribes/unsubscribes with its enabled lifecycle and cancels its refresh invoke when disabled. Unity scene rendering and visual readability remain subject to Play Mode validation.
## City navigation and roadside signage
- Corrected the editor menu label to Generate All 16 Pakistan Cities, matching the actual catalog and validation contract.
- The city scene builder now places a named roadside sign for each of the nine catalog districts/areas and a separate named sign for each of the six landmarks.
- Signs use reusable procedural post, board and TextMesh construction, with city/area identity kept in the generated object names. These are editor-generated scene objects; existing scenes must be regenerated in Unity to receive them.
- Added source regression tests for the city-count menu, per-district signage and landmark labels.
## City arterial road-marking pass
- The two primary arterials and all ten district arterials now generate a yellow centre stripe plus two light edge stripes.
- Markings are thin visual-only primitives; their colliders are removed so they do not create extra collision surfaces or interfere with vehicle physics.
- The helper handles north-south and east-west road orientation from the road dimensions. Existing scenes need regeneration through the Unity editor city builder to receive the new markings.
## Sahiwal Railway Road market and crossing greybox
- Added a Sahiwal-only editor builder for a named Railway Road market corridor with asphalt, lane/edge markings, footpaths, kerbs, street lamps and wayfinding boards.
- Generated six interactive storefronts: auto parts, tyre/puncture, car accessories, general store, tea hotel and workshop. Each storefront uses the existing RoadsideShop stock/inventory transaction; workshop and tyre businesses also expose the existing VehicleWorkshopService.
- Added a visual railway crossing prototype with rails, sleepers, crossing deck and a caution sign. This is an illustrative greybox layout, not surveyed Railway Road geometry or a verified station-side map.
- The builder deletes its previous generated root before rebuilding to avoid duplicate storefronts. Unity editor scene regeneration and runtime interaction testing remain required.
## Sahiwal 89/6.R village feeder-road greybox
- Added a Sahiwal-only generated feeder road named 89/6.R, with lane marker dashes, a village direction board, simple village-house frontage, agricultural plots/crop furrows and an irrigation-drain representation.
- Generation is idempotent for this feature: the prior named root is removed before the replacement is built.
- The location name follows the user's requested example; the road alignment, field placement and drain are illustrative greybox coordinates, not surveyed real-world mapping. Unity scene regeneration and device performance remain unverified.
## Sahiwal 89/6.R feeder-road alignment and village roadside safety batch
- Corrected the feeder carriageway from a horizontal slab to a diagonal road aligned with the start/end vector; centre markers, gravel shoulders and irrigation drain banks follow the same heading.
- Shortened the illustrative feeder span so its end remains within the current 760-unit Sahiwal greybox bounds. This is a layout correction, not a surveyed geographic alignment.
- Added a visual speed-table prototype with reflective stripes, four solar-streetlight assemblies and a small 89/6.R bus shelter with bench and name board.
- Kept farm plots, furrows, irrigation drain, village frontage and the direction sign in the same rebuild-safe generated root.
- Added source-contract tests for alignment, bounds, roadside features and existing farm/frontage generation. Unity scene regeneration, collider behaviour, lighting at night and Android performance still require Unity/device validation.


## Sahiwal Railway Road market access network
- Added two local access streets linking the Railway Road market strip to the central east-west arterial in the Sahiwal greybox.
- Each connection includes footpaths, kerbs, marked pedestrian crossings at both ends, stop lines and direction boards.
- Added eight marked roadside parking bays beside the market corridor.
- The access builder is Sahiwal-only and removes its prior generated root before rebuilding, avoiding duplicate geometry on repeated city generation.
- Road placement is an illustrative city-grid connection, not surveyed Railway Road cadastral/GPS alignment. Junction traffic priority, vehicle turning paths, Unity scene generation and Android performance still require runtime verification.
