# Unity Project Setup (Android)

## Required free tools
- Unity Hub.
- Unity 6 LTS editor.
- Android Build Support module, including Android SDK & NDK Tools and OpenJDK.
- Git (optional if using GitHub Desktop or a Git client).

## Open the project
1. Clone or download this repository to a computer that can run Unity Hub. The repository now includes `ProjectSettings/ProjectVersion.txt` and `Packages/manifest.json` for a Unity 6 URP project scaffold.
2. In Unity Hub, choose **Add** and select the repository folder `PAKISTAN-STREET-RACING-3D`.
3. Install the Unity Editor version shown in `ProjectSettings/ProjectVersion.txt` and its Android Build Support module, including Android SDK & NDK Tools and OpenJDK.
4. Open the project and wait for URP/UGUI packages to resolve and scripts to compile.
5. In the Unity Editor menu, choose **PSR → Create Prototype Scene**. This generates `Assets/Scenes/Prototype.unity` locally.
6. Choose **PSR → World → Create Pakistan City Blockout** to generate the separate city greybox scene. The city builder is not yet connected to the driving prototype as one seamless world.
7. In Build Profiles, select Android and switch platform.
8. Set orientation to Landscape Left or Auto Rotation (landscape only).
9. Set Minimum API Level to Android 10 / API 29 or higher, and enable ARM64.
10. Add `Assets/Scenes/Prototype.unity` to the Android build profile after generating it.

## Android APK build menu
After generating the prototype scene, run **PSR → Android → Configure Android Build**. This sets the application ID to `com.sufyanshahid.psr3d`, landscape orientation, minimum API 29, ARM64 architecture and IL2CPP scripting backend. Then run **PSR → Android → Build ARM64 APK**. Unity writes the output to `Builds/Android/PSR-Android-ARM64.apk`. The menu does not install Android Build Support for you; install that module in Unity Hub first. A successful APK still needs installation and real-device testing.

## Current input integration
ArcadeVehicleController supports keyboard input in the Editor/Standalone. For touch UI, attach MobileVehicleInput to the car and use HoldControlButton on UI elements:
- Left: hold sets steering to -1, release sets steering to 0.
- Right: hold sets steering to 1, release sets steering to 0.
- Throttle: hold sets throttle to 1, release sets throttle to 0.
- Brake: hold sets brake to 1, release sets brake to 0.
- Handbrake: hold enables handbrake, release disables it.

Attach VehicleCameraFollow to the chase camera and assign the car transform as target. Add VehicleCameraSwitcher to a scene object and assign chase/cockpit cameras. Attach CameraToggleButton to the camera UI button and assign the switcher.

## Important validation note
The scripts are source additions only. They have not been compiled by Unity or tested on an Android device in this environment. Treat any compile/build issue as unresolved until it is reproduced and fixed in Unity.

## Ultra HDR graphics setup
The prototype source now includes an Ultra HDR post-processing preset and an in-game graphics selector (Ultra HDR, High, Balanced and Performance). To get the intended look in Unity 6 URP:

1. Open the active Universal Render Pipeline Asset in Project Settings > Graphics (and the active Quality level if it uses a separate URP Asset).
2. Enable **HDR** on the URP Asset. Keep the renderer set to Universal Renderer.
3. Enable Main Light Shadows, set shadow resolution to High or Very High, and use 2–4 shadow cascades. Start with a 100–120 m shadow distance for the Ultra preset.
4. In the prototype scene, keep the directional sun as the main light and make sure the global volume is not excluded by the camera's volume layer mask.
5. Test Ultra HDR on the actual Android device. If frame rate or temperature is poor, use High or Balanced from the in-game GRAPHICS button.

The Ultra HDR preset enables camera HDR, ACES tonemapping, color grading, bloom and vignette, with a 4x MSAA request and 60 FPS target. Actual HDR output depends on the phone display, GPU, Android graphics driver and URP Asset; the preset cannot force a non-HDR display to become HDR. The current car/world meshes are still procedural greybox assets, so post-processing alone does not make them final photorealistic art. Use Performance or Balanced on lower-end devices to avoid overheating and frame drops.

### City blockout lighting
Run **PSR → World → Create Pakistan City Blockout** to regenerate the greybox. It now includes simple road markings and warm street lamps controlled by the day/night cycle. The lamps are intentionally shadowless to keep the prototype mobile-friendly. This is a lighting prototype, not a finished city art pass.

Traffic headlights are controlled by the same day/night cycle as the street lamps. Their spotlights are shadowless by design for mobile performance; tune range, intensity and beam angle in Unity after testing on the target phone.
