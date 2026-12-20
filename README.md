# PAKISTAN STREET RACING 3D

An Android-first, offline-first 3D open-world street racing game project.

## Project direction
- Platform: Android (ARM64 target; minimum Android API 29).
- Engine target: Unity 6 LTS, Universal Render Pipeline (URP), C#.
- Camera: switchable third-person chase and first-person cockpit.
- Play: offline single-player first; online features are designed behind an adapter and are not assumed to have free hosting.
- Budget: use free tools and services; no paid dependency is required by the core game.

## Planned game content
- 60+ cars with unlocks, tuning and visual customization.
- 15 modes: Career, Story, Free Roam, Quick Race, Circuit, Street Race, Drift, Drag, Time Trial, Police Chase, Championship, Online Race, Private Friend Match, Driving Challenges and Parking.
- Multiple Pakistan-inspired districts, traffic, day/night and weather.
- 8 story chapters, progression, garage, events and rewards.
- Touch-first driving controls and accessibility settings.

## Development status
This repository is at the initial project bootstrap stage. The design and implementation roadmap are documented, but a complete Unity project, verified Android build, and installable APK have **not** yet been produced.

## Build strategy
1. Install Unity Hub and Unity 6 LTS with Android Build Support (SDK/NDK and OpenJDK).
2. Create/open the Unity project using the Assets and ProjectSettings folders as they are added.
3. Implement and validate a single-car driving slice before scaling content.
4. Build and test on real Android hardware.
5. Add online multiplayer only after a sustainable free backend is verified.

See docs/GAME_DESIGN.md and docs/ROADMAP.md.
