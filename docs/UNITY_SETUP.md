# Unity Project Setup (Android)

## Required free tools
- Unity Hub.
- Unity 6 LTS editor.
- Android Build Support module, including Android SDK & NDK Tools and OpenJDK.
- Git (optional if using GitHub Desktop or a Git client).

## Create the Unity project
1. In Unity Hub, create a new 3D (URP) project using a Unity 6 LTS editor.
2. Name it PakistanStreetRacing3D.
3. Close the editor before copying this repository Assets folder into the new project.
4. Copy the repository Assets folder into the project root. Keep the Assets/Scripts folder structure unchanged.
5. Open the project and wait for script compilation.
6. In Build Profiles, select Android and switch platform.
7. Set orientation to Landscape Left or Auto Rotation (landscape only).
8. Set Minimum API Level to Android 10 / API 29 or higher, and enable ARM64.
9. Add a scene to the build profile after the prototype scene has been created in the Unity Editor.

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
