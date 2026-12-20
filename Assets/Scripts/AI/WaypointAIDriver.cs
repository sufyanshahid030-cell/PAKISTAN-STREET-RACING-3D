using UnityEngine;

namespace PakistanStreetRacing
{
    [RequireComponent(typeof(ArcadeVehicleController))]
    public sealed class WaypointAIDriver : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private float reachDistance = 7f;
        [SerializeField] private float cruiseThrottle = 0.72f;
        [SerializeField] private float cornerBrake = 0.25f;
        [SerializeField] private float steeringSensitivity = 1.8f;
        [SerializeField] private bool loopPath = true;
        private ArcadeVehicleController vehicle;
        private int targetIndex;

        private void Awake() { vehicle = GetComponent<ArcadeVehicleController>(); }
        private void FixedUpdate()
        {
            if (waypoints == null || waypoints.Length == 0 || waypoints[targetIndex] == null)
            {
                vehicle.ClearInputs();
                return;
            }

            Vector3 localTarget = transform.InverseTransformPoint(waypoints[targetIndex].position);
            float distance = localTarget.magnitude;
            if (distance <= reachDistance)
            {
                targetIndex++;
                if (targetIndex >= waypoints.Length)
                {
                    if (loopPath) targetIndex = 0;
                    else { vehicle.ClearInputs(); enabled = false; return; }
                }
                if (waypoints[targetIndex] == null) return;
                localTarget = transform.InverseTransformPoint(waypoints[targetIndex].position);
            }

            float angle = Mathf.Atan2(localTarget.x, Mathf.Max(0.1f, localTarget.z)) * Mathf.Rad2Deg;
            float steer = Mathf.Clamp(angle / 55f * steeringSensitivity, -1f, 1f);
            float brake = Mathf.Abs(angle) > 48f ? cornerBrake : 0f;
            vehicle.SetSteering(steer);
            vehicle.SetThrottle(brake > 0f ? 0.35f : cruiseThrottle);
            vehicle.SetBrake(brake);
        }

        public void Configure(Transform[] route, bool shouldLoop = true)
        {
            waypoints = route;
            loopPath = shouldLoop;
            targetIndex = 0;
        }
    }
}