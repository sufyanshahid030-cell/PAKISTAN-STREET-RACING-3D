using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class DragRaceController : MonoBehaviour
    {
        [SerializeField] private Transform vehicle;
        [SerializeField] private float startLineZ = 0f;
        [SerializeField] private float finishLineZ = 45f;
        [SerializeField] private float minimumLaunchSpeedKph = 8f;
        [SerializeField] private int cashReward = 750;
        [SerializeField] private int reputationReward = 35;
        private ArcadeVehicleController driving;
        private Rigidbody body;
        private float previousZ;
        private PlayerProgression progression;
        private float raceTime;
        private bool started;
        private bool completed;
        private bool rewarded;

        public bool IsStarted => started;
        public bool IsCompleted => completed;
        public float RaceTime => raceTime;
        public string Status => completed ? "DRAG FINISHED" : started ? "FULL THROTTLE!" : "APPROACH START LINE";

        private static float SafeFinite(float value, float fallback, float minimum, float maximum)
        {
            return float.IsNaN(value) || float.IsInfinity(value)
                ? fallback : Mathf.Clamp(value, minimum, maximum);
        }

        private void Awake() { NormalizeSettings(); }

        private void NormalizeSettings()
        {
            startLineZ = SafeFinite(startLineZ, 0f, -100000f, 90000f);
            finishLineZ = SafeFinite(finishLineZ, 45f, startLineZ + 10f, 100000f);
            minimumLaunchSpeedKph = SafeFinite(minimumLaunchSpeedKph, 8f, 0f, 500f);
            cashReward = Mathf.Max(0, cashReward);
            reputationReward = Mathf.Max(0, reputationReward);
        }

        public void Configure(Transform playerVehicle, float startZ, float finishZ)
        {
            vehicle = playerVehicle;
            startLineZ = SafeFinite(startZ, 0f, -100000f, 90000f);
            finishLineZ = SafeFinite(finishZ, startLineZ + 45f, startLineZ + 10f, 200000f);
            NormalizeSettings();
            driving = vehicle != null ? vehicle.GetComponent<ArcadeVehicleController>() : null;
            body = vehicle != null ? vehicle.GetComponent<Rigidbody>() : null;
            progression = vehicle != null ? vehicle.GetComponent<PlayerProgression>() : null;
            ResetRun();
        }

        private void Update()
        {
            if (vehicle == null || driving == null || completed) return;
            float currentZ = vehicle.position.z;
            Vector3 planarVelocity = body != null
                ? Vector3.ProjectOnPlane(body.velocity, Vector3.up) : Vector3.zero;
            Vector3 planarForward = Vector3.ProjectOnPlane(vehicle.forward, Vector3.up).normalized;
            if (planarForward.sqrMagnitude < 0.0001f) planarForward = vehicle.forward;
            float forwardSpeedKph = Vector3.Dot(planarVelocity, planarForward) * 3.6f;
            if (!started && previousZ <= startLineZ && currentZ > startLineZ &&
                forwardSpeedKph >= minimumLaunchSpeedKph)
                started = true;
            if (started)
            {
                raceTime += Time.deltaTime;
                if (previousZ < finishLineZ && currentZ >= finishLineZ)
                {
                    completed = true;
                    if (!rewarded && progression != null)
                    {
                        progression.AwardRace(cashReward, reputationReward);
                        rewarded = true;
                    }
                }
            }
            previousZ = currentZ;
        }

        public void ResetRun()
        {
            raceTime = 0f;
            previousZ = vehicle != null ? vehicle.position.z : startLineZ;
            started = false;
            completed = false;
            rewarded = false;
        }
    }
}
