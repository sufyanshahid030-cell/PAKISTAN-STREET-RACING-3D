# Seven-Phase Remaining Game Completion Plan

This is the active delivery plan for the remaining work. The earlier ten technical workstreams document work already started in the repository; they are not a second competing phase counter.

## Phase 1 — Core Systems and Prototype Integration
- Close remaining core source and integration defects.
- Validate the Unity 6 project import and C# compilation with zero errors.
- Generate and validate the prototype scene.
- Play-test vehicle spawn, keyboard and touch controls, chase/cockpit camera switching, headlights, day/night, weather, race checkpoints, AI rivals, HUD, pause, restart and results.
- Confirm Android package ID, landscape, API 29 minimum, ARM64 and IL2CPP settings.
- Exit gate: Unity compile and prototype Play Mode smoke test pass. No final APK is required in this phase.

## Phase 2 — Pakistani Cars and Garage Content
- Replace procedural placeholder silhouettes with detailed original Pakistani-market vehicle models, interiors, wheels, lights and materials.
- Prioritize Suzuki, Toyota and Honda models; keep names/branding and model detail legally appropriate.
- Complete garage navigation, ownership, paint, engine, handling, brake and tyre upgrade balancing.
- Exit gate: garage and vehicle selection/upgrades pass Unity play tests.

## Phase 3 — Pakistan Open World
- Turn the nine-district greybox into a connected, drivable Pakistan-inspired world.
- Add authored roads, terrain, landmarks, signage, props, routes, navigation and district transitions.
- Harden district streaming against invalid runtime values and unsafe chunk references; preserve load/unload hysteresis.
- Add authored LOD groups, memory budgets and streaming telemetry.
- Exit gate: continuous world traversal, route completion and streaming tests pass.

## Phase 4 — All Offline Modes, Career and Story
- Make every promised offline mode selectable and playable with authored routes and mode-specific rules.
- Complete the eight story chapters and 24 career events with progression, rivals, objectives, rewards, saves and restart handling.
- Exit gate: every offline mode and career/story progression path passes repeatable play tests.

## Phase 5 — Traffic, Police and World AI
- Complete lane graphs, junction right-of-way, traffic lights, lane changes, civilian profiles and obstacle recovery.
- Complete police pursuit, escalation, interception, escape/capture and safe recovery.
- Exit gate: traffic, AI and police scenarios pass sustained gameplay tests without deadlocks or runaway physics.

## Phase 6 — Online, UI, Audio and Optimization
- Integrate a sustainable multiplayer transport/backend before advertising online and private friend matches as playable.
- Complete menus, settings, accessibility, audio mix, engine/surface sounds and feedback.
- Profile sustained FPS, memory, battery and thermal behaviour; tune mobile graphics presets and URP HDR configuration.
- Exit gate: online matches pass Android-to-Android tests if a viable backend is available; offline release remains fully playable regardless.

## Phase 7 — Full QA and Final Android Build
- Run full regression tests across modes, vehicles, save/progression, UI, traffic and performance.
- Fix all release-blocking defects.
- Build the final signed ARM64 APK with Unity 6000.0.38f1.
- Verify APK ZIP integrity, manifest/package ID, minSdk 29, ARM64 ELF libraries, DEX and signing certificate.
- Install and test the APK on a physical Android phone.
- Exit gate: verified APK and physical-device test evidence. The final game build happens only after Phase 7 is complete.

## Reporting rules
- A phase is complete only when its exit gate is met, not merely when source files exist.
- GitHub static checks are source validation, not Unity compilation or device testing.
- If a required Unity Editor or Android device action cannot be run in the current environment, report that gate as blocked rather than claiming success.
