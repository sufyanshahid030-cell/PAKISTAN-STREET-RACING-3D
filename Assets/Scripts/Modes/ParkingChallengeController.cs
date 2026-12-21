using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class ParkingChallengeController : MonoBehaviour
    {
        private const string RewardClaimedKey = "PSR_Parking_RewardClaimed";
        [SerializeField] private Transform vehicle;
        [SerializeField] private Transform parkingTarget;
        [SerializeField] private float parkingRadius = 2.8f;
        [SerializeField] private float maximumSpeedKph = 2f;
        [SerializeField, Range(1f, 90f)] private float maximumAngleError = 18f;
        [SerializeField] private float holdSecondsRequired = 2f;
        private ArcadeVehicleController driving;
        private PlayerProgression progression;
        private float elapsed;
        private float holdTime;
        private bool active;
        private bool completed;

        public bool IsActive => active;
        public bool IsCompleted => completed;
        public float Elapsed => elapsed;
        public float HoldProgress => Mathf.Clamp01(holdTime / Mathf.Max(0.1f, holdSecondsRequired));
        public string Status
        {
            get
            {
                if (completed) return "PARKING COMPLETE!";
                if (!active) return "READY TO PARK";
                if (vehicle == null || parkingTarget == null || driving == null) return "PARKING TARGET UNAVAILABLE";
                if (Vector3.Distance(vehicle.position, parkingTarget.position) > parkingRadius) return "MOVE INTO THE PARKING BAY";
                if (Quaternion.Angle(vehicle.rotation, parkingTarget.rotation) > maximumAngleError) return "ALIGN THE CAR WITH THE BAY";
                return driving.SpeedKph > maximumSpeedKph ? "SLOW DOWN AND STOP" : "HOLD POSITION...";
            }
        }

        private void Awake() { NormalizeSettings(); }

        private static float SafeFinite(float value, float fallback, float minimum, float maximum)
        {
            return float.IsNaN(value) || float.IsInfinity(value)
                ? fallback : Mathf.Clamp(value, minimum, maximum);
        }

        private void NormalizeSettings()
        {
            parkingRadius = SafeFinite(parkingRadius, 2.8f, 0.1f, 50f);
            maximumSpeedKph = SafeFinite(maximumSpeedKph, 2f, 0f, 50f);
            maximumAngleError = SafeFinite(maximumAngleError, 18f, 1f, 90f);
            holdSecondsRequired = SafeFinite(holdSecondsRequired, 2f, 0.1f, 120f);
        }

        public void Configure(Transform player, Transform target)
        {
            NormalizeSettings();
            vehicle = player;
            parkingTarget = target;
            driving = player != null ? player.GetComponent<ArcadeVehicleController>() : null;
            progression = player != null ? player.GetComponent<PlayerProgression>() : null;
            ResetChallenge();
        }

        public void StartChallenge()
        {
            if (vehicle == null || parkingTarget == null || driving == null || active) return;
            completed = false;
            active = true;
            elapsed = 0f;
            holdTime = 0f;
        }

        private void Update()
        {
            if (!active || completed || vehicle == null || parkingTarget == null || driving == null) return;
            elapsed += Time.deltaTime;
            bool inBay = Vector3.Distance(vehicle.position, parkingTarget.position) <= parkingRadius;
            bool aligned = Quaternion.Angle(vehicle.rotation, parkingTarget.rotation) <= maximumAngleError;
            if (inBay && aligned && driving.SpeedKph <= maximumSpeedKph) holdTime += Time.deltaTime;
            else holdTime = 0f;
            if (holdTime < holdSecondsRequired) return;
            completed = true;
            active = false;
            if (progression != null && PlayerPrefs.GetInt(RewardClaimedKey, 0) == 0)
            {
                progression.AwardRace(600, 30);
                PlayerPrefs.SetInt(RewardClaimedKey, 1);
                PlayerPrefs.Save();
            }
        }

        public void ResetChallenge()
        {
            active = false;
            completed = false;
            elapsed = 0f;
            holdTime = 0f;
        }
    }
}