#!/usr/bin/env python3
"""Static Phase 5 traffic and AI source checks; does not compile or run Unity."""
from pathlib import Path
import sys

root = Path(__file__).resolve().parents[1]
targets = {
    "driver": root / "Assets/Scripts/AI/WaypointAIDriver.cs",
    "spawner": root / "Assets/Scripts/AI/TrafficSpawner.cs",
    "police": root / "Assets/Scripts/Modes/PoliceChaseController.cs",
    "signals": root / "Assets/Scripts/AI/TrafficSignalController.cs",
    "junction": root / "Assets/Scripts/AI/TrafficJunctionController.cs",
}
errors = []
sources = {}
for key, path in targets.items():
    if not path.is_file():
        errors.append(f"missing {key} source: {path.relative_to(root)}")
    else:
        sources[key] = path.read_text(encoding="utf-8")

checks = {
    "driver": ("ScanForward", "GetSideClearance", "stuckTimer",
               "reverseRecoveryTimer", "SetThrottle(-0.42f)", "reverseSafetyDistance = SafeFinite(reverseSafetyDistance, 5f, 1f, 30f)", "private bool IsRearPathClear()", "if (!IsRearPathClear())", "Physics.SphereCastNonAlloc(origin, obstacleDetectionRadius, -transform.forward", "if (hitCount >= sideHits.Length) return false", "ResetForRace",
               "laneChangeDistance", "currentLaneOffset", "targetLaneOffset", "laneChangeCooldownTimer",
               "laneReturnSpeed", "Vector3 returnOrigin", "returnClearance", "forwardMergeClearance", "mergeDirection = (transform.forward + returnDirection).normalized", "minimumReturnClearance", "forwardMergeClearance >= minimumReturnClearance", "targetLaneOffset = currentLaneOffset", "GetSideClearance(returnOrigin, returnDirection)", "Vector3 laneTarget", "laneShiftSteer", "avoidanceSteer", "minimumLaneClearance", "Vector3 leftMergeDirection = (transform.forward - transform.right).normalized", "Vector3 rightMergeDirection = (transform.forward + transform.right).normalized", "float leftForwardClearance = GetSideClearance(origin, leftMergeDirection)", "float rightForwardClearance = GetSideClearance(origin, rightMergeDirection)", "bool leftLaneSafe = leftClearance >= minimumLaneClearance &&", "leftForwardClearance >= minimumLaneClearance", "rightForwardClearance >= minimumLaneClearance", "bool rightLaneSafe = rightClearance >= minimumLaneClearance &&", "else if (leftLaneSafe && !rightLaneSafe)", "else if (rightLaneSafe && !leftLaneSafe)", "junctionPriority",
               "SetJunctionPermission", "SetJunctionPriority", "if (!junctionAllowed)",
                "private void OnValidate() { NormalizeSettings(); }", "private void OnEnable()", "private void OnDisable()", "vehicle.ClearInputs();",
               "private static float SafeFinite", "reachDistance = SafeFinite(reachDistance, 7f, 0.5f, 100f)",
               "cruiseThrottle = SafeFinite(cruiseThrottle, 0.72f, 0f, 1f)",
               "obstacleAvoidanceStrength = SafeFinite(obstacleAvoidanceStrength, 0.7f, 0f, 1f)",
               "obstacleDetectionDistance = SafeFinite(obstacleDetectionDistance, 9f, 1f, 100f)",
               "stuckRecoveryDelay = SafeFinite(stuckRecoveryDelay, 3f, 0.5f, 60f)",
               "junctionPriority = Mathf.Clamp(junctionPriority, 0, 10)", "private static float SafeFinite", "reachDistance = SafeFinite(reachDistance, 7f, 0.5f, 100f)", "reverseRecoveryDuration = SafeFinite(reverseRecoveryDuration, 1.1f, 0.5f, 15f)",
               "body.position = spawnPosition", "body.rotation = spawnRotation", "body.angularVelocity = Vector3.zero", "obstacleReactionSeconds = SafeFinite(obstacleReactionSeconds, 1.25f, 0.1f, 5f)", "obstacleStoppingMargin = SafeFinite(obstacleStoppingMargin, 3f, 0f, 20f)", "float speedMetersPerSecond = Mathf.Max(0f, vehicle.SpeedKph) / 3.6f;", "float forwardDetectionDistance = Mathf.Min(200f, Mathf.Max(obstacleDetectionDistance", "obstacleHits, forwardDetectionDistance", "(speedMetersPerSecond * obstacleReactionSeconds + obstacleStoppingMargin) *", "1f - Mathf.Clamp01(obstacleDistance / safeObstacleDistance)"),
    "spawner": ("SpawnTraffic", "ClearTraffic", "PooledVehicleCount",
                "Range(1, 32)", "SetTrafficEnabled", "Configure",
                "pooledPrefab != vehiclePrefab", "DiscardPool", "pooledPrefab = prefab",
                "if (i < spawned.Count) spawned[i] = car", "private void Awake()", "private void OnValidate() { NormalizeSettings(); }", "private void NormalizeSettings()",
                "spawnSpacing = float.IsNaN(spawnSpacing)", "Mathf.Clamp(spawnSpacing, 2f, 100f)",
                "CalculateRouteLength()", "private float CalculateRouteLength()", "routeCapacity", "Mathf.CeilToInt(routeLength / spawnSpacing)", "int segmentCount = loopRoute ? route.Length : route.Length - 1;", "int spawnCount = Mathf.Min(vehicleCount, routeCapacity)", "TryFindClearSpawnPose(i * spawnSpacing", "private bool TryGetSpawnPose(float distanceAlongRoute",
                "Mathf.Repeat(distanceAlongRoute, totalLength)", "distanceAlongRoute >= totalLength",
                "Vector3.Distance(from.position, to.position)", "Quaternion.LookRotation(delta / segmentLength, Vector3.up)", "private bool hasStarted", "hasStarted = true", "if (hasStarted && spawnOnStart) SpawnTraffic()", "private void OnDisable()", "ClearTraffic();"),
    "police": ("StartChase", "captureTimer", "escapeTimer",
               "hasActivePolice", "ResetChase", "AwardRace",
               "interceptLookAheadSeconds", "predictedPlayerPosition",
               "speedLimitBrake", "updatedPlanarVelocity",
               "formationSideSpacing", "formationRearSpacing",
               "predictedPlayerPosition += player.right", "policeMaxSpeed = Mathf.Max(1f, policeMaxSpeed)",
               "private void NormalizeSettings()", "escapeDistance = SafeFinite(escapeDistance, 55f, captureDistance + 1f, 500f)",
               "interceptLookAheadSeconds = SafeFinite(interceptLookAheadSeconds, 1.25f, 0f, 5f)",
               "policeVehicles = police ?? new Transform[0]", "finished = false", "rewarded = false", "policeBodies = new Rigidbody[policeVehicles != null ? policeVehicles.Length : 0]",
               "int activePolice = 0", "if (activePolice == 0) active = false",
               "policeBodies[i].position = policeStartPositions[i]", "policeBodies[i].rotation = policeStartRotations[i]", "policeBodies[i].velocity = Vector3.zero",
               "if (!hasActivePolice)", "active = false;", "private static float SafeFinite", "captureDistance = SafeFinite(captureDistance, 5f, 0.5f, 100f)", "policeAcceleration = SafeFinite(policeAcceleration, 24f, 0f, 100f)",
               'public string Status => !active && !finished ? "POLICE CHASE READY"',
               "private Rigidbody playerBody;", "playerBody = target != null ? target.GetComponent<Rigidbody>() : null",
               "private void OnValidate() { NormalizeSettings(); }",
               "if (player == null || !player.gameObject.activeInHierarchy)",
               "private void DeactivatePolice()", "private void OnDisable()",
               "if (player == null || !player.gameObject.activeInHierarchy || policeVehicles == null || policeBodies == null) return",
               "DeactivatePolice();", "policeBodies.Length != policeVehicles.Length"),
    "junction": ("OnTriggerEnter", "OnTriggerExit", "JunctionPriority",
                 "PromoteNext", "SetJunctionPermission", "zone.isTrigger", "isActiveAndEnabled",
                 "overlapCounts", "overlaps--", "priorityClaimWindow",
                 "claimTimer = priorityClaimWindow", "priorityClaimWindow = float.IsNaN(priorityClaimWindow)",
                 "activeVehicle.SetJunctionPermission(true)", "waiting[i].SetJunctionPermission(true)",
                 "private readonly List<WaypointAIDriver> staleDrivers", "private void OnValidate()",
                 "foreach (KeyValuePair<WaypointAIDriver, int> entry in overlapCounts)",
                 "if (driver == null || !driver.isActiveAndEnabled) staleDrivers.Add(driver)",
                 "overlapCounts.Remove(staleDrivers[i])"),
    "signals": ("TrafficSignalState", "greenDuration", "yellowDuration",
                "redDuration", "RequiresStop", "CycleDuration", "UpdateState",
                "private static float SafeDuration", "greenDuration = SafeDuration(greenSeconds, 12f, 300f)",
                "yellowDuration = SafeDuration(yellowSeconds, 3f, 60f)", "redDuration = SafeDuration(redSeconds, 12f, 300f)", "private static float SafeDuration", "greenDuration = SafeDuration(greenSeconds, 12f, 300f)", "startOffset = float.IsNaN(phaseOffset)"),
}
for key, tokens in checks.items():
    if key not in sources:
        continue
    for token in tokens:
        if token not in sources[key]:
            errors.append(f"{key} missing behaviour contract: {token}")

