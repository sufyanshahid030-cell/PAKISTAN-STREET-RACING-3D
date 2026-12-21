# Pakistan Street Racing 3D — Technical Workstream Ledger

The active remaining-work counter is the seven-phase plan in [SEVEN_PHASE_RELEASE_PLAN.md](SEVEN_PHASE_RELEASE_PLAN.md). This file preserves the earlier technical workstream history for traceability. Do not treat its legacy phase numbers as a separate phase counter. A phase is not complete merely because a file or checklist exists. Source checks, Unity compilation, play testing and Android validation are reported separately.

## Phase 1 — Core Foundation
- [x] Unity 6 project version pinned (6000.0.38f1).
- [x] URP and UGUI package dependencies declared.
- [x] Android setup configures landscape, application ID, minimum API 29, ARM64 and IL2CPP.
- [x] Editor menu exists to generate the prototype scene.
- [x] Static foundation preflight added to CI.
- [x] Source: premium main menu is wired into the generated prototype scene with dedicated Garage, Career/Story, Game Modes and Settings screens; Garage exposes existing car selection, paint, purchase and upgrade controls, Career/Story exposes event launch controls, Game Modes lists all 15 catalogued modes with prototype-ready/in-development/online-service states and groups the available championship/parking/time-trial/police launch controls, and Settings cycles graphics quality, restores device-automatic graphics selection, and cycles weather. The pause panel can return to the main menu; Android Back navigates through menu screens. Translucent panels keep the vehicle visible behind the interface. Static scene validation checks screen bindings and controls.
- [ ] Open/import project in Unity and resolve all package/compiler errors.
- [ ] Generate prototype scene and verify it opens and plays.
- [ ] Run the prototype Play Mode smoke test and confirm Android build settings. Final signed APK build and physical-device release testing are reserved for active Phase 7.

**Legacy Phase 1 status:** Source/configuration foundation is present and statically checked. Unity Editor compilation and generated-scene Play Mode smoke test remain unverified. Final APK/device release validation is now explicitly reserved for active seven-phase Phase 7.

## Phase 2 — Driving Physics
- [x] Source: Rigidbody acceleration, reverse, braking and planar speed limiting.
- [x] Source: speed-sensitive steering and lateral grip/handbrake grip.
- [x] Source: speed-scaled aerodynamic drag, downforce and rolling resistance.
- [x] Source: ground-plane speed used for HUD/steering and speed-responsive camera effects.
- [x] Source: nitro boost with finite charge and automatic recharge.
- [x] Source: touch steering supports simultaneous left/right presses and reliably releases inputs on focus loss, pause or disable. The pause menu also pauses automatically when the Android app loses focus or enters the background.
- [x] Source: mobile touch axes now reject NaN/infinite values and clamp to a safe range; touch input is suppressed while the app is paused, unfocused or the input component is disabled, preventing stale held controls from reactivating on resume.
- [x] Source: automated checks cover the Phase 2 handling, nitro and mobile input contracts.
- [x] Source: opposite-direction throttle now brakes first before engaging reverse/forward, and braking uses planar velocity rather than airborne vertical velocity.
- [x] Source: vehicle physics settings, garage stats and mobile control inputs are clamped to finite safe ranges.
- [x] Source: nitro force, charge duration, recharge rate and activation speed are normalized to finite safe ranges; disabling the nitro component clears any held boost request.
- [x] Source: chase-camera local offsets, position/rotation smoothing and look-ahead distance are normalized to finite bounded ranges before LateUpdate.
- [x] Source: chase camera uses a non-allocating sphere cast to shorten its follow path around nearby world geometry, ignores the target vehicle's own colliders and applies a small clearance margin.
- [x] Source: dedicated Phase 2 validator is executed in GitHub Actions.
- [ ] Unity Editor compile and play-test acceleration, reverse, braking, steering, handbrake, nitro and camera behaviour.
- [ ] Tune handling against real Android touch input and device frame rate.
- [ ] Validate suspension/road contact feel on a proper vehicle rig; current prototype remains Rigidbody-based and does not yet have a production wheel/suspension setup.

**Phase 2 status:** Core driving source, reverse/forward direction-change braking and dedicated static validation are implemented. Source-level work is complete; formal phase acceptance remains pending Unity compilation, vehicle-rig/suspension validation and Android device handling tests.

