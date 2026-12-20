#!/usr/bin/env python3
"""Static Phase 5 traffic and AI source checks; does not compile or run Unity."""
from pathlib import Path
import sys

root = Path(__file__).resolve().parents[1]
targets = {
    "driver": root / "Assets/Scripts/AI/WaypointAIDriver.cs",
    "spawner": root / "Assets/Scripts/AI/TrafficSpawner.cs",
    "police": root / "Assets/Scripts/Modes/PoliceChaseController.cs",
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
               "reverseRecoveryTimer", "SetThrottle(-0.42f)", "ResetForRace"),
    "spawner": ("SpawnTraffic", "ClearTraffic", "PooledVehicleCount",
                "Range(1, 32)", "SetTrafficEnabled", "Configure"),
    "police": ("StartChase", "captureTimer", "escapeTimer",
               "hasActivePolice", "ResetChase", "AwardRace"),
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

if errors:
    print("\\n".join("ERROR: " + item for item in errors))
    sys.exit(1)
print("Phase 5 static checks passed: waypoint following, obstacle avoidance, stuck recovery, pooled traffic controls and police pursuit guards.")
print("Note: runtime driving, traffic density, collision and pursuit tuning still require Unity and Android play tests.")
