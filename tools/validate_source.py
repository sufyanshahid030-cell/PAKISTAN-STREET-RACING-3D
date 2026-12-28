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
    "Assets/Scripts/Vehicle/FuelTankController.cs",
    "Assets/Scripts/UI/RoadsideInteractionHUD.cs",
    "Assets/Scripts/World/RoadsideShop.cs",
    "Assets/Scripts/World/PetrolStation.cs",
    "Assets/Scripts/World/VehicleDocumentProfile.cs",
    "Assets/Scripts/World/TrafficPoliceCheckpoint.cs",
    "Assets/Scripts/Vehicle/VehicleHeadlightController.cs",
    "Assets/Scripts/UI/HeadlightHUD.cs",
    "Assets/Scripts/World/DayNightCycle.cs",
    "Assets/Scripts/World/PakistanCityCatalog.cs",
    "Assets/Scripts/World/PakistanCityExperienceContract.cs",
    "Assets/Scripts/World/PakistanRouteCatalog.cs",
    "Assets/Scripts/World/CitySceneIdentity.cs",
    "Assets/Scripts/World/PakistanSettlementDatabase.cs",
    "tools/build_settlement_database.py",
    "tools/audit_settlement_coverage.py",
    "tests/test_settlement_database.py",
    "tests/test_settlement_coverage_audit.py",
    "tools/audit_road_graph.py",
    "tests/test_road_graph_audit.py",
    "tests/test_export_unity_roads.py",
    "docs/PAKISTAN_SETTLEMENT_DATA.md",
    "docs/NINE_REGION_SETTLEMENT_ROLLOUT.md",
    "Assets/Editor/PakistanCityWorldBuilder.cs",
    "Assets/Editor/PakistanCityVisualDetailBuilder.cs",
    "Assets/Editor/PakistanScenicTourBuilder.cs",
    "Assets/Editor/PakistanRoadsideServiceBuilder.cs",
    "Assets/Editor/PakistanCarShowroomBuilder.cs",
    "Assets/Scripts/World/CarShowroom.cs",
    "Assets/Scripts/World/PlayerOnFootController.cs",
    "Assets/Scripts/World/PlayerVehicleExitController.cs",
    "Assets/Scripts/World/TourModeController.cs",
    "Assets/Scripts/Camera/VehicleCameraFollow.cs",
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

# All sixteen hubs must use one shared minimum city-content contract.
city_contract_path = root / "Assets/Scripts/World/PakistanCityExperienceContract.cs"
city_builder_path = root / "Assets/Editor/PakistanCityWorldBuilder.cs"
if city_contract_path.is_file():
    city_contract = city_contract_path.read_text(encoding="utf-8")
    for token in ("RequiredCityCount = 16", "DistrictsPerCity = 9", "LandmarksPerCity = 6", "BuildingsPerDistrict = 8", "SharedGameplaySystems", "ValidateCatalog()"):
        if token not in city_contract:
            errors.append(f"shared city experience contract is missing: {token}")
showroom_builder_path = root / "Assets/Editor/PakistanCarShowroomBuilder.cs"
showroom_path = root / "Assets/Scripts/World/CarShowroom.cs"
on_foot_path = root / "Assets/Scripts/World/PlayerOnFootController.cs"
vehicle_exit_path = root / "Assets/Scripts/World/PlayerVehicleExitController.cs"
if showroom_builder_path.is_file():
    showroom_builder = showroom_builder_path.read_text(encoding="utf-8")
    for token in ("ShowroomsPerCity = 3", "CarsPerShowroom = 3", "showroom.ConfigureByMake", "showroom.VehicleIndices[i]", "NEW CAR -"):
        if token not in showroom_builder:
            errors.append(f"city showroom generation is missing: {token}")
if showroom_path.is_file():
    showroom = showroom_path.read_text(encoding="utf-8")
    for token in ("public bool BuyVehicle(int slot, GarageSelection garage)", "garage.BuySelectedVehicle()", "VehicleIndexForSlot"):
        if token not in showroom:
            errors.append(f"showroom purchase flow is missing: {token}")
if on_foot_path.is_file():
    on_foot = on_foot_path.read_text(encoding="utf-8")
    for token in ("controller.SimpleMove", "nearbyShowroom.BuyVehicle(i, garage)", "ENTER CAR"):
        if token not in on_foot:
            errors.append(f"walkable player/showroom interaction is missing: {token}")