## Phase 3 — Pakistani Cars & Garage
- [x] Source: 90 catalog entries with 30 Pakistani-market labels (12 Suzuki, 10 Toyota, 8 Honda) and 60 fictional entries.
- [x] Source: 20 paint colours, persistent selection/ownership, cash-gated vehicle purchase and garage HUD controls.
- [x] Source: vehicle catalog handling rating now changes lateral and handbrake grip when a car is selected.
- [x] Source: per-vehicle engine, handling and brake upgrade levels persist locally; upgrades spend progression cash and apply to the selected vehicle in the prototype scene. Invalid upgrade enum values and empty vehicle IDs are rejected.
- [x] Source: garage paint changes use MaterialPropertyBlock to avoid repeatedly instantiating renderer materials; vehicle upgrade stats are applied once per selection. Procedural preview rebuilds now use edit-mode-safe destruction for generated parts and colliders. Procedural body parts, wheels and paint updates now use property blocks instead of per-part material instances. Upgrade buttons now display their price and disable when the vehicle is locked, cash is insufficient or the upgrade is maxed.
- [x] Source: garage HUD exposes engine, handling and brake upgrade buttons with live level display; prototype scene builder wires all three purchase actions. Runtime reconfiguration also safely rebinds selection-change notifications without duplicate listeners. All mode HUDs now detach old button listeners when rebound and remove callbacks on destruction.
- [x] Source: make-based catalog queries and integrity checks for IDs, stats, prices and brand allocation.
- [x] Source: procedural vehicle silhouettes adapt broadly to hatchback, sedan, SUV, van and pickup labels.
- [x] Source: exterior blockout details expanded with bonnet/deck/roof panels, window pillars, door handles, side skirts, fog lamps, grille slats, number plates and SUV roof rails.
- [x] Source: Phase 3 static validation is part of GitHub Actions.
- [ ] Replace procedural block silhouettes with detailed, original vehicle meshes/materials, interiors, lights and wheel rigs; no licensed OEM models are included.
- [ ] Add fully tuned engine/handling/tyre/brake upgrades and validate their balance in-game.
- [ ] Unity compile, garage navigation/purchase/paint play test and Android touch/device test.

**Phase 3 status:** Catalog, ownership, paint, prototype garage source and a richer procedural exterior blockout are implemented. These remain generated primitive-based prototypes, not detailed production meshes. The phase is not fully accepted until original detailed car assets, balanced upgrades, Unity play tests and Android device validation are complete.

## Phase 4 — Pakistan Open World
- [x] Source: expanded city greybox footprint to a 920m x 920m ground area.
- [x] Source: nine Pakistan-inspired districts (Old City, Modern Centre, Residential, Industrial, Canal Road, University, Outskirts, Ring Road and Hill View).
- [x] Source: district-local building block generation with varied heights and material palette.
- [x] Source: expanded arterial roads and a four-sided perimeter bypass with road markings.
- [x] Source: distance-based district chunk activation with load/unload hysteresis and periodic refresh.
- [x] Source: street lighting, day/night cycle, weather and traffic-template hooks retained in the blockout builder.
- [x] Source: Phase 4 static validation added to GitHub Actions.
- [ ] Replace greybox buildings/roads and landmark placeholders with detailed original Pakistan-inspired art, terrain, props, signage and road furniture.
- [ ] Add robust world bounds, route/navigation data, district transitions and streaming stress tests.
- [ ] Unity compile, generated-scene play test, traffic/camera/lighting checks and Android performance validation.

**Phase 4 status:** Expanded nine-district greybox and source-level chunk streaming are implemented. This is not a finished detailed open world; full acceptance is pending art/content production, Unity play testing and Android performance validation.

