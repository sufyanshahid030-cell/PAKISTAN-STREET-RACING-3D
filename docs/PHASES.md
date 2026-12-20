# Pakistan Street Racing 3D — 10-Phase Delivery Plan

This is the delivery contract for the Android-first game. A phase is not complete merely because a file or checklist exists. Source checks, Unity compilation, play testing and Android validation are reported separately.

## Phase 1 — Core Foundation
- [x] Unity 6 project version pinned (6000.0.38f1).
- [x] URP and UGUI package dependencies declared.
- [x] Android setup configures landscape, application ID, minimum API 29, ARM64 and IL2CPP.
- [x] Editor menu exists to generate the prototype scene.
- [x] Static foundation preflight added to CI.
- [ ] Open/import project in Unity and resolve all package/compiler errors.
- [ ] Generate prototype scene and verify it opens and plays.
- [ ] Build and install a signed ARM64 APK on a physical Android device.

**Phase 1 status:** Source/configuration foundation is present and statically checked. Full phase acceptance remains blocked by Unity Editor compilation, generated-scene play test and physical-device APK verification.

## Phase 2 — Driving Physics
Vehicle handling, suspension feel, braking, steering, drift, nitro and touch-control tuning.

## Phase 3 — Pakistani Cars & Garage
Pakistani-market Suzuki, Toyota and Honda priority; car models, garage, paint, upgrades and ownership.

## Phase 4 — Pakistan Open World
Connected districts, roads, landmarks, highways, environment streaming and world interaction.

## Phase 5 — Traffic & AI
Civilian traffic, racing rivals, police behaviour, obstacle avoidance, lane discipline and recovery.

## Phase 6 — Racing Modes
Race formats, rules, routes, checkpoints, results, drift, drag, time trial, parking and challenges.

## Phase 7 — Career & Story
Eight chapters, missions, progression, unlocks, rewards and narrative presentation.

## Phase 8 — Multiplayer
Online racing and private friend matches, only after a sustainable backend and end-to-end tests are available. Offline play must remain functional.

## Phase 9 — Graphics & Optimization
Materials, lighting, reflections, weather, day/night, audio, visual quality settings, thermal and frame-rate optimization.

## Phase 10 — Final QA & Android Release
Unity build, APK signing and integrity checks, manifest/API verification, install testing, device QA and release artifact.

## Reporting rules
- **Source implemented** means code/configuration exists in the repository.
- **Static validation passed** means automated repository checks passed.
- **Unity validated** means the pinned Unity Editor imported and compiled the project and relevant scenes were tested.
- **Android validated** means a real APK was built, verified, installed and exercised on a physical device.
- Never present a static check as a Unity build or device test.
