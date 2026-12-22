#!/usr/bin/env python3
"""Static Phase 6 racing-mode checks; does not compile or run Unity."""
from pathlib import Path
import re
import sys

root = Path(__file__).resolve().parents[1]
files = {
    "catalog": root / "Assets/Scripts/Modes/GameModeCatalog.cs",
    "rules": root / "Assets/Scripts/Modes/RaceModeRules.cs",
    "championship": root / "Assets/Scripts/Modes/ChampionshipSeriesController.cs",
    "championship_hud": root / "Assets/Scripts/UI/ChampionshipHUD.cs",
    "race": root / "Assets/Scripts/Racing/RaceSessionManager.cs",
    "gate": root / "Assets/Scripts/Racing/RaceGate.cs",
    "drift": root / "Assets/Scripts/Modes/DriftScoreController.cs",
    "drag": root / "Assets/Scripts/Modes/DragRaceController.cs",
    "trial": root / "Assets/Scripts/Modes/TimeTrialController.cs",
    "parking": root / "Assets/Scripts/Modes/ParkingChallengeController.cs",
    "police": root / "Assets/Scripts/Modes/PoliceChaseController.cs",
}
errors = []
src = {}
files["progression"] = root / "Assets/Scripts/Progression/PlayerProgression.cs"
for key, path in files.items():
    if not path.is_file():
        errors.append(f"missing {key} source: {path.relative_to(root)}")
    else:
        src[key] = path.read_text(encoding="utf-8")