if vehicle_exit_path.is_file():
    vehicle_exit = vehicle_exit_path.read_text(encoding="utf-8")
    for token in ("public void ExitVehicle()", "public void EnterVehicle()", "SetCameraTarget(human.transform)", "SetCameraTarget(transform)"):
        if token not in vehicle_exit:
            errors.append(f"vehicle exit/entry flow is missing: {token}")
tour_path = root / "Assets/Scripts/World/TourModeController.cs"
camera_follow_path = root / "Assets/Scripts/Camera/VehicleCameraFollow.cs"
if tour_path.is_file():
    tour = tour_path.read_text(encoding="utf-8")
    for token in ("public void SetTourMode(bool enabled)", "public void TakeSceneryPhoto()", "public void TakeSelfie()", "ScreenCapture.CaptureScreenshot(lastPhotoPath, 2)", "Application.persistentDataPath"):
        if token not in tour:
            errors.append(f"tour mode photo/selfie feature is missing: {token}")
if camera_follow_path.is_file():
    camera_follow = camera_follow_path.read_text(encoding="utf-8")
    for token in ("SetPhotoComposition(Transform newTarget, bool selfie)", "EndPhotoComposition()"):
        if token not in camera_follow:
            errors.append(f"photo camera composition is missing: {token}")
if city_builder_path.is_file():
    city_builder = city_builder_path.read_text(encoding="utf-8")
    for token in ("PakistanCityExperienceContract.ValidateCatalog()", "PakistanCityExperienceContract.BuildingsPerDistrict", "BuildDistrict(city", "BuildLandmarks(city", "BuildRegionalFeatures(city"):
        if token not in city_builder:
            errors.append(f"city scene builder does not enforce shared content parity: {token}")

# Road graph tooling must validate endpoints and provide directed routing diagnostics.
road_audit_path = root / "tools/audit_road_graph.py"
if road_audit_path.is_file():
    road_audit = road_audit_path.read_text(encoding="utf-8")
    for token in ("def audit(data):", "missing endpoint", "duplicate directed edge", "def shortest_path(data,start,end):", "reachable"):
        if token not in road_audit:
            errors.append(f"road graph audit is missing: {token}")
# Unverified or ungeocoded research records must never be sent to world placement.
settlement_loader_path = root / "Assets/Scripts/World/PakistanSettlementDatabase.cs"
if settlement_loader_path.is_file():
    settlement_loader = settlement_loader_path.read_text(encoding="utf-8")
    for token in ("IsWithinPakistanBounds", "IsWorldPlaceable", "coordinateVerified", "administrativelyVerified", "ForWorldPlacement"):
        if token not in settlement_loader:
            errors.append(f"settlement world-placement gate is missing: {token}")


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
    for token in ("private bool TrySelectWaypoint()", "if (!TrySelectWaypoint())", "private void ScanForward(out TrafficSignalController nearestSignal", "vehicle.SetSteering(avoidanceSteer)", "laneShiftSteer", "float minimumLaneClearance = obstacleDetectionRadius * 2f + 0.5f +", "speedMetersPerSecond * laneClearanceLookaheadSeconds;", "Vector3 leftMergeDirection = (transform.forward - transform.right).normalized;", "Vector3 rightMergeDirection = (transform.forward + transform.right).normalized;", "float leftForwardClearance = GetSideClearance(origin, leftMergeDirection);", "float rightForwardClearance = GetSideClearance(origin, rightMergeDirection);", "bool leftLaneSafe = leftClearance >= minimumLaneClearance &&", "leftForwardClearance >= minimumLaneClearance", "rightForwardClearance >= minimumLaneClearance", "bool rightLaneSafe = rightClearance >= minimumLaneClearance &&", "if (!leftLaneSafe && !rightLaneSafe)", "else if (leftLaneSafe && !rightLaneSafe)", "else if (rightLaneSafe && !leftLaneSafe)", "avoidanceSteer = 0f;", "float leftLaneScore = Mathf.Min(leftClearance, leftForwardClearance)", "float rightLaneScore = Mathf.Min(rightClearance, rightForwardClearance)", "leftLaneScore > rightLaneScore + 0.25f", "rightLaneScore > leftLaneScore + 0.25f", "GetSideClearance(origin, -transform.right)", "GetSideClearance(origin, transform.right)", "private float GetSideClearance(Vector3 origin, Vector3 direction)", "if (hitCount >= sideHits.Length) return 0f", "QueryTriggerInteraction.Ignore", "pedestrianAhead = hitCount >= obstacleHits.Length", "obstacleDistance = 0f;", "pedestrianAhead = hitCount >= obstacleHits.Length", "obstacleDistance = 0f;", "ScanForward(out signal, out obstacleDistance, out obstacleSteering, out pedestrianAhead);",
        "if (pedestrianAhead)",
        "GetComponentInParent<PedestrianWalker>() != null", "if (hitCount >= sideHits.Length) return false", "pedestrianAhead = hitCount >= obstacleHits.Length", "obstacleDistance = 0f;", "obstacleReactionSeconds = SafeFinite(obstacleReactionSeconds, 1.25f, 0.1f, 5f)", "obstacleStoppingMargin = SafeFinite(obstacleStoppingMargin, 3f, 0f, 20f)", "float speedMetersPerSecond = Mathf.Max(0f, vehicle.SpeedKph) / 3.6f;", "(speedMetersPerSecond * obstacleReactionSeconds + obstacleStoppingMargin) *", "1f - Mathf.Clamp01(obstacleDistance / safeObstacleDistance)"):
        if token not in ai_driver:
            errors.append(f"AI waypoint/obstacle handling is missing: {token}")
    for token in ("public void ResetForRace()", "targetLaneOffset = 0f", "private void OnValidate() { NormalizeSettings(); }", "private void OnEnable()", "private void OnDisable()", "junctionAllowed = true", "body.velocity = Vector3.zero", "body.angularVelocity = Vector3.zero", "vehicle.ClearInputs()"):
        if token not in ai_driver:
            errors.append(f"reused AI vehicle reset is incomplete: {token}")
    if ai_driver.count("public void ResetForRace()") != 1:
        errors.append("AI driver must define exactly one ResetForRace method")
    if "spawnPosition = transform.position;" not in ai_driver or "spawnRotation = transform.rotation;" not in ai_driver:
        errors.append("AI route configuration must capture its own spawn pose before reset")
