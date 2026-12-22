#!/usr/bin/env python3
"""Lightweight repository checks; this is not a substitute for Unity compilation."""
from pathlib import Path
import re
import sys
import json

root = Path(__file__).resolve().parents[1]
sources = sorted((root / "Assets").rglob("*.cs"))
errors = []
classes = {}

def strip_comments_and_literals(source):
    source = re.sub(r'/\*.*?\*/', '', source, flags=re.S)
    source = re.sub(r'//[^\n]*', '', source)
    source = re.sub(r'@"(?:""|[^"])*"', '""', source)
    source = re.sub(r'"(?:\\.|[^"\\])*"', '""', source)
    source = re.sub(r"'(?:\\.|[^'\\])*'", "''", source)
    return source

for path in sources:
    raw = path.read_text(encoding="utf-8")
    clean = strip_comments_and_literals(raw)
    depth = 0
    for line_no, line in enumerate(clean.splitlines(), 1):
        depth += line.count("{") - line.count("}")
        if depth < 0:
            errors.append(f"{path.relative_to(root)}:{line_no}: closing brace without opener")
            break
    if depth != 0:
        errors.append(f"{path.relative_to(root)}: unbalanced braces (final depth {depth})")
    if re.search(r'(?m)^\s*(?:private|public|protected|internal)\s+[^;{}]+\([^;{}]*\)\s*\n\s*(?:private|public|protected|internal)\s+', clean):
        errors.append(f"{path.relative_to(root)}: method declaration is immediately followed by another declaration without a body")
    if re.search(r'(?m)^ {8}\}\s*\n\s*\n {8}\{\s*$', clean):
        errors.append(f"{path.relative_to(root)}: orphaned class-level code block after a method")
    for match in re.finditer(r'\b(?:class|struct|enum)\s+(\w+)', clean):
        name = match.group(1)
        classes.setdefault(name, []).append(str(path.relative_to(root)))

for name, paths in classes.items():
    if len(paths) > 1:
        errors.append(f"duplicate type '{name}': " + ", ".join(paths))

required = [
    "Packages/manifest.json",
    "ProjectSettings/ProjectVersion.txt",
    "Assets/Scripts/Vehicle/ArcadeVehicleController.cs",
    "Assets/Scripts/Vehicle/VehicleHeadlightController.cs",
    "Assets/Scripts/UI/HeadlightHUD.cs",
    "Assets/Scripts/World/DayNightCycle.cs",
    "Assets/Editor/PrototypeSceneBuilder.cs",
    "Assets/Editor/AndroidBuildSetup.cs",
    "Assets/Scripts/Vehicle/NitroBoostController.cs",
    "Assets/Scripts/Modes/DriftScoreController.cs",
    "Assets/Scripts/UI/DriftScoreHUD.cs",
    "Assets/Scripts/UI/RacePositionHUD.cs",
    "Assets/Scripts/Modes/DragRaceController.cs",
    "Assets/Scripts/Modes/PoliceChaseController.cs",
    "Assets/Scripts/UI/PoliceChaseHUD.cs",
    "Assets/Scripts/Modes/StoryChapterCatalog.cs",
    "Assets/Scripts/Modes/StoryChapterController.cs",
    "Assets/Scripts/UI/StoryChapterHUD.cs",
    "Assets/Scripts/Modes/ParkingChallengeController.cs",
    "Assets/Scripts/UI/ParkingChallengeHUD.cs",
    "Assets/Scripts/World/WeatherController.cs",
    "Assets/Scripts/UI/WeatherHUD.cs",
    "Assets/Scripts/Modes/TimeTrialController.cs",
    "Assets/Scripts/UI/TimeTrialHUD.cs",
    "Assets/Scripts/UI/DragRaceHUD.cs",
]
for relative in required:
    if not (root / relative).is_file():
        errors.append(f"missing required source: {relative}")

# Weather effects must not permanently overwrite the scene lighting configuration.
time_trial_path = root / "Assets/Scripts/Modes/TimeTrialController.cs"
if time_trial_path.is_file():
    time_trial_source = time_trial_path.read_text(encoding="utf-8")
    for token in ("float.IsNaN(elapsed)", "float.IsInfinity(elapsed)", "resultTime > 0f && resultTime <= targetSeconds"):
        if token not in time_trial_source:
            errors.append(f"time trial accepts an invalid result: {token}")
weather_path = root / "Assets/Scripts/World/WeatherController.cs"
if weather_path.is_file():
    weather_source = weather_path.read_text(encoding="utf-8")
    for token in ("CaptureFogSettings()", "originalFogEnabled", "originalFogMode", "originalFogColor", "originalFogDensity", "RenderSettings.fog = originalFogEnabled"):
        if token not in weather_source:
            errors.append(f"weather controller does not restore scene fog state: {token}")
# Day/night and weather components must restore scene state and resume after streaming reactivation.
day_night_path = root / "Assets/Scripts/World/DayNightCycle.cs"
if day_night_path.is_file():
    day_night = day_night_path.read_text(encoding="utf-8")
    for token in ("CaptureOriginalLighting()", "originalAmbientLight", "originalSunRotation", "originalSunColor", "originalSunIntensity", "capturedSun", "private void OnEnable()", "private void OnDisable()", "RenderSettings.ambientLight = originalAmbientLight"):
        if token not in day_night:
            errors.append(f"day/night cycle does not restore/reapply scene lighting: {token}")
if weather_path.is_file():
    for token in ("private void OnEnable()", "if (capturedFogSettings) Apply(preset)"):
        if token not in weather_source:
            errors.append(f"weather preset does not resume after streaming reactivation: {token}")

manifest_path = root / "Packages/manifest.json"
if manifest_path.is_file():
    try:
        manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
        if "com.unity.render-pipelines.universal" not in manifest.get("dependencies", {}):
            errors.append("Unity package manifest is missing URP")
        if "com.unity.ugui" not in manifest.get("dependencies", {}):
            errors.append("Unity package manifest is missing UGUI")
    except (json.JSONDecodeError, OSError) as exc:
        errors.append(f"invalid Unity package manifest: {exc}")

# Catch accidentally committed escaped line breaks in executable C# source.
for path in sources:
    raw = path.read_text(encoding="utf-8")
    if r"\n        " in raw:
        errors.append(f"{path.relative_to(root)}: suspicious escaped newline between C# statements")

# Guard the recently added race and challenge progression behaviour against regressions.
race_hud_path = root / "Assets/Scripts/UI/RaceHUD.cs"
if race_hud_path.is_file():
    race_hud = race_hud_path.read_text(encoding="utf-8")
    for token in ("race.HasStarted", "race.CountdownRemaining", "Mathf.CeilToInt"):
        if token not in race_hud:
            errors.append(f"race HUD countdown display is missing: {token}")

race_session_path = root / "Assets/Scripts/Racing/RaceSessionManager.cs"
if race_session_path.is_file():
    race_session = race_session_path.read_text(encoding="utf-8")
    for token in ("countdownRemaining", "raceStarted", "if (!raceStarted", "CountdownRemaining", "countdownSeconds = IsFinite(countdownSeconds)", "countdownRemaining = Mathf.Clamp(countdownSeconds, 0f, 30f)", "float.IsInfinity(seconds)", "seconds = Mathf.Clamp(seconds, 0f, 599999f)"):
        if token not in race_session:
            errors.append(f"race countdown is missing: {token}")

race_session_text = race_session_path.read_text(encoding="utf-8") if race_session_path.is_file() else ""
if race_session_text and "CompetitorCount" not in race_session_text:
    errors.append("race session does not expose the live competitor count")
if race_session_text and "if (!competitors.TryGetValue(vehicleRoot, out progress)) return;" not in race_session_text:
    errors.append("race session allows unregistered traffic to enter race results")
if race_session_text and "WaypointAIDriver finishedDriver = vehicleRoot.GetComponent<WaypointAIDriver>();" not in race_session_text:
    errors.append("finished AI rivals are not stopped after completing the race")
if race_session_text and "if (finishedDriver != null) finishedDriver.enabled = false;" not in race_session_text:
    errors.append("race session does not disable a finished AI rival")

ai_driver_path = root / "Assets/Scripts/AI/WaypointAIDriver.cs"
if ai_driver_path.is_file():
    ai_driver = ai_driver_path.read_text(encoding="utf-8")
    for token in ("private bool TrySelectWaypoint()", "if (!TrySelectWaypoint())", "private float GetObstacleDistance(out float avoidanceSteer)", "vehicle.SetSteering(avoidanceSteer)", "laneShiftSteer", "nearestSteer = side", "GetSideClearance(origin, -transform.right)", "GetSideClearance(origin, transform.right)", "private float GetSideClearance(Vector3 origin, Vector3 direction)"):
        if token not in ai_driver:
            errors.append(f"AI waypoint/obstacle handling is missing: {token}")
    for token in ("public void ResetForRace()", "targetLaneOffset = 0f", "junctionAllowed = true", "body.velocity = Vector3.zero", "body.angularVelocity = Vector3.zero", "vehicle.ClearInputs()"):
        if token not in ai_driver:
            errors.append(f"reused AI vehicle reset is incomplete: {token}")
    if ai_driver.count("public void ResetForRace()") != 1:
        errors.append("AI driver must define exactly one ResetForRace method")
    if "spawnPosition = transform.position;" not in ai_driver or "spawnRotation = transform.rotation;" not in ai_driver:
        errors.append("AI route configuration must capture its own spawn pose before reset")
results_hud_path = root / "Assets/Scripts/UI/RaceResultsHUD.cs"
if results_hud_path.is_file():
    results_hud = results_hud_path.read_text(encoding="utf-8")
    if "race.GetRacePosition" not in results_hud or "race.CompetitorCount" not in results_hud:
        errors.append("race results do not display the final player position")
    if "race.ResultLabel" not in results_hud:
        errors.append("race results must display the actual event type instead of a fixed career label")
    if "if (!race.IsFinished)" not in results_hud or "panel.SetActive(false)" not in results_hud:
        errors.append("race results panel must hide and reset when a new race or mode starts")
    if "pendingShow = true" not in results_hud or "Time.unscaledTime + 0.1f" not in results_hud:
        errors.append("race results must allow event reward controllers to update before showing totals")
    if "race.CareerRewardsEnabled" not in results_hud or 'race.SetResultLabel("FREE RACE")' not in results_hud:
        errors.append("race results restart must preserve active special modes and clear completed mode labels")

position_hud_path = root / "Assets/Scripts/UI/RacePositionHUD.cs"
if position_hud_path.is_file():
    position_hud = position_hud_path.read_text(encoding="utf-8")
    if "race.CompetitorCount" not in position_hud:
        errors.append("race position HUD does not show the live competitor count")
prototype_builder_path = root / "Assets/Editor/PrototypeSceneBuilder.cs"
if prototype_builder_path.is_file():
    prototype_builder = prototype_builder_path.read_text(encoding="utf-8")
    if "race.RegisterCompetitor(CreateAIOpponent(" not in prototype_builder:
        errors.append("prototype scene does not register AI race competitors")
    if "return opponent.transform;" not in prototype_builder:
        errors.append("AI opponent builder does not return its transform")
if race_session_text and "registeredCompetitors" not in race_session_text:
    errors.append("race session does not preserve registered competitors on reset")
if race_session_text and ("registeredDrivers.Clear()" not in race_session_text or "registeredDrivers[i].enabled = false" not in race_session_text):
    errors.append("race session reconfiguration does not clear stale AI drivers")

if race_session_text:
    for token in ("registeredDrivers", "driver.enabled = raceStarted && !finished", "registeredDrivers[i].ResetForRace()", "registeredDrivers[i].enabled = raceStarted"):
        if token not in race_session_text:
            errors.append(f"AI countdown gating is missing: {token}")

