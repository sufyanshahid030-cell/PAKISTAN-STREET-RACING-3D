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
        private PlayerProgression progression;
        private float raceTime;
        private bool started;
        private bool completed;
        private bool rewarded;

        public bool IsStarted => started;
        public bool IsCompleted => completed;
        public float RaceTime => raceTime;
        public string Status => completed ? "DRAG FINISHED" : started ? "FULL THROTTLE!" : "APPROACH START LINE";

        public void Configure(Transform playerVehicle, float startZ, float finishZ)
        {
            vehicle = playerVehicle;
            startLineZ = startZ;
            finishLineZ = Mathf.Max(startZ + 10f, finishZ);
            driving = vehicle != null ? vehicle.GetComponent<ArcadeVehicleController>() : null;
            progression = vehicle != null ? vehicle.GetComponent<PlayerProgression>() : null;
            ResetRun();
        }

        private void Update()
        {
            if (vehicle == null || driving == null || completed) return;
            if (!started && vehicle.position.z >= startLineZ && driving.SpeedKph >= minimumLaunchSpeedKph)
                started = true;
            if (!started) return;
            raceTime += Time.deltaTime;
            if (vehicle.position.z < finishLineZ) return;

            completed = true;
            if (!rewarded && progression != null)
            {
                progression.AwardRace(cashReward, reputationReward);
                rewarded = true;
            }
        }

        public void ResetRun()
        {
            raceTime = 0f;
            started = false;
            completed = false;
            rewarded = false;
        }
    }
}