traffic_spawner_path = root / "Assets/Scripts/AI/TrafficSpawner.cs"
if traffic_spawner_path.is_file():
    traffic_spawner = traffic_spawner_path.read_text(encoding="utf-8")
    for token in ("private float CalculateRouteLength()", "routeCapacity", "Mathf.CeilToInt(routeLength / spawnSpacing)", "int segmentCount = loopRoute ? route.Length : route.Length - 1;", "int spawnCount = Mathf.Min(vehicleCount, routeCapacity)", "TryFindClearSpawnPose(i * spawnSpacing", "Mathf.Repeat(distanceAlongRoute, totalLength)"):
        if token not in traffic_spawner:
            errors.append(f"traffic spawner route spacing/capacity is missing: {token}")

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
    if "Vector3.ProjectOnPlane(vehicleBody.velocity, Vector3.up)" not in speed_camera or "planarVelocity.magnitude * 3.6f" not in speed_camera:
        errors.append("speed camera FOV effect must derive speed from planar vehicle velocity")

# Guard Phase 2 mobile driving, nitro and camera behaviour.
nitro_path = root / "Assets/Scripts/Vehicle/NitroBoostController.cs"
if nitro_path.is_file():
    nitro_source = nitro_path.read_text(encoding="utf-8")
    if "Vector3.ProjectOnPlane(body.velocity, Vector3.up)" not in nitro_source or "Vector3.Dot(planarVelocity, planarForward) * 3.6f" not in nitro_source:
        errors.append("nitro activation must use signed forward planar road speed, excluding vertical/reverse/lateral velocity")
    for token in ("charge = Mathf.Max(0f", "charge = Mathf.Min(1f", "body.AddForce(transform.forward * safeForce", "remainingDeltaSpeed * body.mass / dt", "private static float SafeFinite", "capacitySeconds = SafeFinite(capacitySeconds, 5f, 1f, 120f)", "minimumSpeedKph = SafeFinite(minimumSpeedKph, 12f, 0f, 300f)", "private void OnDisable()", "requested = false", "IsBoosting = false"):
        if token not in nitro_source:
            errors.append(f"nitro boost/recharge behaviour is missing: {token}")

