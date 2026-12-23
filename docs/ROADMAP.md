# Development Roadmap

## Phase 0 — Repository bootstrap
- [x] Create repository documentation and scope.
- [ ] Add Unity project settings and source structure.
- [x] Add CI/static validation for repository hygiene (brace balance, duplicate type names and required source presence; not a Unity compile).

## Phase 1 — Driving vertical slice
- [x] Source: Rigidbody-based car controller.
- [x] Source: repaired malformed Awake/OnValidate blocks in vehicle, nitro and camera controllers that prevented C# compilation; initialization restored and static regression checks added.
- [x] Source: touch input bridge and hold controls (steer/throttle/brake/reverse/handbrake).
- [x] Source: chase and cockpit camera switching.
- [x] Source: camera follow collision recovery and validated tuning; malformed C# validation declarations corrected with a regression check.
- [x] Source: speedometer HUD.
- [x] Source: speed-responsive camera FOV restores the original lens value on disable/reconfigure, clamps all runtime FOV output, and sanitizes non-finite tuning values.
- [x] Source: camera switching handles missing/duplicate references, keeps the active camera and AudioListener paired, and restores a usable view if the switcher is disabled.
- [x] Source: driving HUD routes its input actions through the mobile input coordinator when available and clamps invalid speed display values; generated scene validation requires that binding.
- [x] Source: editor-generated test road and ordered checkpoint/finish gates.
- [x] Source: race timer and checkpoint progression HUD.
- [ ] Unity compile and generated-scene play test.
- [ ] Tune handling and test on Android device.
- [x] Source: pause/resume overlay and race restart with player reset.
- [x] Source: pause/resume transitions are idempotent and do not overwrite the active time scale on redundant resume/configure calls.
- [x] Source: opening the pause menu releases all held steering/throttle/brake/handbrake and nitro inputs to prevent unintended acceleration on resume.
- [x] Source: touch buttons arbitrate input by independent source so releasing accelerator cannot cancel a separately held reverse/brake/nitro/steering control.
- [x] Source: contradictory simultaneous forward/reverse requests resolve to neutral; remaining held pointers continue to own their controls until their final release.
- [x] Source: input ownership is cleared on pause, focus loss, disable and destruction; static regression checks cover all five mobile input channels.
- [x] Source: nitro charge, force, capacity, recharge and minimum-speed values are sanitized at initialization and every physics tick; missing Rigidbody and non-finite road speed shut boost down safely.
- [x] Source: nitro minimum-speed gating uses signed forward road speed, preventing charge loss while reversing or sliding laterally.
- [x] Source: nitro boost also respects the selected vehicle's sanitized top-speed cap; boost cannot continue accelerating beyond the configured road-speed limit.
- [x] Source: nitro's per-tick force is limited using planar velocity, planar-forward projection, Rigidbody mass and fixed timestep so one boost tick cannot overshoot the configured planar speed cap.
- [x] Source: drift scoring uses signed planar slip and forward motion, rejects reverse skids, sanitizes runtime tuning and banks an earned combo even when disabled during its grace window.
- [x] Source: drag launch speed uses signed planar forward motion, so airborne vertical velocity cannot falsely trigger a launch.
- [x] Source: direction-change and service braking are capped by the current planar stopping force, preventing a single braking tick from reversing velocity; road-direction checks and steering rotation ignore vertical airborne speed.
- [x] Source: race results overlay with replay action and player progression summary.
- [ ] Unity play-test of generated results overlay.

## Phase 2 — Core game systems
- [x] Source: 90-entry vehicle catalog, 20 paint swatches, persistent selection and controller performance application.
- [x] Source: prototype HUD controls for next/previous catalog car and paint selection on the test vehicle.
- [x] Source: procedural 3D vehicle preview with distinct Pakistan-market hatchback, sedan, pickup, van, SUV and sport silhouettes.
- [x] Source: local ownership flags, cash purchase checks and garage BUY control.
- [x] Source: starter cash grant for first-time profiles.
- [ ] Garage showroom presentation and model-accurate manufacturer meshes.
- [x] Source: offline cash, reputation, win count and eight-chapter unlock progression saved locally.
- [x] Source: local profile values are normalized on load/save; corrupt career progress is clamped to the validated 24-event catalog.
- [x] Source: unlocked chapter is reconciled to the next career event on load/save and advances when the previous chapter's event sequence is complete.
- [x] Source: race-finish reward grants cash and reputation once per completed race.
- [x] Source: 24 sequential Pakistan career events across eight chapters, with districts and escalating cash/reputation rewards.
- [x] Source: career/story controllers and both HUDs fail safely when catalog data is invalid, without dereferencing missing event/chapter data.
- [x] Source: race completion advances the next career event and persists chapter progress.
- [ ] Career event selection graph and reward balancing.
- [x] Source: versioned player-profile save schema migrates legacy key-based profiles without discarding existing cash, reputation, chapter, win or career-event progress; regression checks cover migration ordering and version stamping.
- [x] Source: ordered checkpoint validation and timed finish for a single test race.
- [x] Source: configurable multi-lap checkpoint progression in race session manager.
- [x] Source: race finish is restricted to the player vehicle; AI cannot trigger player race completion.
- [x] Source: results overlay displays completed career event, time, cash, wins, reputation and chapter.
- [ ] Circuit route and Unity validation.
- [ ] Audio, UI navigation and settings.
- [x] Source: reusable waypoint-following AI driver (no obstacle avoidance yet).
- [x] Source: waypoint AI now performs forward obstacle sensing and braking.
- [x] Source: traffic spawns with route-facing orientation and configurable spacing.
- [ ] Traffic lane discipline, overtaking, collision recovery and race opponent balancing.

