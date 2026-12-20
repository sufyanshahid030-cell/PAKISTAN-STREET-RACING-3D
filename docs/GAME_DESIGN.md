# Game Design — Pakistan Street Racing 3D

## Core vision
A mobile-first, Pakistan-inspired open-world street racing game with responsive arcade-sim handling, a strong career/story progression loop and a broad range of driving activities.

## Pillars
1. **Driving feel first:** predictable steering, braking, acceleration, traction and drift response.
2. **Readable world:** recognizable local street character without sacrificing mobile performance.
3. **Player choice:** roam freely, follow story missions, compete in events or customize cars.
4. **Offline-first:** core progression and gameplay remain available without an internet connection.
5. **Fair free-first delivery:** no required paid assets, subscriptions or paid APIs.

## Camera and controls
- Third-person chase and first-person cockpit cameras; player can switch at any time.
- Touch steering, accelerator, brake/reverse, handbrake and camera switch.
- Settings for steering sensitivity, assists, camera distance/FOV and audio.
- Controller support can be added after touch controls are stable.

## Modes (15)
1. Career
2. Story
3. Free Roam
4. Quick Race
5. Circuit
6. Street Race
7. Drift
8. Drag
9. Time Trial
10. Police Chase
11. Championship
12. Online Race
13. Private Friend Match
14. Driving Challenges
15. Parking

Online modes are planned, not guaranteed to be operational in the zero-budget release. Keep networking behind an interface so the offline game never depends on a server.

## Content targets
- 90 car entries: 60 fictional performance/world cars plus 30 Pakistan-market Suzuki, Toyota and Honda models; each needs its own finished 3D asset, collider, camera anchors, audio and LODs.
- 60+ paint/colour options for car and visual customization.
- 7+ districts/areas as a long-term target, streamed or loaded additively.
- 8 story chapters with missions, rival progression and unlock rewards.
- Traffic, day/night, weather and road variety, introduced after core driving stability.

## Initial vertical slice
- One drivable placeholder car.
- One compact test road and environment.
- A source catalog for 90 vehicle entries (including 30 Pakistan-market Suzuki, Toyota and Honda models), 20 paint swatches and procedural low-poly vehicle visual prototypes.
- Prototype garage selection controls and two waypoint-driven AI rivals.
- A separate Pakistan city greybox scene generator for early layout iteration.
- Touch controls and speed display.
- Switchable chase/cockpit cameras.
- Pause/restart and a short timed race loop.
- Offline local progression data for cash, reputation, wins and chapter unlocks.
- A data catalog for all 15 intended modes (mode gameplay remains staged).
- Save/load smoke test.

## Performance and quality gates
- Target stable frame pacing on mid-range Android devices; profile on real hardware.
- Use URP, baked lighting where practical, texture compression, LODs, occlusion and pooled traffic.
- Avoid loading the entire open world at once.
- Verify Android ARM64 build, minimum API 29, orientation, permissions, app signing and install/launch before calling a build release-ready.