# Drift scoring must reject reverse skids and bank earned combo points on teardown.
drift_path = root / "Assets/Scripts/Modes/DriftScoreController.cs"
if drift_path.is_file():
    drift_source = drift_path.read_text(encoding="utf-8")
    for token in ("private void NormalizeSettings()", "private void OnValidate()", "Vector3.SignedAngle(planarForward, velocity.normalized, Vector3.up)", "forwardSpeed > 0.5f", "if (body == null) return;", "if (IsDrifting || comboScore > 0) BankCombo()"):
        if token not in drift_source:
            errors.append(f"drift scoring safety is missing: {token}")

mobile_path = root / "Assets/Scripts/Vehicle/MobileVehicleInput.cs"
if mobile_path.is_file():
    mobile_source = mobile_path.read_text(encoding="utf-8")
    for token in ("SetLeftHeld", "SetRightHeld", "SetSteeringHeld(int sourceId", "SetThrottleHeld(int sourceId", "SetBrakeHeld(int sourceId", "SetHandbrakeHeld(int sourceId", "SetNitroHeld(int sourceId", "leftSources.Count > 0", "throttleSources", "forward && reverse", "ReleaseAll()", "nitro.SetBoost(false)", "private static float SafeAxis(float value)", "inputSuppressed", "vehicle.SetSteering(SafeAxis(value))", "vehicle.SetThrottle(CanDrive ? result : 0f)", "vehicle.SetBrake(CanDrive ? result : 0f)", "private void RefreshApplicationInputState()", "SetInputSuppressed(!applicationFocused || applicationPaused)", "private bool applicationFocused = true", "private bool applicationPaused"):
        if token not in mobile_source:
            errors.append(f"mobile driving input safety is missing: {token}")

speed_camera_path = root / "Assets/Scripts/Camera/SpeedCameraEffects.cs"
if speed_camera_path.is_file():
    speed_camera = speed_camera_path.read_text(encoding="utf-8")
    if "Vector3.ProjectOnPlane(vehicleBody.velocity, Vector3.up)" not in speed_camera or "planarVelocity.magnitude * 3.6f" not in speed_camera:
        errors.append("speed camera FOV effect must derive speed from planar vehicle velocity")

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
    for token in ("SetSteeringHeld(int sourceId", "leftHeld || leftSources.Count > 0", "rightHeld || rightSources.Count > 0"):
        if token not in mobile_input:
            errors.append(f"mobile steering multi-touch handling is missing: {token}")
    for token in ("input.SetSteeringHeld(SourceId, true, true)", "input.SetSteeringHeld(SourceId, false, true)", "input.SetSteeringHeld(SourceId, true, false)", "input.SetSteeringHeld(SourceId, false, false)"):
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

# AI forward sensing range must grow with speed so the stopping-distance model can act in time.
ai_driver_path = root / "Assets/Scripts/AI/WaypointAIDriver.cs"
if ai_driver_path.is_file():
    ai_driver_source = ai_driver_path.read_text(encoding="utf-8")
    for token in ("float forwardDetectionDistance = Mathf.Min(200f, Mathf.Max(obstacleDetectionDistance",
                  "obstacleHits, forwardDetectionDistance", "(speedMetersPerSecond * obstacleReactionSeconds + obstacleStoppingMargin) *"):
        if token not in ai_driver_source:
            errors.append(f"AI speed-aware forward detection range is missing: {token}")

# AI lane return must not merge into a blocked adjacent lane.
ai_driver_path = root / "Assets/Scripts/AI/WaypointAIDriver.cs"
if ai_driver_path.is_file():
    ai_driver_source = ai_driver_path.read_text(encoding="utf-8")
    for token in ("Vector3 returnOrigin", "GetSideClearance(returnOrigin, returnDirection)",
                  "minimumReturnClearance", "forwardMergeClearance", "mergeDirection = (transform.forward + returnDirection).normalized", "targetLaneOffset = currentLaneOffset"):
        if token not in ai_driver_source:
            errors.append(f"AI safe lane-return contract is missing: {token}")

# AI reverse recovery must verify rear clearance before and throughout reversing.
ai_driver_path = root / "Assets/Scripts/AI/WaypointAIDriver.cs"
if ai_driver_path.is_file():
    ai_driver_source = ai_driver_path.read_text(encoding="utf-8")
    for token in ("reverseSafetyDistance", "private bool IsRearPathClear()", "if (!IsRearPathClear())",
                  "Physics.SphereCastNonAlloc(origin, obstacleDetectionRadius, -transform.forward",
                  "if (hitCount >= sideHits.Length) return false",
                  "vehicle.SetBrake(1f)"):
        if token not in ai_driver_source:
            errors.append(f"AI reverse recovery rear-clearance safety is missing: {token}")

