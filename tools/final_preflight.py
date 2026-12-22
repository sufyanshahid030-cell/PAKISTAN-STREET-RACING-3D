#!/usr/bin/env python3
"""Phase 10 release preflight. Static checks only; never claims a Unity build."""
from pathlib import Path
import json
import subprocess
import sys

ROOT = Path(__file__).resolve().parents[1]
errors = []
blocked = []
passed = []

def require(condition, message):
    (passed if condition else errors).append(message)

def read(rel):
    path = ROOT / rel
    return path.read_text(encoding="utf-8") if path.is_file() else ""

version = read("ProjectSettings/ProjectVersion.txt")
require("6000.0.38f1" in version, "Pinned Unity Editor version is 6000.0.38f1")
project_settings = ROOT / "ProjectSettings/ProjectSettings.asset"
if project_settings.is_file():
    passed.append("Unity ProjectSettings.asset exists")
else:
    blocked.append("ProjectSettings/ProjectSettings.asset is not tracked; open the project in Unity 6000.0.38f1 and save project settings before release build")
try:
    manifest = json.loads(read("Packages/manifest.json"))
    deps = manifest.get("dependencies", {})
    require(deps.get("com.unity.render-pipelines.universal") == "17.0.3",
            "URP 17.0.3 package is declared")
    require(deps.get("com.unity.ugui") == "2.0.0", "UGUI 2.0.0 package is declared")
except (json.JSONDecodeError, AttributeError):
    errors.append("Packages/manifest.json is missing or invalid JSON")

setup = read("Assets/Editor/AndroidBuildSetup.cs")
for token, label in [
    ('"com.sufyanshahid.psr3d"', "Android application ID"),
    ("AndroidApiLevel29", "minimum Android API 29"),
    ("AndroidArchitecture.ARM64", "ARM64 target"),
    ("ScriptingImplementation.IL2CPP", "IL2CPP backend"),
    ("UIOrientation.LandscapeLeft", "landscape orientation"),
    ("BuildArm64ApkBatch", "non-interactive Unity batch build entry point"),
    ("BuildPipeline.BuildPlayer(options)", "Unity Android build pipeline invocation"),
    ('"Assets/Scenes/Prototype.unity"', "prototype scene build path"),
]:
    require(token in setup, f"Android build setup contains {label}")

verifier = ROOT / "tools/verify_apk.py"
require(verifier.is_file(), "APK integrity and signing verifier exists")

builder = read("Assets/Editor/PrototypeSceneBuilder.cs")
require(bool(builder), "Prototype scene generator source exists")
require('EditorSceneManager.SaveScene(scene, "Assets/Scenes/Prototype.unity")' in builder,
        "Prototype scene generator saves the expected build scene")

scene = ROOT / "Assets/Scenes/Prototype.unity"
build_settings = ROOT / "ProjectSettings/EditorBuildSettings.asset"
if scene.is_file():
    passed.append("Generated Prototype.unity scene exists")
else:
    blocked.append("Prototype.unity is not generated; run PSR > Create Prototype Scene in Unity Editor")
if build_settings.is_file():
    passed.append("EditorBuildSettings.asset exists")
else:
    blocked.append("EditorBuildSettings.asset is absent; AndroidBuildSetup populates it when building")

apk_files = list((ROOT / "Builds").rglob("*.apk")) if (ROOT / "Builds").exists() else []
if apk_files:
    passed.append(f"Found {len(apk_files)} APK artifact(s) in Builds/")
else:
    blocked.append("No APK artifact exists in the repository; no Android build has been produced")

validators = [
    "tools/validate_source.py",
    "tools/validate_phase1.py",
    "tools/validate_phase2.py",
    "tools/validate_phase3.py",
    "tools/validate_phase4.py",
    "tools/validate_phase5.py",
    "tools/validate_phase6.py",
    "tools/validate_phase7.py",
    "tools/validate_phase8.py",
    "tools/validate_phase9.py",
]
for rel in validators:
    path = ROOT / rel
    if not path.is_file():
        errors.append(f"Missing validator: {rel}")
        continue
    result = subprocess.run([sys.executable, str(path)], cwd=ROOT, capture_output=True, text=True)
    if result.returncode == 0:
        passed.append(f"{rel} passed")
    else:
        errors.append(f"{rel} failed: {(result.stdout + result.stderr).strip()[-1200:]}")

print("PHASE 10 — FINAL RELEASE PREFLIGHT")
for item in passed:
    print(f"PASS: {item}")
for item in blocked:
    print(f"BLOCKED: {item}")
for item in errors:
    print(f"FAIL: {item}")
print(f"SUMMARY: {len(passed)} passed, {len(blocked)} release gates blocked, {len(errors)} failed")
if errors:
    sys.exit(1)