time_trial_path = root / "Assets/Scripts/Modes/TimeTrialController.cs"
if time_trial_path.is_file():
    time_trial = time_trial_path.read_text(encoding="utf-8")
    for token in ("BestTimeKey", "PlayerPrefs.SetFloat", "bool newBest", "if (active || race == null || race.IsRunning || !race.CareerRewardsEnabled)", "if (active && race != null)", 'race.SetResultLabel("FREE RACE")', "private void OnDisable()", "race.SetCareerRewardsEnabled(true)", "float.IsNaN(target)", "Mathf.Clamp(target, 10f, 3600f)"):

        if token not in time_trial:
            errors.append(f"time trial record/replay is missing: {token}")

parking_path = root / "Assets/Scripts/Modes/ParkingChallengeController.cs"
if parking_path.is_file():
    parking = parking_path.read_text(encoding="utf-8")
    for token in ("maximumAngleError", "completed = false", "private void NormalizeSettings()", "private static float SafeFinite", "holdSecondsRequired = SafeFinite(holdSecondsRequired, 2f, 0.1f, 120f)", "PARKING TARGET UNAVAILABLE", "progression.AwardRace(600, 30)"):
        if token not in parking:
            errors.append(f"parking challenge replay/alignment is missing: {token}")
    if "RewardClaimedKey" in parking or "PlayerPrefs.GetInt" in parking:
        errors.append("parking challenge rewards must be repeatable after each successful run")

pause_path = root / "Assets/Scripts/UI/RacePauseMenu.cs"
if pause_path.is_file():
    pause_source = pause_path.read_text(encoding="utf-8")
    for token in ("private void OnDisable()", "previousTimeScale", "Time.timeScale = previousTimeScale", "public void Restart()", "race.ResetRace()", "private void OnApplicationFocus(bool hasFocus)", "private void OnApplicationPause(bool paused)", "race.CareerRewardsEnabled", 'race.SetResultLabel("FREE RACE")'):
        if token not in pause_source:
            errors.append(f"pause/restart safety is missing: {token}")

# Ensure runtime HUD reconfiguration detaches old button callbacks before rebinding.
for rel in (
    "Assets/Scripts/UI/CareerEventControllerHUD.cs",
    "Assets/Scripts/UI/StoryChapterHUD.cs",
    "Assets/Scripts/UI/ChampionshipHUD.cs",
    "Assets/Scripts/UI/PoliceChaseHUD.cs",
    "Assets/Scripts/UI/WeatherHUD.cs",
    "Assets/Scripts/UI/VisualQualityHUD.cs",
    "Assets/Scripts/UI/TimeTrialHUD.cs",
    "Assets/Scripts/UI/ParkingChallengeHUD.cs",
    "Assets/Scripts/UI/HeadlightHUD.cs",
    "Assets/Scripts/UI/RaceResultsHUD.cs",
    "Assets/Scripts/UI/RacePauseMenu.cs",
):
    path = root / rel
    if path.is_file():
        source = path.read_text(encoding="utf-8")
        if "RemoveListener" not in source or "OnDestroy" not in source:
            errors.append(f"HUD listener lifecycle is incomplete: {rel}")

garage_hud_path = root / "Assets/Scripts/Garage/GarageHUD.cs"
if garage_hud_path.is_file():
    garage_hud = garage_hud_path.read_text(encoding="utf-8")
    if "SelectionChanged -= OnSelectionChanged" not in garage_hud or "SelectionChanged += OnSelectionChanged" not in garage_hud:
        errors.append("garage HUD must detach and rebind selection notifications safely")

# Guard chase-camera smoothing and offset values against invalid serialized tuning.
camera_follow_path = root / "Assets/Scripts/Camera/VehicleCameraFollow.cs"
if camera_follow_path.is_file():
    camera_follow = camera_follow_path.read_text(encoding="utf-8")
    for token in ("private static float SafeFinite", "positionSmooth = SafeFinite(positionSmooth, 7f, 0.1f, 30f)", "rotationSmooth = SafeFinite(rotationSmooth, 9f, 0.1f, 30f)", "lookAhead = SafeFinite(lookAhead, 5f, 0f, 100f)", "SafeFinite(localOffset.z, -7.5f, -50f, 50f)"):
        if token not in camera_follow:
            errors.append(f"chase camera tuning safety is missing: {token}")

# Guard chase camera collision handling so the view does not pass through nearby world geometry.
if camera_follow_path.is_file():
    camera_follow = camera_follow_path.read_text(encoding="utf-8")
    for token in ("Physics.SphereCastNonAlloc", "collisionRadius = SafeFinite", "collisionPadding = SafeFinite", "QueryTriggerInteraction.Ignore", "hitCollider.transform.IsChildOf(followedTarget)", "hitCollider.attachedRigidbody == targetBody", "hitCount >= CollisionHits.Length", "Physics.SphereCastAll"):
        if token not in camera_follow:
            errors.append(f"chase camera collision avoidance is missing: {token}")

# Guard speed-responsive camera effects against vertical-velocity spikes.
speed_camera_path = root / "Assets/Scripts/Camera/SpeedCameraEffects.cs"
if speed_camera_path.is_file():
    speed_camera = speed_camera_path.read_text(encoding="utf-8")
    if "Vector3.ProjectOnPlane(vehicleBody.velocity, Vector3.up).magnitude * 3.6f" not in speed_camera:
        errors.append("speed camera FOV effect includes vertical airborne velocity")

# Guard Phase 2 mobile driving, nitro and camera behaviour.
nitro_path = root / "Assets/Scripts/Vehicle/NitroBoostController.cs"
if nitro_path.is_file():
    nitro_source = nitro_path.read_text(encoding="utf-8")
    if "Vector3.ProjectOnPlane(body.velocity, Vector3.up).magnitude * 3.6f" not in nitro_source:
        errors.append("nitro activation includes vertical airborne velocity")
    for token in ("charge = Mathf.Max(0f", "charge = Mathf.Min(1f", "body.AddForce(transform.forward * boostForce", "private static float SafeFinite", "capacitySeconds = SafeFinite(capacitySeconds, 5f, 1f, 120f)", "minimumSpeedKph = SafeFinite(minimumSpeedKph, 12f, 0f, 300f)", "private void OnDisable()", "requested = false", "IsBoosting = false"):
        if token not in nitro_source:
            errors.append(f"nitro boost/recharge behaviour is missing: {token}")

mobile_path = root / "Assets/Scripts/Vehicle/MobileVehicleInput.cs"
if mobile_path.is_file():
    mobile_source = mobile_path.read_text(encoding="utf-8")
    for token in ("SetLeftHeld", "SetRightHeld", "leftHeld == rightHeld", "ReleaseAll()", "nitro.SetBoost(false)", "private static float SafeAxis(float value)", "inputSuppressed", "vehicle.SetSteering(SafeAxis(value))", "vehicle.SetThrottle(SafeAxis(value))", "vehicle.SetBrake(SafeAxis(value))", "private void RefreshApplicationInputState()", "SetInputSuppressed(!applicationFocused || applicationPaused)", "private bool applicationFocused = true", "private bool applicationPaused"):
        if token not in mobile_source:
            errors.append(f"mobile driving input safety is missing: {token}")

speed_camera_path = root / "Assets/Scripts/Camera/SpeedCameraEffects.cs"
if speed_camera_path.is_file():
    speed_camera = speed_camera_path.read_text(encoding="utf-8")
    if "Vector3.ProjectOnPlane(vehicleBody.velocity, Vector3.up).magnitude * 3.6f" not in speed_camera:
        errors.append("speed camera FOV effect includes vertical airborne velocity")

# Guard the Phase 2 handling stability additions against accidental removal.
vehicle_path = root / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs"
if vehicle_path.is_file():
    vehicle_source = vehicle_path.read_text(encoding="utf-8")
    for token in ("private static float SafeRange", "steerInput = SafeRange(value, 0f, -1f, 1f)", "throttleInput = SafeRange(value, 0f, -1f, 1f)", "aerodynamicDrag", "downforce", "highSpeedSteeringScale",
                  "rollingResistance", "body.AddForce(Vector3.down * (aeroSpeed * aeroSpeed * downforce)",
                  "Mathf.Lerp(1f, highSpeedSteeringScale, NormalizedSpeed)"):
        if token not in vehicle_source:
            errors.append(f"vehicle stability/handling feature is missing: {token}")
    if "Vector3.ProjectOnPlane(body.velocity, Vector3.up).magnitude * 3.6f" not in vehicle_source:
        errors.append("vehicle speed readout includes vertical airborne velocity")

# Ensure the generated prototype actually wires the two new driving systems.
builder_path = root / "Assets/Editor/PrototypeSceneBuilder.cs"
if builder_path.is_file():
    builder = builder_path.read_text(encoding="utf-8")
    for token in ("AddComponent<NitroBoostController>()", "AddComponent<DriftScoreController>()",
                  "HoldControlButton.Control.Nitro", "driftHud.Configure", "positionHud.Configure", "dragRace.Configure", "dragHud.Configure",
                  "PoliceChaseController", "policeChase.Configure", "policeHud.Configure",
                  "StoryChapterController", "storyController.Configure", "storyHud.Configure",
                  "ParkingChallengeController", "parkingChallenge.Configure", "parkingHud.Configure",
                  "WeatherController", "weather.Configure", "weatherHud.Configure",
                  "TimeTrialController", "timeTrial.Configure", "timeTrialHud.Configure",
                  "CreatePrototypeCityBlocks", "CreateVehicleHeadlight",
                  "headlightController.Configure", "headlightHud.Configure",
                  "DayNightCycle", "dayNight.Configure(light, 900f)",
                  "MobileFrameRateGovernor"):
        if token not in builder:
            errors.append(f"prototype scene is missing integration: {token}")

android_builder = root / "Assets/Editor/AndroidBuildSetup.cs"
if android_builder.is_file():
    android_source = android_builder.read_text(encoding="utf-8")
    for token in ("AndroidApiLevel29", "AndroidArchitecture.ARM64", "ScriptingImplementation.IL2CPP",
                  "PSR/Android/Build ARM64 APK", "BuildPipeline.BuildPlayer"):
        if token not in android_source:
            errors.append(f"Android build setup is missing: {token}")


vehicle_path = root / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs"
if vehicle_path.is_file():
    vehicle_source = vehicle_path.read_text(encoding="utf-8")
    if "planarVelocity.sqrMagnitude > speedLimit * speedLimit" not in vehicle_source:
        errors.append("vehicle controller does not enforce its configured planar speed limit")
headlight_path = root / "Assets/Scripts/Vehicle/VehicleHeadlightController.cs"
if headlight_path.is_file():
    headlight_source = headlight_path.read_text(encoding="utf-8")
    for token in ("manualOverride", "public void SetAutomatic()", "if (manualOverride || dayNightCycle == null)", "Apply(!isEnabled)"):
        if token not in headlight_source:
            errors.append(f"headlight manual/automatic control is missing: {token}")

mobile_input_path = root / "Assets/Scripts/Vehicle/MobileVehicleInput.cs"
hold_button_path = root / "Assets/Scripts/UI/HoldControlButton.cs"
if mobile_input_path.is_file() and hold_button_path.is_file():
    mobile_input = mobile_input_path.read_text(encoding="utf-8")
    hold_button = hold_button_path.read_text(encoding="utf-8")
    for token in ("private void OnDisable()", "private void OnApplicationFocus(bool hasFocus)", "private void OnApplicationPause(bool paused)", "applicationFocused = hasFocus", "applicationPaused = paused", "SetInputSuppressed(!applicationFocused || applicationPaused)", "if (inputSuppressed) ReleaseAll()"):
        if token not in mobile_input:
            errors.append(f"mobile input interruption safety is missing: {token}")
    for token in ("SetLeftHeld", "SetRightHeld", "leftHeld == rightHeld"):
        if token not in mobile_input:
            errors.append(f"mobile steering multi-touch handling is missing: {token}")
    for token in ("input.SetLeftHeld(true)", "input.SetRightHeld(true)", "input.SetLeftHeld(false)", "input.SetRightHeld(false)"):
        if token not in hold_button:
            errors.append(f"directional touch release handling is missing: {token}")