# AI passing-side choice must compare both flank and forward-diagonal corridor clearance.
ai_driver_path = root / "Assets/Scripts/AI/WaypointAIDriver.cs"
if ai_driver_path.is_file():
    ai_driver_source = ai_driver_path.read_text(encoding="utf-8")
    for token in ("float leftLaneScore = Mathf.Min(leftClearance, leftForwardClearance)",
                  "float rightLaneScore = Mathf.Min(rightClearance, rightForwardClearance)",
                  "leftLaneScore > rightLaneScore + 0.25f", "rightLaneScore > leftLaneScore + 0.25f"):
        if token not in ai_driver_source:
            errors.append(f"AI full-corridor lane scoring is missing: {token}")

# AI lane-entry and return clearances must grow with vehicle speed.
ai_driver_path = root / "Assets/Scripts/AI/WaypointAIDriver.cs"
if ai_driver_path.is_file():
    ai_driver_source = ai_driver_path.read_text(encoding="utf-8")
    for token in ("laneClearanceLookaheadSeconds = SafeFinite(laneClearanceLookaheadSeconds, 0.45f, 0f, 2f)",
                  "speedMetersPerSecond * laneClearanceLookaheadSeconds"):
        if token not in ai_driver_source:
            errors.append(f"AI speed-aware lane clearance is missing: {token}")

# AI overtake lane retention must prevent an immediate weave back after clearing traffic.
ai_driver_path = root / "Assets/Scripts/AI/WaypointAIDriver.cs"
if ai_driver_path.is_file():
    ai_driver_source = ai_driver_path.read_text(encoding="utf-8")
    for token in ("laneReturnHoldSeconds = SafeFinite(laneReturnHoldSeconds, 1.5f, 0f, 10f)",
                  "laneReturnHoldTimer = Mathf.Max(0f, laneReturnHoldTimer - Time.fixedDeltaTime)",
                  "laneReturnHoldTimer = laneReturnHoldSeconds", "if (laneReturnHoldTimer > 0f)",
                  "targetLaneOffset = currentLaneOffset"):
        if token not in ai_driver_source:
            errors.append(f"AI overtake lane-retention guard is missing: {token}")

# AI cornering should progressively reduce throttle and apply braking with turn severity.
ai_driver_path = root / "Assets/Scripts/AI/WaypointAIDriver.cs"
if ai_driver_path.is_file():
    ai_driver_source = ai_driver_path.read_text(encoding="utf-8")
    for token in ("cornerThrottle = SafeFinite(cornerThrottle, 0.38f, 0f, 1f)",
                  "fullCornerAngle = SafeFinite(fullCornerAngle, 65f, 10f, 120f)",
                  "float cornerSeverity = Mathf.Clamp01(Mathf.Abs(angle) / fullCornerAngle)",
                  "raceCatchUpPerPosition = SafeFinite(raceCatchUpPerPosition, 0.025f, 0f, 0.08f)",
                  "float racePaceMultiplier = GetRacePaceMultiplier()",
                  "float effectiveCruiseThrottle = Mathf.Clamp01(cruiseThrottle * racePaceMultiplier)",
                  "float cornerThrottleTarget = Mathf.Lerp(effectiveCruiseThrottle, cornerThrottle, cornerSeverity)",
                  "private float GetRacePaceMultiplier()",
                  "raceSession.GetRacePosition(transform)",
                  "cornerBrake * Mathf.InverseLerp(0.55f, 1f, cornerSeverity)",
                  "vehicle.SetThrottle(cornerThrottleTarget)",
                  "float raceCruiseThrottle = Mathf.Clamp01(cruiseThrottle * GetRacePaceMultiplier())",
                  "Mathf.Lerp(raceCruiseThrottle, obstacleCrawlThrottle, slowFactor)",
                  "GetRacePassingSide(preferredSide)",
                  "private float GetRaceAwarenessMultiplier()",
                  "(speedMetersPerSecond * obstacleReactionSeconds + obstacleStoppingMargin) *",
                  "if (raceSession == null) return 1f",
                  "private float GetRacePassingSide(float fallbackSide)",
                  "return racePosition % 2 == 0 ? 1f : -1f",
                  "private float raceDifficultyMultiplier = 1f",
                  "public void SetRaceDifficulty(float multiplier)",
                  "Mathf.Clamp(raceDifficultyMultiplier * catchUpMultiplier, 0.75f, 1.35f)"):
        if token not in ai_driver_source:
            errors.append(f"AI progressive corner control is missing: {token}")


