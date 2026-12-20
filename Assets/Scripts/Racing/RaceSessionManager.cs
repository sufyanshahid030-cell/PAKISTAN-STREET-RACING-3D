using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class RaceSessionManager : MonoBehaviour
    {
        [SerializeField, Min(1)] private int checkpointCount = 2;
        [SerializeField, Min(1)] private int totalLaps = 1;
        [SerializeField] private Transform player;
        [SerializeField] private Vector3 spawnPosition;
        [SerializeField] private Quaternion spawnRotation;
        private PlayerProgression progression;
        private int currentLap = 1;
        private int nextGate;
        private float elapsed;
        private bool finished;
        private bool rewardGranted;

        public float ElapsedSeconds => elapsed;
        public int NextGate => nextGate;
        public int CurrentLap => currentLap;
        public int TotalLaps => totalLaps;
        public bool IsFinished => finished;
        public string Status { get; private set; } = "RACE IN PROGRESS";

        private void Awake()
        {
            if (player != null) progression = player.GetComponent<PlayerProgression>();
        }

        private void Update()
        {
            if (!finished) elapsed += Time.deltaTime;
        }

        public void Configure(int checkpoints, Transform playerTransform = null, int laps = 1)
        {
            checkpointCount = Mathf.Max(1, checkpoints);
            totalLaps = Mathf.Max(1, laps);
            player = playerTransform;
            progression = player != null ? player.GetComponent<PlayerProgression>() : null;
            if (player != null)
            {
                spawnPosition = player.position;
                spawnRotation = player.rotation;
            }
            ResetRace();
        }

        public void TryPassGate(int gateIndex, Transform vehicleRoot)
        {
            if (player != null && vehicleRoot != player) return;
            if (finished || gateIndex != nextGate) return;
            nextGate++;
            if (nextGate >= checkpointCount)
            {
                if (currentLap >= totalLaps)
                {
                    finished = true;
                    Status = "FINISH — " + FormatTime(elapsed);
                    if (!rewardGranted && progression != null)
                    {
                        if (!CareerEventCatalog.IsComplete(progression.CompletedCareerEvents))\n                            progression.CompleteCareerEvent();\n                        else\n                            progression.AwardRace(500, 25);
                        rewardGranted = true;
                    }
                }
                else
                {
                    currentLap++;
                    nextGate = 0;
                    Status = "LAP " + currentLap + " / " + totalLaps;
                }
            }
            else
            {
                Status = "CHECKPOINT " + nextGate + " / " + (checkpointCount - 1) + "  |  LAP " + currentLap + " / " + totalLaps;
            }
        }

        public void ResetRace()
        {
            elapsed = 0f;
            nextGate = 0;
            currentLap = 1;
            finished = false;
            rewardGranted = false;
            Status = "RACE IN PROGRESS";
            if (player != null)
            {
                player.SetPositionAndRotation(spawnPosition, spawnRotation);
                Rigidbody body = player.GetComponent<Rigidbody>();
                if (body != null)
                {
                    body.velocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                }
            }
        }

        public static string FormatTime(float seconds)
        {
            int minutes = Mathf.FloorToInt(seconds / 60f);
            float remainder = seconds - minutes * 60f;
            return minutes.ToString("00") + ":" + remainder.ToString("00.00");
        }
    }
}