if "junction" in sources and sources["junction"].count("claimTimer = priorityClaimWindow;") < 2:
    errors.append("junction release must allow a fresh priority-claim window before promoting the next vehicle")
if "junction" in sources:
    junction = sources["junction"]
    if "claimTimer = priorityClaimWindow;" not in junction or "claimTimer = 0f;\n                PromoteNext();" in junction:
        errors.append("junction exit must wait for the priority-claim window before promoting the next vehicle")

if "driver" in sources:
    signal_stop = sources["driver"].find("ScanForward(out signal, out obstacleDistance, out obstacleSteering, out pedestrianAhead);")
    recovery = sources["driver"].find("if (reverseRecoveryTimer > 0f)")
    stuck_check = sources["driver"].find("if (moved < 0.08f")
    if signal_stop < 0 or recovery < 0 or stuck_check < 0 or not (signal_stop < recovery < stuck_check):
        errors.append("traffic-signal stop must run before reverse and stuck recovery")
    for token in ("stuckTimer = 0f;", "reverseRecoveryTimer = 0f;", "lastPosition = transform.position;", "vehicle.SetBrake(1f);"):
        if token not in sources["driver"][signal_stop:recovery]:
            errors.append(f"red-light wait must clear recovery state: {token}")
    if sources["driver"].count("private void ScanForward") != 1 or sources["driver"].count("ScanForward(out signal, out obstacleDistance, out obstacleSteering, out pedestrianAhead);") != 1:
        errors.append("expected one shared forward-sensing method")
    for token in ("QueryTriggerInteraction.Ignore", "pedestrianAhead = hitCount >= obstacleHits.Length", "obstacleDistance = 0f;",
                  
                  "private void ScanForward(out TrafficSignalController nearestSignal", "RaycastHit[] hits = obstacleHits",
                  "out float avoidanceSteer, out bool pedestrianAhead",
                  "hitCollider.GetComponentInParent<PedestrianWalker>() != null",
                  "if (pedestrianAhead)",
                  "if (hitCount >= sideHits.Length)",
                  "if (hitCount >= sideHits.Length) return 0f",
                  "hitCollider.GetComponentInParent<TrafficSignalController>()",
                  "hits[i].distance < nearest"):
        if token not in sources["driver"]:
            errors.append(f"AI side-clearance filtering missing: {token}")
    if "GetTrafficSignalAhead" in sources["driver"] or "GetObstacleDistance" in sources["driver"]:
        errors.append("duplicate forward physics queries must remain consolidated")
    for token in ("ScanForward", "signal.RequiresStop",
                  "hitCollider.GetComponentInParent<TrafficSignalController>()"):
        if token not in sources["driver"]:
            errors.append(f"AI traffic-signal integration missing: {token}")