# Nine city profiles must remain distinct and individually addressable.
city_catalog_path = root / "Assets/Scripts/World/PakistanCityCatalog.cs"
if city_catalog_path.is_file():
    city_catalog = city_catalog_path.read_text(encoding="utf-8")
    city_ids = ("lahore", "islamabad", "karachi", "faisalabad", "sahiwal",
                "samundri", "murree", "multan", "peshawar")
    for city_id in city_ids:
        if '"'+city_id+'"' not in city_catalog:
            errors.append(f"Pakistan city catalog is missing city id: {city_id}")
    if "RequiredCityCount = 16" not in city_catalog or "public static readonly PakistanCityDefinition[] Cities" not in city_catalog:
        errors.append("Pakistan city catalog does not declare the sixteen-city collection.")
    for token in ("visualIdentity", "terrainStyle", "mainRoadCharacter", "districts", "landmarks", "worldSize", "roadWidth", "IndexOf(string cityId)"):
        if token not in city_catalog:
            errors.append(f"Pakistan city profile is missing data field or lookup: {token}")
city_builder_path = root / "Assets/Editor/PakistanCityWorldBuilder.cs"
if city_builder_path.is_file():
    city_builder = city_builder_path.read_text(encoding="utf-8")
    for token in ("GenerateAllCities()", "Assets/Scenes/Cities", "BuildDistrict(city", "BuildLandmarks(city", "BuildRegionalFeatures(city", "EditorSceneManager.SaveScene(scene, path)"):
        if token not in city_builder:
            errors.append(f"Pakistan city scene generator is missing: {token}")

# Prototype spawn scene must identify Sahiwal as the main city and menu must explain the start.
prototype_builder_path = root / "Assets/Editor/PrototypeSceneBuilder.cs"
if prototype_builder_path.is_file():
    prototype_builder = prototype_builder_path.read_text(encoding="utf-8")
    if 'PakistanRouteCatalog.StartingCityId, "Sahiwal"' not in prototype_builder:
        errors.append("prototype world does not set Sahiwal as its main city identity")
main_menu_path = root / "Assets/Scripts/UI/MainMenuHUD.cs"
if main_menu_path.is_file():
    main_menu = main_menu_path.read_text(encoding="utf-8")
    if "WELCOME TO SAHIWAL" not in main_menu or "Start in Sahiwal Free Roam" not in main_menu:
        errors.append("main menu does not present Sahiwal as the game starting city")

# Settlement ingestion must retain source provenance and never fabricate coordinates.
settlement_loader_path = root / "Assets/Scripts/World/PakistanSettlementDatabase.cs"
if settlement_loader_path.is_file():
    settlement_loader = settlement_loader_path.read_text(encoding="utf-8")
    for token in ("PakistanSettlementRecord", "administrativelyVerified", "coordinateVerified",
                  "PakistanSettlementDatabaseData", "public static PakistanSettlementRecord[] Load(TextAsset jsonAsset)",
                  "ForDistrict(PakistanSettlementRecord[] records, string district)"):
        if token not in settlement_loader:
            errors.append(f"settlement database runtime loader is missing: {token}")
settlement_import_path = root / "tools/build_settlement_database.py"
if settlement_import_path.is_file():
    settlement_import = settlement_import_path.read_text(encoding="utf-8")
    for token in ("--pbs-csv", "--osm-geojson", "administrativelyVerified", "coordinateVerified",
                  "No missing coordinate was guessed", "Pakistan Bureau of Statistics", "OpenStreetMap contributors"):
        if token not in settlement_import:
            errors.append(f"settlement importer is missing source/provenance safety: {token}")

# Connected Pakistan route graph: Sahiwal is the default hub and all major legs have ordered stops.
route_catalog_path = root / "Assets/Scripts/World/PakistanRouteCatalog.cs"
if route_catalog_path.is_file():
    route_catalog = route_catalog_path.read_text(encoding="utf-8")
    for token in ("StartingCityId = \"sahiwal\"", "sahiwal-lahore", "sahiwal-faisalabad", "sahiwal-multan",
                  "lahore-islamabad", "multan-karachi", "islamabad-murree", "islamabad-peshawar",
                  "faisalabad-multan", "sahiwal-samundri", "samundri-faisalabad", "PakistanSettlementKind.VillageBelt", "Qutab Shahana Bridge",
                  "Chak 452 GB", "Samundri", "Yousafwala", "Habibabad", "Kacha Khuh"):
        if token not in route_catalog:
            errors.append(f"connected Pakistan route graph is missing: {token}")