checks = {
    "catalog": ("OnlineRace", "PrivateFriendMatch", "GetOfflineModes", "ValidateCatalog", "All.Length != 15", "enumCount != All.Length"),
    "rules": ("RaceModeRuleset", "GameMode.Circuit", "GameMode.TimeTrial", "IsPlayableOffline", "Validate",
              "Enum.IsDefined(typeof(GameMode), rules.mode)", "Enum.IsDefined(typeof(GameMode), mode)",
              "Unknown game mode."),
    "championship_hud": ("StartNextEvent", "RecordEventResult", "race.ResetRace()", "race.CareerRewardsEnabled", "race.IsRunning", "race.SetResultLabel(\"CHAMPIONSHIP EVENT \" + (championship.CurrentEvent + 1))", 'race.SetResultLabel("FREE RACE")', "OnDisable", "if (awaitingResult && race != null)", 'race.SetResultLabel("FREE RACE")', "startButton.onClick.RemoveListener"),
    "championship": ("PositionPoints", "RecordEventResult", "EventsCompleted", "seriesId", "SaveSeries", "LoadOrBeginSeries", "StandingsSummary", "TryAwardUniqueReward", "private void Awake()", "eventsRequired = Mathf.Clamp(eventsRequired, 2, 20)", "completionCashReward = Mathf.Max(0, completionCashReward)", "completionReputationReward = Mathf.Max(0, completionReputationReward)", "eventRecorded[currentEvent]) return false",
              "private void NormalizeSettings()", "private void OnValidate()", "NormalizeSettings();", "Mathf.Max(0, PlayerPrefs.GetInt(Key(\"Best\"), Mathf.Max(0, PlayerPrefs.GetInt(BestSeriesKey, 0))))"),
    "race": ("TryPassGate", "GetRacePosition", "ResetRace", "FormatTime",
              "private void NormalizeSettings()", "private void OnValidate()",
              "checkpointCount = Mathf.Clamp(checkpointCount, 1, 256)",
              "totalLaps = Mathf.Clamp(totalLaps, 1, 100)",
              "countdownSeconds = IsFinite(countdownSeconds)",
              "if (!IsFinite(spawnPosition)) spawnPosition = Vector3.zero",
              "spawnRotation = spawnRotation.normalized", "private static bool IsFinite(Quaternion value)", "rewardGranted", "progression.AwardRaceResult(GetRacePosition(player))", "countdownSeconds = IsFinite(countdownSeconds)", "countdownRemaining = Mathf.Clamp(countdownSeconds, 0f, 30f)", "public bool CareerRewardsEnabled => careerRewardsEnabled", "careerRewardsEnabled = true;", "public bool IsRunning => raceStarted && !finished", "public string ResultLabel { get; private set; }", "public void SetResultLabel(string label)", "ResultLabel = \"FREE RACE\";", "ResultLabel = safeLabel", "float.IsInfinity(seconds)", "seconds = Mathf.Clamp(seconds, 0f, 599999f)", "lastCheckpointTime = Mathf.Max(0.0001f, elapsed)", "other.lastCheckpointTime < own.lastCheckpointTime", "ArcadeVehicleController playerVehicle = player.GetComponent<ArcadeVehicleController>()", "if (playerVehicle != null) playerVehicle.ClearInputs()", "body.position = spawnPosition", "body.rotation = spawnRotation", "body.angularVelocity = Vector3.zero"),
    "gate": ("OnTriggerEnter", "TryPassGate", "GetComponentInParent"),
    "drift": ("minimumSlipAngle", "maximumSlipAngle", "BankCombo", "CurrentMultiplier", "private static float SafeFinite", "Vector3.ProjectOnPlane(body.velocity, Vector3.up)", "Vector3.SignedAngle(planarForward, velocity.normalized, Vector3.up)", "forwardSpeed > 0.5f", "if (body == null) return;", "if (IsDrifting || comboScore > 0) BankCombo()", "long totalScore", "long totalCombo", "private void OnDisable()", "if (IsDrifting || comboScore > 0) BankCombo()"),
    "drag": ("minimumLaunchSpeedKph", "finishLineZ", "ResetRun", "rewarded", "private static float SafeFinite", "private void NormalizeSettings()", "cashReward = Mathf.Max(0, cashReward)", "Vector3.ProjectOnPlane(body.velocity, Vector3.up)", "Vector3.Dot(planarVelocity, planarForward) * 3.6f", "previousZ <= startLineZ", "previousZ < finishLineZ"),
    "trial": ("StartTrial", "BestTimeKeyPrefix", "BuildBestTimeKey", "bestTimeKey = BuildBestTimeKey(trialId)", "PlayerPrefs.GetFloat(bestTimeKey, 0f)", "PlayerPrefs.SetFloat(bestTimeKey, bestTime)", "SetCareerRewardsEnabled", "ResetTrial", "float.IsNaN(target)", "Mathf.Clamp(target, 10f, 3600f)", "float.IsInfinity(bestTime) || bestTime < 0f", "!race.CareerRewardsEnabled", "public bool CanStart => !active && race != null && !race.IsRunning && race.CareerRewardsEnabled", "if (active && race != null)", 'race.SetResultLabel("FREE RACE")', "bool wasActive = active", 'race.SetResultLabel("FREE RACE")', "race.SetResultLabel(\"TIME TRIAL\""),
    "parking": ("parkingRadius", "maximumAngleError", "holdSecondsRequired", "ResetChallenge", "private void NormalizeSettings()", "private static float SafeFinite", "holdSecondsRequired = SafeFinite(holdSecondsRequired, 2f, 0.1f, 120f)", "PARKING TARGET UNAVAILABLE"),
    "police": ("StartChase", "escapeTimer", "captureTimer", "ResetChase"),
}
for key, tokens in checks.items():
    if key in src:
        for token in tokens:
            if token not in src[key]:
                errors.append(f"{key} missing race-mode contract: {token}")

if "progression" in src and "NormalizeProfile" not in src.get("progression", ""):
    errors.append("player progression profile normalization is missing")
if "catalog" in src:
    catalog = src["catalog"]
    enum_match = re.search(r"public\s+enum\s+GameMode\s*\{([^}]*)\}", catalog, re.S)
    if not enum_match:
        errors.append("GameMode enum declaration could not be parsed")
    else:
        enum_names = [part.strip().split("=")[0].strip() for part in enum_match.group(1).split(",") if part.strip()]
        definitions = re.findall(r"new\s+GameModeInfo\(\s*GameMode\.(\w+)", catalog)
        if len(enum_names) != 15:
            errors.append(f"expected 15 GameMode enum values, found {len(enum_names)}")
        if len(set(enum_names)) != len(enum_names):
            errors.append("GameMode enum contains duplicate names")
        if len(definitions) != 15:
            errors.append(f"expected 15 game mode definitions, found {len(definitions)}")
        if len(set(definitions)) != len(definitions):
            errors.append("game mode catalog contains duplicate definitions")
        if set(definitions) != set(enum_names):
            missing = sorted(set(enum_names) - set(definitions))
            unknown = sorted(set(definitions) - set(enum_names))
            errors.append(f"catalog/enum mismatch; missing={missing}, unknown={unknown}")
