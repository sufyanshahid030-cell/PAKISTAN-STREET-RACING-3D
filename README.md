# PAKISTAN STREET RACING 3D

An Android-first, offline-first 3D open-world street racing game project.

## Project direction
- Platform: Android, ARM64 target, minimum Android API 29.
- Engine target: Unity 6 LTS, Universal Render Pipeline, C#.
- Camera: switchable third-person chase and first-person cockpit.
- Core play: offline single-player; online features remain conditional on a sustainable free backend.
- Budget: free-first tools and services, with no paid dependency required by the core game.

## Planned game content
- 90 car catalog entries: 30 Pakistan-market Suzuki, Toyota and Honda models plus 60 additional fictional performance/world cars.
- 15 modes: Career, Story, Free Roam, Quick Race, Circuit, Street Race, Drift, Drag, Time Trial, Police Chase, Championship, Online Race, Private Friend Match, Driving Challenges and Parking.
- Multiple Pakistan-inspired districts, traffic, day/night and weather.
- 8 story chapters, progression, garage, events and rewards.
- Touch-first driving controls and accessibility settings.
- Premium dark-cinematic Unity front-end menu with Play, Garage, Career, Game Modes and Settings sections, cyan/gold accents and a paused-to-play transition.
- Dedicated interactive Garage, Career/Story and Settings screens are wired into the prototype menu; garage supports the existing car/paint/purchase/upgrade controls, career/story exposes the existing event launch controls, and settings cycles graphics quality, restores device-automatic graphics selection, and cycles weather.
- A dedicated Game Modes screen groups the existing championship, parking, time-trial and police-chase launch controls; the in-race pause panel can return to the main menu.
- The Game Modes screen lists all 15 catalogued modes and distinguishes prototype-ready launch controls, modes still in development, and online modes that require a configured service. Menu screens use translucent overlays so the vehicle and world remain visible; Android Back returns through submenus.

## Implemented source so far
- Rigidbody-based arcade vehicle controller.
- Mobile input bridge and hold controls for steering, throttle, brake, reverse and handbrake.
- Chase/cockpit camera switching and chase-camera follow. The chase camera now adds a smooth speed-responsive field-of-view effect for a more cinematic high-speed feel.
- Speed and race timer/status HUD components.
- Race checkpoint gates, ordered checkpoint/lap progress for player and AI rivals, finish timing, pause/resume, restart and a race-results overlay.
- Data-driven 90-entry vehicle catalog: Suzuki Mehran, Alto, Cultus, Swift, Wagon R, Ravi, Bolan, Toyota Corolla, Yaris, Hilux, Fortuner, Land Cruiser, Prado, Honda Civic, City, BR-V and more; plus 20 paint swatches.
- Persistent 90-car vehicle/paint selection, prototype garage HUD controls, ownership/purchase checks, starter cash and vehicle performance application.
- Procedural low-poly 3D car visuals with body, cabin, windows, lights, wheels and pickup-bed details; garage selection changes vehicle class silhouette and paint.
- Reusable waypoint-following AI driver with forward obstacle sensing, two-sided clearance checks, smooth temporary lane shifts, lane-return interpolation, stuck recovery and two prototype rivals.
- Timed traffic-signal compliance and a prototype junction reservation controller with multi-collider occupancy tracking, configurable lane priority and a short arrival arbitration window.
- Prototype police pursuit with predictive player interception, speed limiting, staggered support-unit positioning, escape/capture outcomes and reset controls.
- Catalog data for all 15 planned modes.
- Offline player progression save data for cash, reputation, wins, career-event completion and chapter unlocks.
- 24 Pakistan-inspired career events across eight chapters, with district names, cash/reputation rewards, a next-event HUD label and race-result summary.
- Eight story chapters with Pakistan locations, mission objectives, start/progress HUD, persistent completion tracking and chapter rewards.
- Playable precision-parking challenge with a marked bay, low-speed hold validation and cash/reputation reward.
- Runtime clear/rain/dense-fog weather selector with follow-player rain particles and fog settings.
- Playable time trial with a 45-second prototype target, checkpoint timing, success/failure result and reward.
- Unity project scaffold with Unity 6 LTS version metadata and URP/UGUI package manifest.
- Editor Android setup/build menu for landscape, API 29 minimum, ARM64 IL2CPP and APK output under `Builds/Android/`.
- Prototype police chase with two pursuit vehicles, escape-distance progress, capture/escape outcomes and reset controls.
- Editor-generated Pakistan city greybox with a basic road grid, placeholder buildings and a simple traffic route.
- Prototype driving scene includes a small Lahore-inspired roadside building blockout and boulevard lane markings.
- Configurable multi-lap checkpoint progression (the current straight test scene is still one lap).
- Ultra HDR camera/post-processing preset with ACES tonemapping, color grading, bloom and vignette, plus Ultra HDR/High/Balanced/Performance in-game quality selection.
- Waypoint traffic spawner prototype with configurable spawn spacing and route-facing orientation, plus a day/night lighting cycle in the city blockout.
- Unity Editor scene generator at PSR > Create Prototype Scene.

## Automated source checks
A GitHub Actions workflow runs `python tools/validate_source.py` on pushes and pull requests. It checks C# brace balance, duplicate top-level type names and key source-file presence. This is a lightweight hygiene check only; it does not compile Unity scripts or build an APK.