else:
    errors.append("missing connected Pakistan route catalog")


# Road signs must use verified cumulative route chainage and retain settlement kinds.
road_signage_path = root / "Assets/Scripts/World/PakistanRoadSignage.cs"
if road_signage_path.is_file():
    road_signage = road_signage_path.read_text(encoding="utf-8")
    for token in ("TryBuildUpcomingSigns", "PakistanSettlementKind[] stopKinds",
                  "cumulativeRoadKm", "orderedStopNames.Length != stopKinds.Length",
                  "(i > 0 && km <= previous)", "playerRouteKm > cumulativeRoadKm",
                  "FormatBoardLine", "FormatRouteConfirmation", "Mathf.CeilToInt",
                  "distanceFromPlayerKm"):
        if token not in road_signage:
            errors.append(f"road sign distance contract is missing: {token}")
else:
    errors.append("missing verified-distance road signage contract")


# Road signage runtime must track measured route chainage and render actual sign geometry.
route_tracker_path = root / "Assets/Scripts/World/PakistanRouteProgressTracker.cs"
if route_tracker_path.is_file():
    route_tracker = route_tracker_path.read_text(encoding="utf-8")
    for token in ("RouteProgressKm", "OffRouteDistanceMeters", "Vector3.Dot",
                  "Mathf.Lerp(cumulativeRoadKm[i], cumulativeRoadKm[i + 1], t)",
                  "IsProfileValid", "routeProgressKm = bestKm"):
        if token not in route_tracker:
            errors.append(f"route progress tracker is missing: {token}")
else:
    errors.append("missing measured route progress tracker")

sign_renderer_path = root / "Assets/Scripts/World/PakistanRoadsideSignageRenderer.cs"
if sign_renderer_path.is_file():
    sign_renderer = sign_renderer_path.read_text(encoding="utf-8")
    for token in ("BuildBoard", "CreatePart", "CreateText", "routeDistanceHud.text",
                  "BoardPlacement", "routeChainageKm", "PakistanRouteProgressTracker",
                  "ROUTE DATA UNAVAILABLE", "ARRIVED"):
        if token not in sign_renderer:
            errors.append(f"roadside sign renderer is missing: {token}")
else:
    errors.append("missing roadside sign renderer")

# Race-session registration is owned by the race manager, not the AI driver source.
race_manager_path = root / "Assets/Scripts/Racing/RaceSessionManager.cs"
if race_manager_path.is_file():
    race_manager_source = race_manager_path.read_text(encoding="utf-8")
    if "driver.SetRaceSession(this)" not in race_manager_source:
        errors.append("Race-session driver registration is missing from RaceSessionManager.")
    for token in ("aiDifficultyMultiplier = IsFinite(aiDifficultyMultiplier)",
                  "driver.SetRaceDifficulty(aiDifficultyMultiplier)",
                  "public void SetAIDifficulty(float multiplier)"):
        if token not in race_manager_source:
            errors.append(f"Race AI difficulty integration is missing: {token}")

if errors:
    print("\n".join("ERROR: " + item for item in errors))
    sys.exit(1)

print(f"Source hygiene checks passed for {len(sources)} C# files.")
print("Note: Unity Editor compilation and Android runtime tests are still required.")

# Roadside service gameplay must share the same minimum contract across all hubs.
roadside_requirements = {
    "Assets/Scripts/Vehicle/FuelTankController.cs": ("litresPer100Km", "idleLitresPerMinute", "vehicle.SetFuelCutoff(!HasFuel)"),
    "Assets/Scripts/World/RoadsideShop.cs": ("RoadsideShopCategory", "progression.TrySpendCash(product.price)", "inventory.Add(product.itemId, 1)"),
    "Assets/Scripts/World/PetrolStation.cs": ("CanRefuel", "maximumRefuelSpeedKph", "progression.TrySpendCash(totalCost)", "nearbyTank.AddFuel(litres)"),
    "Assets/Scripts/World/VehicleDocumentProfile.cs": ("HasDrivingLicence", "HasRegistration", "HasInsurance", "HasVehicleFitness", "AllClear"),
    "Assets/Scripts/World/TrafficPoliceCheckpoint.cs": ("documents.AllClear", "vehicle.SetTrafficStop(true)", "missingDocumentFine", "if (found == null || found != vehicle || !released) return;"),
}
for relative, tokens in roadside_requirements.items():
    path = root / relative
    if path.is_file():
        source = path.read_text(encoding="utf-8")
        for token in tokens:
            if token not in source:
                errors.append(f"roadside service requirement missing in {relative}: {token}")