## Phase 3 — World and content
- [x] Source: editor-generated Pakistan city greybox with boulevard/cross roads and placeholder building blocks.
- [ ] Art pass, local landmarks, traffic props and district-specific detail.
- [ ] Additive district loading and mobile optimization.
- [x] Source: 90-car roster including 30 Pakistan-market Suzuki, Toyota and Honda entries.
- [ ] Replace procedural placeholders with licensed/created model-accurate meshes and detail textures.
- [ ] Add paint/customization options toward 60+.
- [x] Source: 24-event career progression catalog spanning eight Pakistan-inspired chapters.
- [ ] Story cutscenes, dialogue and chapter-specific gameplay.
- [x] Source: configurable day/night lighting cycle in city blockout.
- [x] Source: automatic warm street lamps that switch on at night.
- [x] Source: traffic vehicle spot headlights that activate at night.
- [x] Source: boulevard and cross-avenue road markings in the city greybox.
- [x] Source: Ultra HDR camera/post-processing preset with ACES tonemapping, color grading, bloom and vignette.
- [x] Source: in-game Ultra HDR, High, Balanced and Performance graphics selector.
- [ ] Configure and verify HDR/shadows on the active URP Asset and supported Android hardware.
- [ ] Skybox, vehicle headlights, weather, police systems and final visual art pass.

## Phase 4 — Modes
- [x] Source: data catalog for all 15 planned game modes.
- [ ] Implement mode-specific gameplay, menus and event rules.
- [ ] Drift, drag and time trial.
- [x] Source: offline championship standings, bounded event counts/rewards, one-time series completion rewards and duplicate-result protection.
- [ ] Police chase, championship and driving challenges.
- [ ] Parking mode.
- [ ] Mode-specific QA and balancing.

## Phase 5 — Online (conditional)
- [ ] Evaluate genuinely free/maintainable networking and hosting.
- [ ] Add account/session abstraction without blocking offline play.
- [ ] Online race and private friend match.
- [ ] Abuse prevention, disconnect handling and privacy review.
- [ ] Do not ship online claims until end-to-end tests pass.

## Phase 6 — Release
- [ ] Android ARM64 build and install test.
- [ ] Verify minSdk 29, target/compile SDK, manifest and permissions.
- [ ] Verify APK/AAB signature, package metadata and archive integrity.
- [ ] Device QA, crash fixes and performance pass.
- [ ] Publish release notes and verified artifact.

## Definition of done
A phase is complete only after its code exists, relevant checks pass, and device/Unity validation is recorded. Documentation or placeholder assets alone do not count as a finished feature.

- [x] Source: traffic AI obstacle and side-clearance casts explicitly ignore trigger volumes; saturated NonAlloc hit buffers fall back to complete casts so dense traffic does not silently miss obstacles.

- [x] Source: police pursuit caches the player's Rigidbody at configuration, validates chase targets before starting and during physics updates, and deactivates pooled police vehicles if the target disappears or the controller is disabled; chase tuning is normalized in the Inspector.

- [x] Source: junction occupancy prunes destroyed/disabled AI references from overlap tracking without per-frame collection allocation; disabled AI colliders cannot re-enter the priority queue, and priority timing is normalized in the Inspector.

- [x] Source: traffic-spawner count/spacing values normalize in Inspector and runtime; police chase deactivates the previous roster before reconfiguration/restart and aborts safely if its configured police-body roster becomes inconsistent.

- [x] Source: AI forward sensing now shares one sphere-cast result between signal compliance and obstacle avoidance, computes adjacent-lane clearance only for the nearest obstacle, and clears vehicle inputs when the driver component is disabled; AI tuning also normalizes in the Inspector.

- [x] Source: AI lane selection now refuses lateral steering when both adjacent clearance probes report blocked space; the vehicle remains on its current line and slows instead of swerving into another obstruction.

