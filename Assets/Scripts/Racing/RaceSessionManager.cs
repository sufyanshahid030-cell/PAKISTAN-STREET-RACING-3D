using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class RaceSessionManager : MonoBehaviour
    {
        [SerializeField, Min(1)] private int checkpointCount = 2;
        private int nextGate;
        private float elapsed;
        private bool finished;
        private Transform player;
        private Vector3 spawnPosition;
        private Quaternion spawnRotation;

        public float ElapsedSeconds => elapsed;
        public int NextGate => nextGate;
        public bool IsFinished => finished;
        public string Status { get; private set; } = "RACE IN PROGRESS";

        private void Update()
        {
            if (!finished) elapsed += Time.deltaTime;
        }

        public void Configure(int checkpoints, Transform playerTransform = null)
        {
            checkpointCount = Mathf.Max(1, checkpoints);
            player = playerTransform;
            if (player != null)
            {
                spawnPosition = player.position;
                spawnRotation = player.rotation;
            }
            ResetRace();
        }

        public void TryPassGate(int gateIndex)
        {
            if (finished || gateIndex != nextGate) return;
            nextGate++;
            if (nextGate >= checkpointCount)
            {
                finished = true;
                Status = "FINISH — " + FormatTime(elapsed);
            }
            else
            {
                Status = "CHECKPOINT " + nextGate + " / " + (checkpointCount - 1);
            }
        }

        public void ResetRace()
        {
            elapsed = 0f;
            nextGate = 0;
            finished = false;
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