# Guard the driving controller against using planar velocity before declaration.
vehicle_path = root / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs"
if vehicle_path.is_file():
    vehicle_source = vehicle_path.read_text(encoding="utf-8")
    fixed_start = vehicle_source.find("private void FixedUpdate()")
    fixed_end = vehicle_source.find("\n        public void ApplyGarageStats", fixed_start)
    fixed_body = vehicle_source[fixed_start:fixed_end] if fixed_start >= 0 and fixed_end > fixed_start else ""
    declaration = fixed_body.find("Vector3 planarVelocity =")
    first_use = fixed_body.find("planarVelocity.magnitude")
    if declaration < 0 or first_use < 0 or declaration > first_use:
        errors.append("vehicle FixedUpdate uses planarVelocity before its declaration")

if errors:
    print("\n".join("ERROR: " + item for item in errors))
    sys.exit(1)

print(f"Source hygiene checks passed for {len(sources)} C# files.")
print("Note: Unity Editor compilation and Android runtime tests are still required.")
, clean):
        errors.append(f"{path.relative_to(root)}: orphaned class-level code block after a method")
    for match in re.finditer(r'\b(?:class|struct|enum)\s+(\w+)', clean):
        name = match.group(1)
        classes.setdefault(name, []).append(str(path.relative_to(root)))

for name, paths in classes.items():
    if len(paths) > 1:
        errors.append(f"duplicate type '{name}': " + ", ".join(paths))

required = [
    "Packages/manifest.json",
    "ProjectSettings/ProjectVersion.txt",
    "Assets/Scripts/Vehicle/ArcadeVehicleController.cs",
    "Assets/Scripts/Vehicle/VehicleHeadlightController.cs",
    "Assets/Scripts/UI/HeadlightHUD.cs",
    "Assets/Scripts/World/DayNightCycle.cs",
    "Assets/Editor/PrototypeSceneBuilder.cs",
    "Assets/Editor/AndroidBuildSetup.cs",
    "Assets/Scripts/Vehicle/NitroBoostController.cs",
    "Assets/Scripts/Modes/DriftScoreController.cs",
    "Assets/Scripts/UI/DriftScoreHUD.cs",
    "Assets/Scripts/UI/RacePositionHUD.cs",
    "Assets/Scripts/Modes/DragRaceController.cs",
    "Assets/Scripts/Modes/PoliceChaseController.cs",
    "Assets/Scripts/UI/PoliceChaseHUD.cs",
    "Assets/Scripts/Modes/StoryChapterCatalog.cs",
    "Assets/Scripts/Modes/StoryChapterController.cs",
    "Assets/Scripts/UI/StoryChapterHUD.cs",
    "Assets/Scripts/Modes/ParkingChallengeController.cs",
    "Assets/Scripts/UI/ParkingChallengeHUD.cs",
    "Assets/Scripts/World/WeatherController.cs",
    "Assets/Scripts/UI/WeatherHUD.cs",
    "Assets/Scripts/Modes/TimeTrialController.cs",
    "Assets/Scripts/UI/TimeTrialHUD.cs",
    "Assets/Scripts/UI/DragRaceHUD.cs",
]
for relative in required:
    if not (root / relative).is_file():
        errors.append(f"missing required source: {relative}")

# Weather effects must not permanently overwrite the scene lighting configuration.
time_trial_path = root / "Assets/Scripts/Modes/TimeTrialController.cs"
if time_trial_path.is_file():
    time_trial_source = time_trial_path.read_text(encoding="utf-8")
    for token in ("float.IsNaN(elapsed)", "float.IsInfinity(elapsed)", "resultTime > 0f && resultTime <= targetSeconds"):
        if token not in time_trial_source:
            errors.append(f"time trial accepts an invalid result: {token}")
weather_path = root / "Assets/Scripts/World/WeatherController.cs"
if weather_path.is_file():
    weather_source = weather_path.read_text(encoding="utf-8")
    for token in ("CaptureFogSettings()", "originalFogEnabled", "originalFogMode", "originalFogColor", "originalFogDensity", "RenderSettings.fog = originalFogEnabled"):
        if token not in weather_source:
            errors.append(f"weather controller does not restore scene fog state: {token}")
# Day/night and weather components must restore scene state and resume after streaming reactivation.
day_night_path = root / "Assets/Scripts/World/DayNightCycle.cs"
if day_night_path.is_file():
    day_night = day_night_path.read_text(encoding="utf-8")
    for token in ("CaptureOriginalLighting()", "originalAmbientLight", "originalSunRotation", "originalSunColor", "originalSunIntensity", "capturedSun", "private void OnEnable()", "private void OnDisable()", "RenderSettings.ambientLight = originalAmbientLight"):
        if token not in day_night:
            errors.append(f"day/night cycle does not restore/reapply scene lighting: {token}")
if weather_path.is_file():
    for token in ("private void OnEnable()", "if (capturedFogSettings) Apply(preset)"):
        if token not in weather_source:
            errors.append(f"weather preset does not resume after streaming reactivation: {token}")

manifest_path = root / "Packages/manifest.json"
if manifest_path.is_file():
    try:
        manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
        if "com.unity.render-pipelines.universal" not in manifest.get("dependencies", {}):
            errors.append("Unity package manifest is missing URP")
        if "com.unity.ugui" not in manifest.get("dependencies", {}):
            errors.append("Unity package manifest is missing UGUI")
    except (json.JSONDecodeError, OSError) as exc:
        errors.append(f"invalid Unity package manifest: {exc}")

# Catch accidentally committed escaped line breaks in executable C# source.
for path in sources:
    raw = path.read_text(encoding="utf-8")
    if r"\n        " in raw:
        errors.append(f"{path.relative_to(root)}: suspicious escaped newline between C# statements")

# Guard the recently added race and challenge progression behaviour against regressions.
race_hud_path = root / "Assets/Scripts/UI/RaceHUD.cs"
if race_hud_path.is_file():
    race_hud = race_hud_path.read_text(encoding="utf-8")
    for token in ("race.HasStarted", "race.CountdownRemaining", "Mathf.CeilToInt"):
        if token not in race_hud:
            errors.append(f"race HUD countdown display is missing: {token}")

race_session_path = root / "Assets/Scripts/Racing/RaceSessionManager.cs"
if race_session_path.is_file():
    race_session = race_session_path.read_text(encoding="utf-8")
    for token in ("countdownRemaining", "raceStarted", "if (!raceStarted", "CountdownRemaining", "countdownSeconds = IsFinite(countdownSeconds)", "countdownRemaining = Mathf.Clamp(countdownSeconds, 0f, 30f)", "float.IsInfinity(seconds)", "seconds = Mathf.Clamp(seconds, 0f, 599999f)"):
        if token not in race_session:
            errors.append(f"race countdown is missing: {token}")

race_session_text = race_session_path.read_text(encoding="utf-8") if race_session_path.is_file() else ""
if race_session_text and "CompetitorCount" not in race_session_text:
    errors.append("race session does not expose the live competitor count")
if race_session_text and "if (!competitors.TryGetValue(vehicleRoot, out progress)) return;" not in race_session_text:
    errors.append("race session allows unregistered traffic to enter race results")
if race_session_text and "WaypointAIDriver finishedDriver = vehicleRoot.GetComponent<WaypointAIDriver>();" not in race_session_text:
    errors.append("finished AI rivals are not stopped after completing the race")
if race_session_text and "if (finishedDriver != null) finishedDriver.enabled = false;" not in race_session_text:
    errors.append("race session does not disable a finished AI rival")

ai_driver_path = root / "Assets/Scripts/AI/WaypointAIDriver.cs"
if ai_driver_path.is_file():
    ai_driver = ai_driver_path.read_text(encoding="utf-8")
    for token in ("private bool TrySelectWaypoint()", "if (!TrySelectWaypoint())", "private float GetObstacleDistance(out float avoidanceSteer)", "vehicle.SetSteering(avoidanceSteer)", "laneShiftSteer", "nearestSteer = side", "GetSideClearance(origin, -transform.right)", "GetSideClearance(origin, transform.right)", "private float GetSideClearance(Vector3 origin, Vector3 direction)"):
        if token not in ai_driver:
            errors.append(f"AI waypoint/obstacle handling is missing: {token}")
    for token in ("public void ResetForRace()", "targetLaneOffset = 0f", "junctionAllowed = true", "body.velocity = Vector3.zero", "body.angularVelocity = Vector3.zero", "vehicle.ClearInputs()"):
        if token not in ai_driver:
            errors.append(f"reused AI vehicle reset is incomplete: {token}")
    if ai_driver.count("public void ResetForRace()") != 1:
        errors.append("AI driver must define exactly one ResetForRace method")
    if "spawnPosition = transform.position;" not in ai_driver or "spawnRotation = transform.rotation;" not in ai_driver:
        errors.append("AI route configuration must capture its own spawn pose before reset")
results_hud_path = root / "Assets/Scripts/UI/RaceResultsHUD.cs"
if results_hud_path.is_file():
    results_hud = results_hud_path.read_text(encoding="utf-8")
    if "race.GetRacePosition" not in results_hud or "race.CompetitorCount" not in results_hud:
        errors.append("race results do not display the final player position")
    if "race.ResultLabel" not in results_hud:
        errors.append("race results must display the actual event type instead of a fixed career label")
    if "if (!race.IsFinished)" not in results_hud or "panel.SetActive(false)" not in results_hud:
        errors.append("race results panel must hide and reset when a new race or mode starts")
    if "pendingShow = true" not in results_hud or "Time.unscaledTime + 0.1f" not in results_hud:
        errors.append("race results must allow event reward controllers to update before showing totals")
    if "race.CareerRewardsEnabled" not in results_hud or 'race.SetResultLabel("FREE RACE")' not in results_hud:
        errors.append("race results restart must preserve active special modes and clear completed mode labels")

position_hud_path = root / "Assets/Scripts/UI/RacePositionHUD.cs"
if position_hud_path.is_file():
    position_hud = position_hud_path.read_text(encoding="utf-8")
    if "race.CompetitorCount" not in position_hud:
        errors.append("race position HUD does not show the live competitor count")
prototype_builder_path = root / "Assets/Editor/PrototypeSceneBuilder.cs"
if prototype_builder_path.is_file():
    prototype_builder = prototype_builder_path.read_text(encoding="utf-8")
    if "race.RegisterCompetitor(CreateAIOpponent(" not in prototype_builder:
        errors.append("prototype scene does not register AI race competitors")
    if "return opponent.transform;" not in prototype_builder:
        errors.append("AI opponent builder does not return its transform")
if race_session_text and "registeredCompetitors" not in race_session_text:
    errors.append("race session does not preserve registered competitors on reset")
if race_session_text and ("registeredDrivers.Clear()" not in race_session_text or "registeredDrivers[i].enabled = false" not in race_session_text):
    errors.append("race session reconfiguration does not clear stale AI drivers")

if race_session_text:
    for token in ("registeredDrivers", "driver.enabled = raceStarted && !finished", "registeredDrivers[i].ResetForRace()", "registeredDrivers[i].enabled = raceStarted"):
        if token not in race_session_text:
            errors.append(f"AI countdown gating is missing: {token}")

time_trial_path = root / "Assets/Scripts/Modes/TimeTrialController.cs"
if time_trial_path.is_file():
    time_trial = time_trial_path.read_text(encoding="utf-8")
    for token in ("BestTimeKey", "PlayerPrefs.SetFloat", "bool newBest", "if (active || race == null || race.IsRunning || !race.CareerRewardsEnabled)", "if (active && race != null)", 'race.SetResultLabel("FREE RACE")', "private void OnDisable()", "race.SetCareerRewardsEnabled(true)", "float.IsNaN(target)", "Mathf.Clamp(target, 10f, 3600f)"):

        if token not in time_trial:
            errors.append(f"time trial record/replay is missing: {token}")