## Phase 5 — Traffic & AI
- [x] Source: waypoint-driven AI vehicles with route looping and waypoint null checks.
- [x] Source: forward obstacle detection with side-clearance checks and steering avoidance.
- [x] Source: stuck detection and timed reverse recovery for blocked AI vehicles.
- [x] Source: pooled traffic spawning, clear/reuse behaviour and a bounded runtime density control.
- [x] Source: traffic pool discards old pooled instances when its configured vehicle prefab changes, preventing mixed vehicle reuse after runtime reconfiguration.
- [x] Source: externally destroyed pooled traffic objects are replaced in their original list slots instead of leaving null entries and growing the pool on each respawn.
- [x] Source: traffic density and spawn spacing are clamped to bounded runtime ranges.
- [x] Source: police pursuit start/reset, escape and capture timers, reward guard and empty-patrol safety checks.
- [x] Source: police pursuit now aims at a short player-velocity intercept point and clamps planar speed with opposing-force control.
- [x] Source: multi-unit police pursuit uses a direct lead unit and staggered supporting-unit approach offsets, with runtime acceleration and speed guards.
- [x] Source: police chase reconfiguration restores its assigned patrol array; empty patrols stop cleanly and completed chases can be replayed.
- [x] Source: Phase 5 static validation added to GitHub Actions.
- [x] Source: timed green/yellow/red traffic signal controller with configurable phase lengths, visual lamp references and phase offset.
- [x] Source: cycle duration now uses the same one-second minimum as configured green timing, avoiding a hidden extra red interval on short green phases.
- [x] Source: serialized green, yellow and red durations are normalized before every signal-state evaluation, so invalid inspector values cannot create timing gaps.
- [x] Source: waypoint AI detects signal stop-line colliders and brakes for yellow/red while excluding signal colliders from generic obstacle avoidance.
- [x] Source: side-lane clearance uses non-alloc multi-hit queries and filters self-colliders, triggers and traffic-signal colliders before choosing an escape side.
- [x] Source: waypoint AI performs temporary smooth lane shifts around obstacles, applies a cooldown and returns toward its route lane after clearing.
- [x] Source: junction trigger controller serializes AI entry, applies configurable lane priority and releases the next waiting vehicle on exit.
- [x] Source: junction reservations count overlapping vehicle colliders, preventing a multi-collider car from releasing its slot before fully clearing the conflict zone; inactive drivers are cleaned up.
- [x] Source: junction arbitration opens a fresh short priority-claim window whenever a vehicle clears or becomes inactive, so simultaneous arrivals are ranked before the next reservation.
- [x] Source: a short configurable arbitration window collects near-simultaneous arrivals before selecting the highest-priority waiting vehicle.
- [x] Source: prototype AI rivals receive distinct configurable junction priorities so the arbitration queue can exercise priority ordering.
- [x] Source: waypoint AI, police pursuit, traffic-signal durations and junction claim windows now reject non-finite tuning values and clamp extreme ranges before gameplay.
- [x] Source: prototype scene builder creates a boulevard conflict-zone trigger and scene validator requires exactly one correctly configured junction reservation zone.
- [ ] Add production lane graphs, authored junction trigger zones for every district, robust multi-lane routing and varied civilian driving profiles; current lane-shift and priority-controller systems are prototype source only.
- [ ] Add full police route/path planning, multi-unit containment, pursuit escalation and robust collision/recovery behaviour; current predictive intercept is a basic prototype.
- [ ] Unity compile and play-test traffic flow, avoidance, deadlocks, police chase and pooled respawns; validate CPU/physics cost on Android.

**Phase 5 status:** Core waypoint AI, obstacle avoidance, recovery, timed traffic signal compliance and prototype police pursuit source are implemented and statically checked. Production lane/junction logic, advanced police behaviour and Unity/device play testing remain outstanding.

## Phase 6 — Racing Modes
- [x] Source: 15-mode catalog with explicit network-required flags for online race and private friend match.
- [x] Source: offline mode filtering and catalog integrity checks.
- [x] Source: reusable rulesets for circuit, street race, quick race, time trial, drag, drift, parking, police chase and driving challenges.
- [x] Source: ruleset validation for laps, checkpoint counts, solo challenge constraints and network reward isolation.
- [x] Source: ruleset validation rejects undefined enum values rather than silently treating unknown modes as valid.
- [x] Source: offline mode eligibility also rejects undefined enum values instead of treating them as offline-playable.
- [x] Source: checkpoint/lap race session with registered entrants only, countdown, race positions, finish handling and guarded career reward.
- [x] Source: AI rivals are disabled immediately when their final checkpoint/lap is completed, preventing finished cars from continuing to interfere with the race.
- [x] Source: race countdown and formatted finish times are bounded against invalid values. The results panel also resets and hides when another mode starts a fresh race. It briefly waits for special-mode rewards before displaying final totals. Restarting a race preserves its active special-mode result label and reward lock.
- [x] Source: competitors tied on the same checkpoint are ordered by their checkpoint arrival time, while finished racers retain finish-time ordering. Race session reconfiguration also clears any stale special-mode reward lock. Restart buttons preserve an active event but switch completed events back to free-race context.
- [x] Source: time-trial targets and saved records are validated; parking alignment/hold thresholds are normalized to safe minimums.
- [x] Source: drift scoring uses ground-plane speed and saturating score totals; drag race line/reward settings are bounded; parking HUD status handles a lost vehicle or target safely. Drift combos are banked safely when the scoring component is disabled.
- [x] Source: police chase configuration is normalized and reconfiguration resets stale chase state.
- [x] Source: ordinary race completion grants its standard race reward without silently advancing the 24-event career ladder; only CareerEventController completes a career event.
- [x] Source: drift combo scoring, drag launch/finish timing, time-trial target/best-time tracking, parking alignment/hold challenge and police chase prototype retained.
- [x] Source: offline championship standings with position points, event completion and one-time series reward.
- [x] Source: prototype scene now wires the 24-event career start flow and a five-event championship HUD that records the player's race position and safely releases the race reward lock. Championship results are guarded against duplicate submissions. Race results now show the actual career, story, time-trial or championship context instead of a generic career-complete label.
- [x] Source: Phase 6 static validation added to GitHub Actions.
- [ ] Wire each ruleset to authored routes, checkpoint transforms, AI entrants, mode-specific scene setup and results screens.
- [ ] Build complete challenge/event selection flow and validate race restart/pause/result UI across all modes.
- [ ] Online Race and Private Friend Match remain unavailable until a verified, sustainable multiplayer backend and end-to-end tests exist.
- [ ] Unity compile and play-test every mode, checkpoint order, lap transitions, reward guards, championship progression and Android touch/performance.

