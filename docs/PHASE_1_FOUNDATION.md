# Phase 1 — Core Foundation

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
- Packages/manifest.json declares URP and UGUI.
- Assets/Editor/PrototypeSceneBuilder.cs provides the prototype scene generator.
- Assets/Editor/AndroidBuildSetup.cs provides Android configuration and APK build menu items.
- tools/validate_source.py checks source hygiene and expected gameplay source presence.
- tools/validate_phase1.py checks the Phase 1 project and Android configuration contract.

## Unity Editor actions
1. Open the repository in Unity Hub using the pinned editor and Android Build Support.
2. Wait for package resolution and script compilation; fix all Console errors.
3. Run PSR > Create Prototype Scene.
4. Enter Play mode and verify the car, mobile controls, cameras and race HUD.
5. Run PSR > Android > Configure Android Build.
6. Build ARM64 APK and install it on a physical Android device.

## Exit criteria
Phase 1 can be declared fully complete only when all static checks pass, Unity imports and compiles without errors, the generated prototype scene runs, and an APK is built, verified and installed on a physical Android device. Static checks cannot establish those runtime results.