parking_path = root / "Assets/Scripts/Modes/ParkingChallengeController.cs"
if parking_path.is_file():
    parking = parking_path.read_text(encoding="utf-8")
    for token in ("maximumAngleError", "completed = false", "private void NormalizeSettings()", "private static float SafeFinite", "holdSecondsRequired = SafeFinite(holdSecondsRequired, 2f, 0.1f, 120f)", "PARKING TARGET UNAVAILABLE", "progression.AwardRace(600, 30)"):
        if token not in parking:
            errors.append(f"parking challenge replay/alignment is missing: {token}")
    if "RewardClaimedKey" in parking or "PlayerPrefs.GetInt" in parking:
        errors.append("parking challenge rewards must be repeatable after each successful run")

pause_path = root / "Assets/Scripts/UI/RacePauseMenu.cs"
if pause_path.is_file():
    pause_source = pause_path.read_text(encoding="utf-8")
    for token in ("private void OnDisable()", "previousTimeScale", "Time.timeScale = previousTimeScale", "public void Restart()", "race.ResetRace()", "private void OnApplicationFocus(bool hasFocus)", "private void OnApplicationPause(bool paused)", "race.CareerRewardsEnabled", 'race.SetResultLabel("FREE RACE")'):
        if token not in pause_source:
            errors.append(f"pause/restart safety is missing: {token}")

# Ensure runtime HUD reconfiguration detaches old button callbacks before rebinding.
for rel in (
    "Assets/Scripts/UI/CareerEventControllerHUD.cs",
    "Assets/Scripts/UI/StoryChapterHUD.cs",
    "Assets/Scripts/UI/ChampionshipHUD.cs",
    "Assets/Scripts/UI/PoliceChaseHUD.cs",
    "Assets/Scripts/UI/WeatherHUD.cs",
    "Assets/Scripts/UI/VisualQualityHUD.cs",
    "Assets/Scripts/UI/TimeTrialHUD.cs",
    "Assets/Scripts/UI/ParkingChallengeHUD.cs",
    "Assets/Scripts/UI/HeadlightHUD.cs",
    "Assets/Scripts/UI/RaceResultsHUD.cs",
    "Assets/Scripts/UI/RacePauseMenu.cs",
):
    path = root / rel
    if path.is_file():
        source = path.read_text(encoding="utf-8")
        if "RemoveListener" not in source or "OnDestroy" not in source:
            errors.append(f"HUD listener lifecycle is incomplete: {rel}")

garage_hud_path = root / "Assets/Scripts/Garage/GarageHUD.cs"
if garage_hud_path.is_file():
    garage_hud = garage_hud_path.read_text(encoding="utf-8")
    if "SelectionChanged -= OnSelectionChanged" not in garage_hud or "SelectionChanged += OnSelectionChanged" not in garage_hud:
        errors.append("garage HUD must detach and rebind selection notifications safely")

# Guard chase-camera smoothing and offset values against invalid serialized tuning.
camera_follow_path = root / "Assets/Scripts/Camera/VehicleCameraFollow.cs"
if camera_follow_path.is_file():
    camera_follow = camera_follow_path.read_text(encoding="utf-8")
    for token in ("private static float SafeFinite", "positionSmooth = SafeFinite(positionSmooth, 7f, 0.1f, 30f)", "rotationSmooth = SafeFinite(rotationSmooth, 9f, 0.1f, 30f)", "lookAhead = SafeFinite(lookAhead, 5f, 0f, 100f)", "SafeFinite(localOffset.z, -7.5f, -50f, 50f)"):
        if token not in camera_follow:
            errors.append(f"chase camera tuning safety is missing: {token}")

# Guard chase camera collision handling so the view does not pass through nearby world geometry.
if camera_follow_path.is_file():
    camera_follow = camera_follow_path.read_text(encoding="utf-8")
    for token in ("Physics.SphereCastNonAlloc", "collisionRadius = SafeFinite", "collisionPadding = SafeFinite", "QueryTriggerInteraction.Ignore", "hitCollider.transform.IsChildOf(followedTarget)", "hitCollider.attachedRigidbody == targetBody", "hitCount >= CollisionHits.Length", "Physics.SphereCastAll"):
        if token not in camera_follow:
            errors.append(f"chase camera collision avoidance is missing: {token}")

# Guard speed-responsive camera effects against vertical-velocity spikes.
speed_camera_path = root / "Assets/Scripts/Camera/SpeedCameraEffects.cs"
if speed_camera_path.is_file():
    speed_camera = speed_camera_path.read_text(encoding="utf-8")
    if "Vector3.ProjectOnPlane(vehicleBody.velocity, Vector3.up).magnitude * 3.6f" not in speed_camera:
        errors.append("speed camera FOV effect includes vertical airborne velocity")

# Guard Phase 2 mobile driving, nitro and camera behaviour.
nitro_path = root / "Assets/Scripts/Vehicle/NitroBoostController.cs"
if nitro_path.is_file():
    nitro_source = nitro_path.read_text(encoding="utf-8")
    if "Vector3.ProjectOnPlane(body.velocity, Vector3.up).magnitude * 3.6f" not in nitro_source:
        errors.append("nitro activation includes vertical airborne velocity")
    for token in ("charge = Mathf.Max(0f", "charge = Mathf.Min(1f", "body.AddForce(transform.forward * boostForce", "private static float SafeFinite", "capacitySeconds = SafeFinite(capacitySeconds, 5f, 1f, 120f)", "minimumSpeedKph = SafeFinite(minimumSpeedKph, 12f, 0f, 300f)", "private void OnDisable()", "requested = false", "IsBoosting = false"):
        if token not in nitro_source:
            errors.append(f"nitro boost/recharge behaviour is missing: {token}")

mobile_path = root / "Assets/Scripts/Vehicle/MobileVehicleInput.cs"
if mobile_path.is_file():
    mobile_source = mobile_path.read_text(encoding="utf-8")
    for token in ("SetLeftHeld", "SetRightHeld", "leftHeld == rightHeld", "ReleaseAll()", "nitro.SetBoost(false)", "private static float SafeAxis(float value)", "inputSuppressed", "vehicle.SetSteering(SafeAxis(value))", "vehicle.SetThrottle(SafeAxis(value))", "vehicle.SetBrake(SafeAxis(value))", "private void RefreshApplicationInputState()", "SetInputSuppressed(!applicationFocused || applicationPaused)", "private bool applicationFocused = true", "private bool applicationPaused"):
        if token not in mobile_source:
            errors.append(f"mobile driving input safety is missing: {token}")

speed_camera_path = root / "Assets/Scripts/Camera/SpeedCameraEffects.cs"
if speed_camera_path.is_file():
    speed_camera = speed_camera_path.read_text(encoding="utf-8")
    if "Vector3.ProjectOnPlane(vehicleBody.velocity, Vector3.up).magnitude * 3.6f" not in speed_camera:
        errors.append("speed camera FOV effect includes vertical airborne velocity")

# Guard the Phase 2 handling stability additions against accidental removal.
vehicle_path = root / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs"
if vehicle_path.is_file():
    vehicle_source = vehicle_path.read_text(encoding="utf-8")
    for token in ("private static float SafeRange", "steerInput = SafeRange(value, 0f, -1f, 1f)", "throttleInput = SafeRange(value, 0f, -1f, 1f)", "aerodynamicDrag", "downforce", "highSpeedSteeringScale",
                  "rollingResistance", "body.AddForce(Vector3.down * (aeroSpeed * aeroSpeed * downforce)",
                  "Mathf.Lerp(1f, highSpeedSteeringScale, NormalizedSpeed)"):
        if token not in vehicle_source:
            errors.append(f"vehicle stability/handling feature is missing: {token}")
    if "Vector3.ProjectOnPlane(body.velocity, Vector3.up).magnitude * 3.6f" not in vehicle_source:
        errors.append("vehicle speed readout includes vertical airborne velocity")

# Ensure the generated prototype actually wires the two new driving systems.
builder_path = root / "Assets/Editor/PrototypeSceneBuilder.cs"
if builder_path.is_file():
    builder = builder_path.read_text(encoding="utf-8")
    for token in ("AddComponent<NitroBoostController>()", "AddComponent<DriftScoreController>()",
                  "HoldControlButton.Control.Nitro", "driftHud.Configure", "positionHud.Configure", "dragRace.Configure", "dragHud.Configure",
                  "PoliceChaseController", "policeChase.Configure", "policeHud.Configure",
                  "StoryChapterController", "storyController.Configure", "storyHud.Configure",
                  "ParkingChallengeController", "parkingChallenge.Configure", "parkingHud.Configure",
                  "WeatherController", "weather.Configure", "weatherHud.Configure",
                  "TimeTrialController", "timeTrial.Configure", "timeTrialHud.Configure",
                  "CreatePrototypeCityBlocks", "CreateVehicleHeadlight",
                  "headlightController.Configure", "headlightHud.Configure",
                  "DayNightCycle", "dayNight.Configure(light, 900f)",
                  "MobileFrameRateGovernor"):
        if token not in builder:
            errors.append(f"prototype scene is missing integration: {token}")

android_builder = root / "Assets/Editor/AndroidBuildSetup.cs"
if android_builder.is_file():
    android_source = android_builder.read_text(encoding="utf-8")
    for token in ("AndroidApiLevel29", "AndroidArchitecture.ARM64", "ScriptingImplementation.IL2CPP",
                  "PSR/Android/Build ARM64 APK", "BuildPipeline.BuildPlayer"):
        if token not in android_source:
            errors.append(f"Android build setup is missing: {token}")


vehicle_path = root / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs"
if vehicle_path.is_file():
    vehicle_source = vehicle_path.read_text(encoding="utf-8")
    if "planarVelocity.sqrMagnitude > speedLimit * speedLimit" not in vehicle_source:
        errors.append("vehicle controller does not enforce its configured planar speed limit")
headlight_path = root / "Assets/Scripts/Vehicle/VehicleHeadlightController.cs"
if headlight_path.is_file():
    headlight_source = headlight_path.read_text(encoding="utf-8")
    for token in ("manualOverride", "public void SetAutomatic()", "if (manualOverride || dayNightCycle == null)", "Apply(!isEnabled)"):
        if token not in headlight_source:
            errors.append(f"headlight manual/automatic control is missing: {token}")

mobile_input_path = root / "Assets/Scripts/Vehicle/MobileVehicleInput.cs"
hold_button_path = root / "Assets/Scripts/UI/HoldControlButton.cs"
if mobile_input_path.is_file() and hold_button_path.is_file():
    mobile_input = mobile_input_path.read_text(encoding="utf-8")
    hold_button = hold_button_path.read_text(encoding="utf-8")
    for token in ("private void OnDisable()", "private void OnApplicationFocus(bool hasFocus)", "private void OnApplicationPause(bool paused)", "applicationFocused = hasFocus", "applicationPaused = paused", "SetInputSuppressed(!applicationFocused || applicationPaused)", "if (inputSuppressed) ReleaseAll()"):
        if token not in mobile_input:
            errors.append(f"mobile input interruption safety is missing: {token}")
    for token in ("SetLeftHeld", "SetRightHeld", "leftHeld == rightHeld"):
        if token not in mobile_input:
            errors.append(f"mobile steering multi-touch handling is missing: {token}")
    for token in ("input.SetLeftHeld(true)", "input.SetRightHeld(true)", "input.SetLeftHeld(false)", "input.SetRightHeld(false)"):
        if token not in hold_button:
            errors.append(f"directional touch release handling is missing: {token}")

