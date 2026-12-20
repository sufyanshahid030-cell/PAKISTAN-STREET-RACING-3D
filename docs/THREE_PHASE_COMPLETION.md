# Three-Phase Completion Plan

This plan groups all remaining work into three delivery phases. A phase is not considered production-complete merely because source files or static checks exist.

## Phase A — Playable Core and Scene Integration

### Source work
- Fix source-level compile blockers found during review.
- Wire driving, camera, quality, day/night, HUD and race systems into a reproducible prototype scene.
- Add regression checks for critical source integration.
- Keep Android configuration aligned to landscape, ARM64 and minSdk 29.

### Acceptance gates
- Unity 6 imports and compiles the complete project with zero C# errors.
- Prototype scene opens and runs in the Unity Editor.
- Steering, throttle, brake, reverse, handbrake, nitro, camera switching, race start, checkpoints, finish, pause and restart work.
- No missing-script or missing-reference errors.

### Current evidence
- Core source and prototype-scene builder exist.
- Day/night cycle and adaptive mobile frame-rate governor are now wired into the generated prototype scene.
- GitHub source-validation workflow passes static validators; this is not Unity compilation.

## Phase B — Content and Complete Gameplay

### Source and content work
- Replace greybox city blocks with authored Pakistan-inspired districts, roads, landmarks, signage, props and terrain.
- Add detailed, legally usable Pakistani-market vehicle models, interiors, audio and tuned handling.
- Complete traffic signals, lanes, junction rules, police pursuit and civilian traffic.
- Wire every advertised offline mode to playable routes, objectives, results and rewards.
- Finish career progression, all eight story chapters, rival encounters and save migration.
- Add accessibility, settings, pause/restart and robust save handling.

### Acceptance gates
- Each offline mode is playable end-to-end and repeatable.
- Career/story rewards cannot be duplicated by replay or reset.
- AI, traffic and world streaming remain stable during extended play.
- Asset licensing and Android performance budgets are reviewed.

## Phase C — Online, Optimization and Android Release

### Source and service work
- Select and integrate a real multiplayer transport/backend; the current transport interface alone is not online play.
- Implement room lifecycle, authentication/identity, server-authoritative results, disconnect recovery and abuse protection.
- Profile on representative Android devices; tune quality presets, memory, thermal behaviour, loading and frame pacing.
- Configure secure release signing outside the repository.
- Build and verify the ARM64 APK, then install and test on a physical Android device.

### Acceptance gates
- Online/private rooms pass multi-device tests against a live backend.
- Android release APK passes ZIP integrity, manifest, package ID, minSdk 29, ARM64 ELF, DEX and signature checks.
- Physical-device smoke, long-session, pause/resume, thermal and performance tests pass.
- Release APK and build metadata are published only after all gates pass.

## Current blockers and honest status

- No Unity Editor compilation has been run in this environment.
- No complete Unity play test has been run.
- The prototype city is greybox, and the garage catalogue is not a set of detailed OEM models.
- Online transport/backend is not connected.
- No release APK has been built, verified or installed on a phone.

The project must not be described as 100% complete until all three phases' acceptance gates pass.
