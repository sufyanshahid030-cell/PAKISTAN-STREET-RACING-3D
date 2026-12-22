# Phase 1 — Core Foundation

## Prototype singleton and mode-catalog validation

The generated prototype scene validator requires exactly one instance of every
single-instance gameplay coordinator and HUD controller, including race, menu, pause,
results, quality, weather, garage, career, story, special-mode and police systems.
It also validates all three progression/mode catalogs before accepting the scene:
the 15-entry game-mode catalog must be non-null, unique, complete for the enum, have
non-empty labels/descriptions, and only Online Race and Private Friend Match may require
network service; the 24-event career catalog must contain valid ordered events across
all eight chapters; and the eight-chapter story catalog must contain complete mission
text, supported event types and non-negative rewards.

The Phase 1 static regression checks enforce these source contracts. These checks do
not replace running the editor validator on a Unity-generated scene or testing the
result in Play Mode and on Android hardware.


## Foundation decisions
- Engine: Unity 6, editor version 6000.0.38f1.
- Rendering: Universal Render Pipeline (URP) 17.0.3.
- UI: Unity UGUI 2.0.0.
- Platform: Android, landscape orientation.
- Application ID: com.sufyanshahid.psr3d.
- Android minimum: API 29.
- CPU architecture: ARM64.
- Scripting backend: IL2CPP.
- Prototype APK output: Builds/Android/PSR-Android-ARM64.apk.

## Repository entry points
- ProjectSettings/ProjectVersion.txt pins the Editor version.
- `ProjectSettings/ProjectSettings.asset` is currently absent from the tracked repository; the final preflight now reports this as a release blocker. Open the project with Unity 6000.0.38f1, allow Unity to initialize project settings, then save and commit the generated settings before claiming a complete Unity project.
- Packages/manifest.json declares URP and UGUI.
- Assets/Editor/PrototypeSceneBuilder.cs provides the prototype scene generator.
- Assets/Editor/AndroidBuildSetup.cs provides Android configuration and APK build menu items.
- tools/validate_source.py checks source hygiene and expected gameplay source presence.
- tools/validate_phase1.py checks the Phase 1 project and Android configuration contract.

## Prototype scene integration
The generated prototype scene now wires the day/night cycle to the sun and vehicle headlights, adds the adaptive mobile frame-rate governor beside the quality manager, and attaches PlayerProgression before configuring the race session so race rewards can bind to the player profile. The scene builder also creates the chase/cockpit cameras, mobile touch controls, checkpoint gates, AI rivals, HUD, race results and pause/restart UI.

These are source-level scene-builder integrations. They still require Unity import/compile and Play Mode validation before they can be treated as runtime-tested.

## Phase 1 scene acceptance validator

After opening the project in Unity 6.0.38f1, run **PSR → Validate Prototype Scene** from the Unity menu. The validator generates the prototype scene if it is missing, opens the saved scene, and checks the core vehicle, mobile controls, cameras, quality systems, day/night, weather, race session, HUD, pause/restart, EventSystem, seven touch controls, three race gates and player-plus-two-rival registration. It saves the validated scene and reports a clear pass/fail result in the Unity Console.

This editor-side validator is committed and covered by static source checks. It verifies that the scene hierarchy has no missing MonoBehaviour scripts, that the prototype starts in chase-camera mode with exactly one enabled gameplay camera and one enabled AudioListener, that only the chase camera carries the MainCamera tag, that both cameras target the primary display, and that the graphics manager controls both cameras. It also verifies that the main menu starts visible with its title, description, Play button and CanvasGroup wired; that the mobile HUD has one overlay Canvas, a landscape CanvasScaler and exactly one active EventSystem. Main-menu pause/resume now captures and restores the prior `Time.timeScale` on open, close and teardown, so it does not accidentally unpause a caller that was already paused. It has not itself been executed in Unity in this environment, so its result remains pending until the Unity Editor command is run successfully. Mobile hold controls track active pointer IDs independently, so releasing one finger cannot cancel a second finger still holding the same throttle, brake, steering, handbrake or nitro control; disabling or reconfiguring a control releases all tracked pointers.

## Race-session configuration safeguards

Race checkpoint count, lap count and countdown duration are normalized both when the
component loads and when Inspector values change. Spawn position and rotation reject
NaN/infinite values; invalid or zero-length rotations fall back to identity, and valid
rotations are normalized. Runtime configuration uses the same bounded limits so code
calling Configure cannot bypass the Inspector safeguards. Phase 6 static regression
checks cover these contracts; race countdown, checkpoint progression and restart still
need Unity Play Mode and Android device verification.

## Unity Editor actions
1. Open the repository in Unity Hub using the pinned editor and Android Build Support.
2. Wait for package resolution and script compilation; fix all Console errors.
3. Run PSR > Create Prototype Scene.
4. Enter Play mode and verify the car, mobile controls, cameras and race HUD.
5. Run PSR > Android > Configure Android Build and verify the Android settings in Player Settings. The APK build entry point now stops before building if the editor is not exactly Unity 6000.0.38f1 or if Android Build Support is unavailable; after applying Android settings it independently verifies package ID, API 29 minimum, ARM64-only architecture, IL2CPP, landscape-left orientation and APK (not AAB) output, then verifies that the build scene list contains exactly one enabled Prototype scene; install the matching Android Build Support, SDK & NDK Tools and OpenJDK modules first.
6. Do not create the release APK yet; signed APK generation, verification and physical-device installation are reserved for active Phase 7.

## Phase 1 exit criteria
Phase 1 is the core foundation milestone, not the final release milestone. It can be accepted when:
- All Phase 1 static checks pass.
- Unity 6 imports the project and compiles every C# script with zero errors.
- The generated prototype scene opens and runs in Play Mode.
- The player car, keyboard controls, mobile touch controls, chase/cockpit camera switching, race checkpoints, HUD, pause, restart and results flow pass a basic smoke test.
- Android build settings resolve to the required package ID, landscape orientation, API 29 minimum, ARM64 and IL2CPP.

The final production APK must not be built as a Phase 1 exit requirement. The user has set the release gate after all seven remaining phases are complete. Final APK build, archive/manifest/DEX/signature verification and physical Android installation testing belong to Phase 7. Static checks do not prove Unity compilation or runtime behavior.

The prototype scene validator also rejects an EventSystem without an enabled UI input module, preventing a scene that visually contains touch buttons but cannot receive Android pointer events from passing the release preflight.

Main-menu pause lifecycle also restores the captured time scale when the HUD component is disabled, and reapplies its pause state safely if the component is later re-enabled. This prevents a disabled menu object from leaving gameplay frozen and avoids overwriting the saved time scale during reactivation.


## World streaming safety update

The district streamer now sanitizes load radius, unload buffer and refresh interval both in the Inspector and at runtime. NaN and infinite values fall back to safe defaults and all values are bounded. Chunk entries that point to the streamer, one of its parents, the followed target or a parent containing the followed target are ignored, preventing a malformed chunk list from deactivating the streaming system or player. The Phase 4 static validator checks these guards. These are source-level safeguards; Unity Play Mode streaming and Android memory tests remain required.


The scene acceptance validator now also checks the menu hierarchy as a connected UI system: the menu controller and root must be on the primary HUD Canvas, the root must be a direct Canvas child with its CanvasGroup, and garage/career/settings/modes must be four distinct hidden direct children. It also verifies that the main menu's graphics and weather controls reference the actual scene HUD components. This catches broken serialized panel wiring and duplicate/reparented screens before Play Mode. These checks are source-reviewed and covered by the Phase 1 static validator; Unity execution remains pending.