# Guard the driving controller against using planar velocity before declaration.
vehicle_path = root / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs"
if vehicle_path.is_file():
    vehicle_source = vehicle_path.read_text(encoding="utf-8")
    fixed_start = vehicle_source.find("private void FixedUpdate()")
    fixed_end = vehicle_source.find("\n        public void ApplyGarageStats", fixed_start)
    fixed_body = vehicle_source[fixed_start:fixed_end] if fixed_start >= 0 and fixed_end > fixed_start else ""
    declaration = fixed_body.find("Vector3 planarVelocity =")
    first_use = fixed_body.find("planarVelocity.magnitude")
    if declaration < 0 or first_use < 0 or declaration > first_use:
        errors.append("vehicle FixedUpdate uses planarVelocity before its declaration")

if errors:
    print("\n".join("ERROR: " + item for item in errors))
    sys.exit(1)

print(f"Source hygiene checks passed for {len(sources)} C# files.")
print("Note: Unity Editor compilation and Android runtime tests are still required.")
, clean):
        errors.append(f"{path.relative_to(root)}: orphaned class-level code block after a method")
    for match in re.finditer(r'\b(?:class|struct|enum)\s+(\w+)', clean):
        name = match.group(1)
        classes.setdefault(name, []).append(str(path.relative_to(root)))

for name, paths in classes.items():
    if len(paths) > 1:
        errors.append(f"duplicate type '{name}': " + ", ".join(paths))

required = [
    "Packages/manifest.json",
    "ProjectSettings/ProjectVersion.txt",
    "Assets/Scripts/Vehicle/ArcadeVehicleController.cs",
    "Assets/Scripts/Vehicle/VehicleHeadlightController.cs",
    "Assets/Scripts/UI/HeadlightHUD.cs",
    "Assets/Scripts/World/DayNightCycle.cs",
    "Assets/Editor/PrototypeSceneBuilder.cs",
    "Assets/Editor/AndroidBuildSetup.cs",
    "Assets/Scripts/Vehicle/NitroBoostController.cs",
    "Assets/Scripts/Modes/DriftScoreController.cs",
    "Assets/Scripts/UI/DriftScoreHUD.cs",
    "Assets/Scripts/UI/RacePositionHUD.cs",
    "Assets/Scripts/Modes/DragRaceController.cs",
    "Assets/Scripts/Modes/PoliceChaseController.cs",
    "Assets/Scripts/UI/PoliceChaseHUD.cs",
    "Assets/Scripts/Modes/StoryChapterCatalog.cs",
    "Assets/Scripts/Modes/StoryChapterController.cs",
    "Assets/Scripts/UI/StoryChapterHUD.cs",
    "Assets/Scripts/Modes/ParkingChallengeController.cs",
    "Assets/Scripts/UI/ParkingChallengeHUD.cs",
    "Assets/Scripts/World/WeatherController.cs",
    "Assets/Scripts/UI/WeatherHUD.cs",
    "Assets/Scripts/Modes/TimeTrialController.cs",
    "Assets/Scripts/UI/TimeTrialHUD.cs",
    "Assets/Scripts/UI/DragRaceHUD.cs",
]
for relative in required:
    if not (root / relative).is_file():
        errors.append(f"missing required source: {relative}")

# Weather effects must not permanently overwrite the scene lighting configuration.
time_trial_path = root / "Assets/Scripts/Modes/TimeTrialController.cs"
if time_trial_path.is_file():
    time_trial_source = time_trial_path.read_text(encoding="utf-8")
    for token in ("float.IsNaN(elapsed)", "float.IsInfinity(elapsed)", "resultTime > 0f && resultTime <= targetSeconds"):
        if token not in time_trial_source:
            errors.append(f"time trial accepts an invalid result: {token}")
weather_path = root / "Assets/Scripts/World/WeatherController.cs"
if weather_path.is_file():
    weather_source = weather_path.read_text(encoding="utf-8")
    for token in ("CaptureFogSettings()", "originalFogEnabled", "originalFogMode", "originalFogColor", "originalFogDensity", "RenderSettings.fog = originalFogEnabled"):
        if token not in weather_source:
            errors.append(f"weather controller does not restore scene fog state: {token}")
# Day/night and weather components must restore scene state and resume after streaming reactivation.
day_night_path = root / "Assets/Scripts/World/DayNightCycle.cs"
if day_night_path.is_file():
    day_night = day_night_path.read_text(encoding="utf-8")
    for token in ("CaptureOriginalLighting()", "originalAmbientLight", "originalSunRotation", "originalSunColor", "originalSunIntensity", "capturedSun", "private void OnEnable()", "private void OnDisable()", "RenderSettings.ambientLight = originalAmbientLight"):
        if token not in day_night:
            errors.append(f"day/night cycle does not restore/reapply scene lighting: {token}")
if weather_path.is_file():
    for token in ("private void OnEnable()", "if (capturedFogSettings) Apply(preset)"):
        if token not in weather_source:
            errors.append(f"weather preset does not resume after streaming reactivation: {token}")

manifest_path = root / "Packages/manifest.json"
if manifest_path.is_file():
    try:
        manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
        if "com.unity.render-pipelines.universal" not in manifest.get("dependencies", {}):
            errors.append("Unity package manifest is missing URP")
        if "com.unity.ugui" not in manifest.get("dependencies", {}):
            errors.append("Unity package manifest is missing UGUI")
    except (json.JSONDecodeError, OSError) as exc:
        errors.append(f"invalid Unity package manifest: {exc}")

# Catch accidentally committed escaped line breaks in executable C# source.
for path in sources:
    raw = path.read_text(encoding="utf-8")
    if r"\n        " in raw:
        errors.append(f"{path.relative_to(root)}: suspicious escaped newline between C# statements")

# Guard the recently added race and challenge progression behaviour against regressions.
race_hud_path = root / "Assets/Scripts/UI/RaceHUD.cs"
if race_hud_path.is_file():
    race_hud = race_hud_path.read_text(encoding="utf-8")
    for token in ("race.HasStarted", "race.CountdownRemaining", "Mathf.CeilToInt"):
        if token not in race_hud:
            errors.append(f"race HUD countdown display is missing: {token}")

race_session_path = root / "Assets/Scripts/Racing/RaceSessionManager.cs"
if race_session_path.is_file():
    race_session = race_session_path.read_text(encoding="utf-8")
    for token in ("countdownRemaining", "raceStarted", "if (!raceStarted", "CountdownRemaining", "countdownSeconds = IsFinite(countdownSeconds)", "countdownRemaining = Mathf.Clamp(countdownSeconds, 0f, 30f)", "float.IsInfinity(seconds)", "seconds = Mathf.Clamp(seconds, 0f, 599999f)"):
        if token not in race_session:
            errors.append(f"race countdown is missing: {token}")

race_session_text = race_session_path.read_text(encoding="utf-8") if race_session_path.is_file() else ""
if race_session_text and "CompetitorCount" not in race_session_text:
    errors.append("race session does not expose the live competitor count")
if race_session_text and "if (!competitors.TryGetValue(vehicleRoot, out progress)) return;" not in race_session_text:
    errors.append("race session allows unregistered traffic to enter race results")
if race_session_text and "WaypointAIDriver finishedDriver = vehicleRoot.GetComponent<WaypointAIDriver>();" not in race_session_text:
    errors.append("finished AI rivals are not stopped after completing the race")
if race_session_text and "if (finishedDriver != null) finishedDriver.enabled = false;" not in race_session_text:
    errors.append("race session does not disable a finished AI rival")

ai_driver_path = root / "Assets/Scripts/AI/WaypointAIDriver.cs"
if ai_driver_path.is_file():
    ai_driver = ai_driver_path.read_text(encoding="utf-8")
    for token in ("private bool TrySelectWaypoint()", "if (!TrySelectWaypoint())", "private float GetObstacleDistance(out float avoidanceSteer)", "vehicle.SetSteering(avoidanceSteer)", "laneShiftSteer", "nearestSteer = side", "GetSideClearance(origin, -transform.right)", "GetSideClearance(origin, transform.right)", "private float GetSideClearance(Vector3 origin, Vector3 direction)"):
        if token not in ai_driver:
            errors.append(f"AI waypoint/obstacle handling is missing: {token}")
    for token in ("public void ResetForRace()", "targetLaneOffset = 0f", "junctionAllowed = true", "body.velocity = Vector3.zero", "body.angularVelocity = Vector3.zero", "vehicle.ClearInputs()"):
        if token not in ai_driver:
            errors.append(f"reused AI vehicle reset is incomplete: {token}")
    if ai_driver.count("public void ResetForRace()") != 1:
        errors.append("AI driver must define exactly one ResetForRace method")
    if "spawnPosition = transform.position;" not in ai_driver or "spawnRotation = transform.rotation;" not in ai_driver:
        errors.append("AI route configuration must capture its own spawn pose before reset")
results_hud_path = root / "Assets/Scripts/UI/RaceResultsHUD.cs"
if results_hud_path.is_file():
    results_hud = results_hud_path.read_text(encoding="utf-8")
    if "race.GetRacePosition" not in results_hud or "race.CompetitorCount" not in results_hud:
        errors.append("race results do not display the final player position")
    if "race.ResultLabel" not in results_hud:
        errors.append("race results must display the actual event type instead of a fixed career label")
    if "if (!race.IsFinished)" not in results_hud or "panel.SetActive(false)" not in results_hud:
        errors.append("race results panel must hide and reset when a new race or mode starts")
    if "pendingShow = true" not in results_hud or "Time.unscaledTime + 0.1f" not in results_hud:
        errors.append("race results must allow event reward controllers to update before showing totals")
    if "race.CareerRewardsEnabled" not in results_hud or 'race.SetResultLabel("FREE RACE")' not in results_hud:
        errors.append("race results restart must preserve active special modes and clear completed mode labels")

position_hud_path = root / "Assets/Scripts/UI/RacePositionHUD.cs"
if position_hud_path.is_file():
    position_hud = position_hud_path.read_text(encoding="utf-8")
    if "race.CompetitorCount" not in position_hud:
        errors.append("race position HUD does not show the live competitor count")
prototype_builder_path = root / "Assets/Editor/PrototypeSceneBuilder.cs"
if prototype_builder_path.is_file():
    prototype_builder = prototype_builder_path.read_text(encoding="utf-8")
    if "race.RegisterCompetitor(CreateAIOpponent(" not in prototype_builder:
        errors.append("prototype scene does not register AI race competitors")
    if "return opponent.transform;" not in prototype_builder:
        errors.append("AI opponent builder does not return its transform")
if race_session_text and "registeredCompetitors" not in race_session_text:
    errors.append("race session does not preserve registered competitors on reset")
if race_session_text and ("registeredDrivers.Clear()" not in race_session_text or "registeredDrivers[i].enabled = false" not in race_session_text):
    errors.append("race session reconfiguration does not clear stale AI drivers")

if race_session_text:
    for token in ("registeredDrivers", "driver.enabled = raceStarted && !finished", "registeredDrivers[i].ResetForRace()", "registeredDrivers[i].enabled = raceStarted"):
        if token not in race_session_text:
            errors.append(f"AI countdown gating is missing: {token}")

time_trial_path = root / "Assets/Scripts/Modes/TimeTrialController.cs"
if time_trial_path.is_file():
    time_trial = time_trial_path.read_text(encoding="utf-8")
    for token in ("BestTimeKey", "PlayerPrefs.SetFloat", "bool newBest", "if (active || race == null || race.IsRunning || !race.CareerRewardsEnabled)", "if (active && race != null)", 'race.SetResultLabel("FREE RACE")', "private void OnDisable()", "race.SetCareerRewardsEnabled(true)", "float.IsNaN(target)", "Mathf.Clamp(target, 10f, 3600f)"):

        if token not in time_trial:
            errors.append(f"time trial record/replay is missing: {token}")

