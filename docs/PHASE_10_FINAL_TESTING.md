# Phase 10 — Final QA & Android Release

## Automated repository preflight
Run from the project root:

```bash
python tools/final_preflight.py
```

The preflight runs source validators for Phases 1–9, checks the pinned Unity/package versions and Android build configuration, and reports release blockers separately from source failures. A successful preflight is **not** a Unity compile or an APK.

## Unity batch build command

After Unity 6000.0.38f1 and Android Build Support are installed and licensed, this entry point can generate the prototype scene if missing and run the Android build without interactive dialogs:

```bash
Unity -batchmode -quit -projectPath . -executeMethod AndroidBuildSetup.BuildArm64ApkBatch -logFile Builds/Android/unity-build.log
```

The command exits with a failure code if the Unity build fails. It still requires a valid Unity installation, Android toolchain and license. Configure signing securely in Unity before producing a distributable release. The build is written first to `Builds/Android/PSR-Android-ARM64.staging.apk`; only a successful, non-empty fresh build is copied to the final APK path. A failed build preserves the previous final APK and removes any partial staging file.

## APK integrity and signing verification

After Unity creates the APK, run this on a machine with Android SDK Build Tools (`aapt` and `apksigner`) on PATH:

```bash
python tools/verify_apk.py Builds/Android/PSR-Android-ARM64.apk
```

The verifier checks ZIP CRC, manifest presence, DEX bytecode, and confirms each ARM64 library is a 64-bit little-endian AArch64 ELF, then checks package ID, minSdk and APK signature before printing a SHA-256 checksum. Automated unit tests cover valid and invalid ELF architecture headers, APK archive structure, duplicate entries, root-level DEX placement, empty files, and streaming SHA-256. It fails closed if the Android SDK verification tools are unavailable. This is an artifact check, not gameplay/device QA.

## Current release gates
- [x] Static source validators are part of GitHub Actions.
- [x] Android build configuration declares package ID `com.sufyanshahid.psr3d`, landscape, min API 29, ARM64 and IL2CPP.
- [x] Editor script exists to generate `Assets/Scenes/Prototype.unity`.
- [ ] Open the project in Unity 6000.0.38f1 with Android Build Support, SDK/NDK and OpenJDK installed.
- [ ] Generate and save the prototype scene; verify it is included in Build Settings.
- [ ] Resolve every Unity import/compiler error and test the scene in Play mode.
- [ ] Build a signed ARM64 APK using a privately stored release keystore. Never commit keystore files or passwords.
- [ ] Run `tools/verify_apk.py` and verify APK ZIP integrity, Android manifest, package ID, minSdk 29, ARM64 native libraries, DEX files and signing certificate.
- [ ] Install and test on a physical Android 15 device: launch, touch controls, camera switching, driving, garage, race, pause/restart, graphics and thermal stability.
- [ ] Archive a tested APK and publish a release with a checksum.

## Current honest status
The repository has Android build setup and a prototype-scene generator, but no generated `Prototype.unity`, no checked-in `EditorBuildSettings.asset`, and no verified APK artifact. GitHub source validation cannot replace Unity Editor compilation or device testing. A real APK must not be advertised until the build and integrity/device gates above pass.