- [x] Source: re-enabled pooled AI cars clear stale throttle/brake/steering and reset stuck-recovery, lane-offset and junction-permission state before resuming.

- [x] Source: traffic spawn positions now follow route arc length at the configured spacing instead of assuming waypoint indices are evenly spaced; non-loop routes stop at their end and loop routes wrap by measured route length.

- [x] Source: AI obstacle braking distance now scales with current planar vehicle speed, reaction time and a configurable stopping margin, so fast traffic begins slowing earlier instead of relying on one fixed short detection distance.

- [x] Source: traffic spawner now caps the active roster to the measured route capacity, preventing loop-route vehicles from wrapping onto duplicate spawn positions when configured spacing exceeds available road length.

- [x] Source hardening: fixed route-segment iteration in spawn-pose sampling and corrected non-loop capacity to count only positions strictly before the route endpoint; static validators now guard both cases.

- [x] Source safety: AI lane selection now checks each adjacent side independently against minimum clearance and only commits to a side that meets the safe-distance threshold; if neither side is clear, it holds its line and slows.

- [x] Source safety: AI stuck recovery checks rear clearance before reversing and re-checks every physics step, cancelling reverse and braking if a vehicle or obstacle enters the rear path; source validators cover the guard and saturated-cast fallback.

- [x] Source safety: AI lane-return merges now probe the adjacent space toward the route centre and hold the offset until minimum clearance is available, preventing a post-overtake sideswipe into occupied traffic.

- [x] Source safety: AI lane-return checks both lateral clearance and the forward-diagonal merge corridor before moving back toward its route lane, helping avoid merging into traffic approaching from behind/alongside in the destination lane.

- [x] Source safety: AI forward obstacle sensing now expands with current speed and reaction/stopping margin (bounded to 200 m), so the speed-aware braking model is not limited by the old fixed 9 m cast range.

- [x] Source safety: AI obstacle avoidance now checks both lateral clearance and the forward-diagonal entry corridor on each candidate side before changing lanes, avoiding a merge into a vehicle just ahead of the flank probe.

- [x] Source handling: AI cornering now scales throttle and braking progressively with waypoint turn severity, replacing the previous abrupt fixed-angle brake trigger; corner tuning values are finite-clamped and validator-covered.

- [x] Source handling: AI now holds an established overtake lane for a short configurable, finite-clamped clearance window after the obstacle leaves forward sensing, reducing immediate lane weaving before the safe lateral and forward-diagonal return checks run.

- [x] Source safety: when both passing sides are available, AI now ranks each by its weakest flank/forward-diagonal clearance, choosing the roomier complete corridor instead of favoring a side with a misleadingly wide flank gap.

- [x] Source safety: AI passing-lane entry and return checks now increase their required flank/diagonal clearance with vehicle speed using a finite-clamped lookahead interval, reducing high-speed lane changes into marginal gaps.

- [x] Source: registered race opponents receive a bounded, position-aware catch-up throttle multiplier; ambient traffic remains unaffected, and the pace adjustment is applied before progressive corner-speed control.

- [x] Source: registered AI race opponents now retain their bounded position-aware pace adjustment while approaching traffic; obstacle crawl throttle still takes priority as the detected gap closes, and ambient traffic receives no race boost.

- [x] Source: race AI difficulty is now configurable per session (0.75x–1.25x), applied only to registered AI rivals, and combined with bounded position-based catch-up pacing under a 1.35x final cap; obstacle crawl and corner braking still override excess pace.

- [x] Source: when both overtake corridors have effectively equal safe clearance, registered race rivals now choose a passing side from race-position parity to reduce same-side pack convergence; measured corridor clearance always overrides the tie-breaker, and ambient traffic retains its obstacle-based fallback.

- [x] Source: registered race rivals scale forward obstacle detection and braking reaction distance with AI difficulty (Easy reacts slightly later; Hard scans/reacts earlier); ambient traffic keeps the original timing and distance.

- [x] Source: story chapter completion now updates the profile's reward, reputation, win count and chapter progress through one guarded save operation; existing legacy story progress is imported into the versioned profile.
- [ ] Unity Play Mode verification of story completion, reload persistence and reward-once behavior.

- [x] Source: championship event count, event points, total score, run identity and best score are now persisted per series; reloading resumes at the next unplayed event.
- [x] Source: championship completion rewards use a profile-level unique reward claim, so a reload between reward save and series bookkeeping cannot pay the same completion twice.
- [x] Source: vehicle unlock purchases and per-car engine/handling/brake upgrades now write payment and ownership/level in one profile save transaction.
- [ ] Unity Play Mode verification of championship reload/reward recovery and garage purchase persistence on device.