**Phase 6 status:** Core mode catalog, ruleset source, checkpoint race flow, specialist prototype challenges and offline championship scoring are implemented and statically checked. Complete playable route wiring, online multiplayer and Unity/device testing remain outstanding.

## Phase 7 — Career & Story
- [x] Source: 24 career events across eight chapters, with Pakistan-inspired districts and cash/reputation rewards.
- [x] Source: career event catalog integrity validation for count, chapter order, labels and non-negative rewards.
- [x] Source: explicit career event start/finish flow, one-time completion application and reward isolation from generic race rewards; the prototype scene now includes its start button and controller HUD.
- [x] Source: career catalog lookup returns no next event after all 24 events are complete, instead of repeating the final event.
- [x] Source: eight story chapters with objectives, rival names, intro/outro narrative lines, event types and chapter rewards.
- [x] Source: career events, story chapters and time trials cannot start while another special race mode owns the race reward lock, preventing overlapping race resets and duplicate rewards. Canceling or disabling an active special mode releases its lock and restores free-race result context. The championship HUD follows the same cleanup rule. These modes also refuse to interrupt an already-running race. Their HUD start buttons also reflect that shared availability state. Inactive controllers only release the lock they actually acquired, so disabling an idle mode cannot re-enable generic rewards during another active event.
- [x] Source: story catalog integrity validation and persistent completed-chapter progress.
- [x] Source: player cash, reputation and win counters use overflow-safe non-negative reward accumulation to avoid integer wraparound.
- [x] Source: story mission start gating, chapter unlock synchronization, one-time mission rewards and safe reward-state restoration on disable.
- [x] Source: career and story HUD controls display mission briefing, rival and event type.
- [x] Source: Phase 7 static validation added to GitHub Actions.
- [ ] Author and wire actual chapter-specific routes, rivals, cutscenes, dialogue/audio, mission triggers and district scenes; current narrative text is data, not a playable cinematic campaign.
- [ ] Add save-slot/profile migration, reward recovery after app interruption and full career/story menu navigation.
- [ ] Unity compile and play-test all 24 career events and eight story chapters, including restart, interruption, unlock and reward edge cases on Android.

**Phase 7 status:** Career progression and eight-chapter narrative mission source are implemented and statically checked. Actual chapter content/scene wiring, cinematic production and Unity/device testing remain outstanding.

## Phase 8 — Multiplayer
- [x] Source: backend-agnostic session state model for offline, room, race, results, disconnect and error states.
- [x] Source: private room settings validation (room code, track, player limit and laps).
- [x] Source: transport adapter contract for a future authenticated networking provider; no provider is bundled.
- [x] Source: host-only race start, minimum-player and all-ready gates.
- [x] Source: server roster validation for player IDs, duplicates and room capacity.
- [x] Source: joined clients can validate server rosters without locally-created room settings, and every accepted roster must include the local player identity.
- [x] Source: room codes and track IDs are trimmed before transport calls; verified results reject positions outside the 8-player room limit and non-finite finish times.
- [x] Source: room codes accept only 4–12 letters, digits or hyphens and are normalized to uppercase; track IDs are trimmed and bounded.
- [x] Source: host/readiness validation and temporary server start rejections preserve the multiplayer lobby so players can ready up and retry without recreating the room.
- [x] Source: server roster records validate and trim player IDs, display names and vehicle IDs, and enforce paint-index and ping bounds before exposing them to UI/gameplay.
- [x] Source: online result acceptance requires server verification fields and a matching local player ID; no client-side online rewards are granted.
- [x] Source: Phase 8 static validation added to GitHub Actions.
- [ ] Integrate a sustainable, free-tier-compatible multiplayer service with authentication, matchmaking, relay/transport, room persistence and abuse protection.
- [ ] Implement and test real-time vehicle state synchronization, latency handling, reconnects, race authority and server-signed results.
- [ ] Wire online/private friend lobby, invite/code sharing, race scene and result UI; verify Android-to-Android matches.
- [ ] Unity compile, multiplayer play tests, network interruption tests and Android device performance tests.