contract_text = city_contract_path.read_text(encoding="utf-8") if city_contract_path.is_file() else ""
for token in ("Local Shops and Roadside Businesses", "Petrol Stations and Fuel Refilling", "Traffic Police Document Checkpoints"):
    if token not in contract_text:
        errors.append(f"all-city roadside service parity missing: {token}")

# All generated city scenes must include shops, fuel stations and document checkpoints.
roadside_builder_path = root / "Assets/Editor/PakistanRoadsideServiceBuilder.cs"
roadside_builder_text = roadside_builder_path.read_text(encoding="utf-8") if roadside_builder_path.is_file() else ""
for token in ("BuildShops(city)", "BuildPetrolStations(city)", "BuildPoliceCheckpoint(city)", "new RoadsideShopProduct", "AddComponent<PetrolStation>()", "AddComponent<TrafficPoliceCheckpoint>()"):
    if token not in roadside_builder_text:
        errors.append(f"roadside scene generation is missing: {token}")
if city_builder_path.is_file() and "PakistanRoadsideServiceBuilder.BuildCity(city);" not in city_builder_path.read_text(encoding="utf-8"):
    errors.append("city world builder does not generate roadside service locations")

# Player prototype must include fuel, papers, inventory and mobile roadside interaction.
prototype_text = (root / "Assets/Editor/PrototypeSceneBuilder.cs").read_text(encoding="utf-8")
for token in ("AddComponent<FuelTankController>()", "AddComponent<VehicleDocumentProfile>()", "AddComponent<PlayerRoadsideInventory>()", "AddComponent<RoadsideInteractionHUD>()"):
    if token not in prototype_text:
        errors.append(f"player prototype is missing roadside service component: {token}")

roadside_hud_path = root / "Assets/Scripts/UI/RoadsideInteractionHUD.cs"
if roadside_hud_path.is_file():
    roadside_hud = roadside_hud_path.read_text(encoding="utf-8")
    for token in ("TryRefuelToFull(progression)", "nearbyShop.TryBuy(i, progression, inventory)", "nearbyCheckpoint.Status"):
        if token not in roadside_hud:
            errors.append(f"roadside interaction HUD is missing: {token}")

# Every city scene must receive the shared scenic tour-stop set.
scenic_builder_path = root / "Assets/Editor/PakistanScenicTourBuilder.cs"
if scenic_builder_path.is_file():
    scenic_builder = scenic_builder_path.read_text(encoding="utf-8")
    for token in ("ScenicStopsPerCity = 3", "BuildStop(city, i, centre, feature)", "Visitor parking bay", "Scenic viewing deck", "TOUR STOP SIGN -"):
        if token not in scenic_builder:
            errors.append(f"scenic tour stop generation is missing: {token}")
if city_builder_path.is_file() and "PakistanScenicTourBuilder.BuildCity(city);" not in city_builder_path.read_text(encoding="utf-8"):
    errors.append("city world builder does not generate scenic tour stops")

# Every generated city must receive the same shared visual-detail pass.
visual_builder_path = root / "Assets/Editor/PakistanCityVisualDetailBuilder.cs"
if visual_builder_path.is_file():
    visual_builder = visual_builder_path.read_text(encoding="utf-8")
    for token in ("BuildArterialMarkings", "BuildStreetFurniture", "BuildPerimeterGreenery", "BuildBuildingFacadeDetails", "Street Light Light", "Facade Window"):
        if token not in visual_builder:
            errors.append(f"city visual detail pass is missing: {token}")
if city_builder_path.is_file():
    city_builder = city_builder_path.read_text(encoding="utf-8")
    if "PakistanCityVisualDetailBuilder.BuildCity(city)" not in city_builder:
        errors.append("city generation does not invoke the shared visual-detail pass")