## Current status
The repository now contains a Unity 6 URP project scaffold, an early Unity source prototype and Editor scene generators. The Ultra HDR preset requires HDR to be enabled on the active URP Asset and real HDR output is dependent on compatible device hardware. The 90-car roster has data definitions; the current scene uses procedural low-poly placeholder visuals, not manufacturer-accurate finished models. Real-world brand/model names are roster labels; model-specific 3D assets and licensing/brand approvals have not been supplied. The garage is a prototype HUD, and AI uses simple fixed waypoint routes; production road graphs, district-wide junction placement, realistic lane discipline, advanced overtaking and full collision recovery remain unfinished. Career/story event progression, time trial, parking and weather are source-level prototypes and still need in-Unity play testing. It is **not yet a complete Unity project** and has not been compiled or tested in Unity or on an Android device. No installable APK has been produced or verified.

## Start
Open this repository folder in Unity Hub using the editor version in `ProjectSettings/ProjectVersion.txt`, wait for package import, then run **PSR → Create Prototype Scene**. Follow `docs/UNITY_SETUP.md` for Android configuration and build steps. The generated scene is a greybox test scene, not final game art.

See docs/GAME_DESIGN.md and docs/ROADMAP.md. For the regional roadside dining, waiter service, inventory and payment-recovery prototype, see docs/REGIONAL_DHABA_LIFE.md.

### City lighting prototype
The Pakistan city greybox builder now creates boulevard/cross-avenue lane markings and warm street lamps that switch on automatically during the night portion of the day/night cycle. These remain greybox visuals; final road materials, realistic buildings and a finished skybox are still planned.

Traffic vehicles in the city blockout also receive automatic forward spot headlights for night driving. Lighting is a functional prototype and still needs in-Unity visual tuning on target Android hardware.

## Pakistan city-world expansion
- Nine separate city identities are now defined: Lahore, Islamabad, Karachi, Faisalabad, Sahiwal, Samundri, Murree, Multan and Peshawar.
- Each city profile includes its own districts, recognizable landmark list, terrain identity, road character, world footprint and road width. Lahore's existing single greybox scene is not counted as nine completed cities.
- Unity Editor menu: **PSR → Worlds → Generate All 9 Pakistan Cities** creates separate scene files under `Assets/Scenes/Cities`; individual city generation is also available from the same menu.
- The generated scenes are procedural greybox foundations with city-specific scale, district labels, road layout and landmark silhouettes. They are not yet photorealistic or verified in Unity; detailed architecture, signage, traffic dressing, route gameplay and optimization remain follow-up work.
- Real-world reference research: [Pakistan GIS urban map datasets](https://pakistangis.org/vector-datasets/), [Punjab Urban Unit city connectivity maps](https://urbanunit.gov.pk/Download/publications/Files/12/2021/System%20of%20cities%20copy.pdf), and [OpenStreetMap Pakistan road network notes](https://wiki.openstreetmap.org/wiki/WikiProject_Pakistan). Use these as geographic guidance; do not copy proprietary map tiles or imagery into the game.


## Connected Pakistan road network
- Sahiwal is the game's default starting-city hub (`PakistanRouteCatalog.StartingCityId`).
- Intercity travel is represented as ordered road-route stops, not a city-selection teleport: Sahiwal–Lahore via Yousafwala, Adda Gambir, Okara, Renala Khurd, Habibabad, Pattoki, Bhai Pheru/Phool Nagar, Manga, Sundar Adda and Chung; Sahiwal–Faisalabad via Madhaali, Bahadur Shah, Qutab Shahana Bridge, Garh Fateh Shah, numbered Chak villages, Samundri, Dijkot and Dalowal; and Sahiwal–Multan via Harappa, Chichawatni, Kacha Khuh, Mian Channu and Khanewal.
- The route catalog also links Lahore–Islamabad, Multan–Karachi, Islamabad–Murree, Islamabad–Peshawar and Faisalabad–Multan, so the nine city hubs form a connected regional travel graph.
- Route-stop names are based on published route descriptions and regional planning references. The current catalog is a route-data foundation, not GPS-grade road geometry; surveyed coordinates, all minor village branches, road widths, terrain meshes, junctions and driveable scene streaming still need implementation and verification.
- Route references: [Sahiwal–Lahore N-5 road trip and intermediate towns](https://www.youtube.com/watch?v=ndaSmW1AO20), [Sahiwal–Faisalabad route via Madhaali, Qutab Shahana, Chak villages and Samundri](https://www.distancesfrom.com/pk/directions-from-sahiwal-to-Faisalabad-Pakistan-via-Shahiwal-Madhaali-Bahadur-Shah-Qutab-Shahana-Ravi/DirectionHistory/17558798.aspx), [Punjab Cities Growth Atlas / Sahiwal Division map](https://opendata.com.pk/dataset/e8c5f6a4-594a-4351-89ad-3260916ba11d/resource/f5649afb-5724-422b-9bf9-599be4288516/download/punjab-cities-growth-atlas-1995-2015.pdf), and [Sahiwal district road corridors](https://pmu-lgcdd.gop.pk/public/assets/wp-content/uploads/landuse_report/District_Sahiwal_LandUse_Zoning_Plan_Report.pdf).