parking_path = root / "Assets/Scripts/Modes/ParkingChallengeController.cs"
if parking_path.is_file():
    parking = parking_path.read_text(encoding="utf-8")
    for token in ("maximumAngleError", "completed = false", "private void NormalizeSettings()", "private static float SafeFinite", "holdSecondsRequired = SafeFinite(holdSecondsRequired, 2f, 0.1f, 120f)", "PARKING TARGET UNAVAILABLE", "progression.AwardRace(600, 30)"):
        if token not in parking:
            errors.append(f"parking challenge replay/alignment is missing: {token}")
    if "RewardClaimedKey" in parking or "PlayerPrefs.GetInt" in parking:
        errors.append("parking challenge rewards must be repeatable after each successful run")

pause_path = root / "Assets/Scripts/UI/RacePauseMenu.cs"
if pause_path.is_file():
    pause_source = pause_path.read_text(encoding="utf-8")
    for token in ("private void OnDisable()", "previousTimeScale", "Time.timeScale = previousTimeScale", "public void Restart()", "race.ResetRace()", "private void OnApplicationFocus(bool hasFocus)", "private void OnApplicationPause(bool paused)", "race.CareerRewardsEnabled", 'race.SetResultLabel("FREE RACE")'):
        if token not in pause_source:
            errors.append(f"pause/restart safety is missing: {token}")

# Ensure runtime HUD reconfiguration detaches old button callbacks before rebinding.
for rel in (
    "Assets/Scripts/UI/CareerEventControllerHUD.cs",
    "Assets/Scripts/UI/StoryChapterHUD.cs",
    "Assets/Scripts/UI/ChampionshipHUD.cs",
    "Assets/Scripts/UI/PoliceChaseHUD.cs",
    "Assets/Scripts/UI/WeatherHUD.cs",
    "Assets/Scripts/UI/VisualQualityHUD.cs",
    "Assets/Scripts/UI/TimeTrialHUD.cs",
    "Assets/Scripts/UI/ParkingChallengeHUD.cs",
    "Assets/Scripts/UI/HeadlightHUD.cs",
    "Assets/Scripts/UI/RaceResultsHUD.cs",
    "Assets/Scripts/UI/RacePauseMenu.cs",
):
    path = root / rel
    if path.is_file():
        source = path.read_text(encoding="utf-8")
        if "RemoveListener" not in source or "OnDestroy" not in source:
            errors.append(f"HUD listener lifecycle is incomplete: {rel}")

garage_hud_path = root / "Assets/Scripts/Garage/GarageHUD.cs"
if garage_hud_path.is_file():
    garage_hud = garage_hud_path.read_text(encoding="utf-8")
    if "SelectionChanged -= OnSelectionChanged" not in garage_hud or "SelectionChanged += OnSelectionChanged" not in garage_hud:
        errors.append("garage HUD must detach and rebind selection notifications safely")

# Guard chase-camera smoothing and offset values against invalid serialized tuning.
camera_follow_path = root / "Assets/Scripts/Camera/VehicleCameraFollow.cs"
if camera_follow_path.is_file():
    camera_follow = camera_follow_path.read_text(encoding="utf-8")
    for token in ("private static float SafeFinite", "positionSmooth = SafeFinite(positionSmooth, 7f, 0.1f, 30f)", "rotationSmooth = SafeFinite(rotationSmooth, 9f, 0.1f, 30f)", "lookAhead = SafeFinite(lookAhead, 5f, 0f, 100f)", "SafeFinite(localOffset.z, -7.5f, -50f, 50f)"):
        if token not in camera_follow:
            errors.append(f"chase camera tuning safety is missing: {token}")

# Guard chase camera collision handling so the view does not pass through nearby world geometry.
if camera_follow_path.is_file():
    camera_follow = camera_follow_path.read_text(encoding="utf-8")
    for token in ("Physics.SphereCastNonAlloc", "collisionRadius = SafeFinite", "collisionPadding = SafeFinite", "QueryTriggerInteraction.Ignore", "hitCollider.transform.IsChildOf(followedTarget)", "hitCollider.attachedRigidbody == targetBody", "hitCount >= CollisionHits.Length", "Physics.SphereCastAll"):
        if token not in camera_follow:
            errors.append(f"chase camera collision avoidance is missing: {token}")

# Guard speed-responsive camera effects against vertical-velocity spikes.
speed_camera_path = root / "Assets/Scripts/Camera/SpeedCameraEffects.cs"
if speed_camera_path.is_file():
    speed_camera = speed_camera_path.read_text(encoding="utf-8")
    if "Vector3.ProjectOnPlane(vehicleBody.velocity, Vector3.up).magnitude * 3.6f" not in speed_camera:
        errors.append("speed camera FOV effect includes vertical airborne velocity")

# Guard Phase 2 mobile driving, nitro and camera behaviour.
nitro_path = root / "Assets/Scripts/Vehicle/NitroBoostController.cs"
if nitro_path.is_file():
    nitro_source = nitro_path.read_text(encoding="utf-8")
    if "Vector3.ProjectOnPlane(body.velocity, Vector3.up).magnitude * 3.6f" not in nitro_source:
        errors.append("nitro activation includes vertical airborne velocity")
    for token in ("charge = Mathf.Max(0f", "charge = Mathf.Min(1f", "body.AddForce(transform.forward * boostForce", "private static float SafeFinite", "capacitySeconds = SafeFinite(capacitySeconds, 5f, 1f, 120f)", "minimumSpeedKph = SafeFinite(minimumSpeedKph, 12f, 0f, 300f)", "private void OnDisable()", "requested = false", "IsBoosting = false"):
        if token not in nitro_source:
            errors.append(f"nitro boost/recharge behaviour is missing: {token}")

mobile_path = root / "Assets/Scripts/Vehicle/MobileVehicleInput.cs"
if mobile_path.is_file():
    mobile_source = mobile_path.read_text(encoding="utf-8")
    for token in ("SetLeftHeld", "SetRightHeld", "leftHeld == rightHeld", "ReleaseAll()", "nitro.SetBoost(false)", "private static float SafeAxis(float value)", "inputSuppressed", "vehicle.SetSteering(SafeAxis(value))", "vehicle.SetThrottle(SafeAxis(value))", "vehicle.SetBrake(SafeAxis(value))", "private void RefreshApplicationInputState()", "SetInputSuppressed(!applicationFocused || applicationPaused)", "private bool applicationFocused = true", "private bool applicationPaused"):
        if token not in mobile_source:
            errors.append(f"mobile driving input safety is missing: {token}")

speed_camera_path = root / "Assets/Scripts/Camera/SpeedCameraEffects.cs"
if speed_camera_path.is_file():
    speed_camera = speed_camera_path.read_text(encoding="utf-8")
    if "Vector3.ProjectOnPlane(vehicleBody.velocity, Vector3.up).magnitude * 3.6f" not in speed_camera:
        errors.append("speed camera FOV effect includes vertical airborne velocity")

# Guard the Phase 2 handling stability additions against accidental removal.
vehicle_path = root / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs"
if vehicle_path.is_file():
    vehicle_source = vehicle_path.read_text(encoding="utf-8")
    for token in ("private static float SafeRange", "steerInput = SafeRange(value, 0f, -1f, 1f)", "throttleInput = SafeRange(value, 0f, -1f, 1f)", "aerodynamicDrag", "downforce", "highSpeedSteeringScale",
                  "rollingResistance", "body.AddForce(Vector3.down * (aeroSpeed * aeroSpeed * downforce)",
                  "Mathf.Lerp(1f, highSpeedSteeringScale, NormalizedSpeed)"):
        if token not in vehicle_source:
            errors.append(f"vehicle stability/handling feature is missing: {token}")
    if "Vector3.ProjectOnPlane(body.velocity, Vector3.up).magnitude * 3.6f" not in vehicle_source:
        errors.append("vehicle speed readout includes vertical airborne velocity")

# Ensure the generated prototype actually wires the two new driving systems.
builder_path = root / "Assets/Editor/PrototypeSceneBuilder.cs"
if builder_path.is_file():
    builder = builder_path.read_text(encoding="utf-8")
    for token in ("AddComponent<NitroBoostController>()", "AddComponent<DriftScoreController>()",
                  "HoldControlButton.Control.Nitro", "driftHud.Configure", "positionHud.Configure", "dragRace.Configure", "dragHud.Configure",
                  "PoliceChaseController", "policeChase.Configure", "policeHud.Configure",
                  "StoryChapterController", "storyController.Configure", "storyHud.Configure",
                  "ParkingChallengeController", "parkingChallenge.Configure", "parkingHud.Configure",
                  "WeatherController", "weather.Configure", "weatherHud.Configure",
                  "TimeTrialController", "timeTrial.Configure", "timeTrialHud.Configure",
                  "CreatePrototypeCityBlocks", "CreateVehicleHeadlight",
                  "headlightController.Configure", "headlightHud.Configure",
                  "DayNightCycle", "dayNight.Configure(light, 900f)",
                  "MobileFrameRateGovernor"):
        if token not in builder:
            errors.append(f"prototype scene is missing integration: {token}")

android_builder = root / "Assets/Editor/AndroidBuildSetup.cs"
if android_builder.is_file():
    android_source = android_builder.read_text(encoding="utf-8")
    for token in ("AndroidApiLevel29", "AndroidArchitecture.ARM64", "ScriptingImplementation.IL2CPP",
                  "PSR/Android/Build ARM64 APK", "BuildPipeline.BuildPlayer"):
        if token not in android_source:
            errors.append(f"Android build setup is missing: {token}")


vehicle_path = root / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs"
if vehicle_path.is_file():
    vehicle_source = vehicle_path.read_text(encoding="utf-8")
    if "planarVelocity.sqrMagnitude > speedLimit * speedLimit" not in vehicle_source:
        errors.append("vehicle controller does not enforce its configured planar speed limit")
headlight_path = root / "Assets/Scripts/Vehicle/VehicleHeadlightController.cs"
if headlight_path.is_file():
    headlight_source = headlight_path.read_text(encoding="utf-8")
    for token in ("manualOverride", "public void SetAutomatic()", "if (manualOverride || dayNightCycle == null)", "Apply(!isEnabled)"):
        if token not in headlight_source:
            errors.append(f"headlight manual/automatic control is missing: {token}")

mobile_input_path = root / "Assets/Scripts/Vehicle/MobileVehicleInput.cs"
hold_button_path = root / "Assets/Scripts/UI/HoldControlButton.cs"
if mobile_input_path.is_file() and hold_button_path.is_file():
    mobile_input = mobile_input_path.read_text(encoding="utf-8")
    hold_button = hold_button_path.read_text(encoding="utf-8")
    for token in ("private void OnDisable()", "private void OnApplicationFocus(bool hasFocus)", "private void OnApplicationPause(bool paused)", "applicationFocused = hasFocus", "applicationPaused = paused", "SetInputSuppressed(!applicationFocused || applicationPaused)", "if (inputSuppressed) ReleaseAll()"):
        if token not in mobile_input:
            errors.append(f"mobile input interruption safety is missing: {token}")
    for token in ("SetLeftHeld", "SetRightHeld", "leftHeld == rightHeld"):
        if token not in mobile_input:
            errors.append(f"mobile steering multi-touch handling is missing: {token}")
    for token in ("input.SetLeftHeld(true)", "input.SetRightHeld(true)", "input.SetLeftHeld(false)", "input.SetRightHeld(false)"):
        if token not in hold_button:
            errors.append(f"directional touch release handling is missing: {token}")

# Guard the driving controller against using planar velocity before declaration.
vehicle_path = root / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs"
if vehicle_path.is_file():
    vehicle_source = vehicle_path.read_text(encoding="utf-8")
    fixed_start = vehicle_source.find("private void FixedUpdate()")
    fixed_end = vehicle_source.find("\n        public void ApplyGarageStats", fixed_start)
    fixed_body = vehicle_source[fixed_start:fixed_end] if fixed_start >= 0 and fixed_end > fixed_start else ""
    declaration = fixed_body.find("Vector3 planarVelocity =")
    first_use = fixed_body.find("planarVelocity.magnitude")
    if declaration < 0 or first_use < 0 or declaration > first_use:
        errors.append("vehicle FixedUpdate uses planarVelocity before its declaration")