if "championship" in src and "finishingPosition <= PositionPoints.Length" not in src["championship"]:
    errors.append("championship position scoring must safely bound the points table")
if "race" in src and "competitors.TryGetValue(vehicleRoot, out progress)" not in src["race"]:
    errors.append("race gates must only advance registered entrants")
if "race" in src and "progression.CompleteCareerEvent()" in src["race"]:
    errors.append("ordinary race completion must not silently advance the career event ladder")

if errors:
    print("\\n".join("ERROR: " + item for item in errors))
    sys.exit(1)
print("Phase 6 static checks passed: 15-mode catalog, offline rulesets, checkpoint/lap race flow, specialist challenges and championship scoring.")
print("Note: these checks do not establish Unity compilation, scene wiring, playable route content or online multiplayer readiness.")
for key, path in files.items():
    if not path.is_file():
        errors.append(f"missing {key} source: {path.relative_to(root)}")
    else:
        src[key] = path.read_text(encoding="utf-8")

checks = {
    "catalog": ("OnlineRace", "PrivateFriendMatch", "GetOfflineModes", "ValidateCatalog", "All.Length != 15", "enumCount != All.Length"),
    "rules": ("RaceModeRuleset", "GameMode.Circuit", "GameMode.TimeTrial", "IsPlayableOffline", "Validate",
              "Enum.IsDefined(typeof(GameMode), rules.mode)", "Enum.IsDefined(typeof(GameMode), mode)",
              "Unknown game mode."),
    "championship_hud": ("StartNextEvent", "RecordEventResult", "race.ResetRace()", "race.CareerRewardsEnabled", "race.IsRunning", "race.SetResultLabel(\"CHAMPIONSHIP EVENT \" + (championship.CurrentEvent + 1))", 'race.SetResultLabel("FREE RACE")', "OnDisable", "if (awaitingResult && race != null)", 'race.SetResultLabel("FREE RACE")', "startButton.onClick.RemoveListener"),
    "championship": ("PositionPoints", "RecordEventResult", "EventsCompleted", "BestSeriesKey", "AwardRace", "private void Awake()", "eventsRequired = Mathf.Clamp(eventsRequired, 2, 20)", "completionCashReward = Mathf.Max(0, completionCashReward)", "completionReputationReward = Mathf.Max(0, completionReputationReward)", "eventRecorded[currentEvent]) return false",
              "private void NormalizeSettings()", "private void OnValidate()", "NormalizeSettings();", "Mathf.Max(0, PlayerPrefs.GetInt(BestSeriesKey, 0))"),
    "race": ("TryPassGate", "GetRacePosition", "ResetRace", "FormatTime",
              "private void NormalizeSettings()", "private void OnValidate()",
              "checkpointCount = Mathf.Clamp(checkpointCount, 1, 256)",
              "totalLaps = Mathf.Clamp(totalLaps, 1, 100)",
              "countdownSeconds = IsFinite(countdownSeconds)",
              "if (!IsFinite(spawnPosition)) spawnPosition = Vector3.zero",
              "spawnRotation = spawnRotation.normalized", "private static bool IsFinite(Quaternion value)", "rewardGranted", "progression.AwardRaceResult(GetRacePosition(player))", "countdownSeconds = IsFinite(countdownSeconds)", "countdownRemaining = Mathf.Clamp(countdownSeconds, 0f, 30f)", "public bool CareerRewardsEnabled => careerRewardsEnabled", "careerRewardsEnabled = true;", "public bool IsRunning => raceStarted && !finished", "public string ResultLabel { get; private set; }", "public void SetResultLabel(string label)", "ResultLabel = \"FREE RACE\";", "ResultLabel = safeLabel", "float.IsInfinity(seconds)", "seconds = Mathf.Clamp(seconds, 0f, 599999f)", "lastCheckpointTime = Mathf.Max(0.0001f, elapsed)", "other.lastCheckpointTime < own.lastCheckpointTime", "ArcadeVehicleController playerVehicle = player.GetComponent<ArcadeVehicleController>()", "if (playerVehicle != null) playerVehicle.ClearInputs()", "body.position = spawnPosition", "body.rotation = spawnRotation", "body.angularVelocity = Vector3.zero"),
    "gate": ("OnTriggerEnter", "TryPassGate", "GetComponentInParent"),
    "drift": ("minimumSlipAngle", "maximumSlipAngle", "BankCombo", "CurrentMultiplier", "private static float SafeFinite", "Vector3.ProjectOnPlane(body.velocity, Vector3.up)", "long totalScore", "long totalCombo", "private void OnDisable()", "if (IsDrifting || comboScore > 0) BankCombo()"),
    "drag": ("minimumLaunchSpeedKph", "finishLineZ", "ResetRun", "rewarded", "private static float SafeFinite", "private void NormalizeSettings()", "cashReward = Mathf.Max(0, cashReward)", "Vector3.ProjectOnPlane(body.velocity, Vector3.up)", "Vector3.Dot(planarVelocity, planarForward) * 3.6f", "previousZ <= startLineZ", "previousZ < finishLineZ"),
    "trial": ("StartTrial", "BestTimeKeyPrefix", "BuildBestTimeKey", "bestTimeKey = BuildBestTimeKey(trialId)", "PlayerPrefs.GetFloat(bestTimeKey, 0f)", "PlayerPrefs.SetFloat(bestTimeKey, bestTime)", "SetCareerRewardsEnabled", "ResetTrial", "float.IsNaN(target)", "Mathf.Clamp(target, 10f, 3600f)", "float.IsInfinity(bestTime) || bestTime < 0f", "!race.CareerRewardsEnabled", "public bool CanStart => !active && race != null && !race.IsRunning && race.CareerRewardsEnabled", "if (active && race != null)", 'race.SetResultLabel("FREE RACE")', "bool wasActive = active", 'race.SetResultLabel("FREE RACE")', "race.SetResultLabel(\"TIME TRIAL\""),
    "parking": ("parkingRadius", "maximumAngleError", "holdSecondsRequired", "ResetChallenge", "private void NormalizeSettings()", "private static float SafeFinite", "holdSecondsRequired = SafeFinite(holdSecondsRequired, 2f, 0.1f, 120f)", "PARKING TARGET UNAVAILABLE"),
    "police": ("StartChase", "escapeTimer", "captureTimer", "ResetChase"),
}
for key, tokens in checks.items():
    if key in src:
        for token in tokens:
            if token not in src[key]:
                errors.append(f"{key} missing race-mode contract: {token}")

