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
    "driver": ("GetObstacleDistance", "GetSideClearance", "stuckTimer",
               "reverseRecoveryTimer", "SetThrottle(-0.42f)", "ResetForRace",
               "laneChangeDistance", "currentLaneOffset", "targetLaneOffset", "laneChangeCooldownTimer",
               "laneReturnSpeed", "Vector3 laneTarget", "laneShiftSteer", "avoidanceSteer", "junctionPriority",
               "SetJunctionPermission", "SetJunctionPriority", "if (!junctionAllowed)",
               "reachDistance = Mathf.Max(0.5f, reachDistance)", "cruiseThrottle = Mathf.Clamp(cruiseThrottle, 0f, 1f)",
               "obstacleAvoidanceStrength = Mathf.Clamp01(obstacleAvoidanceStrength)",
               "obstacleDetectionDistance = Mathf.Max(1f, obstacleDetectionDistance)",
               "stuckRecoveryDelay = Mathf.Max(0.5f, stuckRecoveryDelay)",
               "junctionPriority = Mathf.Clamp(junctionPriority, 0, 10)", "private static float SafeFinite", "reachDistance = SafeFinite(reachDistance, 7f, 0.5f, 100f)", "reverseRecoveryDuration = SafeFinite(reverseRecoveryDuration, 1.1f, 0.5f, 15f)"),
    "spawner": ("SpawnTraffic", "ClearTraffic", "PooledVehicleCount",
                "Range(1, 32)", "SetTrafficEnabled", "Configure",
                "pooledPrefab != vehiclePrefab", "DiscardPool", "pooledPrefab = prefab",
                "if (i < spawned.Count) spawned[i] = car", "private void Awake()",
                "spawnSpacing = float.IsNaN(spawnSpacing)", "Mathf.Clamp(spawnSpacing, 2f, 100f)"),
    "police": ("StartChase", "captureTimer", "escapeTimer",
               "hasActivePolice", "ResetChase", "AwardRace",
               "interceptLookAheadSeconds", "predictedPlayerPosition",
               "speedLimitBrake", "updatedPlanarVelocity",
               "formationSideSpacing", "formationRearSpacing",
               "predictedPlayerPosition += player.right", "policeMaxSpeed = Mathf.Max(1f, policeMaxSpeed)",
               "private void NormalizeSettings()", "escapeDistance = Mathf.Max(captureDistance + 1f, escapeDistance)",
               "interceptLookAheadSeconds = Mathf.Clamp(interceptLookAheadSeconds, 0f, 5f)",
               "policeVehicles = police ?? new Transform[0]", "finished = false", "rewarded = false", "policeBodies = new Rigidbody[policeVehicles != null ? policeVehicles.Length : 0]",
               "int activePolice = 0", "if (activePolice == 0) active = false",
               "if (!hasActivePolice)", "active = false;", "private static float SafeFinite", "captureDistance = SafeFinite(captureDistance, 5f, 0.5f, 100f)", "policeAcceleration = SafeFinite(policeAcceleration, 24f, 0f, 100f)"),
    "junction": ("OnTriggerEnter", "OnTriggerExit", "JunctionPriority",
                 "PromoteNext", "SetJunctionPermission", "zone.isTrigger", "isActiveAndEnabled",
                 "overlapCounts", "overlaps--", "priorityClaimWindow",
                 "claimTimer = priorityClaimWindow", "priorityClaimWindow = float.IsNaN(priorityClaimWindow)"),
    "signals": ("TrafficSignalState", "greenDuration", "yellowDuration",
                "redDuration", "RequiresStop", "CycleDuration", "UpdateState",
                "Mathf.Max(1f, greenDuration)", "Mathf.Max(1f, yellowDuration)",
                "Mathf.Max(1f, redDuration)", "private static float SafeDuration", "greenDuration = SafeDuration(greenSeconds, 12f, 300f)", "startOffset = float.IsNaN(phaseOffset)"),
}
for key, tokens in checks.items():
    if key not in sources:
        continue
    for token in tokens:
        if token not in sources[key]:
            errors.append(f"{key} missing behaviour contract: {token}")

if "driver" in sources:
    if sources["driver"].count("private float GetObstacleDistance") != 1:
        errors.append("expected one obstacle detection method")
    if "hitCollider.isTrigger" not in sources["driver"]:
        errors.append("AI obstacle detection must ignore trigger colliders")
    for token in ("Physics.SphereCastNonAlloc(origin, obstacleDetectionRadius, direction",
                  "hitCollider.isTrigger", "hitCollider.GetComponentInParent<TrafficSignalController>()",
                  "sideHits[i].distance < nearest"):
        if token not in sources["driver"]:
            errors.append(f"AI side-clearance filtering missing: {token}")
    for token in ("GetTrafficSignalAhead", "signal.RequiresStop",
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

if errors:
    print("\\n".join("ERROR: " + item for item in errors))
    sys.exit(1)
print("Phase 5 static checks passed: waypoint following, obstacle avoidance, stuck recovery, traffic-signal compliance, pooled traffic controls and police pursuit guards.")
print("Note: runtime driving, traffic density, collision and pursuit tuning still require Unity and Android play tests.")