**Phase 8 status:** Backend-agnostic multiplayer session source and static checks are implemented. No networking provider is installed or connected, so online racing and private friend matches are not playable yet. Offline play remains the supported path.

## Phase 9 — Graphics & Optimization
- [x] Source: four graphics presets (Ultra HDR, High, Balanced and Performance) with post-processing, shadow and anti-aliasing controls.
- [x] Source: Android startup preset selection based on reported graphics memory, system RAM and processor count.
- [x] Source: player-selected graphics preset persists locally across launches, with a reset action to return to automatic device-based selection.
- [x] Source: invalid saved, serialized or runtime graphics preset enum values fall back to High rather than leaving an undefined active preset.
- [x] Source: runtime frame-time governor with sustained slow-frame downgrade and stable-frame recovery; no third-party package required.
- [x] Source: adaptive quality recovery stops at High on devices that cannot support Ultra HDR, avoiding repeated failed upgrade attempts.
- [x] Source: frame governor clamps invalid sample intervals, recovery/slow thresholds and sample counters before runtime evaluation.
- [x] Source: day/night cycle guards invalid duration values.
- [x] Source: weather controller clamps particle emission and controls rain/fog state.
- [x] Source: invalid serialized weather enum values are normalized to Clear before changing global fog and rain state.
- [x] Source: disabling the weather controller clears global fog and stops/clears rain particles so weather effects cannot leak into other scenes or modes.
- [x] Source: day/night time and duration reject NaN/infinite values; weather emission is bounded; runtime-created post-processing profiles are released when their manager is destroyed. Existing volume profiles are cloned into owned runtime instances, and missing profiles receive a safe default. External volume profiles are restored when the quality manager is removed.
- [x] Source: Phase 9 static validation added to GitHub Actions.
- [ ] Configure and verify the actual URP pipeline asset for HDR, render scale, MSAA, shadow cascades and mobile renderer settings; runtime camera flags alone do not enable HDR in an incompatible pipeline.
- [ ] Replace greybox/low-poly world and vehicle art with detailed original meshes, PBR materials, reflection probes, road decals, environment props and optimized LODs.
- [ ] Add production audio mix, engine layers, surface sounds, ambience and spatial tuning.
- [ ] Benchmark sustained FPS, memory, battery drain and thermal throttling on target Android devices; tune presets from real measurements.

**Phase 9 status:** Adaptive quality and frame-time control source are implemented and statically checked. This does not make current greybox assets photorealistic or guarantee HDR output; URP asset configuration, detailed art, audio and physical-device performance validation remain outstanding.

## Phase 10 — Final QA & Android Release
- [x] Source: final preflight checks Unity/package versions and Android build configuration.
- [x] Source: preflight runs Phase 1 and Phase 3–9 validators and separates source failures from release blockers.
- [x] Source: Unity batch-mode Android build entry point generates the prototype scene when missing and returns a non-zero exit code on build failure.
- [x] Source: APK verification script checks archive integrity, AArch64 ELF headers, DEX, package/API metadata and signature, then emits SHA-256.
- [x] Source: Unit tests cover valid AArch64 ELF64 and reject invalid class, endianness, machine and non-ELF data.
- [x] Source: GitHub Actions runs the Phase 10 preflight.
- [ ] Generate the prototype scene in Unity and verify Build Settings.
- [ ] Import/compile and play-test with Unity 6000.0.38f1 and Android Build Support.
- [ ] Build and sign an ARM64 APK; verify ZIP, manifest, minSdk, DEX, native libraries and signature.
- [ ] Install and test on a physical Android device; publish only a verified release artifact.

**Phase 10 status:** Static release preflight source is implemented. No generated Unity scene or verified APK is currently present; Unity compilation, APK build/signing and physical-device testing remain blocked and are not claimed as complete.

## Reporting rules
- **Source implemented** means code/configuration exists in the repository.
- **Static validation passed** means automated repository checks passed.
- **Unity validated** means the pinned Unity Editor imported and compiled the project and relevant scenes were tested.
- **Android validated** means a real APK was built, verified, installed and exercised on a physical device.
- Never present a static check as a Unity build or device test.