if errors:
    print("\n".join("ERROR: " + item for item in errors))
    sys.exit(1)

print(f"Source hygiene checks passed for {len(sources)} C# files.")
print("Note: Unity Editor compilation and Android runtime tests are still required.")
, clean):
        errors.append(f"{path.relative_to(root)}: orphaned class-level code block after a method")
    for match in re.finditer(r'\b(?:class|struct|enum)\s+(\w+)', clean):
        name = match.group(1)
        classes.setdefault(name, []).append(str(path.relative_to(root)))

for name, paths in classes.items():
    if len(paths) > 1:
        errors.append(f"duplicate type '{name}': " + ", ".join(paths))

required = [
    "Packages/manifest.json",
    "ProjectSettings/ProjectVersion.txt",
    "Assets/Scripts/Vehicle/ArcadeVehicleController.cs",
    "Assets/Scripts/Vehicle/VehicleHeadlightController.cs",
    "Assets/Scripts/UI/HeadlightHUD.cs",
    "Assets/Scripts/World/DayNightCycle.cs",
    "Assets/Editor/PrototypeSceneBuilder.cs",
    "Assets/Editor/AndroidBuildSetup.cs",
    "Assets/Scripts/Vehicle/NitroBoostController.cs",
    "Assets/Scripts/Modes/DriftScoreController.cs",
    "Assets/Scripts/UI/DriftScoreHUD.cs",
    "Assets/Scripts/UI/RacePositionHUD.cs",
    "Assets/Scripts/Modes/DragRaceController.cs",
    "Assets/Scripts/Modes/PoliceChaseController.cs",
    "Assets/Scripts/UI/PoliceChaseHUD.cs",
    "Assets/Scripts/Modes/StoryChapterCatalog.cs",
    "Assets/Scripts/Modes/StoryChapterController.cs",
    "Assets/Scripts/UI/StoryChapterHUD.cs",
    "Assets/Scripts/Modes/ParkingChallengeController.cs",
    "Assets/Scripts/UI/ParkingChallengeHUD.cs",
    "Assets/Scripts/World/WeatherController.cs",
    "Assets/Scripts/UI/WeatherHUD.cs",
    "Assets/Scripts/Modes/TimeTrialController.cs",
    "Assets/Scripts/UI/TimeTrialHUD.cs",
    "Assets/Scripts/UI/DragRaceHUD.cs",
]
for relative in required:
    if not (root / relative).is_file():
        errors.append(f"missing required source: {relative}")

# Weather effects must not permanently overwrite the scene lighting configuration.
time_trial_path = root / "Assets/Scripts/Modes/TimeTrialController.cs"
if time_trial_path.is_file():
    time_trial_source = time_trial_path.read_text(encoding="utf-8")
    for token in ("float.IsNaN(elapsed)", "float.IsInfinity(elapsed)", "resultTime > 0f && resultTime <= targetSeconds"):
        if token not in time_trial_source:
            errors.append(f"time trial accepts an invalid result: {token}")
weather_path = root / "Assets/Scripts/World/WeatherController.cs"
if weather_path.is_file():
    weather_source = weather_path.read_text(encoding="utf-8")
    for token in ("CaptureFogSettings()", "originalFogEnabled", "originalFogMode", "originalFogColor", "originalFogDensity", "RenderSettings.fog = originalFogEnabled"):
        if token not in weather_source:
            errors.append(f"weather controller does not restore scene fog state: {token}")
# Day/night and weather components must restore scene state and resume after streaming reactivation.
day_night_path = root / "Assets/Scripts/World/DayNightCycle.cs"
if day_night_path.is_file():
    day_night = day_night_path.read_text(encoding="utf-8")
    for token in ("CaptureOriginalLighting()", "originalAmbientLight", "originalSunRotation", "originalSunColor", "originalSunIntensity", "capturedSun", "private void OnEnable()", "private void OnDisable()", "RenderSettings.ambientLight = originalAmbientLight"):
        if token not in day_night:
            errors.append(f"day/night cycle does not restore/reapply scene lighting: {token}")
if weather_path.is_file():
    for token in ("private void OnEnable()", "if (capturedFogSettings) Apply(preset)"):
        if token not in weather_source:
            errors.append(f"weather preset does not resume after streaming reactivation: {token}")

manifest_path = root / "Packages/manifest.json"
if manifest_path.is_file():
    try:
        manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
        if "com.unity.render-pipelines.universal" not in manifest.get("dependencies", {}):
            errors.append("Unity package manifest is missing URP")
        if "com.unity.ugui" not in manifest.get("dependencies", {}):
            errors.append("Unity package manifest is missing UGUI")
    except (json.JSONDecodeError, OSError) as exc:
        errors.append(f"invalid Unity package manifest: {exc}")

# Catch accidentally committed escaped line breaks in executable C# source.
for path in sources:
    raw = path.read_text(encoding="utf-8")
    if r"\n        " in raw:
        errors.append(f"{path.relative_to(root)}: suspicious escaped newline between C# statements")

# Guard the recently added race and challenge progression behaviour against regressions.
race_hud_path = root / "Assets/Scripts/UI/RaceHUD.cs"
if race_hud_path.is_file():
    race_hud = race_hud_path.read_text(encoding="utf-8")
    for token in ("race.HasStarted", "race.CountdownRemaining", "Mathf.CeilToInt"):
        if token not in race_hud:
            errors.append(f"race HUD countdown display is missing: {token}")

race_session_path = root / "Assets/Scripts/Racing/RaceSessionManager.cs"
if race_session_path.is_file():
    race_session = race_session_path.read_text(encoding="utf-8")
    for token in ("countdownRemaining", "raceStarted", "if (!raceStarted", "CountdownRemaining", "countdownSeconds = IsFinite(countdownSeconds)", "countdownRemaining = Mathf.Clamp(countdownSeconds, 0f, 30f)", "float.IsInfinity(seconds)", "seconds = Mathf.Clamp(seconds, 0f, 599999f)"):
        if token not in race_session:
            errors.append(f"race countdown is missing: {token}")

race_session_text = race_session_path.read_text(encoding="utf-8") if race_session_path.is_file() else ""
if race_session_text and "CompetitorCount" not in race_session_text:
    errors.append("race session does not expose the live competitor count")
if race_session_text and "if (!competitors.TryGetValue(vehicleRoot, out progress)) return;" not in race_session_text:
    errors.append("race session allows unregistered traffic to enter race results")
if race_session_text and "WaypointAIDriver finishedDriver = vehicleRoot.GetComponent<WaypointAIDriver>();" not in race_session_text:
    errors.append("finished AI rivals are not stopped after completing the race")
if race_session_text and "if (finishedDriver != null) finishedDriver.enabled = false;" not in race_session_text:
    errors.append("race session does not disable a finished AI rival")

ai_driver_path = root / "Assets/Scripts/AI/WaypointAIDriver.cs"
if ai_driver_path.is_file():
    ai_driver = ai_driver_path.read_text(encoding="utf-8")
    for token in ("private bool TrySelectWaypoint()", "if (!TrySelectWaypoint())", "private float GetObstacleDistance(out float avoidanceSteer)", "vehicle.SetSteering(avoidanceSteer)", "laneShiftSteer", "nearestSteer = side", "GetSideClearance(origin, -transform.right)", "GetSideClearance(origin, transform.right)", "private float GetSideClearance(Vector3 origin, Vector3 direction)"):
        if token not in ai_driver:
            errors.append(f"AI waypoint/obstacle handling is missing: {token}")
    for token in ("public void ResetForRace()", "targetLaneOffset = 0f", "junctionAllowed = true", "body.velocity = Vector3.zero", "body.angularVelocity = Vector3.zero", "vehicle.ClearInputs()"):
        if token not in ai_driver:
            errors.append(f"reused AI vehicle reset is incomplete: {token}")
    if ai_driver.count("public void ResetForRace()") != 1:
        errors.append("AI driver must define exactly one ResetForRace method")
    if "spawnPosition = transform.position;" not in ai_driver or "spawnRotation = transform.rotation;" not in ai_driver:
        errors.append("AI route configuration must capture its own spawn pose before reset")
results_hud_path = root / "Assets/Scripts/UI/RaceResultsHUD.cs"
if results_hud_path.is_file():
    results_hud = results_hud_path.read_text(encoding="utf-8")
    if "race.GetRacePosition" not in results_hud or "race.CompetitorCount" not in results_hud:
        errors.append("race results do not display the final player position")
    if "race.ResultLabel" not in results_hud:
        errors.append("race results must display the actual event type instead of a fixed career label")
    if "if (!race.IsFinished)" not in results_hud or "panel.SetActive(false)" not in results_hud:
        errors.append("race results panel must hide and reset when a new race or mode starts")
    if "pendingShow = true" not in results_hud or "Time.unscaledTime + 0.1f" not in results_hud:
        errors.append("race results must allow event reward controllers to update before showing totals")
    if "race.CareerRewardsEnabled" not in results_hud or 'race.SetResultLabel("FREE RACE")' not in results_hud:
        errors.append("race results restart must preserve active special modes and clear completed mode labels")

position_hud_path = root / "Assets/Scripts/UI/RacePositionHUD.cs"
if position_hud_path.is_file():
    position_hud = position_hud_path.read_text(encoding="utf-8")
    if "race.CompetitorCount" not in position_hud:
        errors.append("race position HUD does not show the live competitor count")
prototype_builder_path = root / "Assets/Editor/PrototypeSceneBuilder.cs"
if prototype_builder_path.is_file():
    prototype_builder = prototype_builder_path.read_text(encoding="utf-8")
    if "race.RegisterCompetitor(CreateAIOpponent(" not in prototype_builder:
        errors.append("prototype scene does not register AI race competitors")
    if "return opponent.transform;" not in prototype_builder:
        errors.append("AI opponent builder does not return its transform")
if race_session_text and "registeredCompetitors" not in race_session_text:
    errors.append("race session does not preserve registered competitors on reset")
if race_session_text and ("registeredDrivers.Clear()" not in race_session_text or "registeredDrivers[i].enabled = false" not in race_session_text):
    errors.append("race session reconfiguration does not clear stale AI drivers")

if race_session_text:
    for token in ("registeredDrivers", "driver.enabled = raceStarted && !finished", "registeredDrivers[i].ResetForRace()", "registeredDrivers[i].enabled = raceStarted"):
        if token not in race_session_text:
            errors.append(f"AI countdown gating is missing: {token}")

time_trial_path = root / "Assets/Scripts/Modes/TimeTrialController.cs"
if time_trial_path.is_file():
    time_trial = time_trial_path.read_text(encoding="utf-8")
    for token in ("BestTimeKey", "PlayerPrefs.SetFloat", "bool newBest", "if (active || race == null || race.IsRunning || !race.CareerRewardsEnabled)", "if (active && race != null)", 'race.SetResultLabel("FREE RACE")', "private void OnDisable()", "race.SetCareerRewardsEnabled(true)", "float.IsNaN(target)", "Mathf.Clamp(target, 10f, 3600f)"):

        if token not in time_trial:
            errors.append(f"time trial record/replay is missing: {token}")

parking_path = root / "Assets/Scripts/Modes/ParkingChallengeController.cs"
if parking_path.is_file():
    parking = parking_path.read_text(encoding="utf-8")
    for token in ("maximumAngleError", "completed = false", "private void NormalizeSettings()", "private static float SafeFinite", "holdSecondsRequired = SafeFinite(holdSecondsRequired, 2f, 0.1f, 120f)", "PARKING TARGET UNAVAILABLE", "progression.AwardRace(600, 30)"):
        if token not in parking:
            errors.append(f"parking challenge replay/alignment is missing: {token}")
    if "RewardClaimedKey" in parking or "PlayerPrefs.GetInt" in parking:
        errors.append("parking challenge rewards must be repeatable after each successful run")

