using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class RaceSessionManager : MonoBehaviour
    {
        private sealed class CompetitorProgress
        {
            public int nextGate;
            public int lap = 1;
            public bool finished;
            public float finishTime;
            public float lastCheckpointTime;
        }

        [SerializeField, Min(1)] private int checkpointCount = 2;
        [SerializeField, Min(1)] private int totalLaps = 1;
        [SerializeField, Min(0f)] private float countdownSeconds = 3f;
        [SerializeField, Range(0.75f, 1.25f)] private float aiDifficultyMultiplier = 1f;
        [SerializeField] private Transform player;
        [SerializeField] private Vector3 spawnPosition;
        [SerializeField] private Quaternion spawnRotation;
        private PlayerProgression progression;
        private readonly Dictionary<Transform, CompetitorProgress> competitors = new Dictionary<Transform, CompetitorProgress>();
        private readonly List<Transform> registeredCompetitors = new List<Transform>();
        private readonly List<WaypointAIDriver> registeredDrivers = new List<WaypointAIDriver>();
        private int currentLap = 1;
        private int nextGate;
        private float elapsed;
        private float countdownRemaining;
        private bool raceStarted;
        private bool finished;
        private bool rewardGranted;
        private bool lastRaceRewardApplied;
        public bool LastRaceRewardApplied => lastRaceRewardApplied;
        private bool careerRewardsEnabled = true;

        public float ElapsedSeconds => elapsed;
        public float CountdownRemaining => countdownRemaining;
        public bool HasStarted => raceStarted;
        public bool IsRunning => raceStarted && !finished;
        public int NextGate => nextGate;
        public int CurrentLap => currentLap;
        public int TotalLaps => totalLaps;
        public int CompetitorCount
        {
            get
            {
                int count = 0;
                foreach (KeyValuePair<Transform, CompetitorProgress> item in competitors)
                    if (item.Key != null) count++;
                return Mathf.Max(1, count);
            }
        }
        public Transform PlayerTransform => player;
        public bool IsFinished => finished;
        public string ResultLabel { get; private set; } = "FREE RACE";
        public bool CareerRewardsEnabled => careerRewardsEnabled;
        public string Status { get; private set; } = "RACE IN PROGRESS";

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private static bool IsFinite(Vector3 value)
        {
            return IsFinite(value.x) && IsFinite(value.y) && IsFinite(value.z);
        }

        private static bool IsFinite(Quaternion value)
        {
            return IsFinite(value.x) && IsFinite(value.y) &&
                IsFinite(value.z) && IsFinite(value.w);
        }

        private void NormalizeSettings()
        {
            checkpointCount = Mathf.Clamp(checkpointCount, 1, 256);
            totalLaps = Mathf.Clamp(totalLaps, 1, 100);
            countdownSeconds = IsFinite(countdownSeconds)
                ? Mathf.Clamp(countdownSeconds, 0f, 30f) : 3f;
            aiDifficultyMultiplier = IsFinite(aiDifficultyMultiplier)
                ? Mathf.Clamp(aiDifficultyMultiplier, 0.75f, 1.25f) : 1f;
            if (!IsFinite(spawnPosition)) spawnPosition = Vector3.zero;
            if (!IsFinite(spawnRotation) || spawnRotation.sqrMagnitude < 0.000001f)
                spawnRotation = Quaternion.identity;
            else
                spawnRotation = spawnRotation.normalized;
        }

        private void Awake()
        {
            NormalizeSettings();
            if (player != null) progression = player.GetComponent<PlayerProgression>();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            NormalizeSettings();
        }
#endif

        private void Update()
        {
            if (finished) return;
            if (raceStarted)
            {
                elapsed += Time.deltaTime;
                return;
            }
            if (countdownRemaining > 0f)
            {
                countdownRemaining = Mathf.Max(0f, countdownRemaining - Time.deltaTime);
                if (countdownRemaining > 0f)
                {
                    HoldPlayerAtGrid();
                    Status = "START IN " + Mathf.CeilToInt(countdownRemaining);
                    return;
                }
            }
            HoldPlayerAtGrid();
            raceStarted = true;
            for (int i = 0; i < registeredDrivers.Count; i++)
                if (registeredDrivers[i] != null) registeredDrivers[i].enabled = true;
            Status = "GO!";
        }

        public void Configure(int checkpoints, Transform playerTransform = null, int laps = 1)
        {
            careerRewardsEnabled = true;
            ResultLabel = "FREE RACE";
            checkpointCount = Mathf.Clamp(checkpoints, 1, 256);
            totalLaps = Mathf.Clamp(laps, 1, 100);
            NormalizeSettings();
            player = playerTransform;
            progression = player != null ? player.GetComponent<PlayerProgression>() : null;
            competitors.Clear();
            // A reused race manager must not keep rival drivers from its previous setup.
            for (int i = 0; i < registeredDrivers.Count; i++)
                if (registeredDrivers[i] != null) registeredDrivers[i].enabled = false;
            registeredDrivers.Clear();
            registeredCompetitors.Clear();
            if (player != null)
            {
                spawnPosition = player.position;
                spawnRotation = player.rotation;
            }
            ResetRace();
        }

        public void RegisterCompetitor(Transform vehicleRoot)
        {
            if (vehicleRoot == null || vehicleRoot == player || registeredCompetitors.Contains(vehicleRoot)) return;
            registeredCompetitors.Add(vehicleRoot);
            competitors[vehicleRoot] = new CompetitorProgress();
            WaypointAIDriver driver = vehicleRoot.GetComponent<WaypointAIDriver>();
            if (driver != null)
            {
                if (!registeredDrivers.Contains(driver)) registeredDrivers.Add(driver);
                driver.SetRaceSession(this);
                driver.SetRaceDifficulty(aiDifficultyMultiplier);
                // A rival registered after the countdown must join an already-running race.
                driver.enabled = raceStarted && !finished;
            }
        }

        public void SetCareerRewardsEnabled(bool enabled) { careerRewardsEnabled = enabled; }

        public void SetAIDifficulty(float multiplier)
        {
            aiDifficultyMultiplier = IsFinite(multiplier)
                ? Mathf.Clamp(multiplier, 0.75f, 1.25f) : 1f;
            for (int i = 0; i < registeredDrivers.Count; i++)
                if (registeredDrivers[i] != null)
                    registeredDrivers[i].SetRaceDifficulty(aiDifficultyMultiplier);
        }

        public void SetResultLabel(string label)
        {
            string safeLabel = string.IsNullOrWhiteSpace(label) ? "RACE" : label.Trim();
            ResultLabel = safeLabel.Length > 64 ? safeLabel.Substring(0, 64) : safeLabel;
        }

        public void TryPassGate(int gateIndex, Transform vehicleRoot)
        {
            if (!raceStarted || vehicleRoot == null || gateIndex < 0 || gateIndex >= checkpointCount) return;
            // Only the player and explicitly registered race entrants may score gates.
            // Ambient traffic must never become a race competitor by crossing a trigger.
            CompetitorProgress progress;
            if (!competitors.TryGetValue(vehicleRoot, out progress)) return;
            if (progress.finished || gateIndex != progress.nextGate) return;

            progress.nextGate++;
            progress.lastCheckpointTime = Mathf.Max(0.0001f, elapsed);
            if (vehicleRoot == player)
            {
                nextGate = progress.nextGate;
                Status = "CHECKPOINT " + progress.nextGate + " / " + checkpointCount;
            }
            if (progress.nextGate < checkpointCount) return;

            if (progress.lap >= totalLaps)
            {
                progress.finished = true;
                progress.finishTime = elapsed;
                // A finished AI rival must stop driving and cannot keep disturbing the race.
                WaypointAIDriver finishedDriver = vehicleRoot.GetComponent<WaypointAIDriver>();
                if (finishedDriver != null) finishedDriver.enabled = false;
                if (vehicleRoot == player)
                {
                    finished = true;
                    for (int i = 0; i < registeredDrivers.Count; i++)
                        if (registeredDrivers[i] != null) registeredDrivers[i].enabled = false;
                    Status = "FINISH — " + FormatTime(elapsed);
                    if (!rewardGranted)
                    {
                        lastRaceRewardApplied = careerRewardsEnabled && progression != null &&
                            progression.AwardRaceResult(GetRacePosition(player));
                        rewardGranted = true;
                    }
                }
            }
            else
            {
                progress.lap++;
                progress.nextGate = 0;
                if (vehicleRoot == player)
                {
                    currentLap = progress.lap;
                    nextGate = 0;
                    Status = "LAP " + currentLap + " / " + totalLaps;
                }
            }
        }

        public int GetRacePosition(Transform vehicleRoot)
        {
            if (vehicleRoot == null) return 0;
            int position = 1;
            CompetitorProgress own;
            if (!competitors.TryGetValue(vehicleRoot, out own)) return 0;
            int ownProgress = own.finished ? checkpointCount * totalLaps + 1 :
                (own.lap - 1) * checkpointCount + own.nextGate;
            foreach (KeyValuePair<Transform, CompetitorProgress> item in competitors)
            {
                if (item.Key == null || item.Key == vehicleRoot) continue;
                CompetitorProgress other = item.Value;
                int otherProgress = other.finished ? checkpointCount * totalLaps + 1 :
                    (other.lap - 1) * checkpointCount + other.nextGate;
                if (otherProgress > ownProgress ||
                    (otherProgress == ownProgress && other.finished && !own.finished) ||
                    (otherProgress == ownProgress && other.finished && own.finished &&
                     other.finishTime > 0f && own.finishTime > 0f && other.finishTime < own.finishTime) ||
                    (otherProgress == ownProgress && !other.finished && !own.finished &&
                     other.lastCheckpointTime > 0f && own.lastCheckpointTime > 0f &&
                     other.lastCheckpointTime < own.lastCheckpointTime))
                    position++;
            }
            return position;
        }

        public string GetStandingsSummary(int maximumRows = 6)
        {
            List<Transform> ordered = new List<Transform>();
            foreach (KeyValuePair<Transform, CompetitorProgress> item in competitors)
                if (item.Key != null) ordered.Add(item.Key);
            ordered.Sort((a, b) =>
            {
                int rank = GetRacePosition(a).CompareTo(GetRacePosition(b));
                if (rank != 0) return rank;
                CompetitorProgress pa = competitors[a];
                CompetitorProgress pb = competitors[b];
                if (pa.finished && pb.finished) return pa.finishTime.CompareTo(pb.finishTime);
                if (pa.lastCheckpointTime > 0f && pb.lastCheckpointTime > 0f)
                    return pa.lastCheckpointTime.CompareTo(pb.lastCheckpointTime);
                return string.Compare(a.name, b.name, System.StringComparison.Ordinal);
            });
            int limit = Mathf.Clamp(maximumRows, 1, 20);
            System.Text.StringBuilder summary = new System.Text.StringBuilder(160);
            for (int i = 0; i < ordered.Count && i < limit; i++)
            {
                Transform entrant = ordered[i];
                CompetitorProgress progress = competitors[entrant];
                if (i > 0) summary.Append("\n");
                summary.Append(GetRacePosition(entrant)).Append(". ").Append(entrant == player ? "YOU" : entrant.name);
                if (progress.finished) summary.Append("  FINISHED  ").Append(FormatTime(progress.finishTime));
                else summary.Append("  LAP ").Append(progress.lap).Append("/").Append(totalLaps)
                    .Append("  CP ").Append(progress.nextGate).Append("/").Append(checkpointCount);
            }
            return summary.Length == 0 ? "NO RACE ENTRANTS" : summary.ToString();
        }

        private void HoldPlayerAtGrid()
        {
            if (player == null) return;
            Rigidbody body = player.GetComponent<Rigidbody>();
            if (body != null)
            {
                body.position = spawnPosition;
                body.rotation = spawnRotation;
                body.velocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
            else player.SetPositionAndRotation(spawnPosition, spawnRotation);
            ArcadeVehicleController vehicle = player.GetComponent<ArcadeVehicleController>();
            if (vehicle != null) vehicle.ClearInputs();
        }

        public void ResetRace()
        {
            elapsed = 0f;
            countdownRemaining = Mathf.Clamp(countdownSeconds, 0f, 30f);
            raceStarted = countdownSeconds <= 0f;
            nextGate = 0;
            currentLap = 1;
            finished = false;
            rewardGranted = false;
            lastRaceRewardApplied = false;
            Status = raceStarted ? "RACE IN PROGRESS" : "GET READY";
            competitors.Clear();
            if (player != null)
            {
                competitors[player] = new CompetitorProgress();
                Rigidbody body = player.GetComponent<Rigidbody>();
                if (body != null)
                {
                    // Keep the physics pose in sync when restarting a race; moving
                    // only the Transform can leave a stale Rigidbody pose for a step.
                    body.position = spawnPosition;
                    body.rotation = spawnRotation;
                    body.velocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                }
                else
                {
                    player.SetPositionAndRotation(spawnPosition, spawnRotation);
                }
                ArcadeVehicleController playerVehicle = player.GetComponent<ArcadeVehicleController>();
                if (playerVehicle != null) playerVehicle.ClearInputs();
            }
            for (int i = 0; i < registeredDrivers.Count; i++)
                if (registeredDrivers[i] != null)
                {
                    registeredDrivers[i].ResetForRace();
                    registeredDrivers[i].enabled = raceStarted;
                }
            for (int i = registeredCompetitors.Count - 1; i >= 0; i--)
            {
                Transform competitor = registeredCompetitors[i];
                if (competitor == null)
                {
                    registeredCompetitors.RemoveAt(i);
                    continue;
                }
                competitors[competitor] = new CompetitorProgress();
            }
        }

        public static string FormatTime(float seconds)
        {
            if (float.IsNaN(seconds) || float.IsInfinity(seconds)) seconds = 0f;
            seconds = Mathf.Clamp(seconds, 0f, 599999f);
            int minutes = Mathf.FloorToInt(seconds / 60f);
            float remainder = seconds - minutes * 60f;
            return minutes.ToString("00") + ":" + remainder.ToString("00.00");
        }
    }
}