if "catalog" in src:
    catalog = src["catalog"]
    enum_match = re.search(r"public\s+enum\s+GameMode\s*\{([^}]*)\}", catalog, re.S)
    if not enum_match:
        errors.append("GameMode enum declaration could not be parsed")
    else:
        enum_names = [part.strip().split("=")[0].strip() for part in enum_match.group(1).split(",") if part.strip()]
        definitions = re.findall(r"new\s+GameModeInfo\(\s*GameMode\.(\w+)", catalog)
        if len(enum_names) != 15:
            errors.append(f"expected 15 GameMode enum values, found {len(enum_names)}")
        if len(set(enum_names)) != len(enum_names):
            errors.append("GameMode enum contains duplicate names")
        if len(definitions) != 15:
            errors.append(f"expected 15 game mode definitions, found {len(definitions)}")
        if len(set(definitions)) != len(definitions):
            errors.append("game mode catalog contains duplicate definitions")
        if set(definitions) != set(enum_names):
            missing = sorted(set(enum_names) - set(definitions))
            unknown = sorted(set(definitions) - set(enum_names))
            errors.append(f"catalog/enum mismatch; missing={missing}, unknown={unknown}")
if "championship" in src and "finishingPosition <= PositionPoints.Length" not in src["championship"]:
    errors.append("championship position scoring must safely bound the points table")
if "race" in src and "competitors.TryGetValue(vehicleRoot, out progress)" not in src["race"]:
    errors.append("race gates must only advance registered entrants")
if "race" in src and "progression.CompleteCareerEvent()" in src["race"]:
    errors.append("ordinary race completion must not silently advance the career event ladder")

if errors:
    print("\\n".join("ERROR: " + item for item in errors))
    sys.exit(1)
print("Phase 6 static checks passed: 15-mode catalog, offline rulesets, checkpoint/lap race flow, specialist challenges and championship scoring.")
print("Note: these checks do not establish Unity compilation, scene wiring, playable route content or online multiplayer readiness.")