pause_path = root / "Assets/Scripts/UI/RacePauseMenu.cs"
if pause_path.is_file():
    pause_source = pause_path.read_text(encoding="utf-8")
    for token in ("private void OnDisable()", "previousTimeScale", "Time.timeScale = previousTimeScale", "public void Restart()", "race.ResetRace()", "private void OnApplicationFocus(bool hasFocus)", "private void OnApplicationPause(bool paused)", "race.CareerRewardsEnabled", 'race.SetResultLabel("FREE RACE")'):
        if token not in pause_source:
            errors.append(f"pause/restart safety is missing: {token}")

# Ensure runtime HUD reconfiguration detaches old button callbacks before rebinding.
for rel in (
    "Assets/Scripts/UI/CareerEventControllerHUD.cs",
    "Assets/Scripts/UI/StoryChapterHUD.cs",
    "Assets/Scripts/UI/ChampionshipHUD.cs",
    "Assets/Scripts/UI/PoliceChaseHUD.cs",
    "Assets/Scripts/UI/WeatherHUD.cs",
    "Assets/Scripts/UI/VisualQualityHUD.cs",
    "Assets/Scripts/UI/TimeTrialHUD.cs",
    "Assets/Scripts/UI/ParkingChallengeHUD.cs",
    "Assets/Scripts/UI/HeadlightHUD.cs",
    "Assets/Scripts/UI/RaceResultsHUD.cs",
    "Assets/Scripts/UI/RacePauseMenu.cs",
):
    path = root / rel
    if path.is_file():
        source = path.read_text(encoding="utf-8")
        if "RemoveListener" not in source or "OnDestroy" not in source:
            errors.append(f"HUD listener lifecycle is incomplete: {rel}")

garage_hud_path = root / "Assets/Scripts/Garage/GarageHUD.cs"
if garage_hud_path.is_file():
    garage_hud = garage_hud_path.read_text(encoding="utf-8")
    if "SelectionChanged -= OnSelectionChanged" not in garage_hud or "SelectionChanged += OnSelectionChanged" not in garage_hud:
        errors.append("garage HUD must detach and rebind selection notifications safely")

# Guard chase-camera smoothing and offset values against invalid serialized tuning.
camera_follow_path = root / "Assets/Scripts/Camera/VehicleCameraFollow.cs"
if camera_follow_path.is_file():
    camera_follow = camera_follow_path.read_text(encoding="utf-8")
    for token in ("private static float SafeFinite", "positionSmooth = SafeFinite(positionSmooth, 7f, 0.1f, 30f)", "rotationSmooth = SafeFinite(rotationSmooth, 9f, 0.1f, 30f)", "lookAhead = SafeFinite(lookAhead, 5f, 0f, 100f)", "SafeFinite(localOffset.z, -7.5f, -50f, 50f)"):
        if token not in camera_follow:
            errors.append(f"chase camera tuning safety is missing: {token}")

# Guard chase camera collision handling so the view does not pass through nearby world geometry.
if camera_follow_path.is_file():
    camera_follow = camera_follow_path.read_text(encoding="utf-8")
    for token in ("Physics.SphereCastNonAlloc", "collisionRadius = SafeFinite", "collisionPadding = SafeFinite", "QueryTriggerInteraction.Ignore", "hitCollider.transform.IsChildOf(followedTarget)", "hitCollider.attachedRigidbody == targetBody", "hitCount >= CollisionHits.Length", "Physics.SphereCastAll"):
        if token not in camera_follow:
            errors.append(f"chase camera collision avoidance is missing: {token}")

# Guard speed-responsive camera effects against vertical-velocity spikes.
speed_camera_path = root / "Assets/Scripts/Camera/SpeedCameraEffects.cs"
if speed_camera_path.is_file():
    speed_camera = speed_camera_path.read_text(encoding="utf-8")
    if "Vector3.ProjectOnPlane(vehicleBody.velocity, Vector3.up).magnitude * 3.6f" not in speed_camera:
        errors.append("speed camera FOV effect includes vertical airborne velocity")

# Guard Phase 2 mobile driving, nitro and camera behaviour.
nitro_path = root / "Assets/Scripts/Vehicle/NitroBoostController.cs"
if nitro_path.is_file():
    nitro_source = nitro_path.read_text(encoding="utf-8")
    if "Vector3.ProjectOnPlane(body.velocity, Vector3.up).magnitude * 3.6f" not in nitro_source:
        errors.append("nitro activation includes vertical airborne velocity")
    for token in ("charge = Mathf.Max(0f", "charge = Mathf.Min(1f", "body.AddForce(transform.forward * boostForce", "private static float SafeFinite", "capacitySeconds = SafeFinite(capacitySeconds, 5f, 1f, 120f)", "minimumSpeedKph = SafeFinite(minimumSpeedKph, 12f, 0f, 300f)", "private void OnDisable()", "requested = false", "IsBoosting = false"):
        if token not in nitro_source:
            errors.append(f"nitro boost/recharge behaviour is missing: {token}")

mobile_path = root / "Assets/Scripts/Vehicle/MobileVehicleInput.cs"
if mobile_path.is_file():
    mobile_source = mobile_path.read_text(encoding="utf-8")
    for token in ("SetLeftHeld", "SetRightHeld", "leftHeld == rightHeld", "ReleaseAll()", "nitro.SetBoost(false)", "private static float SafeAxis(float value)", "inputSuppressed", "vehicle.SetSteering(SafeAxis(value))", "vehicle.SetThrottle(SafeAxis(value))", "vehicle.SetBrake(SafeAxis(value))", "private void RefreshApplicationInputState()", "SetInputSuppressed(!applicationFocused || applicationPaused)", "private bool applicationFocused = true", "private bool applicationPaused"):
        if token not in mobile_source:
            errors.append(f"mobile driving input safety is missing: {token}")

speed_camera_path = root / "Assets/Scripts/Camera/SpeedCameraEffects.cs"
if speed_camera_path.is_file():
    speed_camera = speed_camera_path.read_text(encoding="utf-8")
    if "Vector3.ProjectOnPlane(vehicleBody.velocity, Vector3.up).magnitude * 3.6f" not in speed_camera:
        errors.append("speed camera FOV effect includes vertical airborne velocity")

# Guard the Phase 2 handling stability additions against accidental removal.
vehicle_path = root / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs"
if vehicle_path.is_file():
    vehicle_source = vehicle_path.read_text(encoding="utf-8")
    for token in ("private static float SafeRange", "steerInput = SafeRange(value, 0f, -1f, 1f)", "throttleInput = SafeRange(value, 0f, -1f, 1f)", "aerodynamicDrag", "downforce", "highSpeedSteeringScale",
                  "rollingResistance", "body.AddForce(Vector3.down * (aeroSpeed * aeroSpeed * downforce)",
                  "Mathf.Lerp(1f, highSpeedSteeringScale, NormalizedSpeed)"):
        if token not in vehicle_source:
            errors.append(f"vehicle stability/handling feature is missing: {token}")
    if "Vector3.ProjectOnPlane(body.velocity, Vector3.up).magnitude * 3.6f" not in vehicle_source:
        errors.append("vehicle speed readout includes vertical airborne velocity")

# Ensure the generated prototype actually wires the two new driving systems.
builder_path = root / "Assets/Editor/PrototypeSceneBuilder.cs"
if builder_path.is_file():
    builder = builder_path.read_text(encoding="utf-8")
    for token in ("AddComponent<NitroBoostController>()", "AddComponent<DriftScoreController>()",
                  "HoldControlButton.Control.Nitro", "driftHud.Configure", "positionHud.Configure", "dragRace.Configure", "dragHud.Configure",
                  "PoliceChaseController", "policeChase.Configure", "policeHud.Configure",
                  "StoryChapterController", "storyController.Configure", "storyHud.Configure",
                  "ParkingChallengeController", "parkingChallenge.Configure", "parkingHud.Configure",
                  "WeatherController", "weather.Configure", "weatherHud.Configure",
                  "TimeTrialController", "timeTrial.Configure", "timeTrialHud.Configure",
                  "CreatePrototypeCityBlocks", "CreateVehicleHeadlight",
                  "headlightController.Configure", "headlightHud.Configure",
                  "DayNightCycle", "dayNight.Configure(light, 900f)",
                  "MobileFrameRateGovernor"):
        if token not in builder:
            errors.append(f"prototype scene is missing integration: {token}")

android_builder = root / "Assets/Editor/AndroidBuildSetup.cs"
if android_builder.is_file():
    android_source = android_builder.read_text(encoding="utf-8")
    for token in ("AndroidApiLevel29", "AndroidArchitecture.ARM64", "ScriptingImplementation.IL2CPP",
                  "PSR/Android/Build ARM64 APK", "BuildPipeline.BuildPlayer"):
        if token not in android_source:
            errors.append(f"Android build setup is missing: {token}")


vehicle_path = root / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs"
if vehicle_path.is_file():
    vehicle_source = vehicle_path.read_text(encoding="utf-8")
    if "planarVelocity.sqrMagnitude > speedLimit * speedLimit" not in vehicle_source:
        errors.append("vehicle controller does not enforce its configured planar speed limit")
headlight_path = root / "Assets/Scripts/Vehicle/VehicleHeadlightController.cs"
if headlight_path.is_file():
    headlight_source = headlight_path.read_text(encoding="utf-8")
    for token in ("manualOverride", "public void SetAutomatic()", "if (manualOverride || dayNightCycle == null)", "Apply(!isEnabled)"):
        if token not in headlight_source:
            errors.append(f"headlight manual/automatic control is missing: {token}")

mobile_input_path = root / "Assets/Scripts/Vehicle/MobileVehicleInput.cs"
hold_button_path = root / "Assets/Scripts/UI/HoldControlButton.cs"
if mobile_input_path.is_file() and hold_button_path.is_file():
    mobile_input = mobile_input_path.read_text(encoding="utf-8")
    hold_button = hold_button_path.read_text(encoding="utf-8")
    for token in ("private void OnDisable()", "private void OnApplicationFocus(bool hasFocus)", "private void OnApplicationPause(bool paused)", "applicationFocused = hasFocus", "applicationPaused = paused", "SetInputSuppressed(!applicationFocused || applicationPaused)", "if (inputSuppressed) ReleaseAll()"):
        if token not in mobile_input:
            errors.append(f"mobile input interruption safety is missing: {token}")
    for token in ("SetLeftHeld", "SetRightHeld", "leftHeld == rightHeld"):
        if token not in mobile_input:
            errors.append(f"mobile steering multi-touch handling is missing: {token}")
    for token in ("input.SetLeftHeld(true)", "input.SetRightHeld(true)", "input.SetLeftHeld(false)", "input.SetRightHeld(false)"):
        if token not in hold_button:
            errors.append(f"directional touch release handling is missing: {token}")

# Guard the driving controller against using planar velocity before declaration.
vehicle_path = root / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs"
if vehicle_path.is_file():
    vehicle_source = vehicle_path.read_text(encoding="utf-8")
    fixed_start = vehicle_source.find("private void FixedUpdate()")
    fixed_end = vehicle_source.find("\n        public void ApplyGarageStats", fixed_start)
    fixed_body = vehicle_source[fixed_start:fixed_end] if fixed_start >= 0 and fixed_end > fixed_start else ""
    declaration = fixed_body.find("Vector3 planarVelocity =")
    first_use = fixed_body.find("planarVelocity.magnitude")
    if declaration < 0 or first_use < 0 or declaration > first_use:
        errors.append("vehicle FixedUpdate uses planarVelocity before its declaration")

if errors:
    print("\n".join("ERROR: " + item for item in errors))
    sys.exit(1)

print(f"Source hygiene checks passed for {len(sources)} C# files.")
print("Note: Unity Editor compilation and Android runtime tests are still required.")