builder_path = root / "Assets/Editor/PrototypeSceneBuilder.cs"
if not builder_path.is_file():
    errors.append("missing prototype scene builder")
else:
    builder = builder_path.read_text(encoding="utf-8")
    for token in ("CreateTrafficSignal(\"Left Lane Traffic Signal\"",
                  "CreateTrafficSignal(\"Right Lane Traffic Signal\"",
                  "TrafficSignalController", "CreateSignalLamp",
                  "CreateTrafficJunction", "Prototype Boulevard Junction",
                  "TrafficJunctionController", "SetJunctionPriority(laneX < 0f ? 6 : 4)", "Police Cruiser 1",
                  "Police Cruiser 2", "policeChase.Configure"):
        if token not in builder:
            errors.append(f"prototype traffic-signal scene integration missing: {token}")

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


# All sixteen city profiles must remain distinct and individually addressable.
city_catalog_path = root / "Assets/Scripts/World/PakistanCityCatalog.cs"
if city_catalog_path.is_file():
    city_catalog = city_catalog_path.read_text(encoding="utf-8")
    city_ids = ("lahore", "islamabad", "karachi", "faisalabad", "sahiwal",
                "samundri", "murree", "multan", "peshawar", "rawalpindi",
                "gujranwala", "hyderabad", "quetta", "bahawalpur", "sialkot", "abbottabad")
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
    print("\\n".join("ERROR: " + item for item in errors))
    sys.exit(1)
print("Phase 5 static checks passed: waypoint following, obstacle avoidance, stuck recovery, traffic-signal compliance, pooled traffic controls and police pursuit guards.")
print("Note: runtime driving, traffic density, collision and pursuit tuning still require Unity and Android play tests.")