- [x] Source: player profile schema is now version 2; legacy version-1 profiles are normalized on load and gain the persistent unique-reward claim ledger without losing career/story progress.

- [x] Source: garage startup now repairs invalid/unowned saved vehicle selections to the starter Mehran slot and persists normalized vehicle/paint indices, avoiding repeated bad selection on every launch.


## Career attempt history pass
- [x] Source: career wins and failed first-place attempts are recorded with chapter/event, finishing position and race time in a bounded 20-entry local history.
- [x] Source: corrupt history JSON falls back safely; positions and elapsed times are normalized before persistence.
- [x] Source: career HUD displays the latest recorded attempt; history is separate from progression rewards and cannot grant cash or unlocks.
- [ ] Unity scene wiring and on-device history display validation.


## Career HUD validation correction
- [x] Fixed malformed career HUD string concatenation that stopped source validation.
- [x] Updated garage transaction regression expectation to match the current non-negative upgrade-level guard.
- [ ] Unity Editor compile and Android HUD layout validation remain pending.


## Championship result-detail persistence pass
- [x] Source: championship saves and restores each event's finishing position and elapsed time alongside points.
- [x] Source: standings summary includes finishing place and formatted time when available.
- [x] Source: race HUD passes the measured race elapsed time to the series controller.
- [ ] Unity scene race-resume and HUD layout validation remain pending.


## Free-race placement rewards and result receipt
- [x] Free-race payouts now scale by finishing place: 1st Rs 500 / 25 reputation; 2nd Rs 300 / 15; 3rd Rs 150 / 8; other valid finishes Rs 50 / 2.
- [x] Wins increase only for first place; lower finishing positions no longer count as wins.
- [x] Last race position and payout are saved in profile schema version 3 and displayed on rewarded free-race result screens.
- [x] Invalid finishing positions are rejected; career events keep their separate reward path.
- [ ] Unity race simulation, result-panel layout and on-device save/reload checks remain pending.


## Race reward regression validation
- [x] Static Phase 6 validator now expects the position-based free-race reward entry point rather than the old fixed payout call.
- [x] Profile save-migration regression test updated to schema version 3 and verifies the new last-race receipt keys.


## Per-vehicle customization pass
- [x] Source: paint selection is saved independently for each vehicle, so each owned car restores its own custom color when selected.
- [x] Source: legacy single-paint profiles migrate the previous color to the saved current vehicle without copying it to every other car.
- [x] Static regression checks cover per-vehicle keys, save/load paths and migration behavior.
- [ ] Unity garage preview, paint renderer appearance and save/reload behavior remain to be verified in Play Mode and on Android.


## Wheel finish customization pass
- [x] Source: eight wheel finish colors are available in the garage catalog.
- [x] Source: each vehicle stores and restores its own wheel finish.
- [x] Source: procedural rim renderers and garage preview controls apply the selected finish.
- [x] Static regression test covers per-vehicle save/load and UI binding.
- [ ] Unity preview rendering and Android touch interaction remain unverified.


## Garage cosmetic profiles
- [x] Five per-vehicle spoiler profiles with saved selection.
- [x] Editable per-vehicle registration plate text with input sanitization and front/rear preview labels.
- [x] Prototype garage controls, source regression test and static Phase 3 validator updated.
- [ ] Validate TextMesh orientation, input keyboard/safe-area layout and spoiler fit in Unity/Android.


## Window tint and underglow pass
- [x] Six per-car window tint presets and glass renderer application.
- [x] Six per-car underglow presets with shared emissive material and four chassis strips.
- [x] Garage controls, source tests and Phase 3 validator updated.
- [ ] Verify mobile GPU cost, glass rendering and UI safe-area in Unity/Android.


## Garage tint, glow and mobile layout
- [x] Six per-car window tint presets and glass renderer application.
- [x] Six per-car underglow presets with shared emissive material and four chassis strips.
- [x] Scrollable garage viewport contains the customization and upgrade controls.
- [x] Garage controls, source tests and Phase 3 validator updated.
- [ ] Verify mobile GPU cost, glass rendering, touch scrolling and safe-area on Android.

- [x] Source: per-vehicle exhaust-tip and body-kit customization profiles with save/load and garage controls.
- [x] Source: animated emissive neon underglow using shared materials and property blocks; no per-strip realtime lights.
- [ ] Unity preview, fitment, shader and Android performance verification for exhaust/body-kit/neon cosmetics.

- [x] Source: procedural dashboard, steering, gear lever, front/rear seats, headrests and cabin ambient-light strips.
- [x] Source: five saved interior themes and five saved cabin-light profiles per vehicle; restore on vehicle selection.
- [ ] Unity visual validation of cabin geometry, transparency, material appearance and Android performance.
